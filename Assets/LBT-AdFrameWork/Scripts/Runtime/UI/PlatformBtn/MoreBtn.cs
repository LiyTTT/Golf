using System.Collections;
using System.Collections.Generic;
using LBT.AdFrame;
using LBT;
using UnityEngine;
using UnityEngine.UI;

public class MoreBtn : MonoBehaviour {
	void Start() {
		gameObject.SetActive(PlatformMessage.mChannel == PlatformMessage.PLATFORM_OPPO
							 || AdMgr.Instance.Platform == Platform.OppoApk);
		if (gameObject.TryGetComponent(out Button btn)) {
			btn.onClick.AddListener(MoreGameBtnOnClick);
		}
	}
	private void MoreGameBtnOnClick() {
#if UNITY_EDITOR
		Debug.Log("More Game Btn Clicked - 编辑器，不执行更多游戏");
		return;
#endif
		OppoApkSdk.GameCenterMore();
	}
}