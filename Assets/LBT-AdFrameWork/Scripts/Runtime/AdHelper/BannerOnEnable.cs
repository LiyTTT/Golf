using LBT.AdFrame;
using UnityEngine;

public class BannerOnEnable : MonoBehaviour {
	void OnEnable() {
		AdMgr.Instance.ShowBanner();
	}
}
