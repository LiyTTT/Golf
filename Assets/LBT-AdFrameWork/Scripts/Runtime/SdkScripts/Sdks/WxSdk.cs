using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using LBT.AdFrame;

#if UNITY_WEBGL && WEB_WEIXIN
using WeChatWASM;
#endif

namespace LBT.AdFrame {
	public class WxSdk : BaseSdk {
#if UNITY_WEBGL && WEB_WEIXIN
		static private WXBannerAd _bannerAd;
		static private WXCustomAd _nativeAd;
		static private WXInterstitialAd _interstitialAd;
		static private WXRewardedVideoAd _rewardedVideoAd;

		private bool _isBannerShow = false;
		private bool _isNativeShow = false;
		private bool _isRewardLoaded = false;
		private Action<WXRewardedVideoAdOnCloseResponse> rewardAction;

		[Header("System Info")]
		public WindowInfo WindowInfo;
		public override void OnInit(AdParam _param) {
			base.OnInit(_param);
#if UNITY_EDITOR
			return;
#endif
			WX.InitSDK(
			  (code) => {
				  Debug.Log("InitSDK: " + code);

				  // 获取微信小游戏的系统信息
				  WindowInfo = WX.GetWindowInfo();

				  // 非小游戏与预览环境下防止报错
				  WindowInfo ??= new WindowInfo { safeArea = new SafeArea() };
				  CreateNativeAd(NativeType.Pause);
				  CreateVideoAd();
				  CreateInterstitialAd();
			  }
		  );
		}

		#region Banner广告
		public void CreateBannerAd() {
			_bannerAd = WX.CreateFixedBottomMiddleBannerAd(curBannerId, 30, 200);
			_bannerAd.OnLoad(
				(res) => {
					Debug.Log("BannerAd OnLoad Result:" + JsonUtility.ToJson(res));
				}
			);
			_bannerAd.OnError(
				(res) => {
					Debug.Log("BannerAd onError Result:" + JsonUtility.ToJson(res));
				}
			);
			_bannerAd.OnResize(
				(res) => {
					Debug.Log("BannerAd onResize Result:" + JsonUtility.ToJson(res));
				}
			);
		}

		// 切换广告显示状态
		public override void ShowBannerAd() {
			if (_isBannerShow) {
				// 隐藏广告
				_bannerAd.Hide();
			}
			else {
				// 展示广告
				_bannerAd.Show();
			}
		}

		// 销毁广告
		private void DestroyBannerAd() {
			_bannerAd.Destroy();
		}

		private void OnBannerAdDestroy() {
			_bannerAd.Destroy();
		}
		#endregion

		#region 原生广告
		public void CreateNativeAd(NativeType _nativeType) {
			base.ShowNativeAd(_nativeType);
			if (string.IsNullOrEmpty(curNativeId)) return;
			// 创建原生模板广告组件
			_nativeAd = WX.CreateCustomAd(
				new WXCreateCustomAdParam() {
					adUnitId = curNativeId,
					adIntervals = 30,
					style = { left = 0, top = 100, },
				}
			);
			_nativeAd.OnLoad(
				(res) => {
					Debug.Log("NativeAd OnLoad Result:" + JsonUtility.ToJson(res));
				}
			);
			_nativeAd.OnError(
				(res) => {
					Debug.Log("NativeAd onError Result:" + JsonUtility.ToJson(res));
				}
			);
			_nativeAd.OnHide(() => {
				_isNativeShow = false;
				Debug.Log("NativeAd onHide");
			});
			_nativeAd.OnClose(() => {
				_isNativeShow = false;
				Debug.Log("NativeAd onClose");
			});
		}

		public override void ShowNativeAd(NativeType _nativeType) {
			ShowInsertAd();
			if (string.IsNullOrEmpty(curNativeId)) return;

			if (_isNativeShow) {
				// 隐藏广告
				_nativeAd.Hide();
			}
			else {
				// 展示广告
				_nativeAd.Show();
				_isNativeShow = true;
			}
		}

		// 销毁广告
		private void DestroyNativeAd() {
			_nativeAd.Destroy();
		}

		private void OnNativeAdDestroy() {
			_nativeAd.Destroy();
		}
		#endregion

		#region 插屏广告
		public void CreateInterstitialAd() {
			base.ShowInsertAd();
			// 创建插屏广告
			_interstitialAd = WX.CreateInterstitialAd(
				new WXCreateInterstitialAdParam() {
					// adUnitId 请填写自己的广告位 ID
					adUnitId = curInsertId
				}
			);

			_interstitialAd.OnLoad(
				(res) => {
					Debug.Log("InterstitialAd OnLoad Result:" + JsonUtility.ToJson(res));
				}
			);
			_interstitialAd.OnError(
				(res) => {
					Debug.Log("InterstitialAd onError Result:" + JsonUtility.ToJson(res));
				}
			);
			_interstitialAd.OnClose(() => {
				Debug.Log("InterstitialAd onClose");
			});
			// 预加载广告
			_interstitialAd.Load();
		}

		public override void ShowInsertAd() {
			base.ShowInsertAd();
			if (string.IsNullOrEmpty(curInsertId)) return;
			_interstitialAd.Show();
		}

		// 销毁广告
		private void DestroyInterstitialAd() {
			_interstitialAd.Destroy();
		}

		private void OnInterstitialAdDestroy() {
			_interstitialAd.Destroy();
		}
		#endregion

		#region 激励视频广告
		public override void CreateVideoAd() {
			base.CreateVideoAd();
			Debug.Log("激励视频ID：" + RewardVideoId);
			if (string.IsNullOrEmpty(RewardVideoId)) return;
#if UNITY_EDITOR
			return;
#endif
			// 创建激励视频广告组件
			_rewardedVideoAd = WX.CreateRewardedVideoAd(
				new WXCreateRewardedVideoAdParam() {
					// adUnitId 请填写自己的广告位 ID
					adUnitId = RewardVideoId
				}
			);

			_rewardedVideoAd.OnLoad(
				(res) => {
					_isRewardLoaded = true;
					Debug.Log("RewardedVideoAd OnLoad Result:" + JsonUtility.ToJson(res));
				}
			);
			_rewardedVideoAd.OnError(
				(res) => {
					Debug.Log("RewardedVideoAd onError Result:" + JsonUtility.ToJson(res));
				}
			);
			_rewardedVideoAd.Load();
		}

		public override void Reward(System.Action _rewardSuccess = null) {
			if (string.IsNullOrEmpty(RewardVideoId)) {
				Debug.Log("激励视频ID为空，直接发放奖励");
				_rewardSuccess?.Invoke();
				return;
			}
#if UNITY_EDITOR || WEBGL_TEST
			Debug.Log("编辑器直接奖励");
			_rewardSuccess?.Invoke();
			return;
#endif

#if UNITY_WEBGL && WEB_WEIXIN

			if (!_isRewardLoaded) {
				_rewardedVideoAd.Load();
				HUDMgr.ShowHUD(new HUDMessage("提示", "暂无广告，请稍后重试！"));
				return;
			}
			_rewardedVideoAd.OffClose(rewardAction);

			rewardAction = (res) => {
				Debug.Log("RewardedVideoAd onClose Result:" + JsonUtility.ToJson(res));

				if (res.isEnded) {
					_rewardSuccess?.Invoke();
				}
				// else {
				//     _rewardFailed?.Invoke();
				// }
				_isRewardLoaded = false;
				_rewardedVideoAd.Load();
			};

			_rewardedVideoAd.OnClose(rewardAction);
			_rewardedVideoAd.Show();
#endif
		}

		// 展示广告
		private void ShowRewardAd() {
			_rewardedVideoAd?.Show();
		}

		// 销毁广告
		private void DestroyRewardAd() {
			_rewardedVideoAd?.Destroy();
		}

		private void OnDestroy() {
			_rewardedVideoAd?.Destroy();
		}
		#endregion

		#region 其它
#if UNITY_WEBGL && WEB_WEIXIN && !WEBGL_TEST
		public void Share() {
		}

		public void AddCommonUse() {
		}

		public void CheckCommonUse() {
		}

		public void AddShortcut() {
		}

		public void CheckShortcut() {
		}

		public void GetSystemInfo() {
		}
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
        // 在类的开头添加这行代码来声明外部JavaScript方法
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void TryVibrate();
#endif

		public void VibrateShort() {
#if UNITY_WEBGL && !UNITY_EDITOR
            // 调用JavaScript方法
            TryVibrate();
#endif
		}

		public void RequestSubscribeMessage() {

		}
		#endregion
#endif
	}
}