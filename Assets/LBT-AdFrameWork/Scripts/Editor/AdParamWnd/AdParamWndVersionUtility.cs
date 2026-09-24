#if UNITY_EDITOR
using System;
using System.IO;
using UnityEngine;

namespace LBT.AdFrame.Editor {
	[Serializable]
	public class AdParamWndVersionData {
		public string version = "v13.0";
		public string changelog = string.Empty;
	}

	public static class AdParamWndVersionUtility {
		public const string VersionJsonPath = "Assets/LBT-AdFrameWork/AdParamWndVersion.json";
		public const string FrameworkRoot = "Assets/LBT-AdFrameWork";

		public static string Current => LoadLocal()?.version ?? "v13.0";

		public static AdParamWndVersionData LoadLocal() {
			string fullPath = Path.GetFullPath(VersionJsonPath);
			if (!File.Exists(fullPath)) return new AdParamWndVersionData();
			try {
				return JsonUtility.FromJson<AdParamWndVersionData>(File.ReadAllText(fullPath)) ?? new AdParamWndVersionData();
			}
			catch (Exception ex) {
				Debug.LogWarning($"读取版本文件失败: {ex.Message}");
				return new AdParamWndVersionData();
			}
		}

		public static void SaveLocal(AdParamWndVersionData data) {
			if (data == null) return;
			string fullPath = Path.GetFullPath(VersionJsonPath);
			string dir = Path.GetDirectoryName(fullPath);
			if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) {
				Directory.CreateDirectory(dir);
			}
			File.WriteAllText(fullPath, JsonUtility.ToJson(data, true));
		}

		public static int CompareVersion(string left, string right) {
			var a = ParseVersion(left);
			var b = ParseVersion(right);
			if (a.major != b.major) return a.major.CompareTo(b.major);
			return a.minor.CompareTo(b.minor);
		}

		public static (int major, int minor) ParseVersion(string version) {
			if (string.IsNullOrWhiteSpace(version)) return (0, 0);
			string text = version.Trim();
			if (text.StartsWith("v", StringComparison.OrdinalIgnoreCase)) {
				text = text.Substring(1);
			}
			string[] parts = text.Split('.');
			int major = 0;
			int minor = 0;
			if (parts.Length > 0) int.TryParse(parts[0], out major);
			if (parts.Length > 1) int.TryParse(parts[1], out minor);
			return (major, minor);
		}

		public static string SuggestNextVersion() {
			var parsed = ParseVersion(Current);
			return $"v{parsed.major}.{parsed.minor + 1}";
		}
	}
}
#endif
