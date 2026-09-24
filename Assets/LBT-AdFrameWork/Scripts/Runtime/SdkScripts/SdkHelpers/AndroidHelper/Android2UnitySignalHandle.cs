using System.Collections;
using System.Collections.Generic;
using LBT.AdFrame;
using UnityEngine;

public class Android2UnitySignalHandle : MonoBehaviour {
	protected void OnMessageFromPlatform2Unity(string strJson) {
		(AdMgr.CurSdk as AndroidApkSdk).OnMessageFromPlatform2Unity(strJson);
	}
}
