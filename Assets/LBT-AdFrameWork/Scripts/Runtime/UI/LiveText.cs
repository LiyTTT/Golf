using System.Collections;
using System.Collections.Generic;
using LBT.AdFrame;
using UnityEngine;

public class LiveText : MonoBehaviour {
	public void Start() {
		if (WebGLPlatformChecker.IsBrowser) {
			gameObject.SetActive(true);
		}
		else {
			gameObject.SetActive(false);
		}
	}
}
