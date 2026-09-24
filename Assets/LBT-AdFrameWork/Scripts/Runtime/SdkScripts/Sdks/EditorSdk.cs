using System;
using LBT.AdFrame;
using UnityEngine;

public class EditorSdk : BaseSdk {
	public override void OnInit(AdParam _param) {
		base.OnInit(_param);
	}
	public override void Login() {
		base.Login();
		AdMgr.OnLoginSuccess?.Invoke();
	}
	public override void ShowBannerAd() {
		base.ShowBannerAd();
	}
	public override void ShowNativeAd(NativeType _nativeType = NativeType.Other) {
		base.ShowNativeAd(_nativeType);
	}
	public override void Reward(Action _rewardSuccess = null) {
		base.Reward(_rewardSuccess);
		_rewardSuccess?.Invoke();
	}
	public override void ShowInsertAd() {
		base.ShowInsertAd();
	}

	public override void ShowSplashAd() {
		base.ShowSplashAd();
	}
	public override void Vibrate(long milliseconds = 500) {
		base.Vibrate(milliseconds);
		// 编辑器模式下不震动
#if UNITY_EDITOR
		Debug.Log("Vibrate: " + milliseconds + "ms (Editor mode, no actual vibration)");
		return;
#endif
#if UNITY_ANDROID || UNITY_IOS
		AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		if (unityPlayer == null) return;
		AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
		if (currentActivity == null) {
			Handheld.Vibrate();
			Debug.LogError("Vibrate: currentActivity is null");
			return;
		}
		AndroidJavaObject vibrator = currentActivity.Call<AndroidJavaObject>("getSystemService", "vibrator");
		vibrator.Call("vibrate", milliseconds);
#endif
	}
}