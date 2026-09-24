using UnityEngine;
namespace LBT.AdFrame {
	public class XmApkSdk : AndroidApkSdk {

		public override void LoginAgain() {
			base.LoginAgain();
			Login();
		}

		public override void LoginCallbackRecevie(int _resCode) {
			print("XmApkSdk Login Recevie" + _resCode);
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
