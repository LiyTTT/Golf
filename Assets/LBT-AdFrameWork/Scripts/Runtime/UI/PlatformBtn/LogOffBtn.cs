using System.Collections;
using System.Collections.Generic;
using LBT;
using LBT.AdFrame;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class LogOffBtn : MonoBehaviour {
	void Start() {
		gameObject.SetActive(PlatformMessage.mChannel == PlatformMessage.PLATFORM_HUAWEI ||
							 AdMgr.Instance.Platform == Platform.HwApk ||
							 AdMgr.Instance.Platform == Platform.HwRpk);
		if (gameObject.TryGetComponent(out Button btn)) {
			btn.onClick.AddListener(BtnOnClick);
		}
	}
	private void BtnOnClick() {
		//FINISH: 注销功能
		HUDMessage msg = new HUDMessage {
			Title = "Log out?",
			Content = "After logging out, you will exit the game and all in-game data will be cleared.\nAre you sure you want to log out?",
			ConfirmText = "Log out",
			BtnShow = true,
			ConfirmAction = () => {
				PlayerPrefs.DeleteAll();
#if UNITY_EDITOR
				EditorApplication.isPlaying = false;
#endif
#if UNITY_WEBGL && WEB_HUAWEI && !UNITY_EDITOR
                HWWASM.QG.ExitApplication(null);
#else
				Application.Quit();
#endif
			}
		};
		HUDMgr.ShowHUD(msg);
	}
}