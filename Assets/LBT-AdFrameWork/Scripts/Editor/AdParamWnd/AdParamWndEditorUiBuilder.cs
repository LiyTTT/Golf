using UnityEngine;
using UnityEngine.UIElements;
using UnityEditor;
using UnityEditor.UIElements;
using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using LBT.AdFrame;
using LBT.AdFrame.Editor;
using LBT.AdFrameWork.EditorTools;

public partial class AdParamWndEditorUiBuilder : EditorWindow {
	private const string UXML_PATH = "Assets/LBT-AdFrameWork/Scripts/Editor/AdParamWnd/AdParamWnd.uxml";
	private const string USS_PATH = "Assets/LBT-AdFrameWork/Scripts/Editor/AdParamWnd/AdParamWndEditor.uss";
	private AdParamScriptObject adParamScriptObject; // 编辑器库 SO（全量）
	private AdParamScriptObject runtimeParamScriptObject;  // Resources SO（运行时单参数）
	private const string EDITOR_SO_PATH = "Assets/Editor/Lbt/AdSettings/广告参数SO.asset";
	private const string RUNTIME_SO_PATH = "Assets/Resources/广告参数SO.asset";

	private VisualElement root;
	private VisualElement welcomeContainer;
	private VisualElement leftPanel;
	private ScrollView rightPanel;
	private Label paramTitleLabel;
	private Label versionLabel;
	private Button addButton;
	private Button clearButton;
	private Button setCurrentButton;
	private Button setPlatformButton;
	private Button applySkinButton;
	private Button copyParamButton;
	private Button pasteParamButton;
	private Button saveButton;
	private Button deleteButton;
	private ToolbarSearchField searchField;
	private SerializedObject serializedObject;
	private int selectedIndex = -1;
	private Dictionary<string, List<AdParam>> groupedParams;
	private string selectedGroup;
	private SerializedProperty currentParamProperty;
	private int currentParamIndex;
	private SerializedProperty currentUsingParamProperty;
	private bool isDirtyCached;
	private bool pendingParamDetailRefresh;
	private bool loadRetryScheduled;
	private bool slotRulesFoldoutExpanded = false;
	private readonly Dictionary<AdSlotType, bool> slotRuleCollapsedStates = new Dictionary<AdSlotType, bool>();
	private AdLimitPresetGroup selectedPresetGroup = AdLimitPresetGroup.FanZong;
	private string selectedPresetId = "fanzong_vivo_rpk_normal";
	[MenuItem("广告/广告参数填写")]
	public static void ShowWindow() {
		ShowWindow(MainViewMode.Params);
	}

	private void OnEnable() {
		root = rootVisualElement;
		if (root == null) {
			Debug.LogError("OnEnable: rootVisualElement is null");
			return;
		}

		if (!LoadShellFromUxml()) return;

		// 加载或创建SO
		LoadOrCreateSO();
		if (adParamScriptObject == null) return;

		// 构建UI
		BuildUI();

		// Ctrl+S 快捷保存（UIElements 事件）
		root.RegisterCallback<KeyDownEvent>(OnKeyDown, TrickleDown.TrickleDown);

		// 更新标题和按钮状态
		UpdateParamTitle(paramTitleLabel);
		UpdateSetCurrentButtonStatus(setCurrentButton);
		RefreshWindowTitle();

		// 打开窗口时跳转到当前选中的参数
		JumpToCurrentIfAny();
	}

	private bool LoadShellFromUxml() {
		root.Clear();

		var uxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(UXML_PATH);
		if (uxml == null) {
			Debug.LogError($"找不到 UXML 文件: {UXML_PATH}");
			return false;
		}

		uxml.CloneTree(root);

		// UXML 内 Style 引用失败时的兜底
		if (root.styleSheets.count == 0) {
			var styleSheet = AssetDatabase.LoadAssetAtPath<StyleSheet>(USS_PATH);
			if (styleSheet != null) {
				root.styleSheets.Add(styleSheet);
			}
			else {
				Debug.LogError($"找不到 USS 文件: {USS_PATH}");
				return false;
			}
		}

		return BindShellReferences();
	}

	private bool BindShellReferences() {
		addButton = root.Q<Button>("add-button");
		clearButton = root.Q<Button>("clear-button");
		setCurrentButton = root.Q<Button>("set-current-button");
		setPlatformButton = root.Q<Button>("set-platform-button");
		applySkinButton = root.Q<Button>("apply-skin-button");
		copyParamButton = root.Q<Button>("copy-param-button");
		pasteParamButton = root.Q<Button>("paste-param-button");
		saveButton = root.Q<Button>("save-button");
		deleteButton = root.Q<Button>("delete-button");
		paramTitleLabel = root.Q<Label>("param-title");
		versionLabel = root.Q<Label>("version-label");
		searchField = root.Q<ToolbarSearchField>("list-search");
		leftPanel = root.Q<ScrollView>("platform-column");
		rightPanel = root.Q<ScrollView>("right-scroll-view");
		welcomeContainer = root.Q<VisualElement>("welcome-container");

		if (leftPanel == null || rightPanel == null || paramTitleLabel == null) {
			Debug.LogError("UXML 布局缺少必要节点，请检查 AdParamWnd.uxml");
			return false;
		}

		RefreshVersionLabel();
		SetupTabNavigation();

		addButton?.RegisterCallback<ClickEvent>(_ => CreateNewParam());
		clearButton?.RegisterCallback<ClickEvent>(_ => ClearAllParams());
		setCurrentButton?.RegisterCallback<ClickEvent>(_ => SetCurrentParam());
		setPlatformButton?.RegisterCallback<ClickEvent>(_ => SetPlatformParams());
		applySkinButton?.RegisterCallback<ClickEvent>(_ => ApplySkinFromCurrentParam());
		copyParamButton?.RegisterCallback<ClickEvent>(_ => CopyCurrentParamToClipboard());
		pasteParamButton?.RegisterCallback<ClickEvent>(_ => PasteParamFromClipboard());
		saveButton?.RegisterCallback<ClickEvent>(_ => SaveChanges());
		deleteButton?.RegisterCallback<ClickEvent>(_ => DeleteParam(currentParamIndex));
		searchField?.RegisterValueChangedCallback(evt => FilterItems(evt.newValue));

		return true;
	}

	private void RefreshVersionLabel() {
		if (versionLabel != null) {
			versionLabel.text = AdFrameVersion.FormatDisplayVersion(AdFrameVersion.ReadLocalVersion());
		}
	}

	private void SetWelcomeVisible(bool visible) {
		if (welcomeContainer == null) return;
		welcomeContainer.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
	}

	private void OnDisable() {
		if (root != null) {
			root.UnregisterCallback<KeyDownEvent>(OnKeyDown, TrickleDown.TrickleDown);
		}
	}

	private void Update() {
		RefreshWindowTitleIfNeeded();
	}

	private void OnKeyDown(KeyDownEvent evt) {
		if (evt == null) return;
		bool isSave = (evt.keyCode == KeyCode.S) && (evt.ctrlKey || evt.commandKey);
		if (isSave) {
			SaveChanges();
			evt.StopImmediatePropagation();
			return;
		}
		// Ctrl+Shift+C / Ctrl+Shift+V：避免与输入框内复制粘贴冲突
		bool mod = evt.ctrlKey || evt.commandKey;
		if (mod && evt.shiftKey) {
			if (evt.keyCode == KeyCode.C) {
				CopyCurrentParamToClipboard();
				evt.StopImmediatePropagation();
			}
			else if (evt.keyCode == KeyCode.V) {
				PasteParamFromClipboard();
				evt.StopImmediatePropagation();
			}
		}
	}

	private void RefreshWindowTitleIfNeeded() {
		if (adParamScriptObject == null) return;
		bool dirty = EditorUtility.IsDirty(adParamScriptObject);
		if (dirty == isDirtyCached) return;
		isDirtyCached = dirty;
		RefreshWindowTitle();
	}

	private void RefreshWindowTitle() {
		if (adParamScriptObject == null) {
			titleContent = new GUIContent("广告参数");
			return;
		}
		bool dirty = EditorUtility.IsDirty(adParamScriptObject);
		isDirtyCached = dirty;
		string star = dirty ? "*" : "";
		titleContent = new GUIContent($"广告参数{star}");
	}

	private void LoadOrCreateSO() {
		if (rightPanel == null) {
			Debug.LogError("LoadOrCreateSO: rightPanel is null");
			return;
		}

		// 1) 加载/创建 编辑器库 SO（全量参数）
		adParamScriptObject = TryLoadAdParamSO(EDITOR_SO_PATH, "Assets/Editor/Lbt/AdSettings");
		if (adParamScriptObject == null) {
			if (ShouldDeferAdParamLoad(EDITOR_SO_PATH)) {
				ScheduleLoadRetry();
				return;
			}
			if (!TryCreateAdParamSO(EDITOR_SO_PATH, "Assets/Editor/Lbt/AdSettings", out adParamScriptObject)) {
				return;
			}
		}

		serializedObject = new SerializedObject(adParamScriptObject);
		if (serializedObject == null) {
			Debug.LogError("LoadOrCreateSO: Failed to create SerializedObject");
			adParamScriptObject = null;
			return;
		}

		// 2) 加载/创建 运行时 Resources SO（单参数）
		runtimeParamScriptObject = TryLoadAdParamSO(RUNTIME_SO_PATH, "Assets/Resources");
		if (runtimeParamScriptObject == null) {
			if (ShouldDeferAdParamLoad(RUNTIME_SO_PATH)) {
				adParamScriptObject = null;
				serializedObject = null;
				ScheduleLoadRetry();
				return;
			}
			if (!TryCreateAdParamSO(RUNTIME_SO_PATH, "Assets/Resources", out runtimeParamScriptObject)) {
				return;
			}
		}

		groupedParams = new Dictionary<string, List<AdParam>>();
	}

	private static string GetAssetFullPath(string assetPath) {
		return Path.GetFullPath(Path.Combine(Application.dataPath, "..", assetPath));
	}

	private static bool AssetFileExistsOnDisk(string assetPath) {
		return File.Exists(GetAssetFullPath(assetPath));
	}

	private static bool ShouldDeferAdParamLoad(string assetPath) {
		return AssetFileExistsOnDisk(assetPath)
			&& (EditorApplication.isCompiling || EditorApplication.isUpdating);
	}

	private void ScheduleLoadRetry() {
		if (loadRetryScheduled) return;
		loadRetryScheduled = true;
		EditorApplication.delayCall += RetryLoadOrCreateSO;
	}

	private void RetryLoadOrCreateSO() {
		loadRetryScheduled = false;
		if (this == null) return;

		LoadOrCreateSO();
		if (adParamScriptObject == null) return;

		BuildUI();
		UpdateParamTitle(paramTitleLabel);
		UpdateSetCurrentButtonStatus(setCurrentButton);
		RefreshWindowTitle();
		JumpToCurrentIfAny();
	}

	private static AdParamScriptObject TryLoadAdParamSO(string assetPath, string searchFolder) {
		var so = AssetDatabase.LoadAssetAtPath<AdParamScriptObject>(assetPath);
		if (so != null) return so;

		if (!AssetFileExistsOnDisk(assetPath)) return null;

		AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
		so = AssetDatabase.LoadAssetAtPath<AdParamScriptObject>(assetPath);
		if (so != null) return so;

		string fileName = Path.GetFileName(assetPath);
		string[] guids = AssetDatabase.FindAssets("t:AdParamScriptObject", new[] { searchFolder });
		foreach (string guid in guids) {
			string path = AssetDatabase.GUIDToAssetPath(guid);
			if (path == assetPath || Path.GetFileName(path) == fileName) {
				so = AssetDatabase.LoadAssetAtPath<AdParamScriptObject>(path);
				if (so != null) return so;
			}
		}

		Debug.LogWarning($"广告参数 SO 文件存在但暂时无法加载: {assetPath}（可能正在编译或导入）");
		return null;
	}

	private static bool TryCreateAdParamSO(string assetPath, string parentFolder, out AdParamScriptObject so) {
		so = null;
		if (AssetFileExistsOnDisk(assetPath)) {
			Debug.LogError($"广告参数 SO 已存在于 {assetPath}，但加载失败；已中止创建以避免覆盖数据。");
			return false;
		}

		EnsureFolderExists(parentFolder);
		so = ScriptableObject.CreateInstance<AdParamScriptObject>();
		AssetDatabase.CreateAsset(so, assetPath);
		if (!EditorUtility.IsPersistent(so)) {
			Debug.LogError($"创建广告参数 SO 失败: {assetPath}");
			UnityEngine.Object.DestroyImmediate(so);
			so = null;
			return false;
		}

		AssetDatabase.SaveAssets();
		return true;
	}

	private static bool IsEditorAdParamReady(AdParamScriptObject so) {
		return so != null && EditorUtility.IsPersistent(so);
	}

	private static void EnsureFolderExists(string path) {
		if (AssetDatabase.IsValidFolder(path)) return;
		string parent = Path.GetDirectoryName(path)?.Replace("\\", "/");
		string folderName = Path.GetFileName(path);
		if (string.IsNullOrEmpty(parent) || string.IsNullOrEmpty(folderName)) return;
		if (!AssetDatabase.IsValidFolder(parent)) {
			EnsureFolderExists(parent);
		}
		AssetDatabase.CreateFolder(parent, folderName);
	}

	private void BuildUI() {
		if (adParamScriptObject == null || serializedObject == null) {
			Debug.LogWarning("BuildUI: adParamScriptObject 或 serializedObject 为空");
			return;
		}

		UpdateGroupedParams();

		// 如果没有选中任何参数且有参数存在，默认选中第一个参数
		if (selectedIndex == -1 && adParamScriptObject.adParams != null && adParamScriptObject.adParams.Length > 0) {
			selectedIndex = 0;
			selectedGroup = adParamScriptObject.adParams[0].projectName;
		}

		// 确保UI组件已初始化
		if (leftPanel != null) {
			BuildLeftPanel();
		}

		if (rightPanel != null) {
			if (selectedIndex == -1) {
				ClearRightPanelContent();
				SetWelcomeVisible(true);
			}
			else {
				ShowParamDetail(selectedIndex);
			}
		}
	}

	private void ClearRightPanelContent() {
		if (rightPanel == null) return;
		var toRemove = new List<VisualElement>();
		foreach (var child in rightPanel.Children()) {
			if (child != welcomeContainer) {
				toRemove.Add(child);
			}
		}
		foreach (var child in toRemove) {
			child.RemoveFromHierarchy();
		}
	}

	private void JumpToCurrentIfAny() {
		if (adParamScriptObject == null || serializedObject == null) return;
		var curProp = serializedObject.FindProperty("currentParamIndex");
		if (curProp == null) return;
		int idx = curProp.intValue;
		if (idx >= 0 && adParamScriptObject.adParams != null && idx < adParamScriptObject.adParams.Length) {
			selectedIndex = idx;
			selectedGroup = adParamScriptObject.adParams[idx].projectName;
			BuildUI();
			ShowParamDetail(selectedIndex);
		}
	}

	private void UpdateGroupedParams() {
		groupedParams = new Dictionary<string, List<AdParam>>();

		// 不再自动删除同名同平台条目，允许保留多条（例如粘贴后）

		// 重新构建分组
		foreach (var param in adParamScriptObject.adParams) {
			if (groupedParams == null) {
				groupedParams = new Dictionary<string, List<AdParam>>();
			}
			if (string.IsNullOrEmpty(param.projectName)) {
				continue;
			}
			if (!groupedParams.ContainsKey(param.projectName)) {
				groupedParams[param.projectName] = new List<AdParam>();
			}
			groupedParams[param.projectName].Add(param);
		}
	}

	private void BuildLeftPanel() {
		var nameColumn = rootVisualElement?.Q<ScrollView>("name-column");
		var platformColumn = rootVisualElement?.Q<ScrollView>("platform-column");

		if (nameColumn == null || platformColumn == null) {
			Debug.LogWarning("BuildLeftPanel: 找不到必要的UI元素");
			return;
		}

		nameColumn.Clear();
		platformColumn.Clear();

		// 如果groupedParams为空，初始化它
		if (groupedParams == null) {
			UpdateGroupedParams();
		}

		int runtimeCurrentIndex = GetRuntimeCurrentIndex();

		// 构建名字栏
		if (groupedParams != null) {
			foreach (var group in groupedParams.Keys) {
				var nameButton = new Button(() => SelectGroup(group));
				nameButton.AddToClassList("name-item");
				nameButton.text = group;

				ApplyNameItemSelectionClasses(nameButton, group, runtimeCurrentIndex);

				// 添加右键菜单
				nameButton.RegisterCallback<ContextClickEvent>(evt => {
					var menu = new GenericMenu();
					menu.AddItem(new GUIContent("创建新参数"), false, () => {
						selectedGroup = group;
						CreateNewParam();
					});
					menu.AddItem(new GUIContent("重命名"), false, () => {
						ShowRenameDialog(group);
					});
					menu.ShowAsContext();
					evt.StopPropagation();
				});

				// 添加双击重命名
				nameButton.RegisterCallback<MouseDownEvent>(evt => {
					if (evt.clickCount == 2) {
						ShowRenameDialog(group);
						evt.StopPropagation();
					}
				});

				nameColumn.Add(nameButton);
			}
		}

		// 为名字栏添加右键菜单
		nameColumn.RegisterCallback<ContextClickEvent>(evt => {
			var menu = new GenericMenu();
			menu.AddItem(new GUIContent("创建新广告"), false, () => {
				selectedGroup = null;
				CreateNewParam();
			});
			menu.ShowAsContext();
			evt.StopPropagation();
		});

		// 为名字栏添加点击创建功能
		nameColumn.RegisterCallback<ClickEvent>(evt => {
			if (groupedParams.Count == 0) {
				selectedGroup = null;
				CreateNewParam();
			}
		});

		// 如果有选中的组，显示其平台列表
		if (!string.IsNullOrEmpty(selectedGroup) && groupedParams.ContainsKey(selectedGroup)) {
			foreach (var param in groupedParams[selectedGroup].OrderBy(p => p.platform)) {
				var item = CreateParamListItem(param);
				platformColumn.Add(item);
			}
		}
	}

	private void SelectGroup(string groupName) {
		selectedGroup = groupName;

		// 如果该组没有参数，创建一个默认的VivoRpk参数
		if (!groupedParams.ContainsKey(groupName) || groupedParams[groupName].Count == 0) {
			var adParamsProperty = serializedObject.FindProperty("adParams");
			adParamsProperty.arraySize++;
			var newParamProperty = adParamsProperty.GetArrayElementAtIndex(adParamsProperty.arraySize - 1);

			newParamProperty.FindPropertyRelative("projectName").stringValue = groupName;
			SetPlatformOnProperty(newParamProperty.FindPropertyRelative("platform"), Platform.VivoRpk);
			AdParamEditorDefaults.ApplyToProperty(newParamProperty);
			InitDefaultAdLimitPara(newParamProperty.FindPropertyRelative("AdLimitPara"));

			serializedObject.ApplyModifiedProperties();
			EditorUtility.SetDirty(adParamScriptObject);

			selectedIndex = adParamsProperty.arraySize - 1;
			BuildUI();
			ShowParamDetail(selectedIndex);
		}
		else {
			// 选择该组的第一个参数
			var firstParam = groupedParams[groupName].First();
			selectedIndex = Array.IndexOf(adParamScriptObject.adParams, firstParam);
			BuildLeftPanel();
			ShowParamDetail(selectedIndex);
		}
	}

	private void FilterItems(string searchText) {
		if (string.IsNullOrEmpty(searchText)) {
			BuildLeftPanel();
			return;
		}

		var nameColumn = rootVisualElement.Q<ScrollView>("name-column");
		var platformColumn = rootVisualElement.Q<ScrollView>("platform-column");

		nameColumn.Clear();
		platformColumn.Clear();

		int runtimeCurrentIndex = GetRuntimeCurrentIndex();

		var filteredGroups = groupedParams.Where(g =>
			g.Key.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
			g.Value.Any(p => p.platform.ToString().IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
		);

		foreach (var group in filteredGroups) {
			var nameButton = new Button(() => SelectGroup(group.Key));
			nameButton.AddToClassList("name-item");
			nameButton.text = group.Key;

			ApplyNameItemSelectionClasses(nameButton, group.Key, runtimeCurrentIndex);

			nameColumn.Add(nameButton);
		}

		if (!string.IsNullOrEmpty(selectedGroup)) {
			var selectedGroupData = filteredGroups.FirstOrDefault(g => g.Key == selectedGroup);
			if (selectedGroupData.Value != null) {
				var filteredItems = selectedGroupData.Value.Where(p =>
					p.platform.ToString().IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0
				).OrderBy(p => p.platform);

				foreach (var param in filteredItems) {
					var item = CreateParamListItem(param);
					platformColumn.Add(item);
				}
			}
		}
	}

	private VisualElement CreateParamListItem(AdParam param) {
		int paramIndex = Array.IndexOf(adParamScriptObject.adParams, param);
		int runtimeCurrentIndex = GetRuntimeCurrentIndex();

		var item = new Button(() => {
			selectedIndex = paramIndex;
			ShowParamDetail(selectedIndex);
		});

		item.AddToClassList("param-list-item");
		ApplyPlatformItemSelectionClasses(item, paramIndex, runtimeCurrentIndex);

		var content = new Label($"{param.platform}");
		content.AddToClassList("param-item-content");
		item.Add(content);

		return item;
	}

	private int GetRuntimeCurrentIndex() {
		if (serializedObject == null) return -1;
		return serializedObject.FindProperty("currentParamIndex")?.intValue ?? -1;
	}

	/// <summary>粉色：当前正在右侧查看的参数 (selectedIndex)</summary>
	private bool IsViewingParamIndex(int paramIndex) {
		return paramIndex >= 0 && paramIndex == selectedIndex;
	}

	/// <summary>绿色：已「设为当前」的运行时参数 (SO currentParamIndex)</summary>
	private bool IsRuntimeCurrentParamIndex(int paramIndex) {
		return paramIndex >= 0 && paramIndex == GetRuntimeCurrentIndex();
	}

	private void ApplyNameItemSelectionClasses(Button nameButton, string groupName, int runtimeCurrentIndex) {
		if (selectedIndex >= 0 && selectedIndex < adParamScriptObject.adParams.Length &&
			adParamScriptObject.adParams[selectedIndex].projectName == groupName) {
			nameButton.AddToClassList("selected-name");
		}

		if (runtimeCurrentIndex >= 0 && runtimeCurrentIndex < adParamScriptObject.adParams.Length &&
			adParamScriptObject.adParams[runtimeCurrentIndex].projectName == groupName) {
			nameButton.AddToClassList("current-name");
		}
	}

	private void ApplyPlatformItemSelectionClasses(VisualElement item, int paramIndex, int runtimeCurrentIndex) {
		if (IsViewingParamIndex(paramIndex)) {
			item.AddToClassList("selected-item");
		}
		if (paramIndex == runtimeCurrentIndex) {
			item.AddToClassList("current-param-item");
		}
	}

	private void CreateNewParam() {
		var paramsProperty = serializedObject.FindProperty("adParams");
		string newAdName = $"新广告{paramsProperty.arraySize + 1}";
		Platform newPlatform = Platform.VivoRpk;
		SerializedProperty templateParam = null;

		// 如果有选中的广告名称，使用该名称并选择下一个未使用的平台
		if (!string.IsNullOrEmpty(selectedGroup)) {
			newAdName = selectedGroup;
		}

		if (groupedParams.ContainsKey(newAdName)) {
			var usedPlatforms = groupedParams[newAdName].Select(p => p.platform).ToList();
			Platform[] platformPriority = new Platform[]
			{
					Platform.VivoRpk,
					Platform.VivoApk,
					Platform.OppoRpk,
					Platform.OppoApk,
					Platform.HwRpk,
					Platform.HwApk,
					Platform.XmRpk,
					Platform.XmApk,
					Platform.Kwai
			};

			// 找到第一个未使用的平台
			newPlatform = platformPriority.FirstOrDefault(p => !usedPlatforms.Contains(p));

			// 如果所有平台都已使用，显示提示
			if (usedPlatforms.Count >= platformPriority.Length) {
				EditorUtility.DisplayDialog("创建失败",
					$"广告 {selectedGroup} 已包含所有平台的参数！", "确定");
				return;
			}

			// 获取同名参数作为模板
			for (int i = 0; i < paramsProperty.arraySize; i++) {
				var paramProperty = paramsProperty.GetArrayElementAtIndex(i);
				if (paramProperty.FindPropertyRelative("projectName").stringValue == selectedGroup) {
					templateParam = paramProperty;
					break;
				}
			}
		}

		paramsProperty.arraySize++;
		var newParamProperty = paramsProperty.GetArrayElementAtIndex(paramsProperty.arraySize - 1);

		if (templateParam != null) {
			Debug.Log("templateParam: " + templateParam.FindPropertyRelative("projectName").stringValue);
			// 复制模板参数的所有属性
			CopySerializedPropertyValues(templateParam, newParamProperty);
			// 更新平台
			SetPlatformOnProperty(newParamProperty.FindPropertyRelative("platform"), newPlatform);
		}
		else {
			newParamProperty.FindPropertyRelative("projectName").stringValue = newAdName;
			SetPlatformOnProperty(newParamProperty.FindPropertyRelative("platform"), newPlatform);
			newParamProperty.FindPropertyRelative("PackageName").stringValue = "";
			AdParamEditorDefaults.ApplyToProperty(newParamProperty);
			InitDefaultAdLimitPara(newParamProperty.FindPropertyRelative("AdLimitPara"));
		}

		serializedObject.ApplyModifiedProperties();
		EditorUtility.SetDirty(adParamScriptObject);
		RefreshWindowTitle();

		selectedIndex = paramsProperty.arraySize - 1;
		selectedGroup = newAdName;
		BuildUI();
		ShowParamDetail(selectedIndex);
	}

	private void CopySerializedPropertyValues(SerializedProperty source, SerializedProperty dest) {
		if (source == null || dest == null) return;
		CopySerializedPropertyRecursive(source, dest);
	}

	private static void CopySerializedPropertyRecursive(SerializedProperty source, SerializedProperty dest) {
		if (source == null || dest == null) return;

		if (source.propertyType == SerializedPropertyType.Generic) {
			if (source.isArray && dest.isArray) {
				dest.arraySize = source.arraySize;
				for (int i = 0; i < source.arraySize; i++) {
					CopySerializedPropertyRecursive(
						source.GetArrayElementAtIndex(i),
						dest.GetArrayElementAtIndex(i));
				}
				return;
			}

			var endProperty = source.GetEndProperty();
			var iterator = source.Copy();
			if (!iterator.NextVisible(true)) {
				return;
			}
			do {
				if (SerializedProperty.EqualContents(iterator, endProperty)) {
					break;
				}
				var destChild = dest.FindPropertyRelative(iterator.name);
				if (destChild != null) {
					CopySerializedPropertyRecursive(iterator, destChild);
				}
			} while (iterator.NextVisible(false));
			return;
		}

		CopySerializedPropertyLeaf(source, dest);
	}

	private static void CopySerializedPropertyLeaf(SerializedProperty source, SerializedProperty dest) {
		if (source == null || dest == null || source.propertyType != dest.propertyType) {
			return;
		}

		switch (source.propertyType) {
			case SerializedPropertyType.Integer:
				dest.intValue = source.intValue;
				break;
			case SerializedPropertyType.Boolean:
				dest.boolValue = source.boolValue;
				break;
			case SerializedPropertyType.Float:
				dest.floatValue = source.floatValue;
				break;
			case SerializedPropertyType.String:
				dest.stringValue = source.stringValue;
				break;
			case SerializedPropertyType.Enum:
				dest.enumValueIndex = source.enumValueIndex;
				break;
			case SerializedPropertyType.ObjectReference:
				dest.objectReferenceValue = source.objectReferenceValue;
				break;
		}
	}

	// 创建参数窗口类
	private class CreateParamWindow : EditorWindow {
		private AdParam param;
		private Action<AdParam> onConfirm;
		private AdParam[] existingParams;

		public void Initialize(AdParam param, AdParam[] existingParams, Action<AdParam> onConfirm) {
			this.param = param;
			this.existingParams = existingParams;
			this.onConfirm = onConfirm;
		}

		private void OnGUI() {
			EditorGUILayout.Space(10);
			EditorGUILayout.LabelField("创建新参数", EditorStyles.boldLabel);
			EditorGUILayout.Space(10);

			param.projectName = EditorGUILayout.TextField("广告名称", param.projectName);
			param.platform = (Platform)EditorGUILayout.EnumPopup("平台", param.platform);

			EditorGUILayout.Space(20);

			using (new EditorGUILayout.HorizontalScope()) {
				if (GUILayout.Button("取消")) {
					Close();
				}

				if (GUILayout.Button("创建")) {
					if (string.IsNullOrWhiteSpace(param.projectName)) {
						EditorUtility.DisplayDialog("错误", "广告名称不能为空！", "确定");
						return;
					}

					onConfirm?.Invoke(param);
					Close();
				}
			}
		}
	}

	private void ScheduleRefreshParamDetail() {
		if (root == null || serializedObject == null || adParamScriptObject == null) return;
		if (pendingParamDetailRefresh) return;
		pendingParamDetailRefresh = true;
		root.schedule.Execute(() => {
			pendingParamDetailRefresh = false;
			if (serializedObject == null || adParamScriptObject == null) return;
			serializedObject.Update();
			serializedObject.ApplyModifiedProperties();
			if (selectedIndex < 0) return;
			ShowParamDetail(selectedIndex);
		});
	}

	/// <summary>广告名称变更：只刷新左侧列表与标题，不重建右侧详情（避免输入框失焦）。</summary>
	private void ScheduleRefreshProjectNameOnly() {
		if (root == null || serializedObject == null || adParamScriptObject == null) return;
		root.schedule.Execute(() => {
			if (serializedObject == null || adParamScriptObject == null || selectedIndex < 0) return;
			serializedObject.Update();
			serializedObject.ApplyModifiedProperties();
			if (selectedIndex >= adParamScriptObject.adParams.Length) return;
			selectedGroup = adParamScriptObject.adParams[selectedIndex].projectName;
			UpdateGroupedParams();
			BuildLeftPanel();
			UpdateParamTitle(paramTitleLabel);
			UpdateSetCurrentButtonStatus(setCurrentButton);
		});
	}

	private void RefreshPackTypeDependentPresetDropdowns() {
		if (rightPanel == null) return;
		var wrapper = rightPanel.Query<VisualElement>(className: "slot-rules-container").First();
		if (wrapper?.userData is SlotRulesEditorContext ctx) {
			ctx.RefreshPresetDropdown?.Invoke();
		}
	}

	private void RegisterParamDetailAutoRefresh(VisualElement container, SerializedProperty paramProperty) {
		if (container == null || paramProperty == null) return;
		var platformProp = paramProperty.FindPropertyRelative("platform");
		var projectNameProp = paramProperty.FindPropertyRelative("projectName");
		if (platformProp != null) {
			container.TrackPropertyValue(platformProp, _ => ScheduleRefreshParamDetail());
		}
		if (projectNameProp != null) {
			container.TrackPropertyValue(projectNameProp, _ => ScheduleRefreshProjectNameOnly());
		}
	}

	private void ShowParamDetail(int index) {
		if (index < 0) {
			index = 0;
		}
		else if (index >= adParamScriptObject.adParams.Length) {
			index = adParamScriptObject.adParams.Length - 1;
		}

		UpdateGroupedParams();

		currentParamIndex = index;
		selectedIndex = index;
		currentParamProperty = serializedObject.FindProperty("adParams").GetArrayElementAtIndex(index);
		selectedGroup = adParamScriptObject.adParams[index].projectName;
		AdLimitPresetEditorUtility.LoadAppliedPresetSelection(currentParamProperty, ref selectedPresetGroup, ref selectedPresetId);

		var currentParamIndexProperty = serializedObject.FindProperty("currentParamIndex");
		if (currentParamIndexProperty.intValue >= 0 && currentParamIndexProperty.intValue < adParamScriptObject.adParams.Length) {
			currentUsingParamProperty = serializedObject.FindProperty("adParams").GetArrayElementAtIndex(currentParamIndexProperty.intValue);
		}
		else {
			currentUsingParamProperty = null;
		}

		BuildRightPanel();
		BuildLeftPanel();
		UpdateParamTitle(paramTitleLabel);
		UpdateSetCurrentButtonStatus(setCurrentButton);
	}

	private VisualElement CreateAdParamElement(SerializedProperty paramProperty, int index) {
		var container = new VisualElement();
		container.AddToClassList("param-detail-container");

		// 参数内容
		var detailContent = new VisualElement();
		detailContent.AddToClassList("detail-content");

		// 添加基本参数部分（左侧文字参数 + 右侧Icon方形选择框）
		var basicSection = new VisualElement();
		basicSection.AddToClassList("param-section");
		basicSection.AddToClassList("basic-section-row");

		var basicLeft = new VisualElement();
		basicLeft.AddToClassList("basic-section-left");
		AddPropertyField(basicLeft, paramProperty.FindPropertyRelative("projectName"), "广告名称");
		var platformProp = paramProperty.FindPropertyRelative("platform");
		AddPropertyField(basicLeft, platformProp, "平台");
		var currentPlatform = ReadPlatformFromProperty(paramProperty);
		if (PlatformUsesAppIdInsteadOfPackageName(currentPlatform)) {
			AddPropertyField(basicLeft, paramProperty.FindPropertyRelative("AppId"), "AppId");
		}
		else {
			AddPropertyField(basicLeft, paramProperty.FindPropertyRelative("PackageName"), "包名");
			if (currentPlatform == Platform.HwRpk || currentPlatform == Platform.Ohos) {
				AddPropertyField(basicLeft, paramProperty.FindPropertyRelative("AppId"), "AppId");
			}
		}
		AddPropertyField(basicLeft, paramProperty.FindPropertyRelative("VersionCode"), "版本号");
		AddPropertyField(basicLeft, paramProperty.FindPropertyRelative("VersionName"), "版本名");

		// ClientId 仅在Ohos平台显示
		if (currentPlatform == Platform.Ohos) {
			AddPropertyField(basicLeft, paramProperty.FindPropertyRelative("ClientId"), "ClientId");
		}

		var iconProp = paramProperty.FindPropertyRelative("Icon");
		var iconField = CreateTextureField(iconProp, null, 96, 96);  // 不显示 Icon 标签
		iconField.style.alignSelf = Align.FlexStart;

		var iconRightContainer = new VisualElement();
		iconRightContainer.AddToClassList("icon-row");

		var buttonColumn = new VisualElement();
		buttonColumn.AddToClassList("icon-button-column");

		var copyIconRelativePathButton = new Button(() => {
			var iconTex = iconProp.objectReferenceValue as Texture2D;
			if (iconTex == null) {
				ShowCenteredNotification("Icon为空，无法复制路径");
				return;
			}

			var iconPath = AssetDatabase.GetAssetPath(iconTex);
			if (string.IsNullOrEmpty(iconPath)) {
				ShowCenteredNotification("未找到Icon资源路径");
				return;
			}

			EditorGUIUtility.systemCopyBuffer = iconPath;
			ShowCenteredNotification("已复制Icon相对路径");
		}) { text = "复制相对路径" };
		copyIconRelativePathButton.AddToClassList("icon-action-button");

		var copyIconAbsolutePathButton = new Button(() => {
			var iconTex = iconProp.objectReferenceValue as Texture2D;
			if (iconTex == null) {
				ShowCenteredNotification("Icon为空，无法复制路径");
				return;
			}

			var iconPath = AssetDatabase.GetAssetPath(iconTex);
			if (string.IsNullOrEmpty(iconPath)) {
				ShowCenteredNotification("未找到Icon资源路径");
				return;
			}

			string absPath = GetAbsoluteAssetPath(iconPath);
			if (string.IsNullOrEmpty(absPath)) {
				ShowCenteredNotification("未找到Icon绝对路径");
				return;
			}

			EditorGUIUtility.systemCopyBuffer = absPath;
			ShowCenteredNotification("已复制Icon绝对路径");
		}) { text = "复制绝对路径" };
		copyIconAbsolutePathButton.AddToClassList("icon-action-button");
		copyIconAbsolutePathButton.AddToClassList("icon-action-button--spaced");

		buttonColumn.Add(copyIconRelativePathButton);
		buttonColumn.Add(copyIconAbsolutePathButton);
		iconRightContainer.Add(iconField);
		iconRightContainer.Add(buttonColumn);

		basicSection.Add(basicLeft);
		basicSection.Add(iconRightContainer);
		detailContent.Add(basicSection);

		// 添加广告参数标题
		var adParamHeader = new Label("广告参数");
		adParamHeader.AddToClassList("param-header");
		detailContent.Add(adParamHeader);
		// 添加广告ID部分
		var idsSection = new VisualElement();
		idsSection.AddToClassList("param-section");
		AddPropertyField(idsSection, paramProperty.FindPropertyRelative("SplashId"), "开屏广告ID");
		AddPropertyField(idsSection, paramProperty.FindPropertyRelative("BannerId"), "横幅广告ID");
		AddPropertyField(idsSection, paramProperty.FindPropertyRelative("RewardVideoId"), "激励视频广告ID");
		AddPropertyField(idsSection, paramProperty.FindPropertyRelative("TreasureRewardVideoId"), "宝箱激励视频广告ID");

		AddPropertyField(idsSection, paramProperty.FindPropertyRelative("LoopNativeId"), "循环原生广告ID");
		AddPropertyField(idsSection, paramProperty.FindPropertyRelative("OtherNativeId"), "其他原生广告ID");
		AddPropertyField(idsSection, paramProperty.FindPropertyRelative("PauseNativeId"), "暂停原生广告ID");
		AddPropertyField(idsSection, paramProperty.FindPropertyRelative("ResultNativeId"), "结算原生广告ID");
		AddPropertyField(idsSection, paramProperty.FindPropertyRelative("InsertId"), "插屏广告ID");
		detailContent.Add(idsSection);

		if (IsSpecialPlatformParamSection(currentPlatform)) {
			var specialPlatformHeader = new Label("特殊平台参数");
			specialPlatformHeader.AddToClassList("param-header");
			detailContent.Add(specialPlatformHeader);

			var specialPlatformSection = new VisualElement();
			specialPlatformSection.AddToClassList("param-section");
			if (currentPlatform == Platform.TT || currentPlatform == Platform.Wx) {
				AddPropertyField(specialPlatformSection, paramProperty.FindPropertyRelative("SubscribeString"), "订阅信息");
				AddPropertyField(specialPlatformSection, paramProperty.FindPropertyRelative("ImgUrl"), "分享图片URL");
				AddPropertyField(specialPlatformSection, paramProperty.FindPropertyRelative("FeedGameIds"), "复访就绪状态ID");
				AddPropertyField(specialPlatformSection, paramProperty.FindPropertyRelative("CustomFeedIds"), "游戏获客ID");
			}
			detailContent.Add(specialPlatformSection);
		}

		var startAllDataProp = paramProperty.FindPropertyRelative("startAllData");

		if (PlatformFuncChecker.NeedPrivacyPolicyParams(currentPlatform)) {
			var privacyHeader = new Label("隐私政策参数");
			privacyHeader.AddToClassList("param-header");
			detailContent.Add(CreateSectionSpacer());
			detailContent.Add(privacyHeader);

			var privacySection = new VisualElement();
			privacySection.AddToClassList("param-section");

			var usingTextAreaProp = paramProperty.FindPropertyRelative("UsingTextArea");
			var ysCompanyProp = paramProperty.FindPropertyRelative("YSCompany");
			var ysCompanyTextAreaProp = paramProperty.FindPropertyRelative("YSCompanyTextArea");

			AddPropertyField(privacySection, usingTextAreaProp, "使用文本区域");

			var privacyCompanyContainer = new VisualElement();
			privacyCompanyContainer.AddToClassList("privacy-company-container");
			privacyCompanyContainer.style.display = !usingTextAreaProp.boolValue ? DisplayStyle.Flex : DisplayStyle.None;
			AddPropertyField(privacyCompanyContainer, ysCompanyProp, "隐私公司");
			privacySection.Add(privacyCompanyContainer);

			var privacyTextContainer = new VisualElement();
			privacyTextContainer.style.display = usingTextAreaProp.boolValue ? DisplayStyle.Flex : DisplayStyle.None;
			privacyTextContainer.AddToClassList("privacy-text-container");
			AddPropertyField(privacyTextContainer, ysCompanyTextAreaProp, "隐私公司文本");
			privacySection.Add(privacyTextContainer);

			var usingTextAreaField = privacySection.Query<PropertyField>().Where(field =>
				field.bindingPath == usingTextAreaProp.propertyPath).First();
			usingTextAreaField?.RegisterValueChangeCallback(evt => {
				privacyCompanyContainer.style.display = !evt.changedProperty.boolValue ? DisplayStyle.Flex : DisplayStyle.None;
				privacyTextContainer.style.display = evt.changedProperty.boolValue ? DisplayStyle.Flex : DisplayStyle.None;
			});

			detailContent.Add(privacySection);
		}

		// 小黑图参数标题（独立 Section）
		var adviseHeader = new Label("小黑图参数");
		adviseHeader.AddToClassList("param-header");
		detailContent.Add(CreateSectionSpacer());
		detailContent.Add(adviseHeader);

		var adviseSection = new VisualElement();
		adviseSection.AddToClassList("param-section");

		var usingAdviseImgProp = paramProperty.FindPropertyRelative("UsingAdviseImg");
		AddPropertyField(adviseSection, usingAdviseImgProp, "使用小黑图图片");

		// 小黑图文字版：未勾选「使用小黑图图片」时显示；勾选后隐藏
		var adviseTextContainer = new VisualElement();
		adviseTextContainer.AddToClassList("advise-text-container");
		adviseTextContainer.style.display = !usingAdviseImgProp.boolValue ? DisplayStyle.Flex : DisplayStyle.None;
		AddPropertyField(adviseTextContainer, startAllDataProp.FindPropertyRelative("company"), "公司");
		AddPropertyField(adviseTextContainer, startAllDataProp.FindPropertyRelative("accession"), "登记号");
		AddPropertyField(adviseTextContainer, startAllDataProp.FindPropertyRelative("age"), "年龄");
		adviseSection.Add(adviseTextContainer);

		// 小黑图贴图版：勾选「使用小黑图图片」时显示
		var adviseImgContainer = new VisualElement();
		adviseImgContainer.AddToClassList("privacy-adviseimg-container");
		adviseImgContainer.style.display = usingAdviseImgProp.boolValue ? DisplayStyle.Flex : DisplayStyle.None;
		// 小黑图贴图高度：与「公司/登记号/年龄」三项区域视觉等高（更接近 3 行字段高度）
		var adviseImgField = CreateTextureField(paramProperty.FindPropertyRelative("AdviseImg"), "小黑图图片", 96, 72);
		adviseImgField.style.alignSelf = Align.FlexStart;
		adviseImgContainer.Add(adviseImgField);
		adviseSection.Add(adviseImgContainer);
		detailContent.Add(adviseSection);

		// 注册「使用小黑图图片」：文字版与贴图版互斥显示
		var usingAdviseImgField = adviseSection.Query<PropertyField>().Where(field =>
			field.bindingPath == usingAdviseImgProp.propertyPath).First();
		usingAdviseImgField?.RegisterValueChangeCallback(evt => {
			bool useImg = evt.changedProperty.boolValue;
			adviseTextContainer.style.display = useImg ? DisplayStyle.None : DisplayStyle.Flex;
			adviseImgContainer.style.display = useImg ? DisplayStyle.Flex : DisplayStyle.None;
		});

		// 广告屏蔽策略（折叠区）
		var limitSection = new VisualElement();
		limitSection.AddToClassList("param-section");
		var adLimitParaProp = paramProperty.FindPropertyRelative("AdLimitPara");

		var rulesFoldout = CreateParamFoldout("广告屏蔽策略", slotRulesFoldoutExpanded);
		rulesFoldout.AddToClassList("slot-rules-foldout");
		rulesFoldout.RegisterValueChangedCallback(evt => slotRulesFoldoutExpanded = evt.newValue);
		BuildSlotRulesEditor(rulesFoldout, adLimitParaProp, paramProperty);
		limitSection.Add(rulesFoldout);
		detailContent.Add(limitSection);

		// 添加包类型部分
		var packageSection = new VisualElement();
		packageSection.AddToClassList("param-section");
		var packTypeProp = paramProperty.FindPropertyRelative("PackType");
		var puryingContainer = new VisualElement();
		puryingContainer.AddToClassList("purying-container");
		puryingContainer.style.display = packTypeProp.intValue != (int)PackType.正常包 ? DisplayStyle.Flex : DisplayStyle.None;
		AddPropertyField(puryingContainer, paramProperty.FindPropertyRelative("PuryingPackName"), "买量包名");
		AddPropertyField(puryingContainer, paramProperty.FindPropertyRelative("PuryingAppID"), "买量AppID");

		var packTypeField = AddPropertyField(packageSection, packTypeProp, "包类型");
		packageSection.Add(puryingContainer);
		packTypeField?.RegisterValueChangeCallback(evt => {
			bool isPurying = evt.changedProperty.intValue != (int)PackType.正常包;
			puryingContainer.style.display = isPurying ? DisplayStyle.Flex : DisplayStyle.None;
			RefreshPackTypeDependentPresetDropdowns();
		});

		detailContent.Add(packageSection);

		container.Add(detailContent);
		RegisterParamDetailAutoRefresh(container, paramProperty);
		return container;
	}

	private static bool IsSpecialPlatformParamSection(Platform platform) {
		return platform == Platform.TT || platform == Platform.Wx;
	}

	private static bool PlatformUsesAppIdInsteadOfPackageName(Platform platform) {
		return platform == Platform.TT || platform == Platform.Wx || platform == Platform.Kwai;
	}

	private static Platform ReadPlatformFromProperty(SerializedProperty paramProperty) {
		return AdLimitPresetEditorUtility.ReadPlatform(paramProperty);
	}

	private static void SetPlatformOnProperty(SerializedProperty platformProp, Platform platform) {
		if (platformProp == null) return;
		platformProp.intValue = (int)platform;
	}

	private static VisualElement CreateSectionSpacer() {
		var spacer = new VisualElement();
		spacer.AddToClassList("section-spacer");
		return spacer;
	}

	private static Foldout CreateParamFoldout(string title, bool expanded = true) {
		var foldout = new Foldout {
			text = title,
			value = expanded,
		};
		foldout.AddToClassList("ad-param-foldout");
		return foldout;
	}

	private PropertyField AddPropertyField(VisualElement parent, SerializedProperty property, string label) {
		var field = new PropertyField(property, label);
		field.AddToClassList("param-field");
		if (property == null) {
			Debug.LogError("SerializedProperty is null for label: " + label);
			return null;
		}
		if (property.propertyType == SerializedPropertyType.String) {
			// 检查是否是需要验证空格的字段
			bool shouldCheckSpace = property.name == "appID" ||
								  property.name == "SplashId" ||
								  property.name == "BannerId" ||
								  property.name == "RewardVideoId" ||
								  property.name == "LoopNativeId" ||
								  property.name == "OtherNativeId" ||
								  property.name == "PauseNativeId" ||
								  property.name == "ResultNativeId";

			// 如果是需要验证的字段，检查是否包含空格
			if (shouldCheckSpace && !string.IsNullOrEmpty(property.stringValue) && property.stringValue.Contains(" ")) {
				field.AddToClassList("has-space");
			}

			field.RegisterValueChangeCallback(evt => {
				if (evt.changedProperty.stringValue != null) {
					evt.changedProperty.stringValue = evt.changedProperty.stringValue.Trim();

					// 更新高亮状态
					if (shouldCheckSpace) {
						if (!string.IsNullOrEmpty(evt.changedProperty.stringValue) &&
							evt.changedProperty.stringValue.Contains(" ")) {
							field.AddToClassList("has-space");
						}
						else {
							field.RemoveFromClassList("has-space");
						}
					}

					serializedObject.ApplyModifiedProperties();
					EditorUtility.SetDirty(adParamScriptObject);
					BuildLeftPanel();
					RefreshWindowTitle();
				}
			});
		}
		else {
			field.RegisterValueChangeCallback(evt => {
				serializedObject.ApplyModifiedProperties();
				EditorUtility.SetDirty(adParamScriptObject);
				BuildLeftPanel();
				RefreshWindowTitle();
			});
		}

		field.BindProperty(serializedObject);
		parent.Add(field);
		return field;
	}

	private void AddTextureWithPreviewField(VisualElement parent, SerializedProperty property, string label, float previewSize) {
		var container = new VisualElement();
		container.AddToClassList("param-field");
		container.style.flexDirection = FlexDirection.Row;
		container.style.alignItems = Align.FlexStart;
		container.style.justifyContent = Justify.SpaceBetween;

		var objectField = new ObjectField(label);
		objectField.objectType = typeof(Texture2D);
		objectField.allowSceneObjects = false;
		objectField.style.flexGrow = 1;
		objectField.style.marginRight = 8;

		// 预览：用 IMGUIContainer 绘制，保证各版本都能显示贴图
		Texture2D previewTex = property.objectReferenceValue as Texture2D;
		var previewBox = new IMGUIContainer(() => {
			var r = EditorGUILayout.GetControlRect(GUILayout.Width(previewSize), GUILayout.Height(previewSize));
			if (previewTex != null) {
				EditorGUI.DrawPreviewTexture(r, previewTex, null, ScaleMode.ScaleToFit);
			}
			else {
				EditorGUI.DrawRect(r, new Color(0.18f, 0.18f, 0.18f));
				GUI.Label(r, "无贴图", EditorStyles.centeredGreyMiniLabel);
			}
		});
		previewBox.style.width = previewSize;
		previewBox.style.height = previewSize;
		previewBox.style.backgroundColor = new StyleColor(new Color(0.18f, 0.18f, 0.18f));
		previewBox.style.borderTopWidth = 1;
		previewBox.style.borderRightWidth = 1;
		previewBox.style.borderBottomWidth = 1;
		previewBox.style.borderLeftWidth = 1;
		previewBox.style.borderTopColor = new StyleColor(new Color(0.25f, 0.25f, 0.25f));
		previewBox.style.borderRightColor = new StyleColor(new Color(0.25f, 0.25f, 0.25f));
		previewBox.style.borderBottomColor = new StyleColor(new Color(0.25f, 0.25f, 0.25f));
		previewBox.style.borderLeftColor = new StyleColor(new Color(0.25f, 0.25f, 0.25f));
		previewBox.AddToClassList("texture-preview");

		objectField.value = previewTex;
		objectField.RegisterValueChangedCallback(evt => {
			property.objectReferenceValue = evt.newValue as Texture2D;
			serializedObject.ApplyModifiedProperties();
			EditorUtility.SetDirty(adParamScriptObject);
			previewTex = evt.newValue as Texture2D;
			previewBox.MarkDirtyRepaint();
			BuildLeftPanel();
			RefreshWindowTitle();
		});

		container.Add(objectField);
		container.Add(previewBox);
		parent.Add(container);
	}

	private VisualElement CreateTextureField(SerializedProperty property, string label, float width, float height) {
		var wrapper = new VisualElement();
		wrapper.style.width = width;
		wrapper.style.flexDirection = FlexDirection.Column;
		wrapper.style.alignItems = Align.Stretch;

		if (!string.IsNullOrEmpty(label)) {
			var title = new Label(label);
			title.style.unityTextAlign = TextAnchor.MiddleLeft;
			title.style.marginBottom = 4;
			wrapper.Add(title);
		}

		// 材质 Inspector 风格：正方形 Texture 输入，点击预览图即可选择
		var size = Mathf.Min(width, height);
		var textureField = new IMGUIContainer(() => {
			EditorGUI.BeginChangeCheck();
			var rect = GUILayoutUtility.GetRect(size, size, GUILayout.ExpandWidth(false), GUILayout.ExpandHeight(false));
			var newVal = EditorGUI.ObjectField(rect, property.objectReferenceValue, typeof(Texture2D), false) as Texture2D;
			if (EditorGUI.EndChangeCheck()) {
				property.objectReferenceValue = newVal;
				serializedObject.ApplyModifiedProperties();
				EditorUtility.SetDirty(adParamScriptObject);
				BuildLeftPanel();
				RefreshWindowTitle();
			}
		});
		textureField.style.width = size;
		textureField.style.height = size;
		wrapper.Add(textureField);

		return wrapper;
	}

	private static string GetAbsoluteAssetPath(string assetPath) {
		if (string.IsNullOrEmpty(assetPath)) return null;
		// assetPath 形如 "Assets/xxx/yyy.png"
		string projectRoot = Directory.GetParent(Application.dataPath)?.FullName;
		if (string.IsNullOrEmpty(projectRoot)) return null;

		string relative = assetPath.Replace('/', Path.DirectorySeparatorChar);
		return Path.GetFullPath(Path.Combine(projectRoot, relative));
	}

	private void ShowCenteredNotification(string message, float duration = 1.5f) {
		var notification = new GUIContent(message);
		var screenPoint = GUIUtility.GUIToScreenPoint(new Vector2(position.width / 2, position.height / 2));
		RemoveNotification(); // 清除之前的通知
		ShowNotification(notification, duration);
	}

	public override void SaveChanges() {
		if (!IsEditorAdParamReady(adParamScriptObject)) {
			Debug.LogWarning("广告参数 SO 尚未就绪，已跳过保存以避免覆盖数据。");
			ShowCenteredNotification("参数尚未加载完成，请稍后再保存");
			return;
		}

		base.SaveChanges();
		serializedObject.ApplyModifiedProperties();
		EditorUtility.SetDirty(adParamScriptObject);
		AssetDatabase.SaveAssets();
		EditorUtility.ClearDirty(adParamScriptObject);

		// 保存（按钮 / Ctrl+S）后，同步“当前参数”到 Resources 里的运行时 SO
		SyncEditorCurrentToRuntimeSO();

		RefreshWindowTitle();
		ShowCenteredNotification("保存成功");

		BuildUI();
	}

	private void SetPlatformParams() {
		if (adParamScriptObject == null || adParamScriptObject.adParams == null) {
			ShowCenteredNotification("请先选择参数");
			return;
		}
		if (currentParamIndex < 0 || currentParamIndex >= adParamScriptObject.adParams.Length) {
			ShowCenteredNotification("请先选择参数");
			return;
		}

		serializedObject.ApplyModifiedProperties();
		var param = adParamScriptObject.adParams[currentParamIndex];
		if (param == null) {
			ShowCenteredNotification("当前参数无效");
			return;
		}

		SetPlayerSettings.ApplyPlatformSettings(param);
		ShowCenteredNotification("平台参数已设置");
	}

	private void ApplySkinFromCurrentParam() {
		if (adParamScriptObject == null || adParamScriptObject.adParams == null) {
			ShowCenteredNotification("请先选择参数");
			return;
		}
		if (currentParamIndex < 0 || currentParamIndex >= adParamScriptObject.adParams.Length) {
			ShowCenteredNotification("请先选择参数");
			return;
		}

		var param = adParamScriptObject.adParams[currentParamIndex];
		if (param == null) {
			ShowCenteredNotification("当前参数无效");
			return;
		}
		if (string.IsNullOrWhiteSpace(param.projectName)) {
			ShowCenteredNotification("当前参数广告名称为空");
			return;
		}

		var result = SkinApplier.ApplySkinByName(param.projectName, confirmOverwrite: true);
		if (result.message == "已取消") return;

		if (result.success) {
			ShowCenteredNotification(result.message);
		}
		else {
			EditorUtility.DisplayDialog("换皮失败", result.message, "确定");
		}
	}

	private void SyncEditorCurrentToRuntimeSO() {
		if (serializedObject == null || adParamScriptObject == null) return;
		var curProp = serializedObject.FindProperty("currentParamIndex");
		if (curProp == null) return;
		int idx = curProp.intValue;
		if (idx < 0 || adParamScriptObject.adParams == null || idx >= adParamScriptObject.adParams.Length) return;

		// 临时用窗口字段来复用现有拷贝逻辑
		int oldIndex = currentParamIndex;
		currentParamIndex = idx;
		try {
			SyncCurrentParamToRuntimeSO();
			// 保存时也同步替换 Icon/小黑图到目标路径
			SetIconAndAdvise.ReplaceIconAndAdviseImg(adParamScriptObject);
		}
		finally {
			currentParamIndex = oldIndex;
		}
	}


	private class ConfirmWindow : EditorWindow {
		private string wndTitle;
		private string message;
		private string confirmText;
		private string cancelText;
		private Action onConfirm;
		private bool hasExecuted = false;

		public static void Show(string wndTitle, string message, string confirmText, string cancelText, Action onConfirm) {
			var window = CreateInstance<ConfirmWindow>();
			window.titleContent = new GUIContent(wndTitle);
			window.wndTitle = wndTitle;
			window.message = message;
			window.confirmText = confirmText;
			window.cancelText = cancelText;
			window.onConfirm = onConfirm;
			window.minSize = new Vector2(300, 150);
			window.maxSize = new Vector2(300, 150);

			// 获取当前活动窗口
			var mainWindow = EditorWindow.mouseOverWindow;
			if (mainWindow == null) {
				mainWindow = EditorWindow.focusedWindow;
			}

			if (mainWindow != null) {
				// 计算确认窗口应该显示的位置
				var centerX = mainWindow.position.x + mainWindow.position.width / 2;
				var centerY = mainWindow.position.y + mainWindow.position.height / 2;
				window.position = new Rect(
					centerX - window.minSize.x / 2,
					centerY - window.minSize.y / 2,
					window.minSize.x,
					window.minSize.y
				);
			}

			window.ShowModal();
		}

		private void OnGUI() {
			EditorGUILayout.Space(20);

			// 标题
			GUIStyle titleStyle = new GUIStyle(EditorStyles.boldLabel);
			titleStyle.alignment = TextAnchor.MiddleCenter;
			titleStyle.fontSize = 16;
			EditorGUILayout.LabelField(wndTitle, titleStyle);

			EditorGUILayout.Space(15);

			// 消息
			GUIStyle messageStyle = new GUIStyle(EditorStyles.label);
			messageStyle.alignment = TextAnchor.MiddleCenter;
			messageStyle.wordWrap = true;
			messageStyle.fontSize = 14;
			EditorGUILayout.LabelField(message, messageStyle, GUILayout.Height(50));

			GUILayout.FlexibleSpace();

			// 按钮
			using (new EditorGUILayout.HorizontalScope()) {
				GUILayout.FlexibleSpace();

				// 取消按钮样式
				var normalButtonStyle = new GUIStyle(GUI.skin.button);
				normalButtonStyle.fontSize = 12;
				var normalColor = normalButtonStyle.normal.background;

				if (GUILayout.Button(cancelText, normalButtonStyle, GUILayout.Width(100), GUILayout.Height(30))) {
					Close();
				}

				GUILayout.Space(10);

				// 删除按钮样式
				var deleteButtonStyle = new GUIStyle(GUI.skin.button);
				deleteButtonStyle.fontSize = 12;
				var texture = new Texture2D(1, 1);
				texture.SetPixel(0, 0, new Color(0.8f, 0.2f, 0.2f));
				texture.Apply();
				deleteButtonStyle.normal.background = texture;
				deleteButtonStyle.hover.background = texture;
				deleteButtonStyle.normal.textColor = Color.white;
				deleteButtonStyle.hover.textColor = Color.white;

				if (GUILayout.Button(confirmText, deleteButtonStyle, GUILayout.Width(100), GUILayout.Height(30))) {
					if (!hasExecuted) {
						hasExecuted = true;
						onConfirm?.Invoke();
					}
					Close();
				}

				GUILayout.FlexibleSpace();
			}

			EditorGUILayout.Space(15);
		}
	}

	private void DeleteParam(int index) {
		ConfirmWindow.Show(
			"确认删除",
			"确定要删除这个广告参数吗？\n此操作无法撤销。",
			"删除",
			"取消",
			() => {
				var adParamsProperty = serializedObject.FindProperty("adParams");
				var currentParamIndexProperty = serializedObject.FindProperty("currentParamIndex");
				int oldCurrent = currentParamIndexProperty != null ? currentParamIndexProperty.intValue : 0;

				adParamsProperty.DeleteArrayElementAtIndex(index);
				int newSize = adParamsProperty.arraySize;

				// 列表选中：优先「后一条」（删后下一条顶到 index）；删的是最后一条则选前一条
				int newSelectedIndex;
				if (newSize == 0) {
					newSelectedIndex = -1;
				}
				else if (index < newSize) {
					newSelectedIndex = index;
				}
				else {
					newSelectedIndex = newSize - 1;
				}

				// 「设为当前」索引：删除位置之后的下标前移；若删的是原当前项则跟到新选中项
				if (currentParamIndexProperty != null) {
					if (oldCurrent > index) {
						currentParamIndexProperty.intValue = oldCurrent - 1;
					}
					else if (oldCurrent == index) {
						currentParamIndexProperty.intValue = newSelectedIndex >= 0 ? newSelectedIndex : 0;
					}
					if (newSize > 0 && currentParamIndexProperty.intValue >= newSize) {
						currentParamIndexProperty.intValue = Math.Max(0, newSize - 1);
					}
					if (newSize == 0) {
						currentParamIndexProperty.intValue = 0;
					}
				}

				serializedObject.ApplyModifiedProperties();
				EditorUtility.SetDirty(adParamScriptObject);
				AssetDatabase.SaveAssets();

				if (newSize == 0) {
					selectedIndex = -1;
					selectedGroup = null;
				}
				else {
					selectedIndex = newSelectedIndex;
					selectedGroup = adParamScriptObject.adParams[newSelectedIndex].projectName;
				}

				BuildUI();
				ShowCenteredNotification("删除成功");
			}
		);
	}

	private void ShowRenameDialog(string oldName) {
		var window = CreateInstance<RenameWindow>();
		window.Initialize(oldName, newName => {
			if (string.IsNullOrWhiteSpace(newName)) {
				EditorUtility.DisplayDialog("错误", "名称不能为空！", "确定");
				return;
			}

			if (newName == oldName) return;

			// 更新所有相同名称的参数
			var adParamsProperty = serializedObject.FindProperty("adParams");
			bool hasChanges = false;

			for (int i = 0; i < adParamsProperty.arraySize; i++) {
				var paramProperty = adParamsProperty.GetArrayElementAtIndex(i);
				var adNameProperty = paramProperty.FindPropertyRelative("adName");
				if (adNameProperty.stringValue == oldName) {
					adNameProperty.stringValue = newName;
					hasChanges = true;
				}
			}

			if (hasChanges) {
				serializedObject.ApplyModifiedProperties();
				EditorUtility.SetDirty(adParamScriptObject);
				AssetDatabase.SaveAssets();

				if (selectedGroup == oldName) {
					selectedGroup = newName;
				}
				BuildUI();
			}
		});
		window.titleContent = new GUIContent("重命名");
		window.minSize = new Vector2(300, 100);
		window.ShowModal();
	}

	private class RenameWindow : EditorWindow {
		private string oldName;
		private string newName;
		private Action<string> onConfirm;

		public void Initialize(string oldName, Action<string> onConfirm) {
			this.oldName = oldName;
			this.newName = oldName;
			this.onConfirm = onConfirm;
		}

		private void OnGUI() {
			EditorGUILayout.Space(10);
			EditorGUILayout.LabelField("重命名", EditorStyles.boldLabel);
			EditorGUILayout.Space(10);

			GUI.SetNextControlName("NewNameField");
			newName = EditorGUILayout.TextField("新名称", newName);
		}
	}

	private void BuildRightPanel() {
		ClearRightPanelContent();
		SetWelcomeVisible(false);

		if (currentParamProperty == null) {
			SetWelcomeVisible(true);
			if (welcomeContainer != null) {
				var title = welcomeContainer.Q<Label>(className: "welcome-title");
				if (title != null) title.text = "请选择一个广告参数";
			}
			return;
		}

		if (welcomeContainer != null) {
			var title = welcomeContainer.Q<Label>(className: "welcome-title");
			if (title != null) title.text = "请在左侧选择或创建参数";
		}

		// 创建参数详情容器
		var detailContainer = new VisualElement();
		detailContainer.AddToClassList("param-detail-card");

		var paramContent = CreateAdParamElement(currentParamProperty, currentParamIndex);
		detailContainer.Add(paramContent);

		rightPanel.Add(detailContainer);

		// 更新顶部工具栏状态
		if (paramTitleLabel != null) UpdateParamTitle(paramTitleLabel);
		if (setCurrentButton != null) UpdateSetCurrentButtonStatus(setCurrentButton);
	}

	private void SetCurrentParam() {
		if (!IsEditorAdParamReady(adParamScriptObject)) {
			ShowCenteredNotification("参数尚未加载完成");
			return;
		}
		if (currentParamProperty == null) return;

		var currentParamIndexProperty = serializedObject.FindProperty("currentParamIndex");
		currentParamIndexProperty.intValue = currentParamIndex;
		serializedObject.ApplyModifiedProperties();
		EditorUtility.SetDirty(adParamScriptObject);
		AssetDatabase.SaveAssets();

		SyncCurrentParamToRuntimeSO();
		ShowCenteredNotification("已设置为当前参数");
		BuildUI();
	}

	private void SyncCurrentParamToRuntimeSO() {
		if (runtimeParamScriptObject == null) {
			runtimeParamScriptObject = TryLoadAdParamSO(RUNTIME_SO_PATH, "Assets/Resources");
		}
		if (!IsEditorAdParamReady(runtimeParamScriptObject)) return;
		if (!IsEditorAdParamReady(adParamScriptObject)) return;
		if (adParamScriptObject.adParams == null) return;
		if (currentParamIndex < 0 || currentParamIndex >= adParamScriptObject.adParams.Length) return;

		// 用 SerializedProperty 深拷贝（包含嵌套字段和 Object 引用）
		var editorSO = new SerializedObject(adParamScriptObject);
		var src = editorSO.FindProperty("adParams").GetArrayElementAtIndex(currentParamIndex);

		var runtimeSO = new SerializedObject(runtimeParamScriptObject);
		var runtimeArray = runtimeSO.FindProperty("adParams");
		var runtimeIdxProp = runtimeSO.FindProperty("currentParamIndex");
		if (runtimeArray == null || !runtimeArray.isArray || runtimeIdxProp == null) return;

		// Resources 里的 SO 只存 1 个参数：adParams[0]，currentParamIndex = 0
		runtimeArray.arraySize = 1;
		var dst = runtimeArray.GetArrayElementAtIndex(0);

		CopySerializedPropertyValues(src, dst);
		runtimeIdxProp.intValue = 0;
		runtimeSO.ApplyModifiedProperties();
		EditorUtility.SetDirty(runtimeParamScriptObject);
		AssetDatabase.SaveAssets();
	}



	/// <summary>剪贴板 JSON：含 AdParam 的 JsonUtility 串 + Icon/小黑图资源路径（JsonUtility 不序列化 Texture2D）</summary>
	[Serializable]
	private class AdParamClipboardPayload {
		public string version = "1";
		public string adParamJson;
		public string iconAssetPath = "";
		public string adviseImgAssetPath = "";
	}

	private void CopyCurrentParamToClipboard() {
		if (adParamScriptObject == null || adParamScriptObject.adParams == null) return;
		if (currentParamIndex < 0 || currentParamIndex >= adParamScriptObject.adParams.Length) {
			ShowCenteredNotification("请先选中一条参数");
			return;
		}
		var p = adParamScriptObject.adParams[currentParamIndex];
		string body = JsonUtility.ToJson(p, true);
		var payload = body;

		EditorGUIUtility.systemCopyBuffer = JsonUtility.ToJson(payload, true);
		ShowCenteredNotification("已复制参数(JSON)到剪贴板");
	}

	private void PasteParamFromClipboard() {
		if (adParamScriptObject == null || adParamScriptObject.adParams == null) return;
		if (currentParamIndex < 0 || currentParamIndex >= adParamScriptObject.adParams.Length) {
			ShowCenteredNotification("请先选中一条参数");
			return;
		}
		string text = EditorGUIUtility.systemCopyBuffer;
		if (string.IsNullOrWhiteSpace(text)) {
			ShowCenteredNotification("剪贴板为空");
			return;
		}
		AdParam newParam = null;
		var payload = JsonUtility.FromJson<AdParam>(text);
		if (payload != null) {
			newParam = payload;
		}
		if (newParam == null) {
			ShowCenteredNotification("粘贴失败：无法解析 JSON");
			return;
		}
		adParamScriptObject.adParams[currentParamIndex] = newParam;
		EditorUtility.SetDirty(adParamScriptObject);
		serializedObject.Update();
		BuildUI();
		ShowParamDetail(currentParamIndex);
		ShowCenteredNotification("已粘贴并覆盖当前参数");
	}



	private void ClearAllParams() {
		ConfirmWindow.Show(
			"确认清除",
			"确定要清除所有广告参数吗？\n此操作无法撤销。",
			"清除",
			"取消",
			() => {
				var adParamsProperty = serializedObject.FindProperty("adParams");
				adParamsProperty.ClearArray();
				serializedObject.ApplyModifiedProperties();
				EditorUtility.SetDirty(adParamScriptObject);
				AssetDatabase.SaveAssets();

				selectedIndex = -1;
				selectedGroup = null;
				BuildUI();
				ShowCenteredNotification("已清除全部参数");
			}
		);
	}

	private sealed class SlotRulesEditorContext {
		public SerializedProperty AdLimitParaProp;
		public SerializedProperty ParamProperty;
		public List<Action> SummaryUpdaters = new List<Action>();
		public Action RefreshPresetDropdown;
		public Action RefreshAppliedPresetLabel;
	}

	private void BuildSlotRulesEditor(VisualElement parent, SerializedProperty adLimitParaProp, SerializedProperty paramProperty) {
		var wrapper = new VisualElement();
		wrapper.AddToClassList("slot-rules-container");
		wrapper.userData = new SlotRulesEditorContext {
			AdLimitParaProp = adLimitParaProp,
			ParamProperty = paramProperty,
		};

		BuildPresetSelectorRow(wrapper, adLimitParaProp, paramProperty);

		var globalHint = new Label("以下规则全广告位共用，只需设置一次；下方列表里为每个广告位选择是否套用。");
		globalHint.AddToClassList("slot-rules-hint");
		wrapper.Add(globalHint);

		var globalContainer = new VisualElement();
		globalContainer.AddToClassList("slot-rules-global");
		BuildGlobalLimitSettings(globalContainer, adLimitParaProp, paramProperty, wrapper);
		wrapper.Add(globalContainer);

		var listHeader = new Label("各广告位套用设置");
		listHeader.AddToClassList("slot-rules-list-header");
		wrapper.Add(listHeader);

		var headerRow = new VisualElement();
		headerRow.AddToClassList("slot-rules-header-row");

		var hint = new Label("加入列表的广告位才会检查屏蔽；未加入的默认允许展示。");
		hint.AddToClassList("slot-rules-hint");
		headerRow.Add(hint);

		var buttonRow = new VisualElement();
		buttonRow.AddToClassList("slot-rules-button-row");

		var addButton = new Button(() => ShowAddSlotRuleMenu(adLimitParaProp, wrapper)) { text = "+ 添加广告位" };
		addButton.AddToClassList("top-button");
		addButton.AddToClassList("add-button");

		var defaultButton = new Button(() => {
			InitDefaultAdLimitPara(adLimitParaProp);
			RefreshSlotRulesList(wrapper.Q<VisualElement>("slot-rules-list"), adLimitParaProp, wrapper);
			serializedObject.ApplyModifiedProperties();
			EditorUtility.SetDirty(adParamScriptObject);
		}) { text = "填充默认" };
		defaultButton.AddToClassList("top-button");
		defaultButton.AddToClassList("copy-button");

		buttonRow.Add(addButton);
		buttonRow.Add(defaultButton);
		headerRow.Add(buttonRow);
		wrapper.Add(headerRow);

		var listContainer = new VisualElement { name = "slot-rules-list" };
		listContainer.AddToClassList("slot-rules-list");
		wrapper.Add(listContainer);

		RefreshSlotRulesList(listContainer, adLimitParaProp, wrapper);
		parent.Add(wrapper);
	}

	private void BuildPresetSelectorRow(VisualElement parent, SerializedProperty adLimitParaProp, SerializedProperty paramProperty) {
		var section = new VisualElement();
		section.AddToClassList("slot-rules-preset-section");
		parent.Add(section);

		var title = new Label("预设策略");
		title.AddToClassList("slot-rules-preset-title");
		section.Add(title);

		var currentPresetLabel = new Label();
		currentPresetLabel.AddToClassList("slot-rules-preset-current");
		currentPresetLabel.AddToClassList("slot-rules-hint");
		section.Add(currentPresetLabel);

		void RefreshCurrentPresetLabel() {
			currentPresetLabel.text = AdLimitPresetEditorUtility.GetAppliedPresetDisplayText(paramProperty, adLimitParaProp);
		}

		var dropdownRow = new VisualElement();
		dropdownRow.AddToClassList("slot-rules-preset-dropdown-row");
		section.Add(dropdownRow);

		var groupNames = new List<string>();
		var groupValues = new List<AdLimitPresetGroup>();
		foreach (var group in AdLimitPresetGroupUtility.AllGroups()) {
			groupNames.Add(AdLimitPresetGroupUtility.GetDisplayName(group));
			groupValues.Add(group);
		}

		int groupIndex = groupValues.IndexOf(selectedPresetGroup);
		if (groupIndex < 0) groupIndex = 0;

		var groupDropdown = new DropdownField("组别", groupNames, groupIndex);
		groupDropdown.AddToClassList("slot-rules-preset-group");
		dropdownRow.Add(groupDropdown);

		var presetDropdown = new DropdownField("策略");
		presetDropdown.AddToClassList("slot-rules-preset-list");
		dropdownRow.Add(presetDropdown);

		var descLabel = new Label();
		descLabel.AddToClassList("slot-rules-preset-desc");
		section.Add(descLabel);

		var customRow = new VisualElement();
		customRow.AddToClassList("slot-rules-preset-custom-row");
		section.Add(customRow);

		var customNameField = new TextField("预设名称");
		customNameField.AddToClassList("slot-rules-preset-custom-name");
		customRow.Add(customNameField);

		var buttonRow = new VisualElement();
		buttonRow.AddToClassList("slot-rules-preset-buttons");
		section.Add(buttonRow);

		Button saveCustomButton = null;
		Button deleteCustomButton = null;

		List<IAdLimitPreset> GetFilteredPresets(AdLimitPresetGroup group) {
			var context = AdLimitPresetEditorUtility.CreateContext(paramProperty);
			var list = new List<IAdLimitPreset>();
			foreach (var preset in AdLimitPresetRegistry.GetByGroupAndContext(group, context)) {
				list.Add(preset);
			}
			return list;
		}

		void UpdateCustomRowVisibility() {
			bool isCustom = selectedPresetGroup == AdLimitPresetGroup.Custom;
			customRow.style.display = isCustom ? DisplayStyle.Flex : DisplayStyle.None;
			if (saveCustomButton != null) {
				saveCustomButton.style.display = isCustom ? DisplayStyle.Flex : DisplayStyle.None;
			}
			if (deleteCustomButton != null) {
				deleteCustomButton.style.display = isCustom ? DisplayStyle.Flex : DisplayStyle.None;
			}
		}

		void RefreshPresetDropdownChoices(int groupIdx, DropdownField presetField, Label desc) {
			var presets = new List<IAdLimitPreset>();
			var names = new List<string>();
			var group = groupValues[groupIdx];
			selectedPresetGroup = group;
			UpdateCustomRowVisibility();

			var context = AdLimitPresetEditorUtility.CreateContext(paramProperty);
			foreach (var preset in AdLimitPresetRegistry.GetByGroupAndContext(group, context)) {
				presets.Add(preset);
				names.Add(preset.DisplayName);
			}

			if (presets.Count == 0) {
				if (selectedPresetGroup == AdLimitPresetGroup.Custom) {
					presetField.choices = names;
					selectedPresetId = null;
					desc.text = $"当前平台暂无自定义预设。保存后写入 {AdLimitCustomPresetStorage.JsonPath}，提交 Git 即可与同事共享。";
					return;
				}

				presetField.choices = new List<string> { AdLimitPresetRegistry.NoPlatformMatchLabel };
				presetField.index = 0;
				selectedPresetId = AdLimitPresetRegistry.NoPlatformMatchId;
				var fallback = AdLimitPresetRegistry.GetDefaultThreeDayFallback();
				desc.text = $"当前组别在平台 {context.Platform.ToString()} 下无匹配策略，已选「{AdLimitPresetRegistry.NoPlatformMatchLabel}」。\n应用预设时将使用默认策略：{fallback.DisplayName}（{fallback.Description}）";
				return;
			}

			presetField.choices = names;

			int presetIndex = 0;
			for (int i = 0; i < presets.Count; i++) {
				if (presets[i].Id == selectedPresetId) {
					presetIndex = i;
					break;
				}
			}
			presetField.index = presetIndex;
			selectedPresetId = presets[presetIndex].Id;
			var platformName = context.Platform.ToString();
			desc.text = $"{presets[presetIndex].Description}\n（仅显示与当前平台 {platformName} 匹配的预设）";
			if (selectedPresetGroup == AdLimitPresetGroup.Custom) {
				customNameField.SetValueWithoutNotify(presets[presetIndex].DisplayName);
			}
		}

		var applyButton = new Button(() => {
			var preset = AdLimitPresetRegistry.ResolvePresetForApply(selectedPresetId);
			bool usedFallback = AdLimitPresetRegistry.IsNoPlatformMatchSelection(selectedPresetId);
			AdLimitPresetEditorUtility.ApplyPresetToProperty(preset, adLimitParaProp, paramProperty);
			AdLimitPresetEditorUtility.BindAppliedPreset(paramProperty, selectedPresetId, selectedPresetGroup, adLimitParaProp);
			serializedObject.ApplyModifiedProperties();
			EditorUtility.SetDirty(adParamScriptObject);
			ShowCenteredNotification(usedFallback
				? $"无本平台策略，已应用默认：{preset.DisplayName}"
				: $"已应用：{preset.DisplayName}");
			RefreshSlotRulesListAfterPresetApply(parent, adLimitParaProp);
			RefreshCurrentPresetLabel();
		}) { text = "应用预设" };
		applyButton.AddToClassList("top-button");
		applyButton.AddToClassList("copy-button");
		buttonRow.Add(applyButton);

		var matchButton = new Button(() => {
			var context = AdLimitPresetEditorUtility.CreateContext(paramProperty);
			var preset = AdLimitPresetRegistry.FindAutoMatch(context, selectedPresetGroup);
			bool usedFallback = preset == null;
			if (usedFallback) {
				selectedPresetId = AdLimitPresetRegistry.NoPlatformMatchId;
				preset = AdLimitPresetRegistry.GetDefaultThreeDayFallback();
			}
			else {
				selectedPresetId = preset.Id;
			}
			RefreshPresetDropdownChoices(groupDropdown.index, presetDropdown, descLabel);
			AdLimitPresetEditorUtility.ApplyPresetToProperty(preset, adLimitParaProp, paramProperty);
			AdLimitPresetEditorUtility.BindAppliedPreset(paramProperty, selectedPresetId, selectedPresetGroup, adLimitParaProp);
			serializedObject.ApplyModifiedProperties();
			EditorUtility.SetDirty(adParamScriptObject);
			ShowCenteredNotification(usedFallback
				? $"无本平台策略，已应用默认：{preset.DisplayName}"
				: $"已匹配并应用：{preset.DisplayName}");
			RefreshSlotRulesListAfterPresetApply(parent, adLimitParaProp);
			RefreshCurrentPresetLabel();
		}) { text = "匹配当前平台" };
		matchButton.AddToClassList("top-button");
		matchButton.AddToClassList("add-button");
		buttonRow.Add(matchButton);

		saveCustomButton = new Button(() => {
			string displayName = customNameField.value?.Trim();
			if (string.IsNullOrEmpty(displayName)) {
				ShowCenteredNotification("请先填写预设名称");
				return;
			}

			var context = AdLimitPresetEditorUtility.CreateContext(paramProperty);
			var limitPara = AdLimitPresetEditorUtility.ReadLimitParaFromProperty(adLimitParaProp);
			string id = AdLimitCustomPresetStorage.BuildCustomPresetId(context.Platform, displayName);
			var record = new AdLimitCustomPresetRecord {
				id = id,
				displayName = displayName,
				description = $"自定义 · {context.Platform} · 保存于 {DateTime.Now:yyyy-MM-dd HH:mm}",
				platform = (int)context.Platform,
				packType = (int)context.PackType,
				limitPara = AdLimitParaCloneUtility.Clone(limitPara),
				author = Environment.UserName,
				createdAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
			};
			AdLimitCustomPresetStorage.SaveOrUpdate(record);
			selectedPresetGroup = AdLimitPresetGroup.Custom;
			selectedPresetId = id;
			int customGroupIdx = groupValues.IndexOf(AdLimitPresetGroup.Custom);
			if (customGroupIdx >= 0) {
				groupDropdown.index = customGroupIdx;
			}
			RefreshPresetDropdownChoices(groupDropdown.index, presetDropdown, descLabel);
			ShowCenteredNotification($"已保存自定义预设：{displayName}");
		}) { text = "保存为自定义预设" };
		saveCustomButton.AddToClassList("top-button");
		saveCustomButton.AddToClassList("add-button");
		buttonRow.Add(saveCustomButton);

		deleteCustomButton = new Button(() => {
			if (selectedPresetGroup != AdLimitPresetGroup.Custom || string.IsNullOrEmpty(selectedPresetId)) {
				ShowCenteredNotification("请先选择要删除的自定义预设");
				return;
			}
			if (!selectedPresetId.StartsWith("custom_", StringComparison.Ordinal)) {
				ShowCenteredNotification("只能删除自定义(Custom)组内的预设");
				return;
			}
			if (!EditorUtility.DisplayDialog("删除自定义预设", $"确定删除「{presetDropdown.value}」？", "删除", "取消")) {
				return;
			}
			if (!AdLimitCustomPresetStorage.DeleteById(selectedPresetId)) {
				ShowCenteredNotification("删除失败，预设可能已被移除");
				return;
			}
			selectedPresetId = null;
			RefreshPresetDropdownChoices(groupDropdown.index, presetDropdown, descLabel);
			ShowCenteredNotification("已删除自定义预设");
		}) { text = "删除自定义预设" };
		deleteCustomButton.AddToClassList("top-button");
		deleteCustomButton.AddToClassList("clear-button");
		buttonRow.Add(deleteCustomButton);

		RefreshPresetDropdownChoices(groupIndex, presetDropdown, descLabel);
		RefreshCurrentPresetLabel();

		var slotRulesContext = parent.userData as SlotRulesEditorContext;
		if (slotRulesContext != null) {
			slotRulesContext.RefreshPresetDropdown = () => RefreshPresetDropdownChoices(groupDropdown.index, presetDropdown, descLabel);
			slotRulesContext.RefreshAppliedPresetLabel = RefreshCurrentPresetLabel;
		}

		parent.TrackPropertyValue(adLimitParaProp, _ => RefreshCurrentPresetLabel());
		var playTimingProp = paramProperty.FindPropertyRelative("playTiming");
		if (playTimingProp != null) {
			parent.TrackPropertyValue(playTimingProp, _ => RefreshCurrentPresetLabel());
		}

		groupDropdown.RegisterValueChangedCallback(evt => {
			int idx = groupNames.IndexOf(evt.newValue);
			if (idx < 0) idx = 0;
			selectedPresetId = null;
			RefreshPresetDropdownChoices(idx, presetDropdown, descLabel);
		});

		presetDropdown.RegisterValueChangedCallback(evt => {
			if (evt.newValue == AdLimitPresetRegistry.NoPlatformMatchLabel) {
				selectedPresetId = AdLimitPresetRegistry.NoPlatformMatchId;
				var fallback = AdLimitPresetRegistry.GetDefaultThreeDayFallback();
				descLabel.text = $"应用时将使用默认策略：{fallback.DisplayName}（{fallback.Description}）";
				return;
			}
			var presets = GetFilteredPresets(selectedPresetGroup);
			int idx = presetDropdown.index;
			if (idx >= 0 && idx < presets.Count) {
				selectedPresetId = presets[idx].Id;
				descLabel.text = presets[idx].Description;
				if (selectedPresetGroup == AdLimitPresetGroup.Custom) {
					customNameField.SetValueWithoutNotify(presets[idx].DisplayName);
				}
			}
		});
	}

	private void BuildGlobalLimitSettings(
		VisualElement parent,
		SerializedProperty adLimitParaProp,
		SerializedProperty paramProperty,
		VisualElement wrapper) {
		var useLimitTimeProp = adLimitParaProp.FindPropertyRelative("useLimitTime");
		var limitTimeProp = adLimitParaProp.FindPropertyRelative("limitTime");

		var limitTimeHeaderRow = new VisualElement();
		limitTimeHeaderRow.AddToClassList("slot-rule-toggle-action-row");
		parent.Add(limitTimeHeaderRow);

		var useLimitTimeField = AddCompactRuleField(limitTimeHeaderRow, useLimitTimeProp, "开放日期前不展示");
		var limitTimeFields = CreateRuleSubFields(parent);
		var limitTimeField = AddCompactRuleField(limitTimeFields, limitTimeProp, "广告开放日期");
		var addWorkdaysButton = new Button(() => SetOpenDateAfterWorkingDays(limitTimeProp, limitTimeField, 3)) {
			text = "设为今天+3工作日",
		};
		addWorkdaysButton.AddToClassList("top-button");
		addWorkdaysButton.AddToClassList("copy-button");
		addWorkdaysButton.AddToClassList("slot-rule-quick-btn");
		limitTimeHeaderRow.Add(addWorkdaysButton);

		var useWorkingTimeProp = adLimitParaProp.FindPropertyRelative("useWorkingTime");
		var useWorkingTimeField = AddCompactRuleField(parent, useWorkingTimeProp, "工作时段不展示");
		var workingTimeFields = CreateRuleSubFields(parent);
		var workingTimeField = AddCompactRuleField(workingTimeFields, adLimitParaProp.FindPropertyRelative("limitStrategy"), "屏蔽时段（工作日）");

		var useLocationProp = adLimitParaProp.FindPropertyRelative("useLocation");
		var useLocationField = AddCompactRuleField(parent, useLocationProp, "指定地区不展示");
		var locationFields = CreateRuleSubFields(parent);
		var locationTypeField = AddCompactRuleField(locationFields, adLimitParaProp.FindPropertyRelative("limitLocationType"), "屏蔽地区范围");

		var useGgProp = adLimitParaProp.FindPropertyRelative("useGgType");
		var useGgField = AddCompactRuleField(parent, useGgProp, "按服务器GG值控制");
		var ggFieldsContainer = CreateRuleSubFields(parent);
		ggFieldsContainer.AddToClassList("gg-server-container");
		AddPropertyField(ggFieldsContainer, paramProperty.FindPropertyRelative("HKT_PKG"), "HKT包名");
		AddPropertyField(ggFieldsContainer, paramProperty.FindPropertyRelative("Changle"), "Changle参数");

		void BindGlobalToggleSection(SerializedProperty toggleProp, VisualElement container, PropertyField toggleField) {
			void UpdateVisibility() {
				container.style.display = toggleProp.boolValue ? DisplayStyle.Flex : DisplayStyle.None;
			}
			UpdateVisibility();
			toggleField?.RegisterValueChangeCallback(_ => {
				UpdateVisibility();
				RefreshAllSlotRuleSummaries(wrapper);
				RefreshSlotRulesListVisibility(adLimitParaProp, wrapper);
			});
		}

		void BindLimitTimeSection() {
			void UpdateVisibility() {
				bool visible = useLimitTimeProp.boolValue;
				limitTimeFields.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
				addWorkdaysButton.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
			}
			UpdateVisibility();
			useLimitTimeField?.RegisterValueChangeCallback(_ => {
				UpdateVisibility();
				RefreshAllSlotRuleSummaries(wrapper);
				RefreshSlotRulesListVisibility(adLimitParaProp, wrapper);
			});
		}

		BindLimitTimeSection();
		BindGlobalToggleSection(useWorkingTimeProp, workingTimeFields, useWorkingTimeField);
		BindGlobalToggleSection(useLocationProp, locationFields, useLocationField);
		BindGlobalToggleSection(useGgProp, ggFieldsContainer, useGgField);

		void BindGlobalSummary(PropertyField field) {
			field?.RegisterValueChangeCallback(_ => RefreshAllSlotRuleSummaries(wrapper));
		}
		BindGlobalSummary(limitTimeField);
		BindGlobalSummary(workingTimeField);
		BindGlobalSummary(locationTypeField);
	}

	private void SetOpenDateAfterWorkingDays(SerializedProperty limitTimeProp, PropertyField limitTimeField, int workingDays) {
		if (limitTimeProp == null) return;

		var targetDate = AdLimit.AddWorkingDaysFrom(DateTime.Now, workingDays);
		limitTimeProp.FindPropertyRelative("year").intValue = targetDate.Year;
		limitTimeProp.FindPropertyRelative("month").intValue = targetDate.Month;
		limitTimeProp.FindPropertyRelative("day").intValue = targetDate.Day;
		limitTimeProp.FindPropertyRelative("second").intValue = 0;

		serializedObject.ApplyModifiedProperties();
		EditorUtility.SetDirty(adParamScriptObject);
		limitTimeField?.Unbind();
		limitTimeField?.BindProperty(serializedObject);
		limitTimeField?.MarkDirtyRepaint();
	}

	private static void RefreshAllSlotRuleSummaries(VisualElement wrapper) {
		if (wrapper?.userData is SlotRulesEditorContext context) {
			for (int i = 0; i < context.SummaryUpdaters.Count; i++) {
				context.SummaryUpdaters[i]?.Invoke();
			}
		}
	}

	private void RefreshSlotRulesListVisibility(SerializedProperty adLimitParaProp, VisualElement wrapper) {
		var listContainer = wrapper?.Q<VisualElement>("slot-rules-list");
		if (listContainer == null || adLimitParaProp == null) return;
		bool globalLimitTime = adLimitParaProp.FindPropertyRelative("useLimitTime").boolValue;
		bool globalWorkingTime = adLimitParaProp.FindPropertyRelative("useWorkingTime").boolValue;
		bool globalLocation = adLimitParaProp.FindPropertyRelative("useLocation").boolValue;
		bool globalGg = adLimitParaProp.FindPropertyRelative("useGgType").boolValue;

		listContainer.Query(className: "slot-rule-apply-limit-time").ForEach(el => {
			el.style.display = globalLimitTime ? DisplayStyle.Flex : DisplayStyle.None;
		});
		listContainer.Query(className: "slot-rule-apply-working-time").ForEach(el => {
			el.style.display = globalWorkingTime ? DisplayStyle.Flex : DisplayStyle.None;
		});
		listContainer.Query(className: "slot-rule-apply-location").ForEach(el => {
			el.style.display = globalLocation ? DisplayStyle.Flex : DisplayStyle.None;
		});
		listContainer.Query(className: "slot-rule-apply-gg-group").ForEach(el => {
			el.style.display = globalGg ? DisplayStyle.Flex : DisplayStyle.None;
		});
	}

	private void RefreshSlotRulesListAfterPresetApply(VisualElement wrapper, SerializedProperty adLimitParaProp) {
		if (wrapper == null || adLimitParaProp == null) return;
		serializedObject.Update();
		var listContainer = wrapper.Q<VisualElement>("slot-rules-list");
		if (listContainer != null) {
			RefreshSlotRulesList(listContainer, adLimitParaProp, wrapper);
		}
		if (wrapper.userData is SlotRulesEditorContext context) {
			foreach (var updater in context.SummaryUpdaters) {
				updater?.Invoke();
			}
			context.RefreshAppliedPresetLabel?.Invoke();
		}
	}

	private void RefreshSlotRulesList(VisualElement listContainer, SerializedProperty adLimitParaProp, VisualElement wrapper) {
		if (listContainer == null || adLimitParaProp == null) return;
		var slotRulesProp = adLimitParaProp.FindPropertyRelative("slotRules");
		listContainer.Clear();

		if (wrapper?.userData is SlotRulesEditorContext context) {
			context.SummaryUpdaters.Clear();
		}

		if (slotRulesProp.arraySize == 0) {
			var empty = new Label("暂无条目，点击「添加广告位」或「填充默认」。");
			empty.AddToClassList("slot-rules-empty-hint");
			listContainer.Add(empty);
			return;
		}

		for (int i = 0; i < slotRulesProp.arraySize; i++) {
			listContainer.Add(CreateSlotRuleItem(adLimitParaProp, slotRulesProp, i, listContainer, wrapper));
		}

		RefreshSlotRulesListVisibility(adLimitParaProp, wrapper);
	}

	private VisualElement CreateSlotRuleItem(
		SerializedProperty adLimitParaProp,
		SerializedProperty slotRulesProp,
		int index,
		VisualElement listContainer,
		VisualElement wrapper) {
		var ruleProp = slotRulesProp.GetArrayElementAtIndex(index);
		var slotProp = ruleProp.FindPropertyRelative("slotType");
		var slotType = (AdSlotType)slotProp.enumValueIndex;
		bool isCollapsed = slotRuleCollapsedStates.TryGetValue(slotType, out bool collapsed) && collapsed;

		var card = new VisualElement();
		card.AddToClassList("slot-rule-card");

		var titleRow = new VisualElement();
		titleRow.AddToClassList("slot-rule-title-row");

		var collapseButton = new Button { text = isCollapsed ? "▶" : "▼" };
		collapseButton.AddToClassList("slot-rule-collapse-btn");
		titleRow.Add(collapseButton);

		var titleLabel = new Label(GetSlotRuleTitle(slotProp));
		titleLabel.AddToClassList("slot-rule-title");
		titleRow.Add(titleLabel);

		var summaryLabel = new Label(GetSlotRuleStrategySummary(ruleProp, adLimitParaProp));
		summaryLabel.AddToClassList("slot-rule-summary");
		titleRow.Add(summaryLabel);

		var removeButton = new Button(() => {
			serializedObject.ApplyModifiedProperties();
			serializedObject.Update();
			int removeIndex = -1;
			for (int i = 0; i < slotRulesProp.arraySize; i++) {
				var current = slotRulesProp.GetArrayElementAtIndex(i).FindPropertyRelative("slotType");
				if (current != null && current.enumValueIndex == slotProp.enumValueIndex) {
					removeIndex = i;
					break;
				}
			}
			if (removeIndex < 0) return;
			SerializedPropertyArrayEditorUtility.TryDeleteArrayElementAt(serializedObject, slotRulesProp, removeIndex);
			EditorUtility.SetDirty(adParamScriptObject);
			RefreshSlotRulesList(listContainer, adLimitParaProp, wrapper);
		}) { text = "移除" };
		removeButton.AddToClassList("top-button");
		removeButton.AddToClassList("delete-button");
		titleRow.Add(removeButton);
		card.Add(titleRow);

		var body = new VisualElement();
		body.AddToClassList("slot-rule-body");
		body.style.display = isCollapsed ? DisplayStyle.None : DisplayStyle.Flex;
		card.Add(body);

		void SetCollapsed(bool collapsedState) {
			isCollapsed = collapsedState;
			slotRuleCollapsedStates[slotType] = collapsedState;
			body.style.display = collapsedState ? DisplayStyle.None : DisplayStyle.Flex;
			collapseButton.text = collapsedState ? "▶" : "▼";
		}

		collapseButton.clicked += () => SetCollapsed(!isCollapsed);

		void UpdateSummary() {
			summaryLabel.text = GetSlotRuleStrategySummary(ruleProp, adLimitParaProp);
		}

		if (wrapper?.userData is SlotRulesEditorContext context) {
			context.SummaryUpdaters.Add(UpdateSummary);
		}

		void BindSummaryUpdate(PropertyField field) {
			field?.RegisterValueChangeCallback(_ => UpdateSummary());
		}

		var slotField = new PropertyField(slotProp, "广告位类型");
		slotField.AddToClassList("param-field");
		slotField.AddToClassList("slot-rule-compact-field");
		slotField.style.marginTop = 0;
		slotField.style.marginBottom = 0;
		slotField.RegisterValueChangeCallback(_ => {
			var newSlot = (AdSlotType)slotProp.enumValueIndex;
			if (slotRuleCollapsedStates.TryGetValue(slotType, out bool wasCollapsed)) {
				slotRuleCollapsedStates.Remove(slotType);
				slotRuleCollapsedStates[newSlot] = wasCollapsed;
			}
			slotType = newSlot;
			titleLabel.text = GetSlotRuleTitle(slotProp);
			UpdateSummary();
		});
		body.Add(slotField);

		AdSlotDefaultCdEditorSection.Build(body, ruleProp, slotType, UpdateSummary);

		var useBlackWhiteProp = ruleProp.FindPropertyRelative("useBlackWhite");
		var useBlackWhiteField = AddCompactRuleField(body, useBlackWhiteProp, "检查黑白包");
		var blackWhiteFields = CreateRuleSubFields(body);
		var blackWhiteOpenField = AddCompactRuleField(blackWhiteFields, ruleProp.FindPropertyRelative("blackWhiteOpen"), "当前为白包（关=不展示）");

		var shieldGroup = new VisualElement();
		shieldGroup.AddToClassList("slot-rule-shield-group");
		body.Add(shieldGroup);

		var useLimitTimeField = AddCompactRuleField(shieldGroup, ruleProp.FindPropertyRelative("useLimitTime"), "套用：开放日期");
		useLimitTimeField?.AddToClassList("slot-rule-apply-limit-time");

		var useWorkingTimeField = AddCompactRuleField(shieldGroup, ruleProp.FindPropertyRelative("useWorkingTime"), "套用：工作时段");
		useWorkingTimeField?.AddToClassList("slot-rule-apply-working-time");

		var useLocationField = AddCompactRuleField(shieldGroup, ruleProp.FindPropertyRelative("useLocation"), "套用：地区屏蔽");
		useLocationField?.AddToClassList("slot-rule-apply-location");

		var useGgProp = ruleProp.FindPropertyRelative("useGgType");
		var ggGroup = new VisualElement();
		ggGroup.AddToClassList("slot-rule-apply-gg-group");
		ggGroup.style.display = adLimitParaProp.FindPropertyRelative("useGgType").boolValue
			? DisplayStyle.Flex
			: DisplayStyle.None;
		body.Add(ggGroup);

		var useGgField = AddCompactRuleField(ggGroup, useGgProp, "套用：GG值校验");
		var ggFieldsContainer = CreateRuleSubFields(ggGroup);
		var ggIndexField = AddCompactRuleField(ggFieldsContainer, ruleProp.FindPropertyRelative("indexOfGG"), "GG参数序号");

		bool isLoopSlot = slotType == AdSlotType.LoopNative || slotType == AdSlotType.LoopBanner;

		VisualElement loopIntervalSection = null;
		VisualElement loopIntervalFields = null;

		var tierHint = new Label(isLoopSlot
			? "通过下方 GG1/2/3 的「允许展示」控制各档位是否展示；内置 CD 默认启用，填 0 或 -1 表示无冷却。"
			: "通过下方 GG1/2/3 的「允许展示」控制各档位是否展示；内置 CD 默认启用，填 0 或 -1 表示无冷却。");
		tierHint.AddToClassList("slot-rules-hint");
		ggFieldsContainer.Add(tierHint);

		void EnsureGgTierSettingsForValidation() {
			if (!useGgProp.boolValue) return;
			var useGgTierProp = ruleProp.FindPropertyRelative("useGgTierSettings");
			var tierSettingsProp = ruleProp.FindPropertyRelative("ggTierSettings");
			useGgTierProp.boolValue = true;
			if (tierSettingsProp.arraySize == 0) {
				var ggValueProp = ruleProp.FindPropertyRelative("ggValue");
				int defaultMin = slotType == AdSlotType.StartTreasure || slotType == AdSlotType.ResultTreasure ? 3 : 2;
				int minShowLevel = ggValueProp != null && ggValueProp.intValue > 0 ? ggValueProp.intValue : defaultMin;
				AdSlotGgTierSettingsEditorSection.ApplyMinLevelShowTierSettings(
					tierSettingsProp, minShowLevel, isLoopSlot);
				serializedObject.ApplyModifiedProperties();
			}
		}

		void UpdateLoopIntervalVisibility() {
			if (loopIntervalSection == null) return;
			bool ruleGg = useGgProp.boolValue;
			bool globalGg = adLimitParaProp.FindPropertyRelative("useGgType").boolValue;
			bool useTierLoop = ruleGg && globalGg && ruleProp.FindPropertyRelative("useGgTierSettings").boolValue;
			var useLoopIntervalProp = ruleProp.FindPropertyRelative("useLoopInterval");
			loopIntervalSection.style.display = useTierLoop ? DisplayStyle.None : DisplayStyle.Flex;
			if (loopIntervalFields != null) {
				loopIntervalFields.style.display = useLoopIntervalProp.boolValue ? DisplayStyle.Flex : DisplayStyle.None;
			}
		}

		AdSlotGgTierSettingsEditorSection.Build(ggFieldsContainer, ruleProp, serializedObject, () => {
			serializedObject.ApplyModifiedProperties();
			EditorUtility.SetDirty(adParamScriptObject);
			UpdateLoopIntervalVisibility();
		}, () => {
			UpdateSummary();
			UpdateLoopIntervalVisibility();
		}, isLoopSlot, ggValidationMode: true);

		void UpdateShieldGroupVisibility() {
			bool visible = useBlackWhiteProp.boolValue;
			shieldGroup.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
			blackWhiteFields.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
		}

		BindToggleSection(useBlackWhiteProp, blackWhiteFields, useBlackWhiteField);
		BindToggleSection(useGgProp, ggFieldsContainer, useGgField, () => {
			EnsureGgTierSettingsForValidation();
			UpdateLoopIntervalVisibility();
		});
		UpdateShieldGroupVisibility();
		EnsureGgTierSettingsForValidation();

		if (isLoopSlot) {
			loopIntervalSection = new VisualElement();
			loopIntervalSection.AddToClassList("slot-rule-loop-section");
			body.Add(loopIntervalSection);

			var loopHint = new Label("循环间隔控制 LoopNative / LoopBanner 的 Invoke 频率；按档位配置时以档位为准。");
			loopHint.AddToClassList("slot-rules-hint");
			loopIntervalSection.Add(loopHint);

			var useLoopIntervalProp = ruleProp.FindPropertyRelative("useLoopInterval");
			var loopIntervalToggleField = AddCompactRuleField(loopIntervalSection, useLoopIntervalProp, "启用循环间隔");
			loopIntervalFields = CreateRuleSubFields(loopIntervalSection);
			AddCompactRuleField(loopIntervalFields, ruleProp.FindPropertyRelative("loopIntervalSeconds"), "循环间隔(秒)");

			loopIntervalToggleField?.RegisterValueChangeCallback(_ => {
				UpdateLoopIntervalVisibility();
				UpdateSummary();
			});
			UpdateLoopIntervalVisibility();
		}

		useBlackWhiteField?.RegisterValueChangeCallback(_ => {
			UpdateShieldGroupVisibility();
			UpdateSummary();
		});
		useGgField?.RegisterValueChangeCallback(_ => {
			UpdateSummary();
			UpdateLoopIntervalVisibility();
		});

		BindSummaryUpdate(blackWhiteOpenField);
		BindSummaryUpdate(useLimitTimeField);
		BindSummaryUpdate(useWorkingTimeField);
		BindSummaryUpdate(useLocationField);
		BindSummaryUpdate(useGgField);
		BindSummaryUpdate(ggIndexField);

		return card;

		void BindToggleSection(SerializedProperty toggleProp, VisualElement container, PropertyField toggleField, Action onToggle = null) {
			void UpdateVisibility() {
				container.style.display = toggleProp.boolValue ? DisplayStyle.Flex : DisplayStyle.None;
				onToggle?.Invoke();
			}
			UpdateVisibility();
			toggleField?.RegisterValueChangeCallback(_ => UpdateVisibility());
		}
	}

	private static string GetSlotRuleStrategySummary(SerializedProperty ruleProp, SerializedProperty adLimitParaProp) {
		if (ruleProp == null) return "不检查";

		var slotProp = ruleProp.FindPropertyRelative("slotType");
		bool IsLoopSlot() {
			if (slotProp == null) return false;
			var slot = (AdSlotType)slotProp.enumValueIndex;
			return slot == AdSlotType.LoopNative || slot == AdSlotType.LoopBanner;
		}

		var parts = new List<string>();
		var slot = slotProp != null ? (AdSlotType)slotProp.enumValueIndex : AdSlotType.OtherNative;
		string defaultCdSummary = AdSlotDefaultCdEditorSection.GetSummary(ruleProp, slot, adLimitParaProp);
		if (!string.IsNullOrEmpty(defaultCdSummary)) {
			parts.Add(defaultCdSummary);
		}

		if (ruleProp.FindPropertyRelative("useBlackWhite").boolValue) {
			parts.Add(ruleProp.FindPropertyRelative("blackWhiteOpen").boolValue ? "白包" : "非白包");
			if (adLimitParaProp != null &&
				adLimitParaProp.FindPropertyRelative("useLimitTime").boolValue &&
				ruleProp.FindPropertyRelative("useLimitTime").boolValue) {
				parts.Add("开放日期");
			}
			if (adLimitParaProp != null &&
				adLimitParaProp.FindPropertyRelative("useWorkingTime").boolValue &&
				ruleProp.FindPropertyRelative("useWorkingTime").boolValue) {
				parts.Add("工作时段");
			}
			if (adLimitParaProp != null &&
				adLimitParaProp.FindPropertyRelative("useLocation").boolValue &&
				ruleProp.FindPropertyRelative("useLocation").boolValue) {
				parts.Add("地区");
			}
		}

		if (adLimitParaProp != null &&
			adLimitParaProp.FindPropertyRelative("useGgType").boolValue &&
			ruleProp.FindPropertyRelative("useGgType").boolValue) {
			int ggIndex = ruleProp.FindPropertyRelative("indexOfGG").intValue;
			bool isLoopSlot = IsLoopSlot();
			string tierSummary = AdSlotGgTierSettingsEditorSection.GetSummary(ruleProp, isLoopSlot, adLimitParaProp);
			if (!string.IsNullOrEmpty(tierSummary)) {
				parts.Add($"GG[{ggIndex}]·{tierSummary}");
			}
			else {
				parts.Add($"GG[{ggIndex}]");
			}
		}
		else {
			bool isLoopSlot = IsLoopSlot();
			if (isLoopSlot) {
				string loopSummary = AdSlotGgTierSettingsEditorSection.GetSummary(ruleProp, true, adLimitParaProp);
				if (!string.IsNullOrEmpty(loopSummary)) {
					parts.Add(loopSummary);
				}
			}
		}

		return parts.Count > 0 ? string.Join(" · ", parts) : "不检查";
	}

	private static string GetSlotRuleTitle(SerializedProperty slotProp) {
		if (slotProp == null) return "未知广告位";
		return AdSlotTypeUtility.GetDisplayName((AdSlotType)slotProp.enumValueIndex);
	}

	private void ShowAddSlotRuleMenu(SerializedProperty adLimitParaProp, VisualElement wrapper) {
		var slotRulesProp = adLimitParaProp.FindPropertyRelative("slotRules");
		var menu = new GenericMenu();
		var used = new HashSet<AdSlotType>();
		for (int i = 0; i < slotRulesProp.arraySize; i++) {
			var slot = (AdSlotType)slotRulesProp.GetArrayElementAtIndex(i).FindPropertyRelative("slotType").enumValueIndex;
			used.Add(slot);
		}

		bool hasItem = false;
		foreach (var slot in AdSlotTypeUtility.AllTypes()) {
			if (used.Contains(slot)) continue;
			hasItem = true;
			var captured = slot;
			menu.AddItem(new GUIContent(AdSlotTypeUtility.GetDisplayName(captured)), false, () => {
				AddSlotRule(slotRulesProp, captured);
				var listContainer = wrapper.Q<VisualElement>("slot-rules-list");
				RefreshSlotRulesList(listContainer, adLimitParaProp, wrapper);
				serializedObject.ApplyModifiedProperties();
				EditorUtility.SetDirty(adParamScriptObject);
			});
		}

		if (!hasItem) {
			ShowCenteredNotification("所有广告位类型都已添加");
			return;
		}
		menu.ShowAsContext();
	}

	private static void AddSlotRule(SerializedProperty slotRulesProp, AdSlotType slot) {
		int index = slotRulesProp.arraySize;
		slotRulesProp.InsertArrayElementAtIndex(index);
		ApplyRuleDefaults(slotRulesProp.GetArrayElementAtIndex(index), AdSlotLimitRuleDefaults.CreateDefaultRule(slot));
	}

	private static void InitDefaultAdLimitPara(SerializedProperty adLimitParaProp) {
		if (adLimitParaProp == null) return;
		ApplyDefaultGlobalSettingsToProperty(adLimitParaProp);
		InitDefaultSlotRules(adLimitParaProp.FindPropertyRelative("slotRules"));
	}

	private static void ApplyDefaultGlobalSettingsToProperty(SerializedProperty adLimitParaProp) {
		if (adLimitParaProp == null) return;
		var defaults = new AdLimitPara();
		AdSlotLimitRuleDefaults.ApplyDefaultGlobalSettings(defaults);
		adLimitParaProp.FindPropertyRelative("useLimitTime").boolValue = defaults.useLimitTime;
		CopySerializableDateTime(adLimitParaProp.FindPropertyRelative("limitTime"), defaults.limitTime);
		adLimitParaProp.FindPropertyRelative("useWorkingTime").boolValue = defaults.useWorkingTime;
		CopyLimitStrategy(adLimitParaProp.FindPropertyRelative("limitStrategy"), defaults.limitStrategy);
		adLimitParaProp.FindPropertyRelative("useLocation").boolValue = defaults.useLocation;
		adLimitParaProp.FindPropertyRelative("limitLocationType").enumValueIndex = (int)defaults.limitLocationType;
		adLimitParaProp.FindPropertyRelative("useGgType").boolValue = defaults.useGgType;
	}

	private static void InitDefaultSlotRules(SerializedProperty slotRulesProp) {
		slotRulesProp.ClearArray();
		var defaults = AdSlotLimitRuleDefaults.CreateLegacyNormalRules();
		for (int i = 0; i < defaults.Count; i++) {
			slotRulesProp.InsertArrayElementAtIndex(i);
			ApplyRuleDefaults(slotRulesProp.GetArrayElementAtIndex(i), defaults[i]);
		}
	}

	private static VisualElement CreateRuleSubFields(VisualElement parent) {
		var container = new VisualElement();
		container.AddToClassList("slot-rule-sub-fields");
		parent.Add(container);
		return container;
	}

	private PropertyField AddCompactRuleField(VisualElement parent, SerializedProperty property, string label) {
		var field = AddPropertyField(parent, property, label);
		if (field == null) return null;
		field.AddToClassList("slot-rule-compact-field");
		field.style.marginTop = 0;
		field.style.marginBottom = 0;
		field.style.paddingTop = 0;
		field.style.paddingBottom = 0;
		return field;
	}

	private static void ApplyRuleDefaults(SerializedProperty ruleProp, AdSlotLimitRule rule) {
		if (ruleProp == null || rule == null) return;
		ruleProp.FindPropertyRelative("slotType").enumValueIndex = (int)rule.slotType;
		ruleProp.FindPropertyRelative("useBlackWhite").boolValue = rule.useBlackWhite;
		ruleProp.FindPropertyRelative("blackWhiteOpen").boolValue = rule.blackWhiteOpen;
		ruleProp.FindPropertyRelative("useLimitTime").boolValue = rule.useLimitTime;
		ruleProp.FindPropertyRelative("useWorkingTime").boolValue = rule.useWorkingTime;
		ruleProp.FindPropertyRelative("useLocation").boolValue = rule.useLocation;
		ruleProp.FindPropertyRelative("useGgType").boolValue = rule.useGgType;
		ruleProp.FindPropertyRelative("indexOfGG").intValue = rule.indexOfGG;
		ruleProp.FindPropertyRelative("useGgTierSettings").boolValue = rule.useGgTierSettings;
		CopyGgTierSettingsToProperty(ruleProp.FindPropertyRelative("ggTierSettings"), rule.ggTierSettings);
		ruleProp.FindPropertyRelative("slotCdSeconds").floatValue = rule.slotCdSeconds;
		ruleProp.FindPropertyRelative("useLoopInterval").boolValue = rule.useLoopInterval;
		ruleProp.FindPropertyRelative("loopIntervalSeconds").floatValue = rule.loopIntervalSeconds;
	}

	static void CopyGgTierSettingsToProperty(SerializedProperty listProp, List<AdSlotGgTierSetting> settings) {
		if (listProp == null) return;
		listProp.ClearArray();
		if (settings == null) return;
		for (int i = 0; i < settings.Count; i++) {
			listProp.InsertArrayElementAtIndex(i);
			var item = listProp.GetArrayElementAtIndex(i);
			item.FindPropertyRelative("ggLevel").intValue = settings[i].ggLevel;
			item.FindPropertyRelative("allowShow").boolValue = settings[i].allowShow;
			item.FindPropertyRelative("slotCdSeconds").floatValue = settings[i].slotCdSeconds;
			item.FindPropertyRelative("useLoopInterval").boolValue = settings[i].useLoopInterval;
			item.FindPropertyRelative("loopIntervalSeconds").floatValue = settings[i].loopIntervalSeconds;
		}
	}

	private static void CopySerializableDateTime(SerializedProperty prop, SerializableDateTime value) {
		if (prop == null || value == null) return;
		prop.FindPropertyRelative("year").intValue = value.year;
		prop.FindPropertyRelative("month").intValue = value.month;
		prop.FindPropertyRelative("day").intValue = value.day;
		prop.FindPropertyRelative("hour").intValue = value.hour;
		prop.FindPropertyRelative("minute").intValue = value.minute;
		prop.FindPropertyRelative("second").intValue = value.second;
	}

	private static void CopyLimitStrategy(SerializedProperty prop, LimitStrategy value) {
		if (prop == null || value == null) return;
		var start = prop.FindPropertyRelative("start");
		var end = prop.FindPropertyRelative("end");
		if (value.start != null) {
			start.FindPropertyRelative("hour").intValue = value.start.hour;
			start.FindPropertyRelative("minute").intValue = value.start.minute;
		}
		if (value.end != null) {
			end.FindPropertyRelative("hour").intValue = value.end.hour;
			end.FindPropertyRelative("minute").intValue = value.end.minute;
		}
	}

	private void UpdateParamTitle(Label title) {
		if (title == null || adParamScriptObject == null || adParamScriptObject.adParams == null) return;

		if (selectedIndex >= 0 && selectedIndex < adParamScriptObject.adParams.Length) {
			title.text = adParamScriptObject.adParams[selectedIndex].projectName;
			title.RemoveFromClassList("no-param-selected");
		}
		else {
			title.text = "未选择参数";
			title.AddToClassList("no-param-selected");
		}
	}

	private void UpdateSetCurrentButtonStatus(Button button) {
		if (button == null) return;
		if (currentParamIndex < 0 || currentParamIndex >= adParamScriptObject.adParams.Length) {
			button.SetEnabled(false);
			button.RemoveFromClassList("active");
			return;
		}

		var currentParamIndexProperty = serializedObject.FindProperty("currentParamIndex");
		bool isCurrentParam = currentParamIndex == currentParamIndexProperty.intValue;

		button.SetEnabled(!isCurrentParam);
		if (isCurrentParam) {
			button.AddToClassList("active");
		}
		else {
			button.RemoveFromClassList("active");
		}
	}
}
