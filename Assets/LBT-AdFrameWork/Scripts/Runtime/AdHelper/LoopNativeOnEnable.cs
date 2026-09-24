using System.Collections;
using System.Collections.Generic;
using LBT.AdFrame;
using UnityEngine;

public class LoopNativeOnEnable : MonoBehaviour {
	void OnEnable() {

		if (!AdMgr.HasLoopNative) {
			AdMgr.Instance.LoopNative();
		}
	}
}
