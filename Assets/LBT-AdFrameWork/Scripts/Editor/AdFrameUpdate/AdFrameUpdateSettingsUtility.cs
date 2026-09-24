#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace LBT.AdFrame.Editor {
	public static class AdFrameUpdateSettingsUtility {
		public const string PlatformSdkPathSegment = "platform-sdk";

		public static readonly string[] BuiltInUpdatePreservePaths = {
			"Scenes/AdviseScene.unity",
			"Scenes/AdviseScene.unity.meta",
		};

		public static AdFrameUpdateSettings LoadOrCreate() {
			var assetPath = AdFrameVersion.SettingsAssetPath;
			var diskPath = Path.GetFullPath(assetPath.Replace('/', Path.DirectorySeparatorChar));
			if (!File.Exists(diskPath)) {
				var defaults = AdFrameMaintainerBridge.IsMaintainer
					? CreateMaintainerDefaultSettings()
					: CreateUserDefaultSettings();
				Save(defaults);
				return defaults;
			}

			try {
				var json = File.ReadAllText(diskPath);
				var settings = JsonUtility.FromJson<AdFrameUpdateSettings>(json);
				if (settings == null)
					return AdFrameMaintainerBridge.IsMaintainer
						? CreateMaintainerDefaultSettings()
						: CreateUserDefaultSettings();
				if (settings.preserveRelativePaths == null || settings.preserveRelativePaths.Length == 0)
					settings.preserveRelativePaths = CreateUserDefaultSettings().preserveRelativePaths;
				if (AdFrameMaintainerBridge.IsMaintainer &&
				    string.IsNullOrWhiteSpace(settings.iisPublishDirectory))
					settings.iisPublishDirectory = CreateMaintainerDefaultSettings().iisPublishDirectory;
				return settings;
			}
			catch (Exception ex) {
				Debug.LogWarning("[AdFrameUpdate] 读取 update-settings.json 失败，使用默认配置: " + ex.Message);
				return AdFrameMaintainerBridge.IsMaintainer
					? CreateMaintainerDefaultSettings()
					: CreateUserDefaultSettings();
			}
		}

		public static void Save(AdFrameUpdateSettings settings) {
			var assetPath = AdFrameVersion.SettingsAssetPath;
			var diskPath = Path.GetFullPath(assetPath.Replace('/', Path.DirectorySeparatorChar));
			var dir = Path.GetDirectoryName(diskPath);
			if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
				Directory.CreateDirectory(dir);

			File.WriteAllText(diskPath, JsonUtility.ToJson(settings, true));
			AssetDatabase.ImportAsset(assetPath);
		}

		public static AdFrameUpdateSettings CreateUserDefaultSettings() {
			return new AdFrameUpdateSettings {
				serverBaseUrl = "http://BF-202505151054:8088",
				platformSdkServerBaseUrl = "http://BF-202505151054:8088/platform-sdk",
				platformSdkPublishDirectory = @"F:\LBT_AdFrame\platform-sdk",
				preserveRelativePaths = MergePreservePaths(
					BuiltInUpdatePreservePaths,
					new[] {
						"update-settings.json",
						"update-settings.json.meta",
					}),
				deleteOrphansOnUpdate = false,
			};
		}

		public static AdFrameUpdateSettings CreateMaintainerDefaultSettings() {
			var settings = CreateUserDefaultSettings();
			settings.iisPublishDirectory = @"F:\LBT_AdFrame";
			settings.platformSdkPublishDirectory = @"F:\LBT_AdFrame\platform-sdk";
			return settings;
		}

		public static string GetPlatformSdkServerBaseUrl(AdFrameUpdateSettings settings) {
			if (settings != null && !string.IsNullOrWhiteSpace(settings.platformSdkServerBaseUrl))
				return settings.platformSdkServerBaseUrl.Trim().TrimEnd('/');

			var frameworkUrl = (settings?.serverBaseUrl ?? "http://BF-202505151054:8088").Trim().TrimEnd('/');
			return frameworkUrl + "/" + PlatformSdkPathSegment;
		}

		public static string GetPlatformSdkPublishDirectory(AdFrameUpdateSettings settings) {
			if (settings != null && !string.IsNullOrWhiteSpace(settings.platformSdkPublishDirectory))
				return settings.platformSdkPublishDirectory.Trim();

			var root = settings?.iisPublishDirectory;
			if (string.IsNullOrWhiteSpace(root))
				root = @"F:\LBT_AdFrame";
			return Path.Combine(root.Trim(), PlatformSdkPathSegment);
		}

		public static string BuildPlatformSdkManifestUrl(AdFrameUpdateSettings settings) {
			return GetPlatformSdkServerBaseUrl(settings) + "/" + PlatformSdkPluginService.ManifestFileName;
		}

		public static HashSet<string> BuildPreserveSet(AdFrameUpdateSettings settings) {
			var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (var path in BuiltInUpdatePreservePaths) {
				var normalized = NormalizeRelativePath(path);
				if (!string.IsNullOrEmpty(normalized))
					set.Add(normalized);
			}

			if (settings?.preserveRelativePaths == null)
				return set;

			foreach (var path in settings.preserveRelativePaths) {
				var normalized = NormalizeRelativePath(path);
				if (!string.IsNullOrEmpty(normalized))
					set.Add(normalized);
			}

			return set;
		}

		static string[] MergePreservePaths(params string[][] groups) {
			var list = new List<string>();
			var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (var group in groups) {
				if (group == null)
					continue;
				foreach (var path in group) {
					var normalized = NormalizeRelativePath(path);
					if (string.IsNullOrEmpty(normalized) || !seen.Add(normalized))
						continue;
					list.Add(normalized);
				}
			}
			return list.ToArray();
		}

		public static string NormalizeRelativePath(string path) {
			if (string.IsNullOrWhiteSpace(path))
				return string.Empty;
			return path.Replace('\\', '/').Trim().TrimStart('/');
		}

		public static string BuildManifestUrl(string serverBaseUrl) {
			var baseUrl = (serverBaseUrl ?? string.Empty).Trim().TrimEnd('/');
			return baseUrl + "/manifest.json";
		}

		public static string BuildPackageUrl(string serverBaseUrl, string fileName) {
			var baseUrl = (serverBaseUrl ?? string.Empty).Trim().TrimEnd('/');
			return baseUrl + "/" + Uri.EscapeDataString(fileName).Replace("%2F", "/");
		}
	}
}
#endif
