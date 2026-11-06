using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.SceneManagement;
using UnityEngine.Networking;
using UnityEngine.Serialization;

namespace LBT.AdFrame {
	public enum NativeType {
		Other = 0,
		Pause = 1,
		Result = 2,
		Loop = 3,
	}

	public partial class BaseSdk : MonoBehaviour {
		public AdParam adParam;
		[HideInInspector] public string appId = ""; // 仅华为登录
		protected string SplashId = "";

		protected string BannerId = "";
		protected string LoopNativeId = "";
		protected string OtherNativeId = "";
		protected string PauseNativeId = "";
		protected string ResultNativeId = "";
		protected string RewardVideoId = "";
		protected string InsertId = "";
		protected bool m_loadRewardVideoAdSuccess = false;

		protected string curNativeId;
		protected string curInsertId;
		protected string curBannerId;

		/*是否是竖屏*/
		protected bool isPortrait = false;
		public bool LoginSuccess = false;

		public virtual void OnInit(AdParam _param) {
			adParam = _param;
			appId = adParam.AppId;
			SplashId = adParam.SplashId;
			BannerId = adParam.BannerId;
			LoopNativeId = adParam.LoopNativeId;
			OtherNativeId = adParam.OtherNativeId;
			PauseNativeId = adParam.PauseNativeId;
			ResultNativeId = adParam.ResultNativeId;
			RewardVideoId = adParam.RewardVideoId;
			InsertId = adParam.InsertId;
			isPortrait = Screen.height > Screen.width;

			CreateVideoAd();
		}

		public virtual void Login() {
			// 部分平台需要登录
		}

		public virtual void LoginAgain() {
			// 部分平台需要重新登录
		}

		// 创建视频广告
		public virtual void CreateVideoAd() {
			// 创建视频广告
		}

		public virtual void ShowSplashAd() {
			Debug.Log("请求调用开屏广告 - 当前SplashID===" + SplashId);
		}

		public virtual void Reward(Action _rewardSuccess = null) {
			Debug.Log("请求调用激励视频 - 当前RewardVideoId===" + RewardVideoId);
		}

		public virtual void ShowBannerAd() {
			curBannerId = BannerId;
			Debug.Log("请求调用Banner - 当前BannerId===" + BannerId);
		}

		public virtual void ShowNativeAd(NativeType _nativeType = NativeType.Other) {
			switch (_nativeType) {
				case NativeType.Loop:
					curNativeId = LoopNativeId;
					break;
				case NativeType.Other:
					curNativeId = OtherNativeId;
					break;
				case NativeType.Pause:
					curNativeId = PauseNativeId;
					break;
				case NativeType.Result:
					curNativeId = ResultNativeId;
					break;
				default:
					curNativeId = OtherNativeId;
					break;
			}
			Debug.Log("请求调用" + _nativeType + "原生 - 当前NativeId===" + curNativeId);
		}

		public virtual void ShowInsertAd() {
			curInsertId = InsertId;
			Debug.Log("请求调用插屏 - 当前InsertId===" + curInsertId);
		}

		public virtual void Vibrate(long milliseconds = 0) {
			// 震动
		}

		/// <summary>添加桌面快捷方式。</summary>
		public virtual void AddShortcut() {
			Debug.Log("当前平台未实现 AddShortcut");
		}

		/// <summary>检查是否已添加桌面。onResult(true)=已添加。</summary>
		public virtual void CheckShortcut(Action<bool> onResult = null) {
			onResult?.Invoke(false);
		}
	}
}