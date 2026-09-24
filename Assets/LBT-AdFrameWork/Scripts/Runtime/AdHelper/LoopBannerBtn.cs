using System.Collections;
using System.Collections.Generic;
using LBT.AdFrame;
using UnityEngine;
using UnityEngine.UI;

public class LoopBannerBtn : MonoBehaviour {
	private static bool hasLoop;
	void Start() {
		Button btn = GetComponent<Button>();
		if (btn != null)
			btn.onClick.AddListener(() => {
				if (!hasLoop) {
					AdMgr.Instance.LoopBanner();
					hasLoop = true;
				}
				else {
					Debug.Log("已经启动Loop Banner了");
				}
			});
	}
}