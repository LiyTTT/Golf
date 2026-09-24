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
			Title = "是否注销",
			Content = "注销后将退出游戏并清除游戏内的所有数据\n是否注销?",
			ConfirmText = "注销",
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