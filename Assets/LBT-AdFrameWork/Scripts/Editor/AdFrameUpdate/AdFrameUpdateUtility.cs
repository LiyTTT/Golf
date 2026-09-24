#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace LBT.AdFrame.Editor {
	public static class AdFrameUpdateUtility {
		public struct ManifestFetchResult {
			public bool success;
			public string error;
			public AdFrameUpdateManifest manifest;
			public AdFramePackageEntry latestPackage;
		}

		public static ManifestFetchResult FetchManifest(string serverBaseUrl) {
			var url = AdFrameUpdateSettingsUtility.BuildManifestUrl(serverBaseUrl);
			var json = DownloadText(url, out var error);
			if (json == null) {
				return new ManifestFetchResult { success = false, error = error };
			}

			try {
				var manifest = JsonUtility.FromJson<AdFrameUpdateManifest>(json);
				if (manifest == null || manifest.packages == null || manifest.packages.Length == 0) {
					return new ManifestFetchResult {
						success = false,
						error = "manifest.json 缺少 packages 数组",
					};
				}

				var latestVersion = AdFrameVersion.NormalizeVersion(
					string.IsNullOrEmpty(manifest.latestVersion)
						? manifest.packages[manifest.packages.Length - 1].version
						: manifest.latestVersion);

				AdFramePackageEntry latest = null;
				foreach (var pkg in manifest.packages) {
					if (AdFrameVersion.NormalizeVersion(pkg.version) == latestVersion) {
						latest = pkg;
						break;
					}
				}

				latest ??= manifest.packages
					.OrderByDescending(p => p.version, Comparer<string>.Create(AdFrameVersion.CompareVersion))
					.First();

				return new ManifestFetchResult {
					success = true,
					manifest = manifest,
					latestPackage = latest,
				};
			}
			catch (Exception ex) {
				return new ManifestFetchResult { success = false, error = "解析 manifest 失败: " + ex.Message };
			}
		}

		public static AdFramePackageEntry[] GetSortedPackages(AdFrameUpdateManifest manifest) {
			if (manifest?.packages == null || manifest.packages.Length == 0)
				return Array.Empty<AdFramePackageEntry>();
			return manifest.packages
				.OrderByDescending(p => p.version, Comparer<string>.Create(AdFrameVersion.CompareVersion))
				.ToArray();
		}

		public static bool DownloadPackage(string serverBaseUrl, AdFramePackageEntry packageEntry, out string downloadedPath, out string error) {
			downloadedPath = null;
			error = null;
			if (packageEntry == null || string.IsNullOrEmpty(packageEntry.fileName)) {
				error = "包信息不完整";
				return false;
			}

			var url = AdFrameUpdateSettingsUtility.BuildPackageUrl(serverBaseUrl, packageEntry.fileName);
			var tempDir = Path.Combine(Path.GetTempPath(), "LBT-AdFrameWork-Update");
			Directory.CreateDirectory(tempDir);
			downloadedPath = Path.Combine(tempDir, packageEntry.fileName);

			if (!DownloadFile(url, downloadedPath, out error))
				return false;

			if (!string.IsNullOrEmpty(packageEntry.sha256)) {
				var actual = AdFrameHashUtility.ComputeSha256(downloadedPath);
				if (!string.Equals(actual, packageEntry.sha256.Trim(), StringComparison.OrdinalIgnoreCase)) {
					error = $"SHA256 校验失败。期望 {packageEntry.sha256}，实际 {actual}";
					try { File.Delete(downloadedPath); } catch { /* ignore */ }
					downloadedPath = null;
					return false;
				}
			}

			return true;
		}

		public static AdFrameApplyUpdateResult ApplyDownloadedPackage(string zipPath, AdFrameUpdateSettings settings, string targetVersion = null) {
			var result = new AdFrameApplyUpdateResult();
			if (string.IsNullOrEmpty(zipPath) || !File.Exists(zipPath)) {
				result.message = "更新包不存在";
				return result;
			}

			settings ??= AdFrameUpdateSettingsUtility.LoadOrCreate();
			var preserveSet = AdFrameUpdateSettingsUtility.BuildPreserveSet(settings);
			var frameworkRoot = AdFrameVersion.GetFrameworkDiskPath();
			if (!Directory.Exists(frameworkRoot)) {
				result.message = "本地框架目录不存在";
				return result;
			}

			var localVersion = AdFrameVersion.ReadLocalVersion();
			var backupRoot = AdFrameVersion.GetBackupRootPath();
			var backupDir = Path.Combine(backupRoot, $"{DateTime.Now:yyyyMMdd_HHmmss}_v{localVersion}");
			var extractDir = Path.Combine(Path.GetTempPath(), "LBT-AdFrameWork-Extract", Guid.NewGuid().ToString("N"));

			try {
				Directory.CreateDirectory(backupDir);
				CopyDirectory(frameworkRoot, backupDir);
				result.backupPath = backupDir;

				Directory.CreateDirectory(extractDir);
				ZipFile.ExtractToDirectory(zipPath, extractDir);

				var packageRoot = ResolvePackageRoot(extractDir);
				var packageFiles = Directory
					.EnumerateFiles(packageRoot, "*", SearchOption.AllDirectories)
					.Select(f => GetRelativePath(packageRoot, f).Replace('\\', '/'))
					.ToList();

				var packageFileSet = new HashSet<string>(packageFiles, StringComparer.OrdinalIgnoreCase);
				var preservedConflicts = new List<string>();

				AssetDatabase.DisallowAutoRefresh();
				try {
					foreach (var relative in packageFiles) {
						if (preserveSet.Contains(relative)) {
							result.skippedPreserveCount++;
							var localTarget = Path.Combine(frameworkRoot, relative.Replace('/', Path.DirectorySeparatorChar));
							if (File.Exists(localTarget))
								preservedConflicts.Add(relative);
							continue;
						}

						var source = Path.Combine(packageRoot, relative.Replace('/', Path.DirectorySeparatorChar));
						var target = Path.Combine(frameworkRoot, relative.Replace('/', Path.DirectorySeparatorChar));
						var targetDir = Path.GetDirectoryName(target);
						if (!string.IsNullOrEmpty(targetDir) && !Directory.Exists(targetDir))
							Directory.CreateDirectory(targetDir);

						File.Copy(source, target, true);
						result.copiedFileCount++;
					}

					if (settings.deleteOrphansOnUpdate) {
						foreach (var localFile in Directory.EnumerateFiles(frameworkRoot, "*", SearchOption.AllDirectories)) {
							var relative = GetRelativePath(frameworkRoot, localFile).Replace('\\', '/');
							if (preserveSet.Contains(relative))
								continue;
							if (packageFileSet.Contains(relative))
								continue;

							File.Delete(localFile);
							result.deletedOrphanCount++;
						}
					}
				}
				finally {
					AssetDatabase.AllowAutoRefresh();
				}

				if (!string.IsNullOrWhiteSpace(targetVersion))
					AdFrameVersion.TryWriteRelease(targetVersion, null, out _);

				result.preservedConflictFiles = preservedConflicts.ToArray();
				result.success = true;
				result.message = BuildApplyMessage(result);
				AssetDatabase.Refresh();
				return result;
			}
			catch (Exception ex) {
				result.success = false;
				result.message = "应用更新失败: " + ex.Message;
				Debug.LogException(ex);
				return result;
			}
			finally {
				try {
					if (Directory.Exists(extractDir))
						Directory.Delete(extractDir, true);
				}
				catch {
					// ignore temp cleanup failure
				}
			}
		}

		public static AdFrameApplyUpdateResult RestoreBackup(string backupDir) {
			var result = new AdFrameApplyUpdateResult();
			if (string.IsNullOrEmpty(backupDir) || !Directory.Exists(backupDir)) {
				result.message = "备份目录不存在";
				return result;
			}

			var frameworkRoot = AdFrameVersion.GetFrameworkDiskPath();
			var safetyBackup = Path.Combine(
				AdFrameVersion.GetBackupRootPath(),
				$"{DateTime.Now:yyyyMMdd_HHmmss}_before-restore");

			try {
				Directory.CreateDirectory(safetyBackup);
				if (Directory.Exists(frameworkRoot))
					CopyDirectory(frameworkRoot, safetyBackup);

				if (Directory.Exists(frameworkRoot))
					Directory.Delete(frameworkRoot, true);
				Directory.CreateDirectory(frameworkRoot);

				AssetDatabase.DisallowAutoRefresh();
				try {
					CopyDirectory(backupDir, frameworkRoot);
				}
				finally {
					AssetDatabase.AllowAutoRefresh();
				}

				result.success = true;
				result.backupPath = safetyBackup;
				result.message = "已从备份恢复框架。恢复前当前版本已另存至:\n" + safetyBackup;
				AssetDatabase.Refresh();
				return result;
			}
			catch (Exception ex) {
				result.message = "恢复备份失败: " + ex.Message;
				return result;
			}
		}

		public static IReadOnlyList<string> ListBackups() {
			var backupRoot = AdFrameVersion.GetBackupRootPath();
			if (!Directory.Exists(backupRoot))
				return Array.Empty<string>();

			return Directory.GetDirectories(backupRoot)
				.OrderByDescending(Path.GetFileName)
				.ToArray();
		}

		static string BuildApplyMessage(AdFrameApplyUpdateResult result) {
			var sb = new StringBuilder();
			sb.AppendLine("框架更新已应用。");
			sb.AppendLine($"写入文件: {result.copiedFileCount}");
			sb.AppendLine($"保留跳过: {result.skippedPreserveCount}");
			if (result.deletedOrphanCount > 0)
				sb.AppendLine($"删除旧文件: {result.deletedOrphanCount}");
			sb.AppendLine("备份目录: " + result.backupPath);

			if (result.preservedConflictFiles != null && result.preservedConflictFiles.Length > 0) {
				sb.AppendLine();
				sb.AppendLine("以下保留文件未覆盖（本地定制仍生效，请手动对比新版本）:");
				foreach (var file in result.preservedConflictFiles)
					sb.AppendLine("  • " + file);
			}

			sb.AppendLine();
			sb.AppendLine("广告参数 SO（Assets/Resources、Assets/Editor/Lbt）不在框架目录内，不会被覆盖。");
			return sb.ToString();
		}

		static string ResolvePackageRoot(string extractDir) {
			var nested = Path.Combine(extractDir, "LBT-AdFrameWork");
			if (Directory.Exists(nested) && File.Exists(Path.Combine(nested, "readme.txt")))
				return nested;
			return extractDir;
		}

		static string DownloadText(string url, out string error) {
			error = null;
			try {
				using var client = new WebClient();
				client.Encoding = Encoding.UTF8;
				return client.DownloadString(url);
			}
			catch (Exception ex) {
				error = ex.Message + " (" + url + ")";
				return null;
			}
		}

		static bool DownloadFile(string url, string targetPath, out string error) {
			error = null;
			var dir = Path.GetDirectoryName(targetPath);
			if (!string.IsNullOrEmpty(dir))
				Directory.CreateDirectory(dir);
			if (File.Exists(targetPath))
				File.Delete(targetPath);

			try {
				using var client = new WebClient();
				client.DownloadFile(url, targetPath);
				return true;
			}
			catch (Exception ex) {
				error = ex.Message + " (" + url + ")";
				return false;
			}
		}

		static void CopyDirectory(string sourceDir, string targetDir) {
			Directory.CreateDirectory(targetDir);
			foreach (var dir in Directory.EnumerateDirectories(sourceDir, "*", SearchOption.AllDirectories)) {
				var relative = GetRelativePath(sourceDir, dir);
				Directory.CreateDirectory(Path.Combine(targetDir, relative));
			}

			foreach (var file in Directory.EnumerateFiles(sourceDir, "*", SearchOption.AllDirectories)) {
				var relative = GetRelativePath(sourceDir, file);
				var target = Path.Combine(targetDir, relative);
				var targetParent = Path.GetDirectoryName(target);
				if (!string.IsNullOrEmpty(targetParent) && !Directory.Exists(targetParent))
					Directory.CreateDirectory(targetParent);
				File.Copy(file, target, true);
			}
		}

		static string GetRelativePath(string root, string fullPath) {
			return fullPath.Substring(root.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
		}
	}
}
#endif
