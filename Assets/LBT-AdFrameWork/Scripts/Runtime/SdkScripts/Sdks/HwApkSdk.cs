namespace LBT.AdFrame {
	public class HwApkSdk : AndroidApkSdk {
		public override void LoginAgain() {
			SendUnityMessageToPlatform(GetMessageId(EVENT_LOGIN), "Hw Platform Login");
		}

		public override void LoginCallbackRecevie(int _resCode) {
			print("HonorApkSdk Login Recevie" + _resCode);
			if (_resCode == 1) {
				AdMgr.OnLoginSuccess?.Invoke();
			}
			else {
				AndroidLoginFail();
			}
		}
		public override void AndroidAdInitFail() {
			Toast.ShowToast("初始化失败", ToastLength.LENGTH_SHORT);
			AdMgr.OnLoginFail?.Invoke();
		}
		public override void AndroidGameCenterInitFail() {
			Toast.ShowToast("游戏中心初始化失败", ToastLength.LENGTH_SHORT);
			AdMgr.OnLoginFail?.Invoke();
		}
		public override void AndroidLoginFail() {
			Toast.ShowToast("登录失败", ToastLength.LENGTH_SHORT);
			AdMgr.OnLoginFail?.Invoke();
		}
	}
}
