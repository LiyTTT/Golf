using LBT.AdFrame;
using UnityEngine;

public class LiveText : MonoBehaviour {
	void Start() {
		// 不依赖 AdMgr 时序：先确保平台已检测，再决定显隐
		WebGLPlatformChecker.OnInit();
		gameObject.SetActive(WebGLPlatformChecker.IsBrowser);
	}
}
