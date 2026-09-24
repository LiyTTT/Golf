using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LandscapePortraitSet : MonoBehaviour {
	[Header("分辨率设置")]
	public Vector2 landscapeResolution = new Vector2(1280, 720);  // 横屏分辨率
	public Vector2 portraitResolution = new Vector2(720, 1280);   // 竖屏分辨率

	[Header("CanvasScaler设置")]
	public CanvasScaler.ScaleMode scaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
	public CanvasScaler.ScreenMatchMode matchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;

	private CanvasScaler canvasScaler;
	private bool isLandscape = true;

	void OnValidate() {
		SetupCanvasScaler();
		UpdateResolution();
	}

	void OnReset() {
		SetupCanvasScaler();
		UpdateResolution();
	}


	[ContextMenu("设置宽高")]
	public void SetCanvasScaler() {
		SetupCanvasScaler();
		UpdateResolution();
	}

	void Start() {
		// 获取或添加CanvasScaler组件
		SetupCanvasScaler();

		// 根据当前屏幕方向设置分辨率
		UpdateResolution();
	}



	void SetupCanvasScaler() {
		isLandscape = Screen.width > Screen.height;
		// 尝试获取CanvasScaler组件
		canvasScaler = GetComponent<CanvasScaler>();

		// 如果不存在，尝试从父级Canvas获取
		if (canvasScaler == null) {
			Canvas canvas = GetComponentInParent<Canvas>();
			if (canvas != null) {
				canvasScaler = canvas.GetComponent<CanvasScaler>();
			}
		}

		// 如果仍然不存在，添加组件
		if (canvasScaler == null) {
			canvasScaler = gameObject.AddComponent<CanvasScaler>();
			Debug.Log("添加了CanvasScaler组件到: " + gameObject.name);
		}

		// 设置CanvasScaler的基本属性
		if (canvasScaler != null) {
			canvasScaler.uiScaleMode = scaleMode;
			canvasScaler.screenMatchMode = matchMode;
			canvasScaler.matchWidthOrHeight = isLandscape? 1 : 0;
		}
	}

	void UpdateResolution() {
		if (canvasScaler == null) return;

		Vector2 targetResolution = isLandscape ? landscapeResolution : portraitResolution;

		canvasScaler.referenceResolution = targetResolution;
	}

	// 手动设置横屏分辨率
	public void SetLandscapeResolution(Vector2 resolution) {
		landscapeResolution = resolution;
		if (isLandscape) {
			UpdateResolution();
		}
	}

	// 手动设置竖屏分辨率
	public void SetPortraitResolution(Vector2 resolution) {
		portraitResolution = resolution;
		if (!isLandscape) {
			UpdateResolution();
		}
	}

	
}
