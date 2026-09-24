#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using LBT.AdFrame;
using LBT.AdFrame.Editor;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

public partial class AdParamWndEditorUiBuilder {
	public enum MainViewMode {
		Params = 0,
		Help = 1,
		Update = 2,
		Calendar = 3,
		PlatformSdk = 4,
	}

	[SerializeField] MainViewMode mainViewMode = MainViewMode.Params;
	[SerializeField] string selectedHelpSectionId = "overview";

	VisualElement paramViewRoot;
	VisualElement helpViewRoot;
	VisualElement updateViewRoot;
	VisualElement platformSdkViewRoot;
	VisualElement calendarViewRoot;
	VisualElement viewHost;
	VisualElement paramToolbarLeft;
	VisualElement paramToolbarMiddle;
	Button paramsTabButton;
	Button helpTabButton;
	Button updateTabButton;
	Button platformSdkTabButton;
	Button calendarTabButton;

	AdFrameUpdatePanelController updateController;
	PlatformSdkPluginPanelController platformSdkController;

	[MenuItem("广告/平台 SDK 插件")]
	public static void ShowPlatformSdkWindow() {
		ShowWindow(MainViewMode.PlatformSdk);
	}

	[MenuItem("广告/框架更新")]
	public static void ShowUpdateWindow() {
		ShowWindow(MainViewMode.Update);
	}

	public static void ShowWindow(MainViewMode mode) {
		var window = GetWindow<AdParamWndEditorUiBuilder>("广告参数");
		window.minSize = new Vector2(800, 500);
		window.mainViewMode = mode;
		window.Show();
		if (mode == MainViewMode.Update)
			window.updateController?.Reload();
		if (mode == MainViewMode.PlatformSdk)
			window.platformSdkController?.Reload();
		window.SwitchMainView(mode);
	}

	void SetupTabNavigation() {
		var mainContainer = root.Q<VisualElement>("main-container");
		if (mainContainer == null || viewHost != null)
			return;

		var topToolbar = mainContainer.Q<VisualElement>(className: "top-toolbar");
		var contentSplit = mainContainer.Q<TwoPaneSplitView>("content-split");
		if (topToolbar == null || contentSplit == null)
			return;

		paramToolbarLeft = topToolbar.Q<VisualElement>(className: "tool-group--left");
		paramToolbarMiddle = topToolbar.Q<VisualElement>(className: "tool-group--center");

		mainContainer.Remove(topToolbar);
		mainContainer.Remove(contentSplit);

		var subNavBar = new VisualElement();
		subNavBar.name = "sub-nav-bar";
		subNavBar.AddToClassList("sub-nav-bar");

		paramsTabButton = new Button(() => SwitchMainView(MainViewMode.Params)) { text = "参数填写" };
		paramsTabButton.name = "params-tab";
		paramsTabButton.AddToClassList("sub-nav-tab");

		helpTabButton = new Button(() => SwitchMainView(MainViewMode.Help)) { text = "注意事项" };
		helpTabButton.name = "help-tab";
		helpTabButton.AddToClassList("sub-nav-tab");

		updateTabButton = new Button(() => SwitchMainView(MainViewMode.Update)) { text = "框架更新" };
		updateTabButton.name = "update-tab";
		updateTabButton.AddToClassList("sub-nav-tab");

		platformSdkTabButton = new Button(() => SwitchMainView(MainViewMode.PlatformSdk)) { text = "平台 SDK" };
		platformSdkTabButton.name = "platform-sdk-tab";
		platformSdkTabButton.AddToClassList("sub-nav-tab");

		calendarTabButton = new Button(() => SwitchMainView(MainViewMode.Calendar)) { text = "屏蔽日历" };
		calendarTabButton.name = "calendar-tab";
		calendarTabButton.AddToClassList("sub-nav-tab");

		subNavBar.Add(paramsTabButton);
		subNavBar.Add(helpTabButton);
		subNavBar.Add(updateTabButton);
		subNavBar.Add(platformSdkTabButton);
		subNavBar.Add(calendarTabButton);

		viewHost = new VisualElement { name = "view-host" };
		viewHost.AddToClassList("view-host");
		viewHost.style.flexGrow = 1;
		viewHost.style.flexShrink = 1;
		viewHost.style.minHeight = 0;

		paramViewRoot = new VisualElement { name = "param-view-root" };
		paramViewRoot.AddToClassList("tab-view-root");
		paramViewRoot.style.flexGrow = 1;
		paramViewRoot.style.flexShrink = 1;
		paramViewRoot.style.minHeight = 0;
		paramViewRoot.style.flexDirection = FlexDirection.Column;
		paramViewRoot.Add(topToolbar);
		paramViewRoot.Add(contentSplit);
		viewHost.Add(paramViewRoot);

		helpViewRoot = AdParamWndHelpDocs.CreateHelpView(selectedHelpSectionId, SelectHelpSection);
		helpViewRoot.name = "help-view-root";
		helpViewRoot.AddToClassList("tab-view-root");
		helpViewRoot.style.flexGrow = 1;
		helpViewRoot.style.flexShrink = 1;
		helpViewRoot.style.minHeight = 0;
		helpViewRoot.style.display = DisplayStyle.None;
		viewHost.Add(helpViewRoot);

		updateController = new AdFrameUpdatePanelController();
		updateController.Reload();
		updateViewRoot = AdParamWndUpdatePanel.CreateUpdateView(updateController);
		viewHost.Add(updateViewRoot);

		platformSdkController = new PlatformSdkPluginPanelController();
		platformSdkController.Reload();
		platformSdkViewRoot = AdParamWndPlatformSdkPanel.CreatePlatformSdkView(platformSdkController);
		viewHost.Add(platformSdkViewRoot);

		calendarViewRoot = CreateCalendarTabView();
		viewHost.Add(calendarViewRoot);

		mainContainer.style.flexDirection = FlexDirection.Column;
		mainContainer.style.flexGrow = 1;
		mainContainer.Insert(0, subNavBar);
		mainContainer.Add(viewHost);

		SwitchMainView(mainViewMode);
	}

	VisualElement CreateCalendarTabView() {
		var root = new VisualElement { name = "calendar-view-root" };
		root.AddToClassList("tab-view-root");
		root.style.flexGrow = 1;
		root.style.flexShrink = 1;
		root.style.minHeight = 0;
		root.style.display = DisplayStyle.None;
		root.style.paddingLeft = 16;
		root.style.paddingRight = 16;
		root.style.paddingTop = 12;

		var title = new Label("屏蔽日历");
		title.style.unityFontStyleAndWeight = FontStyle.Bold;
		title.style.fontSize = 14;
		root.Add(title);

		root.Add(new Label("编辑特殊日期屏蔽规则（黑包/白包/常规）。") {
			style = { whiteSpace = WhiteSpace.Normal, marginBottom = 12 },
		});

		var openBtn = new Button(() => CalendarEditor.ShowWindow()) { text = "打开屏蔽日历编辑器" };
		openBtn.AddToClassList("top-button");
		openBtn.AddToClassList("set-current-button");
		openBtn.style.height = 32;
		openBtn.style.marginBottom = 8;
		root.Add(openBtn);

		root.Add(new Label("也可通过菜单「广告 / 屏蔽日历」打开独立窗口。") {
			style = { color = new Color(0.7f, 0.7f, 0.7f) },
		});
		return root;
	}

	void SelectHelpSection(string sectionId) {
		selectedHelpSectionId = sectionId;
		if (helpViewRoot == null)
			return;
		var parent = helpViewRoot.parent;
		var index = parent?.IndexOf(helpViewRoot) ?? -1;
		if (index < 0)
			return;
		helpViewRoot.RemoveFromHierarchy();
		helpViewRoot = AdParamWndHelpDocs.CreateHelpView(selectedHelpSectionId, SelectHelpSection);
		helpViewRoot.name = "help-view-root";
		helpViewRoot.AddToClassList("tab-view-root");
		helpViewRoot.style.flexGrow = 1;
		helpViewRoot.style.flexShrink = 1;
		helpViewRoot.style.minHeight = 0;
		helpViewRoot.style.display = mainViewMode == MainViewMode.Help ? DisplayStyle.Flex : DisplayStyle.None;
		parent.Insert(index, helpViewRoot);
	}

	void SwitchMainView(MainViewMode mode) {
		mainViewMode = mode;

		if (paramViewRoot != null)
			paramViewRoot.style.display = mode == MainViewMode.Params ? DisplayStyle.Flex : DisplayStyle.None;
		if (helpViewRoot != null)
			helpViewRoot.style.display = mode == MainViewMode.Help ? DisplayStyle.Flex : DisplayStyle.None;
		if (updateViewRoot != null)
			updateViewRoot.style.display = mode == MainViewMode.Update ? DisplayStyle.Flex : DisplayStyle.None;
		if (platformSdkViewRoot != null)
			platformSdkViewRoot.style.display = mode == MainViewMode.PlatformSdk ? DisplayStyle.Flex : DisplayStyle.None;
		if (calendarViewRoot != null)
			calendarViewRoot.style.display = mode == MainViewMode.Calendar ? DisplayStyle.Flex : DisplayStyle.None;

		var showParamToolbar = mode == MainViewMode.Params;
		if (paramToolbarLeft != null)
			paramToolbarLeft.style.display = showParamToolbar ? DisplayStyle.Flex : DisplayStyle.None;
		if (paramToolbarMiddle != null)
			paramToolbarMiddle.style.display = showParamToolbar ? DisplayStyle.Flex : DisplayStyle.None;

		if (mode == MainViewMode.Update)
			updateController?.Reload();
		if (mode == MainViewMode.PlatformSdk)
			platformSdkController?.Reload();

		RefreshFrameworkVersionLabel();
		SetSubNavTabActive(paramsTabButton, mode == MainViewMode.Params);
		SetSubNavTabActive(helpTabButton, mode == MainViewMode.Help);
		SetSubNavTabActive(updateTabButton, mode == MainViewMode.Update);
		SetSubNavTabActive(platformSdkTabButton, mode == MainViewMode.PlatformSdk);
		RefreshPlatformSdkTabWarning();
		SetSubNavTabActive(calendarTabButton, mode == MainViewMode.Calendar);
	}

	static void SetSubNavTabActive(Button button, bool active) {
		if (button == null)
			return;
		if (active)
			button.AddToClassList("sub-nav-tab-active");
		else
			button.RemoveFromClassList("sub-nav-tab-active");
	}

	void RefreshFrameworkVersionLabel() {
		RefreshVersionLabel();
	}

	void RefreshPlatformSdkTabWarning() {
		if (platformSdkTabButton == null || platformSdkController == null)
			return;
		if (platformSdkController.HasPluginMismatch())
			platformSdkTabButton.AddToClassList("sub-nav-tab-warning");
		else
			platformSdkTabButton.RemoveFromClassList("sub-nav-tab-warning");
	}
}
#endif
