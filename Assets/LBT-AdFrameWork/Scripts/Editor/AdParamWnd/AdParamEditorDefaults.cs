#if UNITY_EDITOR
using UnityEditor;

namespace LBT.AdFrame.Editor {
	/// <summary>新建 AdParam 时写入与 <see cref="AdParam"/> 字段默认值一致的序列化属性。</summary>
	public static class AdParamEditorDefaults {
		public static void ApplyToProperty(SerializedProperty paramProperty) {
			if (paramProperty == null) return;

			paramProperty.FindPropertyRelative("VersionCode").intValue = 100;
			paramProperty.FindPropertyRelative("VersionName").stringValue = "1.0.0";

			paramProperty.FindPropertyRelative("AppId").stringValue = "AppId";
			paramProperty.FindPropertyRelative("ClientId").stringValue = "ClientId";
			paramProperty.FindPropertyRelative("YSCompany").stringValue = "萝卜兔";
			paramProperty.FindPropertyRelative("YSCompanyTextArea").stringValue = "";
			paramProperty.FindPropertyRelative("UsingTextArea").boolValue = false;

			paramProperty.FindPropertyRelative("SplashId").stringValue = "SplashId";
			paramProperty.FindPropertyRelative("BannerId").stringValue = "BannerId";
			paramProperty.FindPropertyRelative("RewardVideoId").stringValue = "RewardVideoId";
			paramProperty.FindPropertyRelative("TreasureRewardVideoId").stringValue = "TreasureRewardVideoId";
			paramProperty.FindPropertyRelative("LoopNativeId").stringValue = "LoopNativeId";
			paramProperty.FindPropertyRelative("OtherNativeId").stringValue = "OtherNativeId";
			paramProperty.FindPropertyRelative("PauseNativeId").stringValue = "PauseNativeId";
			paramProperty.FindPropertyRelative("ResultNativeId").stringValue = "ResultNativeId";
			paramProperty.FindPropertyRelative("InsertId").stringValue = "InsertId";
			paramProperty.FindPropertyRelative("SubscribeString").stringValue = "";
			paramProperty.FindPropertyRelative("ImgUrl").stringValue = "";
			paramProperty.FindPropertyRelative("FeedGameIds").stringValue = "CONTENT13183949314";
			paramProperty.FindPropertyRelative("CustomFeedIds").stringValue = "CONTENT13265210370";

			paramProperty.FindPropertyRelative("HKT_PKG").stringValue = "";
			paramProperty.FindPropertyRelative("Changle").stringValue = "";
			paramProperty.FindPropertyRelative("PackType").enumValueIndex = (int)PackType.正常包;
			paramProperty.FindPropertyRelative("PuryingPackName").stringValue = "com.sjf.jklsd.xyx.huawei";
			paramProperty.FindPropertyRelative("PuryingAppID").stringValue = "C109429909";

			var startAllData = paramProperty.FindPropertyRelative("startAllData");
			if (startAllData != null) {
				startAllData.FindPropertyRelative("company").stringValue = "著作权人: 萝卜兔";
				startAllData.FindPropertyRelative("accession").stringValue = "登记号: 2026SR0617";
				startAllData.FindPropertyRelative("age").enumValueIndex = (int)Age.Age_12;
			}

			AdPlayTimingPresets.ApplyDefaults(paramProperty.FindPropertyRelative("playTiming"));
		}
	}
}
#endif
