using LBT.AdFrame;
using UnityEngine;

public class LoopBannerOnEnable : MonoBehaviour {
	public static bool hasLoop;
	void OnEnable() {
		if (!AdMgr.HasLoopBanner) {
			AdMgr.Instance.LoopBanner();
		}
	}
}
