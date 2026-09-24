using LBT.AdFrame;
using UnityEngine;

public class LoopTreasureWndOnEnable : MonoBehaviour {
	private static bool isLooping = false;
	void OnEnable() {
		if (AdMgr.Instance.CanShowTreasure() && isLooping == false) {
			isLooping = true;
			InvokeRepeating(nameof(ShowTreasure), 120, 120);
		}
	}

	public void ShowTreasure() {
		TreasureWnd.Open();
	}
}
