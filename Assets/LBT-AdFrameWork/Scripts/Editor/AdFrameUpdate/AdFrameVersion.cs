#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace LBT.AdFrame.Editor {
	public static class AdFrameVersion {
		public const string FrameworkAssetRoot = "Assets/LBT-AdFrameWork";
		public const string ReadmeAssetPath = FrameworkAssetRoot + "/readme.txt";
		public const string SettingsAssetPath = FrameworkAssetRoot + "/update-settings.json";
		public const string PackExcludeAssetPath = FrameworkAssetRoot + "/pack-exclude.txt";

		public const string VersionHeaderPrefix = "LBT-AdFrameWork-Version:";

		static readonly Regex VersionHeaderRegex =
			new Regex(@"^LBT-AdFrameWork-Version:\s*(\S+)\s*$", RegexOptions.Multiline | RegexOptions.Compiled);

		static readonly Regex LegacyBlockRegex =
			new Regex(@"^=+\s*version\s*([\d.]+)\s*=+\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase | RegexOptions.Compiled);

		public static string GetFrameworkDiskPath() =>
			Path.Combine(Application.dataPath, "LBT-AdFrameWork");

		public static string GetProjectRootPath() => Path.GetDirectoryName(Application.dataPath);

		public static string GetBackupRootPath() =>
			Path.Combine(GetProjectRootPath(), "LBT-AdFrameWork_Backups");

		public static string ReadLocalVersion() {
			var diskPath = Path.GetFullPath(ReadmeAssetPath.Replace('/', Path.DirectorySeparatorChar));
			if (!File.Exists(diskPath))
				return "0.0.0";

			var text = File.ReadAllText(diskPath);
			var headerMatch = VersionHeaderRegex.Match(text);
			if (headerMatch.Success)
				return NormalizeVersion(headerMatch.Groups[1].Value);

			var legacyMatch = LegacyBlockRegex.Match(text);
			if (legacyMatch.Success)
				return NormalizeVersion(legacyMatch.Groups[1].Value);

			return "0.0.0";
		}

		public static string NormalizeVersion(string raw) {
			if (string.IsNullOrWhiteSpace(raw))
				return "0.0.0";
			return raw.Trim().TrimStart('v', 'V');
		}

		public static int CompareVersion(string a, string b) {
			if (TryParseVersion(a, out var va) && TryParseVersion(b, out var vb))
				return va.CompareTo(vb);
			return string.Compare(NormalizeVersion(a), NormalizeVersion(b), StringComparison.OrdinalIgnoreCase);
		}

		public static bool TryParseVersion(string raw, out Version version) {
			version = null;
			raw = NormalizeVersion(raw);
			if (Version.TryParse(raw, out var parsed)) {
				version = parsed;
				return true;
			}

			if (int.TryParse(raw, out var major)) {
				version = new Version(major, 0);
				return true;
			}

			return false;
		}

		public static string FormatDisplayVersion(string raw) {
			var normalized = NormalizeVersion(raw);
			return string.IsNullOrEmpty(normalized) ? "?" : "v" + normalized;
		}

		public static bool TryWriteRelease(string version, string changelogText, out string error) {
			error = null;
			version = NormalizeVersion(version);
			if (CompareVersion(version, "0.0.0") <= 0) {
				error = "版本号无效";
				return false;
			}

			var diskPath = Path.GetFullPath(ReadmeAssetPath.Replace('/', Path.DirectorySeparatorChar));
			if (!File.Exists(diskPath)) {
				error = "readme.txt 不存在";
				return false;
			}

			try {
				var text = File.ReadAllText(diskPath);
				text = UpdateVersionHeader(text, version);
				text = InsertOrReplaceChangelogBlock(text, version, changelogText);
				File.WriteAllText(diskPath, text);
				AssetDatabase.ImportAsset(ReadmeAssetPath);
				return true;
			}
			catch (Exception ex) {
				error = ex.Message;
				return false;
			}
		}

		static string UpdateVersionHeader(string text, string version) {
			var lines = SplitLines(text);
			if (lines.Count == 0) {
				lines.Add(VersionHeaderPrefix + " " + version);
				return JoinLines(lines);
			}

			if (lines[0].StartsWith(VersionHeaderPrefix, StringComparison.OrdinalIgnoreCase))
				lines[0] = VersionHeaderPrefix + " " + version;
			else
				lines.Insert(0, VersionHeaderPrefix + " " + version);

			return JoinLines(lines);
		}

		static string InsertOrReplaceChangelogBlock(string text, string version, string changelogText) {
			var lines = SplitLines(text);
			var blockLines = BuildChangelogBlockLines(version, changelogText);
			var blockHeader = blockLines[0];

			var existingIndex = -1;
			for (var i = 0; i < lines.Count; i++) {
				if (string.Equals(lines[i].Trim(), blockHeader.Trim(), StringComparison.OrdinalIgnoreCase)) {
					existingIndex = i;
					break;
				}
			}

			if (existingIndex >= 0) {
				var removeCount = 1;
				while (existingIndex + removeCount < lines.Count) {
					var next = lines[existingIndex + removeCount].Trim();
					if (next.StartsWith("====") || next.StartsWith("----"))
						break;
					removeCount++;
				}
				lines.RemoveRange(existingIndex, removeCount);
			}

			var insertAt = 1;
			for (; insertAt < lines.Count; insertAt++) {
				var line = lines[insertAt].Trim();
				if (string.IsNullOrEmpty(line))
					continue;
				if (line.StartsWith("（") || line.Contains("版本号"))
					continue;
				if (line.StartsWith(VersionHeaderPrefix, StringComparison.OrdinalIgnoreCase))
					continue;
				break;
			}

			lines.InsertRange(insertAt, blockLines);
			if (insertAt + blockLines.Count < lines.Count && !string.IsNullOrWhiteSpace(lines[insertAt + blockLines.Count]))
				lines.Insert(insertAt + blockLines.Count, string.Empty);

			return JoinLines(lines);
		}

		static List<string> BuildChangelogBlockLines(string version, string changelogText) {
			var result = new List<string> {
				$"=============================version{version}=============================",
			};

			if (string.IsNullOrWhiteSpace(changelogText))
				return result;

			foreach (var rawLine in changelogText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)) {
				var line = rawLine.Trim();
				if (string.IsNullOrEmpty(line))
					continue;
				if (!line.StartsWith("+"))
					line = "+" + line;
				result.Add(line);
			}

			return result;
		}

		static List<string> SplitLines(string text) =>
			new List<string>(text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None));

		static string JoinLines(List<string> lines) => string.Join("\r\n", lines);
	}
}
#endif
