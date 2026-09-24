namespace LBT.AdFrame {
	public static class PlatformFuncChecker {
		public static bool NeedShowPrivacyWhenStart() {
#if !UNITY_WEBGL
			return false;
#endif
			return NeedShowPrivacyBtn();
		}

		public static bool NeedShowPrivacyWhenStart(Platform platform) {
			return NeedShowPrivacyWhenStartForPlatform(platform);
		}

		public static bool NeedShowPrivacyBtn() {
#if WEB_KUAISHOU || WEB_TT || WEB_VIVO || WEB_WEIXIN || WEB_BLIBLI || WEB_EDITOR
			return false;
#endif
			return true;
		}

		/// <summary>编辑器：是否展示「隐私政策参数」配置区（与运行时是否弹自定义隐私一致）。</summary>
		public static bool NeedPrivacyPolicyParams(Platform platform) {
			return NeedShowPrivacyWhenStartForPlatform(platform);
		}

		/// <summary>按平台推断是否会在启动时弹自定义隐私窗（非 APK/鸿蒙 等原生流程）。</summary>
		public static bool NeedShowPrivacyWhenStartForPlatform(Platform platform) {
			if (IsNativeNoStartPrivacyPlatform(platform)) {
				return false;
			}
			return NeedShowPrivacyBtnForPlatform(platform);
		}

		public static bool NeedShowPrivacyBtnForPlatform(Platform platform) {
			switch (platform) {
				case Platform.Kwai:
				case Platform.TT:
				case Platform.TikTok:
				case Platform.Wx:
				case Platform.Blibli:
				case Platform.Editor:
				case Platform.VivoRpk:
					return false;
				default:
					return true;
			}
		}

		static bool IsNativeNoStartPrivacyPlatform(Platform platform) {
			switch (platform) {
				case Platform.VivoApk:
				case Platform.OppoApk:
				case Platform.HwApk:
				case Platform.XmApk:
				case Platform.HonorApk:
				case Platform.Ohos:
					return true;
				default:
					return false;
			}
		}
	}
}
