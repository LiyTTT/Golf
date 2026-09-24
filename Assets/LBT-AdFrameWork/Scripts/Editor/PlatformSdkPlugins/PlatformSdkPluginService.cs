#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using UnityEditor;
using UnityEngine;

namespace LBT.AdFrame.Editor {
	public static class PlatformSdkPluginService {
		public const string ManifestFileName = "platform-sdk-manifest.json";

		public struct ManifestFetchResult {
			public bool success;
			public string error;
			public PlatformSdkManifest manifest;
		}

		public static string BuildManifestUrl(string serverBaseUrl) {
			var baseUrl = (serverBaseUrl ?? string.Empty).Trim().TrimEnd('/');
			return baseUrl + "/" + ManifestFileName;
		}

		public static string BuildPackageUrl(string serverBaseUrl, string fileName) {
			return AdFrameUpdateSettingsUtility.BuildPackageUrl(serverBaseUrl, fileName);
		}

		public static ManifestFetchResult FetchManifest(string serverBaseUrl) {
			var url = BuildManifestUrl(serverBaseUrl);
			try {
				using var client = new WebClient();
				var json = client.DownloadString(url);
				var manifest = JsonUtility.FromJson<PlatformSdkManifest>(json);
				if (manifest == null || manifest.packages == null || manifest.packages.Length == 0) {
					return new ManifestFetchResult {
						success = false,
						error = "platform-sdk-manifest.json 缺少 packages 数组",
					};
				}
				return new ManifestFetchResult { success = true, manifest = manifest };
			}
			catch (Exception ex) {
				return new ManifestFetchResult { success = false, error = ex.Message + " (" + url + ")" };
			}
		}

		public static PlatformSdkPackageEntry FindPackage(PlatformSdkManifest manifest, string id) {
			if (manifest?.packages == null || string.IsNullOrEmpty(id))
				return null;
			return manifest.packages.FirstOrDefault(p =>
				string.Equals(p.id, id, StringComparison.OrdinalIgnoreCase));
		}

		public static PlatformSdkInstalledInfo[] DetectInstalledPlugins() {
			var results = new List<PlatformSdkInstalledInfo>();
			var seenGroups = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

			foreach (var descriptor in PlatformSdkPluginRegistry.All) {
				if (!string.IsNullOrEmpty(descriptor.sharedDetectionGroup)) {
					if (!seenGroups.Add(descriptor.sharedDetectionGroup))
						continue;
				}

				var matchedPath = FindFirstExistingAssetPath(descriptor.detectAssetPaths);
				if (matchedPath == null)
					continue;

				results.Add(new PlatformSdkInstalledInfo {
					descriptor = descriptor,
					matchedPath = matchedPath,
				});
			}

			return results.ToArray();
		}

		public static PlatformSdkMatchReport AnalyzeMacroMatch(PlatformSdkManifest manifest) {
			var report = new PlatformSdkMatchReport {
				installed = DetectInstalledPlugins(),
			};

			var actives = SetWebDefine.GetActiveWebDefineMacros();
			if (actives.Count == 0) {
				report.status = PlatformSdkMatchStatus.MacroNotSet;
				report.summary = "当前 WebGL 未配置任何 WEB_* 平台宏。";
				report.recommendation = BuildInstalledHint(report.installed) +
				                        "请先在「设置平台参数」或 WebGL 宏中设置目标平台。";
				return report;
			}

			if (actives.Count > 1) {
				report.status = PlatformSdkMatchStatus.MultipleMacros;
				report.activeMacro = string.Join("、", actives);
				report.summary = $"检测到多个 WebGL 平台宏：{report.activeMacro}。";
				report.recommendation = "请仅保留一个 WEB_* 宏，并确保已安装对应平台 SDK。";
				return report;
			}

			report.activeMacro = actives[0];
			report.activeMacroIndex = SetWebDefine.GetMacroIndex(report.activeMacro);

			if (report.activeMacro == "WEB_EDITOR" ||
			    SetWebDefine.GetPlatformFromDefineSymbol(report.activeMacro) == Platform.Editor) {
				report.status = PlatformSdkMatchStatus.EditorMode;
				report.summary = "当前为 WEB_EDITOR 调试宏，无需导入平台 SDK。";
				report.recommendation = report.installed.Length > 0
					? "工程内检测到平台 SDK，但 Editor 宏下通常不需要。打包前请切换为目标平台宏。"
					: "可直接在 Editor 下调试；正式打包前请切换目标平台宏并导入对应 SDK。";
				return report;
			}

			if (report.activeMacroIndex == null || report.activeMacroIndex < 0) {
				report.status = PlatformSdkMatchStatus.MacroNotSet;
				report.summary = $"当前宏 {report.activeMacro} 不在本工具 WEB_* 列表内。";
				report.recommendation = "请检查 Project Settings → WebGL 宏。";
				return report;
			}

			var expected = PlatformSdkPluginRegistry.GetByWebDefineIndex(report.activeMacroIndex.Value);
			if (expected == null) {
				report.status = PlatformSdkMatchStatus.MacroNotSet;
				report.summary = $"宏 {report.activeMacro} 暂无 SDK 检测规则。";
				return report;
			}

			if (report.installed.Length > 1) {
				report.status = PlatformSdkMatchStatus.MultiplePluginsInstalled;
				report.summary = "工程内检测到多个平台 SDK：" +
				                 string.Join("、", report.installed.Select(i => i.descriptor.displayName)) + "。";
				report.recommendation =
					$"当前宏为 {report.activeMacro}（{expected.displayName}）。请移除无关 SDK，仅保留与宏匹配的平台插件。";
				TryAttachSuggestedDownload(report, manifest, expected.id);
				return report;
			}

			if (report.installed.Length == 0) {
				report.status = PlatformSdkMatchStatus.MissingPlugin;
				report.summary = $"当前宏 {report.activeMacro}（{expected.displayName}），但工程内未检测到对应 SDK。";
				report.recommendation = TryAttachSuggestedDownload(report, manifest, expected.id)
					? $"建议下载并导入：{FormatPackageHint(report.suggestedDownload)}"
					: "请从「平台 SDK」页获取 manifest 并下载对应 unitypackage。";
				return report;
			}

			var installed = report.installed[0];
			if (IsMacroCompatibleWithInstalled(report.activeMacroIndex.Value, installed.descriptor)) {
				report.status = PlatformSdkMatchStatus.Matched;
				report.summary =
					$"宏 {report.activeMacro} 与已安装 SDK（{installed.descriptor.displayName}）匹配。";
				report.recommendation = $"检测路径：Assets/{installed.matchedPath}";
				return report;
			}

			report.status = PlatformSdkMatchStatus.WrongPluginInstalled;
			report.summary =
				$"当前宏 {report.activeMacro}（{expected.displayName}），但工程内为 {installed.descriptor.displayName} SDK。";
			report.recommendation = TryAttachSuggestedDownload(report, manifest, expected.id)
				? $"应下载并导入：{FormatPackageHint(report.suggestedDownload)}；并移除或忽略 {installed.descriptor.displayName} SDK。"
				: $"请导入 {expected.displayName} 对应 unitypackage，并检查是否混入了 {installed.descriptor.displayName} SDK。";
			return report;
		}

		static bool TryAttachSuggestedDownload(PlatformSdkMatchReport report, PlatformSdkManifest manifest, string id) {
			report.suggestedDownload = FindPackage(manifest, id);
			return report.suggestedDownload != null;
		}

		static string FormatPackageHint(PlatformSdkPackageEntry entry) {
			if (entry == null)
				return string.Empty;
			return string.IsNullOrEmpty(entry.version)
				? entry.fileName
				: $"{entry.fileName}（v{entry.version}）";
		}

		static string BuildInstalledHint(PlatformSdkInstalledInfo[] installed) {
			if (installed == null || installed.Length == 0)
				return string.Empty;
			return "已检测到：" + string.Join("、", installed.Select(i => i.descriptor.displayName)) + "。\n";
		}

		static bool IsMacroCompatibleWithInstalled(int macroIndex, PlatformSdkPluginDescriptor installedDescriptor) {
			if (installedDescriptor.webDefineIndex == macroIndex)
				return true;
			if (string.IsNullOrEmpty(installedDescriptor.sharedDetectionGroup))
				return false;
			var expected = PlatformSdkPluginRegistry.GetByWebDefineIndex(macroIndex);
			return expected != null &&
			       string.Equals(expected.sharedDetectionGroup, installedDescriptor.sharedDetectionGroup,
				       StringComparison.OrdinalIgnoreCase);
		}

		static string FindFirstExistingAssetPath(string[] relativePaths) {
			if (relativePaths == null)
				return null;

			foreach (var relative in relativePaths) {
				if (string.IsNullOrWhiteSpace(relative))
					continue;

				var normalized = relative.Replace('\\', '/').Trim().TrimStart('/');
				var fullPath = Path.Combine(Application.dataPath, normalized.Replace('/', Path.DirectorySeparatorChar));
				if (Directory.Exists(fullPath) || File.Exists(fullPath))
					return normalized;
			}

			return null;
		}

		public static bool DownloadPackage(string serverBaseUrl, PlatformSdkPackageEntry entry, out string downloadedPath, out string error) {
			downloadedPath = null;
			error = null;
			if (entry == null || string.IsNullOrEmpty(entry.fileName)) {
				error = "包信息不完整";
				return false;
			}

			var url = BuildPackageUrl(serverBaseUrl, entry.fileName);
			var tempDir = Path.Combine(Path.GetTempPath(), "LBT-PlatformSdkPlugins");
			Directory.CreateDirectory(tempDir);
			downloadedPath = Path.Combine(tempDir, entry.fileName);

			try {
				if (File.Exists(downloadedPath))
					File.Delete(downloadedPath);

				EditorUtility.DisplayProgressBar("平台 SDK 下载", entry.fileName, 0.1f);
				using var client = new WebClient();
				client.DownloadFile(url, downloadedPath);

				if (!File.Exists(downloadedPath) || new FileInfo(downloadedPath).Length == 0) {
					error = "下载完成但文件为空，请检查服务器上是否存在该 unitypackage。";
					downloadedPath = null;
					return false;
				}
			}
			catch (Exception ex) {
				error = ex.Message + "\nURL: " + url;
				downloadedPath = null;
				return false;
			}
			finally {
				EditorUtility.ClearProgressBar();
			}

			if (!string.IsNullOrEmpty(entry.sha256)) {
				var actual = AdFrameHashUtility.ComputeSha256(downloadedPath);
				if (!string.Equals(actual, entry.sha256.Trim(), StringComparison.OrdinalIgnoreCase)) {
					error = $"SHA256 校验失败。期望 {entry.sha256}，实际 {actual}";
					try { File.Delete(downloadedPath); } catch { /* ignore */ }
					downloadedPath = null;
					return false;
				}
			}

			return true;
		}

		public static void ImportDownloadedPackage(string unityPackagePath) {
			if (string.IsNullOrEmpty(unityPackagePath) || !File.Exists(unityPackagePath)) {
				EditorUtility.DisplayDialog("导入失败", "unitypackage 文件不存在。", "确定");
				return;
			}

			AssetDatabase.ImportPackage(unityPackagePath, true);
		}
	}
}
#endif
