#if UNITY_EDITOR
using System;
using System.Reflection;

namespace LBT.AdFrame.Editor {
	/// <summary>
	/// 使用者包不含 AdFrameMaintainer 目录；通过反射调用维护者模块，无维护者脚本时自动降级。
	/// </summary>
	public static class AdFrameMaintainerBridge {
		const string RoleTypeName = "LBT.AdFrame.Editor.AdFrameUpdateRoleUtility";
		const string PanelTypeName = "LBT.AdFrame.Editor.AdFrameMaintainerPanelController";

		public static bool IsMaintainer {
			get {
				var type = FindEditorType(RoleTypeName);
				var method = type?.GetMethod("IsMaintainer", BindingFlags.Public | BindingFlags.Static);
				return method != null && (bool)method.Invoke(null, null);
			}
		}

		public static bool HasMaintainerModule => FindEditorType(PanelTypeName) != null;

		public static bool TryDrawPackTab(AdFrameUpdatePanelController controller) {
			var type = FindEditorType(PanelTypeName);
			var method = type?.GetMethod("Draw", BindingFlags.Public | BindingFlags.Static);
			if (method == null)
				return false;
			method.Invoke(null, new object[] { controller });
			return true;
		}

		static Type FindEditorType(string fullName) {
			foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies()) {
				var type = assembly.GetType(fullName);
				if (type != null)
					return type;
			}
			return null;
		}
	}
}
#endif
