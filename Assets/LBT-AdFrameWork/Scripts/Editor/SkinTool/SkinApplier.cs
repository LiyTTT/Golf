using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace LBT.AdFrameWork.EditorTools {
	/// <summary>
	/// 换皮核心逻辑：按名称查找皮肤并覆盖原资源文件。
	/// </summary>
	public static class SkinApplier {
		public const string DefaultAssetPath = "Assets/Editor/SkinLibrary.asset";

		public struct ApplyResult {
			public bool success;
			public int successCount;
			public int failCount;
			public string skinName;
			public string message;
		}

		public static SkinLibrary LoadLibrary() {
			var library = AssetDatabase.LoadAssetAtPath<SkinLibrary>(DefaultAssetPath);
			if (library != null) return library;

			string[] guids = AssetDatabase.FindAssets("t:SkinLibrary");
			if (guids.Length == 0) return null;

			string path = AssetDatabase.GUIDToAssetPath(guids[0]);
			return AssetDatabase.LoadAssetAtPath<SkinLibrary>(path);
		}

		public static string[] GetSkinNames(SkinLibrary library) {
			if (library == null || library.skins == null) return Array.Empty<string>();
			var names = new string[library.skins.Count];
			for (int i = 0; i < names.Length; i++) {
				names[i] = library.skins[i].name;
			}
			return names;
		}

		public static int FindSkinIndex(SkinLibrary library, string skinName) {
			if (library == null || library.skins == null || string.IsNullOrWhiteSpace(skinName)) {
				return -1;
			}

			string trimmed = skinName.Trim();
			for (int i = 0; i < library.skins.Count; i++) {
				if (library.skins[i].name == trimmed) return i;
			}

			for (int i = 0; i < library.skins.Count; i++) {
				if (string.Equals(library.skins[i].name, trimmed, StringComparison.OrdinalIgnoreCase)) {
					return i;
				}
			}

			return -1;
		}

		public static ApplyResult ApplySkinByName(string skinName, bool confirmOverwrite = true) {
			var library = LoadLibrary();
			if (library == null) {
				return Fail("未找到皮肤库，请先在「皮肤替换工具」中创建 SkinLibrary。");
			}

			int index = FindSkinIndex(library, skinName);
			if (index < 0) {
				return Fail($"未找到名为「{skinName.Trim()}」的皮肤。");
			}

			if (confirmOverwrite) {
				var skin = library.skins[index];
				if (!EditorUtility.DisplayDialog(
					"确认应用换皮",
					$"确定要应用皮肤「{skin.name}」吗？\n这将覆盖原始资源文件，首次覆盖会自动生成 .bak 备份。",
					"确定",
					"取消")) {
					return new ApplyResult { success = false, message = "已取消" };
				}
			}

			return ApplySkin(library, library.skins[index]);
		}

		public static ApplyResult ApplySkin(SkinLibrary library, SkinPicturesReplaceTool.SkinSet skin) {
			if (library == null) return Fail("皮肤库无效。");
			if (skin == null) return Fail("皮肤无效。");
			if (library.slots == null || library.slots.Count == 0) {
				return Fail("皮肤库中没有配置原皮槽位。");
			}

			SyncSkinEntries(library, skin);

			int successCount = 0;
			int failCount = 0;

			foreach (var slot in library.slots) {
				var entry = FindEntry(skin, slot.slotName);
				if (entry == null || entry.asset == null || string.IsNullOrEmpty(slot.originalPath)) {
					Debug.LogWarning($"槽位 {slot.slotName} 缺少原资源或替换资源，已跳过。");
					failCount++;
					continue;
				}

				string srcPath = GetAssetPathSafe(entry.asset);
				string dstPath = slot.originalPath;

				if (string.IsNullOrEmpty(srcPath) || !File.Exists(srcPath)) {
					Debug.LogWarning($"替换文件不存在：{srcPath}");
					failCount++;
					continue;
				}

				if (!string.IsNullOrEmpty(slot.backupPath) && !File.Exists(slot.backupPath)) {
					try {
						FileUtil.CopyFileOrDirectory(dstPath, slot.backupPath);
						Debug.Log($"已备份原资源到 {slot.backupPath}");
					}
					catch (Exception e) {
						Debug.LogError($"备份失败: {e.Message}");
					}
				}

				try {
					if (File.Exists(dstPath)) {
						File.Delete(dstPath);
					}

					FileUtil.CopyFileOrDirectory(srcPath, dstPath);
					Debug.Log($"已用皮肤 '{skin.name}' 替换槽位 '{slot.slotName}'");
					successCount++;
				}
				catch (Exception e) {
					Debug.LogError($"替换失败: {e.Message}");
					failCount++;
				}
			}

			AssetDatabase.Refresh();

			bool success = successCount > 0;
			return new ApplyResult {
				success = success,
				successCount = successCount,
				failCount = failCount,
				skinName = skin.name,
				message = success
					? $"换皮「{skin.name}」完成：成功 {successCount}，失败 {failCount}"
					: $"换皮「{skin.name}」失败：所有槽位均未成功替换"
			};
		}

		public static int RestoreBackup(SkinLibrary library) {
			if (library == null) return 0;

			int restoreCount = 0;
			foreach (var slot in library.slots) {
				if (string.IsNullOrEmpty(slot.backupPath) || !File.Exists(slot.backupPath) ||
				    string.IsNullOrEmpty(slot.originalPath)) {
					continue;
				}

				try {
					if (File.Exists(slot.originalPath)) {
						File.Delete(slot.originalPath);
					}

					FileUtil.CopyFileOrDirectory(slot.backupPath, slot.originalPath);
					Debug.Log($"已还原槽位 '{slot.slotName}'");
					restoreCount++;
				}
				catch (Exception e) {
					Debug.LogError($"还原失败: {e.Message}");
				}
			}

			AssetDatabase.Refresh();
			return restoreCount;
		}

		public static void SyncSkinEntries(SkinLibrary library) {
			if (library?.skins == null) return;
			foreach (var skin in library.skins) {
				SyncSkinEntries(library, skin);
			}
		}

		static void SyncSkinEntries(SkinLibrary library, SkinPicturesReplaceTool.SkinSet skin) {
			foreach (var slot in library.slots) {
				if (FindEntry(skin, slot.slotName) == null) {
					skin.entries.Add(new SkinPicturesReplaceTool.SkinEntry { slotName = slot.slotName });
				}
			}

			skin.entries.RemoveAll(e => library.slots.TrueForAll(s => s.slotName != e.slotName));
		}

		static SkinPicturesReplaceTool.SkinEntry FindEntry(
			SkinPicturesReplaceTool.SkinSet skin,
			string slotName) =>
			skin.entries.Find(e => e.slotName == slotName);

		static string GetAssetPathSafe(UnityEngine.Object obj) =>
			obj == null ? null : AssetDatabase.GetAssetPath(obj);

		static ApplyResult Fail(string message) =>
			new ApplyResult { success = false, message = message };
	}
}
