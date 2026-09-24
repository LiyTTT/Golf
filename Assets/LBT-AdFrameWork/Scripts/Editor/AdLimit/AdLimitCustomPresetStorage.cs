#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace LBT.AdFrame {
	public static class AdLimitCustomPresetStorage {
		public const string JsonPath = "Assets/Editor/Lbt/AdSettings/AdLimitCustomPresets.json";

		[InitializeOnLoadMethod]
		static void Bootstrap() {
			LoadAndRegister();
		}

		public static void LoadAndRegister() {
			var collection = LoadCollectionFromDisk();
			var presets = new List<IAdLimitPreset>();
			if (collection.presets != null) {
				for (int i = 0; i < collection.presets.Count; i++) {
					var record = collection.presets[i];
					if (record == null || string.IsNullOrEmpty(record.id)) continue;
					if (record.limitPara == null) record.limitPara = new AdLimitPara();
					presets.Add(new AdLimitCustomPreset(record));
				}
			}
			AdLimitPresetRegistry.ReplaceCustomPresets(presets);
		}

		public static AdLimitCustomPresetCollection LoadCollectionFromDisk() {
			EnsureFolderExists("Assets/Editor/Lbt/AdSettings");
			if (!File.Exists(JsonPath)) {
				var empty = new AdLimitCustomPresetCollection();
				WriteCollection(empty);
				return empty;
			}
			try {
				string json = File.ReadAllText(JsonPath, Encoding.UTF8);
				if (string.IsNullOrWhiteSpace(json)) {
					return new AdLimitCustomPresetCollection();
				}
				var collection = JsonUtility.FromJson<AdLimitCustomPresetCollection>(json);
				return collection ?? new AdLimitCustomPresetCollection();
			}
			catch (Exception ex) {
				Debug.LogError($"读取自定义预设失败: {JsonPath}\n{ex}");
				return new AdLimitCustomPresetCollection();
			}
		}

		public static void SaveOrUpdate(AdLimitCustomPresetRecord record) {
			if (record == null || string.IsNullOrEmpty(record.id)) return;
			var collection = LoadCollectionFromDisk();
			if (collection.presets == null) collection.presets = new List<AdLimitCustomPresetRecord>();

			int index = -1;
			for (int i = 0; i < collection.presets.Count; i++) {
				if (collection.presets[i]?.id == record.id) {
					index = i;
					break;
				}
			}
			if (index >= 0) {
				collection.presets[index] = record;
			}
			else {
				collection.presets.Add(record);
			}

			WriteCollection(collection);
			LoadAndRegister();
			AssetDatabase.Refresh();
		}

		public static bool DeleteById(string id) {
			if (string.IsNullOrEmpty(id)) return false;
			var collection = LoadCollectionFromDisk();
			if (collection.presets == null) return false;

			int removed = 0;
			for (int i = collection.presets.Count - 1; i >= 0; i--) {
				if (collection.presets[i]?.id == id) {
					collection.presets.RemoveAt(i);
					removed++;
				}
			}
			if (removed == 0) return false;

			WriteCollection(collection);
			LoadAndRegister();
			AssetDatabase.Refresh();
			return true;
		}

		public static string BuildCustomPresetId(Platform platform, string displayName) {
			string slug = SanitizeSlug(displayName);
			if (string.IsNullOrEmpty(slug)) slug = "preset";
			return $"custom_{platform}_{slug}";
		}

		public static string SanitizeSlug(string displayName) {
			if (string.IsNullOrWhiteSpace(displayName)) return string.Empty;
			string slug = displayName.Trim().ToLowerInvariant();
			slug = Regex.Replace(slug, @"\s+", "_");
			slug = Regex.Replace(slug, @"[^a-z0-9_\u4e00-\u9fff-]", "");
			if (slug.Length > 32) slug = slug.Substring(0, 32);
			return slug;
		}

		static void WriteCollection(AdLimitCustomPresetCollection collection) {
			EnsureFolderExists("Assets/Editor/Lbt/AdSettings");
			string json = JsonUtility.ToJson(collection, true);
			File.WriteAllText(JsonPath, json, Encoding.UTF8);
		}

		static void EnsureFolderExists(string path) {
			if (AssetDatabase.IsValidFolder(path)) return;
			string parent = Path.GetDirectoryName(path)?.Replace("\\", "/");
			string name = Path.GetFileName(path);
			if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent)) {
				EnsureFolderExists(parent);
			}
			if (!string.IsNullOrEmpty(parent) && !string.IsNullOrEmpty(name)) {
				AssetDatabase.CreateFolder(parent, name);
			}
		}
	}
}
#endif
