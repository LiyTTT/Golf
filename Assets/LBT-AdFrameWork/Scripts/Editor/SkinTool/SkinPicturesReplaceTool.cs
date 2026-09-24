using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace LBT.AdFrameWork.EditorTools {
	/// <summary>
	/// 换皮工具（UIToolKit）：用 ScriptableObject 保存皮肤数据，选择皮肤并一键覆盖原始资源文件。
	/// </summary>
	public class SkinPicturesReplaceTool : EditorWindow {
		const string UxmlPath = "Assets/LBT-AdFrameWork/Scripts/Editor/SkinTool/SkinPicturesReplaceTool.uxml";
		const string UssPath = "Assets/LBT-AdFrameWork/Scripts/Editor/SkinTool/SkinPicturesReplaceTool.uss";
		const string DefaultAssetPath = SkinApplier.DefaultAssetPath;

		[Serializable]
		public class PictureSlot {
			public string slotName;
			public UnityEngine.Object original;
			[HideInInspector] public string originalPath;
			[HideInInspector] public string backupPath;
		}

		[Serializable]
		public class SkinEntry {
			public string slotName;
			public UnityEngine.Object asset;
		}

		[Serializable]
		public class SkinSet {
			public string name = "NewSkin";
			public List<SkinEntry> entries = new List<SkinEntry>();
		}

		SkinLibrary _library;
		VisualElement _emptyState;
		VisualElement _mainContent;
		VisualElement _slotsList;
		VisualElement _skinsEmptyHint;
		VisualElement _skinsEditor;
		VisualElement _skinEntriesList;
		Label _libraryTitle;
		DropdownField _skinDropdown;
		TextField _skinNameField;
		bool _suppressSkinDropdownCallback;
		bool _suppressSkinNameCallback;

		[MenuItem("广告/皮肤替换工具")]
		static void ShowWindow() {
			var window = GetWindow<SkinPicturesReplaceTool>("皮肤替换工具");
			window.minSize = new Vector2(520, 480);
		}

		void CreateGUI() {
			rootVisualElement.Clear();

			var uxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(UxmlPath);
			if (uxml == null) {
				rootVisualElement.Add(new Label($"找不到 UXML: {UxmlPath}"));
				return;
			}

			uxml.CloneTree(rootVisualElement);

			var styleSheet = AssetDatabase.LoadAssetAtPath<StyleSheet>(UssPath);
			if (styleSheet != null) {
				rootVisualElement.styleSheets.Add(styleSheet);
			}

			ConfigureScrollViewLayout();
			BindStaticControls();
			LoadOrCreateLibrary();
			RefreshUI();
		}

		static void ConfigureInlineField(VisualElement field) {
			if (field == null) return;
			field.style.flexGrow = 1;
			field.style.flexShrink = 1;
			field.style.minWidth = 100;
			field.style.marginBottom = 0;
		}

		void ConfigureScrollViewLayout() {
			rootVisualElement.style.flexDirection = FlexDirection.Column;
			rootVisualElement.style.flexGrow = 1;

			var scrollView = rootVisualElement.Q<ScrollView>(className: "content-scroll");
			if (scrollView == null) return;

			scrollView.style.flexGrow = 1;
			scrollView.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
			scrollView.contentContainer.style.minWidth = 0;
		}

		void BindStaticControls() {
			_emptyState = rootVisualElement.Q<VisualElement>("empty-state");
			_mainContent = rootVisualElement.Q<VisualElement>("main-content");
			_slotsList = rootVisualElement.Q<VisualElement>("slots-list");
			_skinsEmptyHint = rootVisualElement.Q<VisualElement>("skins-empty-hint");
			_skinsEditor = rootVisualElement.Q<VisualElement>("skins-editor");
			_skinEntriesList = rootVisualElement.Q<VisualElement>("skin-entries-list");
			_libraryTitle = rootVisualElement.Q<Label>("library-title");
			_skinDropdown = rootVisualElement.Q<DropdownField>("skin-dropdown");
			_skinNameField = rootVisualElement.Q<TextField>("skin-name-field");

			ConfigureInlineField(_skinDropdown);
			ConfigureInlineField(_skinNameField);

			rootVisualElement.Q<Button>("create-library-btn")?.RegisterCallback<ClickEvent>(_ => CreateLibraryFromDialog());
			rootVisualElement.Q<Button>("load-library-btn")?.RegisterCallback<ClickEvent>(_ => LoadLibraryFromDialog());
			rootVisualElement.Q<Button>("new-library-btn")?.RegisterCallback<ClickEvent>(_ => CreateLibraryFromDialog());
			rootVisualElement.Q<Button>("save-btn")?.RegisterCallback<ClickEvent>(_ => SaveLibrary());
			rootVisualElement.Q<Button>("reload-btn")?.RegisterCallback<ClickEvent>(_ => {
				LoadOrCreateLibrary();
				RefreshUI();
			});
			rootVisualElement.Q<Button>("add-slot-btn")?.RegisterCallback<ClickEvent>(_ => AddSlot());
			rootVisualElement.Q<Button>("create-skin-btn")?.RegisterCallback<ClickEvent>(_ => ShowCreateSkinDialog());
			rootVisualElement.Q<Button>("delete-skin-btn")?.RegisterCallback<ClickEvent>(_ => DeleteCurrentSkin());
			rootVisualElement.Q<Button>("delete-all-skins-btn")?.RegisterCallback<ClickEvent>(_ => DeleteAllSkins());
			rootVisualElement.Q<Button>("apply-current-btn")?.RegisterCallback<ClickEvent>(_ => ApplyCurrentSkin());
			rootVisualElement.Q<Button>("restore-btn")?.RegisterCallback<ClickEvent>(_ => RestoreBackup());

			_skinDropdown?.RegisterValueChangedCallback(evt => {
				if (_suppressSkinDropdownCallback || _library == null) return;
				int index = _library.skins.FindIndex(s => s.name == evt.newValue);
				if (index >= 0 && index != _library.selectedSkinIndex) {
					_library.selectedSkinIndex = index;
					MarkDirty();
					RefreshSkinEditor();
				}
			});

			_skinNameField?.RegisterValueChangedCallback(evt => {
				if (_suppressSkinNameCallback || _library == null) return;
				if (!HasValidSkinSelection()) return;
				var skin = _library.skins[_library.selectedSkinIndex];
				if (skin.name == evt.newValue) return;
				skin.name = evt.newValue;
				MarkDirty();
				RefreshSkinDropdown();
				RefreshSkinEntries();
			});
		}

		void RefreshUI() {
			bool hasLibrary = _library != null;
			_emptyState.style.display = hasLibrary ? DisplayStyle.None : DisplayStyle.Flex;
			_mainContent.style.display = hasLibrary ? DisplayStyle.Flex : DisplayStyle.None;
			if (!hasLibrary) return;

			_libraryTitle.text = $"当前皮肤库: {_library.name}";

			RefreshSlotsList();
			RefreshSkinSection();
		}

		void RefreshSlotsList() {
			_slotsList.Clear();
			if (_library?.slots == null) return;

			for (int i = 0; i < _library.slots.Count; i++) {
				int slotIndex = i;
				var slot = _library.slots[slotIndex];

				var row = new VisualElement();
				row.AddToClassList("slot-row");

				var nameField = new TextField { value = slot.slotName ?? string.Empty, label = "名称" };
				nameField.AddToClassList("slot-name-field");
				nameField.style.flexGrow = 1;
				nameField.style.flexShrink = 1;
				nameField.style.flexBasis = 0;
				nameField.style.minWidth = 0;

				var objectField = new ObjectField {
					label = "资源",
					objectType = typeof(UnityEngine.Object),
					allowSceneObjects = false,
					value = slot.original
				};
				objectField.AddToClassList("slot-object-field");
				objectField.style.flexGrow = 2;
				objectField.style.flexShrink = 1;
				objectField.style.flexBasis = 0;
				objectField.style.minWidth = 0;

				nameField.RegisterValueChangedCallback(evt => {
					if (slot.slotName == evt.newValue) return;
					slot.slotName = evt.newValue;
					SyncSkinEntries();
					MarkDirty();
					RefreshSkinEntries();
				});

				objectField.RegisterValueChangedCallback(evt => {
					if (slot.original == evt.newValue) return;
					slot.original = evt.newValue;
					slot.originalPath = GetAssetPathSafe(evt.newValue);
					slot.backupPath = string.IsNullOrEmpty(slot.originalPath)
						? null
						: GetBackupPath(slot.originalPath);
					MarkDirty();
				});

				var deleteBtn = new Button(() => DeleteSlot(slotIndex)) { text = "删除" };
				deleteBtn.AddToClassList("danger-button");
				deleteBtn.AddToClassList("slot-delete-button");
				deleteBtn.style.flexGrow = 0;
				deleteBtn.style.flexShrink = 0;

				row.Add(nameField);
				row.Add(objectField);
				row.Add(deleteBtn);
				_slotsList.Add(row);
			}
		}

		void RefreshSkinSection() {
			bool hasSkins = _library.skins.Count > 0;
			_skinsEmptyHint.style.display = hasSkins ? DisplayStyle.None : DisplayStyle.Flex;
			_skinsEditor.style.display = hasSkins ? DisplayStyle.Flex : DisplayStyle.None;

			if (_library.selectedSkinIndex >= _library.skins.Count) {
				_library.selectedSkinIndex = Mathf.Max(0, _library.skins.Count - 1);
			}

			RefreshSkinDropdown();
			RefreshSkinEditor();
		}

		void RefreshSkinDropdown() {
			if (_skinDropdown == null) return;

			var names = GetSkinNames();
			_suppressSkinDropdownCallback = true;
			try {
				if (names.Length == 0) {
					_skinDropdown.choices = new List<string>();
					_skinDropdown.SetValueWithoutNotify(string.Empty);
					_skinDropdown.SetEnabled(false);
				}
				else {
					_skinDropdown.choices = new List<string>(names);
					_skinDropdown.SetEnabled(true);
					int index = Mathf.Clamp(_library.selectedSkinIndex, 0, names.Length - 1);
					_skinDropdown.SetValueWithoutNotify(names[index]);
				}
			}
			finally {
				_suppressSkinDropdownCallback = false;
			}
		}

		void RefreshSkinEditor() {
			if (!HasValidSkinSelection()) {
				_skinNameField?.SetEnabled(false);
				_skinEntriesList?.Clear();
				return;
			}

			var skin = _library.skins[_library.selectedSkinIndex];
			SyncSkinEntries();

			_suppressSkinNameCallback = true;
			try {
				_skinNameField.SetEnabled(true);
				_skinNameField.SetValueWithoutNotify(skin.name ?? string.Empty);
			}
			finally {
				_suppressSkinNameCallback = false;
			}

			RefreshSkinEntries();
		}

		void RefreshSkinEntries() {
			_skinEntriesList.Clear();
			if (!HasValidSkinSelection()) return;

			var skin = _library.skins[_library.selectedSkinIndex];
			foreach (var slot in _library.slots) {
				var entry = FindEntry(skin, slot.slotName);
				if (entry == null) continue;

				var row = new VisualElement();
				row.AddToClassList("entry-row");

				var slotLabel = new Label(slot.slotName);
				slotLabel.AddToClassList("entry-slot-label");

				var objectField = new ObjectField {
					label = "替换资源",
					objectType = typeof(UnityEngine.Object),
					allowSceneObjects = false,
					value = entry.asset
				};
				objectField.AddToClassList("entry-object-field");
				objectField.RegisterValueChangedCallback(evt => {
					if (entry.asset == evt.newValue) return;
					entry.asset = evt.newValue;
					MarkDirty();
				});

				row.Add(slotLabel);
				row.Add(objectField);
				_skinEntriesList.Add(row);
			}
		}

		void AddSlot() {
			_library.slots.Add(new PictureSlot { slotName = $"Slot{_library.slots.Count + 1}" });
			SyncSkinEntries();
			MarkDirty();
			RefreshSlotsList();
			RefreshSkinEntries();
		}

		void DeleteSlot(int index) {
			if (index < 0 || index >= _library.slots.Count) return;
			var slot = _library.slots[index];
			if (!EditorUtility.DisplayDialog("确认删除", $"确定要删除槽位 '{slot.slotName}' 吗？", "确定", "取消")) {
				return;
			}

			_library.slots.RemoveAt(index);
			SyncSkinEntries();
			MarkDirty();
			RefreshSlotsList();
			RefreshSkinEntries();
		}

		void ShowCreateSkinDialog() {
			if (_library == null) return;

			string defaultName = $"Skin{_library.skins.Count + 1}";
			SkinNameInputDialog.Show(this, "创建新皮肤", "请输入皮肤名称:", defaultName, skinName => {
				if (string.IsNullOrWhiteSpace(skinName)) return;
				CreateSkin(skinName.Trim());
			});
		}

		void CreateSkin(string skinName) {
			_library.skins.Add(new SkinSet { name = skinName });
			SyncSkinEntries();
			_library.selectedSkinIndex = _library.skins.Count - 1;
			MarkDirty();
			RefreshSkinSection();
		}

		void DeleteCurrentSkin() {
			if (!HasValidSkinSelection()) return;
			var skin = _library.skins[_library.selectedSkinIndex];
			if (!EditorUtility.DisplayDialog("确认删除", $"确定要删除皮肤 '{skin.name}' 吗？", "确定", "取消")) {
				return;
			}

			_library.skins.RemoveAt(_library.selectedSkinIndex);
			_library.selectedSkinIndex = Mathf.Clamp(_library.selectedSkinIndex, 0, Mathf.Max(0, _library.skins.Count - 1));
			SyncSkinEntries();
			MarkDirty();
			RefreshSkinSection();
		}

		void DeleteAllSkins() {
			if (_library == null || _library.skins.Count == 0) {
				EditorUtility.DisplayDialog("提示", "当前没有可删除的皮肤。", "确定");
				return;
			}

			if (!EditorUtility.DisplayDialog(
				"确认删除全部",
				$"确定要删除全部 {_library.skins.Count} 个皮肤吗？此操作不可撤销。",
				"确定",
				"取消")) {
				return;
			}

			_library.skins.Clear();
			_library.selectedSkinIndex = 0;
			MarkDirty();
			RefreshSkinSection();
		}

		void ApplyCurrentSkin() {
			if (!HasValidSkinSelection()) {
				EditorUtility.DisplayDialog("错误", "没有可用的皮肤！", "确定");
				return;
			}

			if (!EditorUtility.DisplayDialog("确认应用", "确定要应用当前皮肤吗？这将覆盖原始资源文件。", "确定", "取消")) {
				return;
			}

			var skin = _library.skins[_library.selectedSkinIndex];
			var result = SkinApplier.ApplySkin(_library, skin);
			EditorUtility.DisplayDialog(result.success ? "完成" : "失败", result.message, "确定");
		}

		void RestoreBackup() {
			if (!EditorUtility.DisplayDialog("确认还原", "确定要还原所有备份吗？", "确定", "取消")) {
				return;
			}

			int restoreCount = SkinApplier.RestoreBackup(_library);
			EditorUtility.DisplayDialog("完成", $"成功还原了 {restoreCount} 个槽位", "确定");
		}

		void SaveLibrary() {
			if (_library == null) return;
			EditorUtility.SetDirty(_library);
			AssetDatabase.SaveAssets();
			EditorUtility.DisplayDialog("成功", "数据已保存！", "确定");
		}

		void LoadOrCreateLibrary() {
			_library = AssetDatabase.LoadAssetAtPath<SkinLibrary>(DefaultAssetPath);
			if (_library == null) {
				string[] guids = AssetDatabase.FindAssets("t:SkinLibrary");
				if (guids.Length > 0) {
					string path = AssetDatabase.GUIDToAssetPath(guids[0]);
					_library = AssetDatabase.LoadAssetAtPath<SkinLibrary>(path);
				}
			}
		}

		void CreateLibraryFromDialog() {
			string path = EditorUtility.SaveFilePanelInProject("创建皮肤库", "SkinLibrary", "asset", "请选择保存位置");
			if (string.IsNullOrEmpty(path)) return;

			var dir = Path.GetDirectoryName(path);
			if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) {
				Directory.CreateDirectory(dir);
			}

			_library = ScriptableObject.CreateInstance<SkinLibrary>();
			AssetDatabase.CreateAsset(_library, path);
			AssetDatabase.SaveAssets();
			AssetDatabase.Refresh();
			Debug.Log($"已创建皮肤存档：{path}");
			EditorUtility.DisplayDialog("成功", $"皮肤库已创建：{path}", "确定");
			RefreshUI();
		}

		void LoadLibraryFromDialog() {
			string path = EditorUtility.OpenFilePanel("加载皮肤库", "Assets", "asset");
			if (string.IsNullOrEmpty(path)) return;

			path = "Assets" + path.Substring(Application.dataPath.Length);
			_library = AssetDatabase.LoadAssetAtPath<SkinLibrary>(path);
			if (_library == null) {
				EditorUtility.DisplayDialog("错误", "无法加载该文件，请确保是有效的 SkinLibrary 文件。", "确定");
				return;
			}

			RefreshUI();
		}

		void SyncSkinEntries() => SkinApplier.SyncSkinEntries(_library);

		SkinEntry FindEntry(SkinSet skin, string slotName) =>
			skin.entries.Find(e => e.slotName == slotName);

		string[] GetSkinNames() {
			var names = new string[_library.skins.Count];
			for (int i = 0; i < names.Length; i++) names[i] = _library.skins[i].name;
			return names;
		}

		bool HasValidSkinSelection() =>
			_library != null && _library.skins.Count > 0 &&
			_library.selectedSkinIndex >= 0 && _library.selectedSkinIndex < _library.skins.Count;

		void MarkDirty() => EditorUtility.SetDirty(_library);

		static string GetAssetPathSafe(UnityEngine.Object obj) =>
			obj == null ? null : AssetDatabase.GetAssetPath(obj);

		static string GetBackupPath(string originalPath) {
			var ext = Path.GetExtension(originalPath);
			var withoutExt = originalPath.Substring(0, originalPath.Length - ext.Length);
			return $"{withoutExt}.bak{ext}";
		}
	}
}
