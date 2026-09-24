#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UIElements;

namespace LBT.AdFrame.Editor {
	public static class AdParamWndUpdatePanel {
		public static VisualElement CreateUpdateView(AdFrameUpdatePanelController controller) {
			var root = new VisualElement();
			root.AddToClassList("update-view-root");
			root.name = "update-view-root";
			root.style.flexGrow = 1;
			root.style.flexShrink = 1;
			root.style.minHeight = 0;
			root.style.display = DisplayStyle.None;
			root.userData = controller;

			var scroll = new ScrollView(ScrollViewMode.Vertical);
			scroll.AddToClassList("update-content-scroll");
			scroll.style.flexGrow = 1;
			scroll.style.flexShrink = 1;
			scroll.style.minHeight = 0;

			var imgui = new IMGUIContainer(() => {
				if (root.userData is AdFrameUpdatePanelController c)
					c.OnGUI();
			});
			imgui.style.flexShrink = 0;
			imgui.style.paddingLeft = 12;
			imgui.style.paddingRight = 12;
			imgui.style.paddingTop = 8;
			imgui.style.paddingBottom = 12;

			scroll.Add(imgui);
			root.Add(scroll);
			return root;
		}
	}
}
#endif
