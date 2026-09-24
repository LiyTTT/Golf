using System.IO;
using UnityEditor;
using UnityEngine;

namespace LBT.AdFrame {
	public static class SetWebPlatformParam {
		public const string VivoQGGameConfigPath = "Assets/VIVO-GAME-SDK/Editor/QGGameConfig.asset";
		public const string HonorQGGameConfigPath = "Assets/QG-GAME-SDK/Editor/QGGameConfig.asset";
		public const string OppoBuildConfigPath = "Assets/OPPO-GAME-SDK_UserData/BuildConfig.asset";
		public const string Sign7aFolderAssetPath = "Assets/LBT-AdFrameWork/Sign/Sign_7a";
		public const string XmIconTargetPath = "Assets/XIAOMI-minigame/MiQGame/image/icon.png";
		public const string XmManifestPath = "Assets/XIAOMI-minigame/MiQGame/manifest.json";

		public static void Set(AdParam param) {
			if (param == null) return;

			switch (param.platform) {
				case Platform.VivoRpk:
					SetVivoParam(param);
					break;
				case Platform.HonorRpk:
					SetHonorParam(param);
					break;
				case Platform.OppoRpk:
					SetOppoParam(param);
					break;
				case Platform.XmRpk:
					SetXmParam(param);
					break;
			}
		}

		public static void SetVivoParam(AdParam param) {
#if WEB_VIVO && UNITY_EDITOR && UNITY_WEBGL
			if (param == null) {
				Debug.LogWarning("当前参数为空，无法同步 VIVO 小游戏配置");
				return;
			}

			if (param.platform != Platform.VivoRpk) {
				Debug.LogWarning($"当前平台为 {param.platform}，跳过 VIVO QGGameConfig 同步");
				return;
			}

			QGMiniGameCore.QGGameConfig configAsset = AssetDatabase.LoadAssetAtPath<QGMiniGameCore.QGGameConfig>(VivoQGGameConfigPath);
			if (configAsset == null) {
				Debug.LogError($"找不到 VIVO 配置: {VivoQGGameConfigPath}");
				return;
			}

			string buildSrc = BuildMiniGameOutputPath(param.projectName);
			EnsureDirectoryExists(buildSrc);
			SyncQGGameConfig(configAsset, param, minPlatformVersion: "1103", usTargetIconType: 0, buildSrc);
			Debug.Log($"已同步 VIVO QGGameConfig: name={configAsset.envConfig.name}, package={configAsset.envConfig.package}, version={configAsset.envConfig.versionName}({configAsset.envConfig.versionCode}), buildSrc={configAsset.buildSrc}");
#endif
		}

		public static void SetHonorParam(AdParam param) {
#if WEB_HONOR && UNITY_EDITOR && UNITY_WEBGL
			if (param == null) {
				Debug.LogWarning("当前参数为空，无法同步荣耀小游戏配置");
				return;
			}

			if (param.platform != Platform.HonorRpk) {
				Debug.LogWarning($"当前平台为 {param.platform}，跳过荣耀 QGGameConfig 同步");
				return;
			}

			QGMiniGameCore.QGGameConfig configAsset = AssetDatabase.LoadAssetAtPath<QGMiniGameCore.QGGameConfig>(HonorQGGameConfigPath);
			if (configAsset == null) {
				Debug.LogError($"找不到荣耀配置: {HonorQGGameConfigPath}");
				return;
			}

			string buildSrc = BuildMiniGameOutputPath(param.projectName);
			EnsureDirectoryExists(buildSrc);
			SyncQGGameConfig(configAsset, param, minPlatformVersion: "1200", usTargetIconType: 0, buildSrc);
			Debug.Log($"已同步荣耀 QGGameConfig: name={configAsset.envConfig.name}, package={configAsset.envConfig.package}, version={configAsset.envConfig.versionName}({configAsset.envConfig.versionCode}), buildSrc={configAsset.buildSrc}");
#endif
		}

		public static void SetOppoParam(AdParam param) {
#if WEB_OPPO && UNITY_EDITOR && UNITY_WEBGL
			if (param == null) {
				Debug.LogWarning("当前参数为空，无法同步 OPPO 小游戏配置");
				return;
			}

			if (param.platform != Platform.OppoRpk) {
				Debug.LogWarning($"当前平台为 {param.platform}，跳过 OPPO BuildConfig 同步");
				return;
			}

			if (AssetDatabase.LoadAssetAtPath<ScriptableObject>(OppoBuildConfigPath) == null) {
				Debug.LogError($"找不到 OPPO 配置: {OppoBuildConfigPath}");
				return;
			}

			string exportPath = BuildMiniGameOutputPath(param.projectName);
			EnsureDirectoryExists(exportPath);

			var fundamentals = QGMiniGame.BuildConfigAsset.Fundamentals;
			fundamentals.exportPath = exportPath;
			fundamentals.iconPath = GetProjectFullPath(SetIconAndAdvise.ICON_REPLACE_PATH);
			fundamentals.packageName = param.PackageName ?? string.Empty;
			fundamentals.projectName = param.projectName ?? string.Empty;
			fundamentals.projectVersionName = param.VersionName ?? string.Empty;
			fundamentals.projectVersion = param.VersionCode;
			fundamentals.minPlatformVersion = QGMiniGame.BuildFundamentalConfig.MIN_PLATFORM_VERSION;
			fundamentals.useCustomSign = true;
			string signRoot = GetProjectFullPath(Sign7aFolderAssetPath);
			fundamentals.signCertificate = Path.Combine(signRoot, "release", "certificate.pem");
			fundamentals.signPrivate = Path.Combine(signRoot, "release", "private.pem");
			QGMiniGame.BuildConfigAsset.AssetCache.enableBundleCache = false;
			QGMiniGame.BuildConfigAsset.Save();
			Debug.Log($"已同步 OPPO BuildConfig: name={fundamentals.projectName}, package={fundamentals.packageName}, version={fundamentals.projectVersionName}({fundamentals.projectVersion}), exportPath={fundamentals.exportPath}");
#endif
		}

		public static void SetXmParam(AdParam param) {
#if WEB_XIAOMI && UNITY_EDITOR && UNITY_WEBGL
			if (param == null) {
				Debug.LogWarning("当前参数为空，无法同步小米快游戏配置");
				return;
			}

			if (param.platform != Platform.XmRpk) {
				Debug.LogWarning($"当前平台为 {param.platform}，跳过小米快游戏配置同步");
				return;
			}

			string buildPath = BuildMiniGameOutputPath(param.projectName);
			EnsureDirectoryExists(buildPath);

			CopyIconToXmTarget(param);

			string signPath = GetProjectFullPath(Sign7aFolderAssetPath);

			SyncXmConverterPlayerPrefs(param, buildPath, signPath, release: true, portrait: false);
			UpdateXmSourceManifest(param, portrait: false);
			Debug.Log($"已同步小米快游戏配置: name={param.projectName}, package={param.PackageName}, version={param.VersionName}({param.VersionCode}), buildPath={buildPath}");
#endif
		}

#if WEB_XIAOMI && UNITY_EDITOR && UNITY_WEBGL
		// 与 MiQGameConverter 内 PlayerPrefs 键名保持一致，避免修改第三方脚本
		const string XmKeyName = "key_mi_qgame_name";
		const string XmKeyPackage = "key_mi_qgame_package";
		const string XmKeyVersion = "key_mi_qgame_version";
		const string XmKeyVersionCode = "key_mi_qgame_version_code";
		const string XmKeyBuildPath = "key_mi_qgame_build_path";
		const string XmKeyBuildMode = "key_mi_qgame_build_mode";
		const string XmKeyOrientation = "key_mi_qgame_orientation";
		const string XmKeySignPath = "key_mi_qgame_sign_path";

		static void SyncXmConverterPlayerPrefs(AdParam param, string buildPath, string signPath, bool release, bool portrait) {
			PlayerPrefs.SetString(XmKeyName, param.projectName ?? string.Empty);
			PlayerPrefs.SetString(XmKeyPackage, param.PackageName ?? string.Empty);
			PlayerPrefs.SetString(XmKeyVersion, param.VersionName ?? string.Empty);
			PlayerPrefs.SetInt(XmKeyVersionCode, param.VersionCode);
			PlayerPrefs.SetString(XmKeyBuildPath, buildPath ?? string.Empty);
			PlayerPrefs.SetInt(XmKeyBuildMode, release ? 1 : 0);
			PlayerPrefs.SetInt(XmKeyOrientation, portrait ? 1 : 0);
			if (!string.IsNullOrEmpty(signPath)) {
				PlayerPrefs.SetString(XmKeySignPath, signPath);
			}
			PlayerPrefs.Save();
		}

		static void CopyIconToXmTarget(AdParam param) {
			if (param.Icon != null) {
				string iconSrc = AssetDatabase.GetAssetPath(param.Icon);
				if (!string.IsNullOrEmpty(iconSrc)) {
					SetIconAndAdvise.CopyTextureToPath(iconSrc, XmIconTargetPath);
				}
			}
			else if (File.Exists(GetProjectFullPath(SetIconAndAdvise.ICON_REPLACE_PATH))) {
				SetIconAndAdvise.CopyTextureToPath(SetIconAndAdvise.ICON_REPLACE_PATH, XmIconTargetPath);
			}
		}

		static void UpdateXmSourceManifest(AdParam param, bool portrait) {
			string orientation = portrait ? "portrait" : "landscape";
			string manifest = "{\n";
			manifest += $"  \"package\":\"{EscapeJson(param.PackageName)}\",\n";
			manifest += $"  \"name\":\"{EscapeJson(param.projectName)}\",\n";
			manifest += $"  \"versionName\":\"{EscapeJson(param.VersionName)}\",\n";
			manifest += $"  \"versionCode\":{param.VersionCode},\n";
			manifest += "  \"minPlatformVersion\":1106,\n";
			manifest += "  \"icon\":\"/image/icon.png\",\n";
			manifest += $"  \"orientation\":\"{orientation}\",\n";
			manifest += "  \"type\":\"game\",\n";
			manifest += "  \"config\":{\"logLevel\": \"log\"},\n";
			manifest += "  \"display\":{},\n";
			manifest += "  \"subpackages\": [\n";
			manifest += "    {\n";
			manifest += "      \"name\" : \"subpackage\",\n";
			manifest += "      \"root\" : \"subpackage/\"\n";
			manifest += "    }\n";
			manifest += "  ]\n";
			manifest += "}";
			File.WriteAllText(GetProjectFullPath(XmManifestPath), manifest);
			AssetDatabase.Refresh();
		}

		static string EscapeJson(string value) {
			if (string.IsNullOrEmpty(value)) return string.Empty;
			return value.Replace("\\", "\\\\").Replace("\"", "\\\"");
		}
#endif

#if (WEB_VIVO || WEB_HONOR) && UNITY_EDITOR && UNITY_WEBGL
		static void SyncQGGameConfig(QGMiniGameCore.QGGameConfig configAsset, AdParam param, string minPlatformVersion, int usTargetIconType, string buildSrc) {
			configAsset.envConfig.icon = SetIconAndAdvise.ICON_REPLACE_PATH;
			configAsset.envConfig.package = param.PackageName ?? string.Empty;
			configAsset.envConfig.name = param.projectName ?? string.Empty;
			configAsset.envConfig.versionName = param.VersionName ?? string.Empty;
			configAsset.envConfig.versionCode = param.VersionCode.ToString();
			configAsset.envConfig.minPlatformVersion = minPlatformVersion;
			configAsset.envConfig.assetCache.enabled = false;
			configAsset.buildSrc = buildSrc;
			configAsset.useReleaseSign = true;
			configAsset.usTargetIconType = usTargetIconType;
			configAsset.useSubPkgLoading = false;

			EditorUtility.SetDirty(configAsset);
			AssetDatabase.SaveAssets();
		}
#endif

		public static string BuildMiniGameOutputPath(string projectName) {
			string safeName = string.IsNullOrWhiteSpace(projectName) ? "Game" : projectName.Trim();
			string projectRoot = Path.GetDirectoryName(Application.dataPath);
			return Path.Combine(projectRoot, "Build", "MiniGame", safeName).Replace('\\', '/');
		}

		public static void EnsureDirectoryExists(string path) {
			if (string.IsNullOrWhiteSpace(path)) return;
			if (Directory.Exists(path)) return;
			Directory.CreateDirectory(path);
			Debug.Log($"已创建导出目录: {path}");
		}

		static string GetProjectFullPath(string assetPath) {
			if (string.IsNullOrEmpty(assetPath)) return string.Empty;
			string projectRoot = Path.GetDirectoryName(Application.dataPath);
			return Path.GetFullPath(Path.Combine(projectRoot, assetPath.Replace('/', Path.DirectorySeparatorChar)));
		}
	}
}
