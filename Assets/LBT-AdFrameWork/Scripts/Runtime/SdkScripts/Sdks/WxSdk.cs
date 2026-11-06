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
			// 微信原生入口统一走插屏
			ShowInsertAd();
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
			if (string.IsNullOrEmpty(curInsertId)) {
				Debug.LogWarning("[WxSdk] InsertId 为空，无法创建插屏");
				return;
			}
			if (_interstitialAd != null) {
				return;
			}
			// 创建插屏广告
			_interstitialAd = WX.CreateInterstitialAd(
				new WXCreateInterstitialAdParam() {
					// adUnitId 请填写自己的广告位 ID
					adUnitId = curInsertId
				}
			);
			if (_interstitialAd == null) {
				Debug.LogWarning("[WxSdk] CreateInterstitialAd 返回 null");
				return;
			}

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
#if UNITY_EDITOR
			Debug.Log("[WxSdk] 编辑器跳过插屏 Show");
			return;
#endif
			if (string.IsNullOrEmpty(curInsertId)) {
				Debug.LogWarning("[WxSdk] ShowInsertAd: InsertId 为空");
				return;
			}
			// InitSDK 异步未完成时实例可能尚未创建，按需补建
			if (_interstitialAd == null) {
				Debug.Log("[WxSdk] 插屏未创建，尝试懒创建后展示");
				CreateInterstitialAd();
			}
			if (_interstitialAd == null) {
				Debug.LogWarning("[WxSdk] ShowInsertAd: _interstitialAd 仍为 null，跳过");
				return;
			}
			_interstitialAd.Show(
				(res) => {
					Debug.Log("InterstitialAd Show success");
				},
				(res) => {
					Debug.LogWarning("InterstitialAd Show fail: " + JsonUtility.ToJson(res));
					// 展示失败时重新加载，便于下次再试
					_interstitialAd.Load();
				}
			);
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
			if (_rewardedVideoAd != null) {
				_rewardedVideoAd.Load();
				return;
			}
			// 创建激励视频广告组件
			_rewardedVideoAd = WX.CreateRewardedVideoAd(
				new WXCreateRewardedVideoAdParam() {
					// adUnitId 请填写自己的广告位 ID
					adUnitId = RewardVideoId
				}
			);
			if (_rewardedVideoAd == null) {
				Debug.LogWarning("[WxSdk] CreateRewardedVideoAd 返回 null");
				return;
			}

			_rewardedVideoAd.OnLoad(
				(res) => {
					_isRewardLoaded = true;
					Debug.Log("RewardedVideoAd OnLoad Result:" + JsonUtility.ToJson(res));
				}
			);
			_rewardedVideoAd.OnError(
				(res) => {
					_isRewardLoaded = false;
					Debug.LogWarning("RewardedVideoAd onError Result:" + JsonUtility.ToJson(res));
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
			if (_rewardedVideoAd == null) {
				CreateVideoAd();
			}
			if (_rewardedVideoAd == null) {
				Debug.LogWarning("[WxSdk] 激励视频实例为空");
				AdMgr.InvokeOnRewardError();
				HUDMgr.ShowHUD(new HUDMessage("提示", "暂无广告，请稍后重试！"));
				return;
			}

			if (!_isRewardLoaded) {
				_rewardedVideoAd.Load();
				// 必须通知上层结束本次请求，否则 s_rewardInFlight 卡住导致第二次调不起
				AdMgr.InvokeOnRewardError();
				HUDMgr.ShowHUD(new HUDMessage("提示", "暂无广告，请稍后重试！"));
				return;
			}

			if (rewardAction != null) {
				_rewardedVideoAd.OffClose(rewardAction);
			}

			rewardAction = (res) => {
				Debug.Log("RewardedVideoAd onClose Result:" + JsonUtility.ToJson(res));
				_isRewardLoaded = false;
				try {
					_rewardedVideoAd.Load();
				}
				catch (Exception e) {
					Debug.LogWarning("[WxSdk] 激励视频重新 Load 失败: " + e.Message);
				}

				if (res != null && res.isEnded) {
					Debug.Log("激励视频看完，发放奖励");
					AdMgr.InvokeOnRewardFinish();
					_rewardSuccess?.Invoke();
					// AdsManager 主要靠 success/Close 清 s_rewardInFlight；再补 Close 防只监听事件的路径
					AdMgr.InvokeOnRewardClose();
				}
				else {
					// 未看完关闭：必须通知 Close，否则第二次无法调起激励视频
					Debug.Log("激励视频未看完关闭，不发放奖励");
					AdMgr.InvokeOnRewardClose();
				}
			};

			_rewardedVideoAd.OnClose(rewardAction);
			AdMgr.InvokeOnRewardShow();
			_rewardedVideoAd.Show(
				(ok) => {
					Debug.Log("RewardedVideoAd Show success");
				},
				(err) => {
					Debug.LogWarning("RewardedVideoAd Show fail: " + JsonUtility.ToJson(err));
					_isRewardLoaded = false;
					try {
						_rewardedVideoAd.Load();
					}
					catch (Exception e) {
						Debug.LogWarning("[WxSdk] Show fail 后 Load 失败: " + e.Message);
					}
					AdMgr.InvokeOnRewardError();
					HUDMgr.ShowHUD(new HUDMessage("提示", "广告播放失败，请稍后重试！"));
				}
			);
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

		public void GetSystemInfo() {
		}
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
		[System.Runtime.InteropServices.DllImport("__Internal")]
		private static extern void WxAddShortcut();

		[System.Runtime.InteropServices.DllImport("__Internal")]
		private static extern int WxCheckShortcut();
#endif

		public override void AddShortcut() {
			Debug.Log("[WxSdk] AddShortcut");
#if UNITY_EDITOR
			Toast.ShowToast("编辑器模式：添加到桌面", ToastLength.LENGTH_SHORT);
			return;
#endif
#if UNITY_WEBGL && WEB_WEIXIN && !UNITY_EDITOR
			try {
				WxAddShortcut();
			}
			catch (Exception e) {
				Debug.LogWarning("[WxSdk] AddShortcut 异常: " + e.Message);
				Toast.ShowToast("请从右上角菜单添加到桌面", ToastLength.LENGTH_LONG);
			}
#endif
		}

		public override void CheckShortcut(Action<bool> onResult = null) {
			Debug.Log("[WxSdk] CheckShortcut");
#if UNITY_EDITOR
			onResult?.Invoke(false);
			return;
#endif
#if UNITY_WEBGL && WEB_WEIXIN && !UNITY_EDITOR
			bool exist = false;
			try {
				exist = WxCheckShortcut() == 1;
			}
			catch (Exception e) {
				Debug.LogWarning("[WxSdk] CheckShortcut 异常: " + e.Message);
			}
			onResult?.Invoke(exist);
#else
			onResult?.Invoke(false);
#endif
		}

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