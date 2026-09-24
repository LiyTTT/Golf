using UnityEditor;
using UnityEngine;

namespace LBT.AdFrame {
	public class SetPlayerSettings {
		public static void ApplyPlatformSettings(AdParam param) {
			if (param == null) {
				Debug.LogError("AdParam 为 null，无法设置平台参数");
				return;
			}

			SetIconAndAdvise.ReplaceIconAndAdviseImg(param);
			ApplyBasicPlayerSettings(param);
			SetWebPlatformParam.Set(param);
#if UNITY_WEBGL
			SetWebDefine.SetWebDefineSymbols(param.platform);
#endif
#if UNITY_OPENHARMONY
			PlayerSettings.OpenHarmony.openHarmonyAppID = param.AppId;
			PlayerSettings.OpenHarmony.openHarmonyClientID = param.ClientId;
#endif
		}

		static void ApplyBasicPlayerSettings(AdParam param) {
			PlayerSettings.companyName = "NULL";
			PlayerSettings.productName = param.projectName;
			PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown, new Texture2D[] { SetIconAndAdvise.LoadTextureFromPath() });
			PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, param.PackageName);
			PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, param.PackageName);
			PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Standalone, param.PackageName);
			PlayerSettings.bundleVersion = param.VersionName;
			PlayerSettings.Android.bundleVersionCode = param.VersionCode;
		}
	}
}
