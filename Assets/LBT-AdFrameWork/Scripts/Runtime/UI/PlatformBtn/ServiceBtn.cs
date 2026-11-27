using System.Collections;
using System.Collections.Generic;
using LBT.AdFrame;
using UnityEngine;
using UnityEngine.UI;

public class ServiceBtn : MonoBehaviour {
	void Start() {
		if (gameObject.TryGetComponent(out Button btn)) {
			btn.onClick.AddListener(OnClick);
		}
		if (!PlatformFuncChecker.NeedShowPrivacyBtn()) {
			btn.gameObject.SetActive(false);
		}
	}
	private void OnClick() {
#if UNITY_EDITOR
		ServiceWnd.Instance.ShowPrivacyAgain();
		return;
#endif
#if UNITY_ANDROID
		AndroidApkSdk.SendUnityMessageToPlatform(-2, null);
		return;
#endif
#if UNITY_OPENHARMONY
		OhosSdk.SendMessageToPlatform(-2, null);
		return;
#endif
		//FINISH:制作打开隐私界面
		ServiceWnd.Instance.ShowPrivacyAgain();
	}
}