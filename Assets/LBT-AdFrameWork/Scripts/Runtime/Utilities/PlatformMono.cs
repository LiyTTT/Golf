using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(-1000)]
public class PlatformMono : MonoBehaviour {
	[SerializeField] private GameObject WebGLGO;
	[SerializeField] private GameObject AndroidGO;

	private void Awake() {
		PlatformSet();
	}
	private void PlatformSet() {
#if UNITY_WEBGL
        if (WebGLGO != null) WebGLGO.SetActive(true);
        if (AndroidGO != null) AndroidGO.SetActive(false);
#elif UNITY_ANDROID
		if (WebGLGO != null) WebGLGO.SetActive(false);
		if (AndroidGO != null) AndroidGO.SetActive(true);
#else
		if (WebGLGO != null) WebGLGO.SetActive(false);
		if (AndroidGO != null) AndroidGO.SetActive(true);
#endif
	}

	private void OnValidate() {
		PlatformSet();
	}
}