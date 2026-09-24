#if UNITY_EDITOR
using UnityEditor;

namespace LBT.AdFrame.Editor {
	public enum AdPlayTimingPresetKind {
		InsertCd60,
		InsertLoopSharedCd60,
		LoopNative30,
		LoopNative90,
	}

	public static class AdPlayTimingPresets {
		public static string GetDisplayName(AdPlayTimingPresetKind kind) {
			switch (kind) {
				case AdPlayTimingPresetKind.InsertCd60: return "插屏CD 60秒";
				case AdPlayTimingPresetKind.InsertLoopSharedCd60: return "插屏+自弹共用CD 60秒";
				case AdPlayTimingPresetKind.LoopNative30: return "循环自弹 30秒";
				case AdPlayTimingPresetKind.LoopNative90: return "循环自弹 90秒";
				default: return kind.ToString();
			}
		}

		public static void ApplyToProperty(SerializedProperty playTimingProp, AdPlayTimingPresetKind kind) {
			if (playTimingProp == null) return;

			switch (kind) {
				case AdPlayTimingPresetKind.InsertCd60:
					playTimingProp.FindPropertyRelative("useInsertCd").boolValue = true;
					playTimingProp.FindPropertyRelative("insertCdSeconds").floatValue = 60f;
					playTimingProp.FindPropertyRelative("shareInsertLoopNativeCd").boolValue = false;
					break;
				case AdPlayTimingPresetKind.InsertLoopSharedCd60:
					playTimingProp.FindPropertyRelative("useInsertCd").boolValue = true;
					playTimingProp.FindPropertyRelative("insertCdSeconds").floatValue = 60f;
					playTimingProp.FindPropertyRelative("shareInsertLoopNativeCd").boolValue = true;
					playTimingProp.FindPropertyRelative("sharedCdSeconds").floatValue = 60f;
					break;
				case AdPlayTimingPresetKind.LoopNative30:
					playTimingProp.FindPropertyRelative("loopNativeInterval").floatValue = 30f;
					break;
				case AdPlayTimingPresetKind.LoopNative90:
					playTimingProp.FindPropertyRelative("loopNativeInterval").floatValue = 90f;
					break;
			}
		}

		public static void ApplyDefaults(SerializedProperty playTimingProp) {
			if (playTimingProp == null) return;
			playTimingProp.FindPropertyRelative("loopNativeInterval").floatValue = 30f;
			playTimingProp.FindPropertyRelative("loopBannerInterval").floatValue = 30f;
			playTimingProp.FindPropertyRelative("useInsertCd").boolValue = true;
			playTimingProp.FindPropertyRelative("insertCdSeconds").floatValue = 60f;
			playTimingProp.FindPropertyRelative("shareInsertLoopNativeCd").boolValue = false;
			playTimingProp.FindPropertyRelative("sharedCdSeconds").floatValue = 60f;
		}
	}
}
#endif
