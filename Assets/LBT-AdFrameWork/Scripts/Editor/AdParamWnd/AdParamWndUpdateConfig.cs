#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace LBT.AdFrame.Editor {
	[Serializable]
	public class AdParamWndUpdateConfigData {
		public string publicBaseUrl = AdParamWndHotUpdateService.DefaultPublicBaseUrl;
		public string intranetBaseUrl = string.Empty;
		public bool preferIntranet = true;
		public bool fallbackToPublic = true;
	}

	public static class AdParamWndUpdateConfig {
		public const string ConfigPath = "Assets/Editor/Lbt/AdSettings/AdParamWndUpdateConfig.json";

		public static AdParamWndUpdateConfigData Load() {
			string fullPath = Path.GetFullPath(ConfigPath);
			if (!File.Exists(fullPath)) {
				return CreateDefault();
			}
			try {
				var data = JsonUtility.FromJson<AdParamWndUpdateConfigData>(File.ReadAllText(fullPath));
				return data ?? CreateDefault();
			}
			catch (Exception ex) {
				Debug.LogWarning($"读取热更配置失败: {ex.Message}");
				return CreateDefault();
			}
		}

		public static void Save(AdParamWndUpdateConfigData data) {
			if (data == null) return;
			string fullPath = Path.GetFullPath(ConfigPath);
			string dir = Path.GetDirectoryName(fullPath);
			if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) {
				Directory.CreateDirectory(dir);
			}
			File.WriteAllText(fullPath, JsonUtility.ToJson(data, true));
			AssetDatabase.Refresh();
		}

		public static AdParamWndUpdateConfigData CreateDefault() {
			return new AdParamWndUpdateConfigData();
		}

		public static List<string> GetOrderedBaseUrls() {
			var config = Load();
			var urls = new List<string>();

			void TryAdd(string url) {
				if (string.IsNullOrWhiteSpace(url)) return;
				string trimmed = url.Trim().TrimEnd('/');
				if (!urls.Contains(trimmed)) urls.Add(trimmed);
			}

			if (config.preferIntranet) {
				TryAdd(config.intranetBaseUrl);
				if (config.fallbackToPublic) TryAdd(config.publicBaseUrl);
			}
			else {
				TryAdd(config.publicBaseUrl);
				if (config.fallbackToPublic) TryAdd(config.intranetBaseUrl);
			}

			if (urls.Count == 0) {
				TryAdd(AdParamWndHotUpdateService.DefaultPublicBaseUrl);
			}
			return urls;
		}

		public static bool IsIntranetBase(string baseUrl) {
			if (string.IsNullOrWhiteSpace(baseUrl)) return false;
			var config = Load();
			if (string.IsNullOrWhiteSpace(config.intranetBaseUrl)) return false;
			return baseUrl.Trim().TrimEnd('/')
				.Equals(config.intranetBaseUrl.Trim().TrimEnd('/'), StringComparison.OrdinalIgnoreCase);
		}

		[MenuItem("广告/配置热更地址（公网+内网）")]
		public static void OpenConfigWindow() {
			var window = EditorWindow.GetWindow<AdParamWndUpdateConfigWindow>(true, "热更地址配置", true);
			window.minSize = new Vector2(520, 280);
			window.SetConfig(Load());
		}
	}

	public class AdParamWndUpdateConfigWindow : EditorWindow {
		AdParamWndUpdateConfigData _config;

		public void SetConfig(AdParamWndUpdateConfigData config) {
			_config = config ?? AdParamWndUpdateConfig.CreateDefault();
		}

		void OnGUI() {
			if (_config == null) _config = AdParamWndUpdateConfig.CreateDefault();

			EditorGUILayout.HelpBox(
				"公网地址用于外网环境；内网地址用于公司局域网（如 http://192.168.x.x:8080/UnityAD/AdParamWnd）。\n" +
				"检查更新时会按优先级尝试，内网不可达时自动回退公网。此文件可提交 Git，全组共享。",
				MessageType.Info);

			_config.publicBaseUrl = EditorGUILayout.TextField("公网 Base URL", _config.publicBaseUrl);
			_config.intranetBaseUrl = EditorGUILayout.TextField("内网 Base URL", _config.intranetBaseUrl);
			_config.preferIntranet = EditorGUILayout.Toggle("优先使用内网", _config.preferIntranet);
			_config.fallbackToPublic = EditorGUILayout.Toggle("失败时回退其他地址", _config.fallbackToPublic);

			EditorGUILayout.Space(8);
			EditorGUILayout.LabelField("配置路径", AdParamWndUpdateConfig.ConfigPath);

			if (GUILayout.Button("保存配置", GUILayout.Height(28))) {
				AdParamWndUpdateConfig.Save(_config);
				EditorUtility.DisplayDialog("已保存", "热更地址配置已更新。", "确定");
			}
		}
	}
}
#endif
