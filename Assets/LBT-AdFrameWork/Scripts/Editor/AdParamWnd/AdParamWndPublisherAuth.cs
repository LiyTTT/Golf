#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace LBT.AdFrame.Editor {
	[Serializable]
	public class AdParamWndPublisherLocalConfig {
		public string publishToken = string.Empty;
		public string publishUrl = string.Empty;
		public string ossAccessKeyId = string.Empty;
		public string ossAccessKeySecret = string.Empty;
		public string ossBucket = string.Empty;
		public string ossEndpoint = string.Empty;
		public string ossObjectPrefix = "UnityAD/AdParamWnd";
		public string intranetPublishUrl = string.Empty;

		public bool HasOssCredentials =>
			!string.IsNullOrWhiteSpace(ossAccessKeyId) &&
			!string.IsNullOrWhiteSpace(ossAccessKeySecret) &&
			!string.IsNullOrWhiteSpace(ossBucket) &&
			!string.IsNullOrWhiteSpace(ossEndpoint);

		public bool HasHttpPublish =>
			!string.IsNullOrWhiteSpace(publishUrl) &&
			!string.IsNullOrWhiteSpace(publishToken);
	}

	public static class AdParamWndPublisherAuth {
		public const string LocalConfigPath = "Assets/Editor/Lbt/AdSettings/AdParamWndPublisher.local.json";

		public static bool CanPublish {
			get {
				var config = Load();
				return config != null && (config.HasOssCredentials || config.HasHttpPublish);
			}
		}

		public static AdParamWndPublisherLocalConfig Load() {
			string fullPath = Path.GetFullPath(LocalConfigPath);
			if (!File.Exists(fullPath)) return null;
			try {
				return JsonUtility.FromJson<AdParamWndPublisherLocalConfig>(File.ReadAllText(fullPath));
			}
			catch (Exception ex) {
				Debug.LogWarning($"读取发布配置失败: {ex.Message}");
				return null;
			}
		}

		public static void Save(AdParamWndPublisherLocalConfig config) {
			if (config == null) return;
			string fullPath = Path.GetFullPath(LocalConfigPath);
			string dir = Path.GetDirectoryName(fullPath);
			if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) {
				Directory.CreateDirectory(dir);
			}
			File.WriteAllText(fullPath, JsonUtility.ToJson(config, true));
			AssetDatabase.Refresh();
		}

		[MenuItem("广告/配置发布权限（仅本机）")]
		public static void OpenPublisherConfigWindow() {
			var config = Load() ?? new AdParamWndPublisherLocalConfig {
				ossBucket = "klt-minigame",
				ossEndpoint = "oss-cn-hangzhou.aliyuncs.com",
				ossObjectPrefix = "UnityAD/AdParamWnd",
			};

			var window = EditorWindow.GetWindow<AdParamWndPublisherConfigWindow>(true, "发布权限配置", true);
			window.minSize = new Vector2(480, 360);
			window.SetConfig(config);
		}
	}

	public class AdParamWndPublishWindow : EditorWindow {
		string _version;
		string _changelog;

		public void SetDefaults(string version, string changelog) {
			_version = version;
			_changelog = changelog ?? string.Empty;
		}

		void OnGUI() {
			EditorGUILayout.LabelField("当前版本", AdParamWndVersionUtility.Current);
			_version = EditorGUILayout.TextField("发布版本号", _version);
			EditorGUILayout.LabelField("更新说明");
			_changelog = EditorGUILayout.TextArea(_changelog, GUILayout.MinHeight(72));

			EditorGUILayout.Space(8);
			if (GUILayout.Button("确认发布到服务器", GUILayout.Height(30))) {
				if (string.IsNullOrWhiteSpace(_version)) {
					EditorUtility.DisplayDialog("发布失败", "请填写版本号", "确定");
					return;
				}
				if (!EditorUtility.DisplayDialog(
					"确认发布",
					$"将打包并上传 LBT-AdFrameWork 到:\n{AdParamWndHotUpdateService.UpdateBaseUrl}\n\n版本: {_version}",
					"发布",
					"取消")) {
					return;
				}

				if (AdParamWndHotUpdateService.PublishVersion(_version, _changelog, out string error)) {
					EditorUtility.DisplayDialog("发布成功", $"版本 {_version} 已上传。", "确定");
					Close();
				}
				else {
					EditorUtility.DisplayDialog("发布失败", error, "确定");
				}
			}
		}
	}

	public class AdParamWndPublisherConfigWindow : EditorWindow {
		AdParamWndPublisherLocalConfig _config;

		public void SetConfig(AdParamWndPublisherLocalConfig config) {
			_config = config ?? new AdParamWndPublisherLocalConfig();
		}

		void OnGUI() {
			if (_config == null) _config = new AdParamWndPublisherLocalConfig();

			EditorGUILayout.HelpBox(
				"此文件仅保存在本机，不会提交 Git。同事没有此文件则无法发布版本，只能检查更新并下载。",
				MessageType.Info);

			EditorGUILayout.LabelField("方式一：阿里云 OSS 直传", EditorStyles.boldLabel);
			_config.ossAccessKeyId = EditorGUILayout.TextField("AccessKeyId", _config.ossAccessKeyId);
			_config.ossAccessKeySecret = EditorGUILayout.PasswordField("AccessKeySecret", _config.ossAccessKeySecret);
			_config.ossBucket = EditorGUILayout.TextField("Bucket", _config.ossBucket);
			_config.ossEndpoint = EditorGUILayout.TextField("Endpoint", _config.ossEndpoint);
			_config.ossObjectPrefix = EditorGUILayout.TextField("对象前缀", _config.ossObjectPrefix);

			EditorGUILayout.Space(8);
			EditorGUILayout.LabelField("方式二：HTTP 发布接口（可选）", EditorStyles.boldLabel);
			_config.publishUrl = EditorGUILayout.TextField("公网 Publish URL", _config.publishUrl);
			_config.intranetPublishUrl = EditorGUILayout.TextField("内网 Publish URL", _config.intranetPublishUrl);
			_config.publishToken = EditorGUILayout.PasswordField("Publish Token", _config.publishToken);

			EditorGUILayout.Space(12);
			if (GUILayout.Button("保存到本机", GUILayout.Height(28))) {
				AdParamWndPublisherAuth.Save(_config);
				EditorUtility.DisplayDialog("已保存", $"配置已写入:\n{AdParamWndPublisherAuth.LocalConfigPath}", "确定");
			}
		}
	}
}
#endif
