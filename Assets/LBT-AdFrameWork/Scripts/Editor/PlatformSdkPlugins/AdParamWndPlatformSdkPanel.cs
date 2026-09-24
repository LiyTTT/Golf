#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UIElements;

namespace LBT.AdFrame.Editor {
	public static class AdParamWndPlatformSdkPanel {
		public static VisualElement CreatePlatformSdkView(PlatformSdkPluginPanelController controller) {
			var root = new VisualElement();
			root.AddToClassList("update-view-root");
			root.name = "platform-sdk-view-root";
			root.style.flexGrow = 1;
			root.style.flexShrink = 1;
			root.style.minHeight = 0;
			root.style.display = DisplayStyle.None;
			root.userData = controller;

			var imgui = new IMGUIContainer(() => {
				if (root.userData is PlatformSdkPluginPanelController c)
					c.OnGUI();
			});
			imgui.style.flexGrow = 1;
			imgui.style.flexShrink = 1;
			imgui.style.minHeight = 0;
			imgui.style.paddingLeft = 12;
			imgui.style.paddingRight = 12;
			imgui.style.paddingTop = 8;
			imgui.style.paddingBottom = 12;

			controller.BindRepaintTarget(imgui);
			root.Add(imgui);
			return root;
		}
	}
}
#endif
