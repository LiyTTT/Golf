#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace LBT.AdFrame.Editor {
	public static class AdParamWndHelpDocs {
		public readonly struct Section {
			public readonly string Id;
			public readonly string Title;
			public readonly string Body;

			public Section(string id, string title, string body) {
				Id = id;
				Title = title;
				Body = body;
			}
		}

		public static IReadOnlyList<Section> Sections { get; } = new Section[] {
			new Section("overview", "概述与数据流", @"广告参数保存在：
• 编辑器库：Assets/Editor/Lbt/AdSettings/广告参数SO.asset（全量）
• 运行时：Assets/Resources/广告参数SO.asset（当前选中一条）

流程：填写参数 → 设为当前 → 保存 → 打包后 Resources SO 随包发布。

运行时：AdMgr 读取 Resources SO → AdLimit 判断屏蔽 → 游戏代码调用 AdMgr API。"),

			new Section("save", "保存与编译注意", @"• 「保存」会写入编辑器库 SO，并同步当前参数到 Resources SO。
• Ctrl+S 仅保存参数，不会自动设置 WebGL 宏。
• 修改后务必点「设为当前」「保存」，否则运行时仍用旧参数。"),

			new Section("framework-update", "框架热更新", @"「框架更新」页通过 IIS 服务器 manifest.json 管理版本。

1. 在 update-settings.json 配置 serverBaseUrl（如 http://BF-202505151054:8088）
2. 服务器根目录放置 manifest.json 与各版本 LBT-AdFrameWork-x.x.zip
3. 点击「检查更新」查看版本列表与更新说明
4. 更新前自动备份到 LBT-AdFrameWork_Backups；保留路径不会被覆盖
5. 「恢复备份」可回退到本地历史备份"),

			new Section("platform-sdk", "平台 SDK 插件", @"「平台 SDK」页从 platform-sdk-manifest.json 下载各渠道 unitypackage。

服务器目录示例：F:\LBT_AdFrame\platform-sdk\
URL 示例：http://BF-202505151054:8088/platform-sdk/

若 manifest 能加载但 unitypackage 404，需在 IIS 注册 .unitypackage MIME（application/octet-stream）。
维护者可在「平台 SDK → 服务器设置」部署 web.config。"),
		};

		public static VisualElement CreateHelpView(string selectedSectionId, Action<string> onSelectSection) {
			var root = new VisualElement();
			root.name = "help-view-root";
			root.AddToClassList("tab-view-root");
			root.style.flexDirection = FlexDirection.Row;
			root.style.flexGrow = 1;

			var nav = new ScrollView(ScrollViewMode.Vertical);
			nav.AddToClassList("help-nav");
			nav.style.width = 180;
			nav.style.flexShrink = 0;
			nav.style.paddingTop = 8;
			nav.style.paddingLeft = 8;

			var contentScroll = new ScrollView(ScrollViewMode.Vertical);
			contentScroll.AddToClassList("help-content-scroll");
			contentScroll.style.flexGrow = 1;
			contentScroll.style.paddingTop = 12;
			contentScroll.style.paddingRight = 16;
			contentScroll.style.paddingLeft = 12;

			var contentHost = new VisualElement();
			contentScroll.Add(contentHost);

			void RefreshContent(string sectionId) {
				contentHost.Clear();
				Section? section = null;
				foreach (var s in Sections) {
					if (s.Id == sectionId) {
						section = s;
						break;
					}
				}
				if (section == null && Sections.Count > 0)
					section = Sections[0];

				if (section == null)
					return;

				var title = new Label(section.Value.Title);
				title.style.unityFontStyleAndWeight = FontStyle.Bold;
				title.style.fontSize = 15;
				title.style.marginBottom = 8;
				contentHost.Add(title);

				var body = new Label(section.Value.Body);
				body.style.whiteSpace = WhiteSpace.Normal;
				contentHost.Add(body);
			}

			foreach (var section in Sections) {
				var id = section.Id;
				var btn = new Button(() => {
					onSelectSection?.Invoke(id);
					RefreshContent(id);
				}) { text = section.Title };
				btn.AddToClassList("help-nav-btn");
				if (id == selectedSectionId)
					btn.AddToClassList("help-nav-btn-active");
				nav.Add(btn);
			}

			RefreshContent(selectedSectionId);
			root.Add(nav);
			root.Add(contentScroll);
			return root;
		}
	}
}
#endif
