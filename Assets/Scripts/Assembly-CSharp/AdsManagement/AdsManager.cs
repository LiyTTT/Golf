using System;
using LBT.AdFrame;
using UnityEngine;

namespace AdsManagement
{
	/// <summary>
	/// Golf Orbit 广告入口 → 转发到 LBT-AdFrameWork AdMgr。
	/// </summary>
	public static class AdsManager
	{
		private static float s_lastInterstitialRealtime = -1f;

		private static float s_timeSinceLastRewardedVideo = -1f;

		private static bool s_rewardInFlight;

		public static bool isInitialized { get; private set; }

		public static bool haveAdAgent
		{
			get { return isInitialized && AdMgr.Instance != null; }
		}

		public static bool haveVisibleBanner { get; set; }

		public static float timeSinceLastInterstitial
		{
			get
			{
				if (s_lastInterstitialRealtime < 0f)
				{
					return -1f;
				}
				return Time.realtimeSinceStartup - s_lastInterstitialRealtime;
			}
		}

		public static float timeSinceLastRewardedVideo
		{
			get { return s_timeSinceLastRewardedVideo; }
		}

		public static bool isTabletFormat
		{
			get
			{
				return (float)Math.Max(Screen.width, Screen.height) / (float)Math.Min(Screen.width, Screen.height) < 1.4f;
			}
		}

		public static event Action<BannerEvent> onBannerEvent;

		public static bool isInterstitialReady()
		{
			return isInitialized;
		}

		public static bool isRewardedVideoAvailable()
		{
			if (ShouldSimulateRewardedReward())
			{
				return true;
			}
			return isInitialized && !s_rewardInFlight;
		}

		/// <summary>
		/// Unity Editor 运行，或广告参数平台为 Editor 时，激励视频直接发奖。
		/// </summary>
		public static bool ShouldSimulateRewardedReward()
		{
			if (Application.isEditor)
			{
				return true;
			}
			try
			{
				if (AdMgr.CurSdk is EditorSdk)
				{
					return true;
				}
				if (AdMgr.Instance != null && AdMgr.Instance.Platform == Platform.Editor)
				{
					return true;
				}
				AdParamScriptObject so = Resources.Load<AdParamScriptObject>("广告参数SO");
				if (so != null)
				{
					AdParam param = so.GetAdParam();
					if (param != null && param.platform == Platform.Editor)
					{
						return true;
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[AdsManager] ShouldSimulateRewardedReward check failed: " + ex.Message);
			}
			return false;
		}

		public static void Initialize()
		{
			if (isInitialized)
			{
				return;
			}
			try
			{
				AdMgr mgr = AdMgr.Instance;
				if (mgr != null)
				{
					isInitialized = true;
					Debug.Log("[AdsManager] LBT AdMgr initialized, platform=" + mgr.Platform);
#if WEB_TT
					// 抖音：启动循环插屏（LoopNative → TTSdk 插屏）
					if (!AdMgr.HasLoopNative)
					{
						mgr.LoopNative();
						Debug.Log("[AdsManager] WEB_TT LoopNative started");
					}
#endif
				}
				else
				{
					Debug.LogError("[AdsManager] AdMgr.Instance is null");
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("[AdsManager] AdMgr init failed: " + ex);
			}
		}

		public static void ShowInterstitial(Action<InterstitialEvent> onEvent)
		{
			ShowInterstitial("default", onEvent);
		}

		public static void ShowInterstitial(string placementId, Action<InterstitialEvent> onEvent)
		{
			Initialize();
			if (!isInitialized)
			{
				if (onEvent != null)
				{
					onEvent(InterstitialEvent.Failed);
				}
				return;
			}
			try
			{
				if (onEvent != null)
				{
					onEvent(InterstitialEvent.Opened);
				}
				Debug.Log("[AdsManager] ShowInterstitial → AdMgr.ShowInsert");
				AdMgr.Instance.ShowInsert();
				s_lastInterstitialRealtime = Time.realtimeSinceStartup;
				// LBT 插屏多数平台无统一关闭回调，结束后通知 Closed 以延续游戏流程
				if (onEvent != null)
				{
					onEvent(InterstitialEvent.Closed);
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("[AdsManager] ShowInsert failed: " + ex);
				if (onEvent != null)
				{
					onEvent(InterstitialEvent.Failed);
				}
			}
		}

		public static bool isInterstitialPlacementCapped(string placementid)
		{
			return false;
		}

		public static void ShowRewardedVideo(Action<RewardedVideoEvent> onEvent)
		{
			ShowRewardedVideo("default", onEvent);
		}

		public static void ShowRewardedVideo(string placementId, Action<RewardedVideoEvent> onEvent)
		{
			// Editor 环境 / 广告参数平台=Editor：不播真广告，直接发奖
			if (ShouldSimulateRewardedReward())
			{
				Debug.Log("[AdsManager] Editor 平台模拟激励视频成功，直接发放奖励");
				if (onEvent != null)
				{
					onEvent(RewardedVideoEvent.Opened);
					onEvent(RewardedVideoEvent.Rewarded);
					onEvent(RewardedVideoEvent.Closed);
				}
				s_timeSinceLastRewardedVideo = 0f;
				return;
			}

			Initialize();
			if (!isInitialized)
			{
				if (onEvent != null)
				{
					onEvent(RewardedVideoEvent.Failed);
					onEvent(RewardedVideoEvent.Closed);
				}
				return;
			}
			if (s_rewardInFlight)
			{
				if (onEvent != null)
				{
					onEvent(RewardedVideoEvent.Failed);
					onEvent(RewardedVideoEvent.Closed);
				}
				return;
			}

			s_rewardInFlight = true;
			bool gotReward = false;
			bool finished = false;

			Action onShow = null;
			Action onFinish = null;
			Action onClose = null;
			Action onError = null;

			Action cleanup = delegate
			{
				AdMgr.OnRewardShow -= onShow;
				AdMgr.OnRewardFinish -= onFinish;
				AdMgr.OnRewardClose -= onClose;
				AdMgr.OnRewardError -= onError;
			};

			Action completeClose = delegate
			{
				if (finished)
				{
					return;
				}
				finished = true;
				cleanup();
				s_rewardInFlight = false;
				s_timeSinceLastRewardedVideo = 0f;
				if (gotReward && onEvent != null)
				{
					onEvent(RewardedVideoEvent.Rewarded);
				}
				if (onEvent != null)
				{
					onEvent(RewardedVideoEvent.Closed);
				}
			};

			Action completeFail = delegate
			{
				if (finished)
				{
					return;
				}
				finished = true;
				cleanup();
				s_rewardInFlight = false;
				if (onEvent != null)
				{
					onEvent(RewardedVideoEvent.Failed);
					onEvent(RewardedVideoEvent.Closed);
				}
			};

			onShow = delegate
			{
				if (onEvent != null)
				{
					onEvent(RewardedVideoEvent.Opened);
				}
			};
			onFinish = delegate
			{
				gotReward = true;
			};
			onClose = completeClose;
			onError = completeFail;

			AdMgr.OnRewardShow += onShow;
			AdMgr.OnRewardFinish += onFinish;
			AdMgr.OnRewardClose += onClose;
			AdMgr.OnRewardError += onError;

			try
			{
				AdMgr.Instance.ShowReward(delegate
				{
					gotReward = true;
					// Editor / 部分 SDK 只走 success 回调，没有 Close 事件
					completeClose();
				});
				if (!finished)
				{
					AdMgr.Instance.StartCoroutine(RewardWatchdog(completeFail, () => finished));
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("[AdsManager] ShowReward failed: " + ex);
				completeFail();
			}
		}

		private static System.Collections.IEnumerator RewardWatchdog(Action onTimeoutFail, Func<bool> isFinished)
		{
			float elapsed = 0f;
			while (!isFinished() && elapsed < 120f)
			{
				elapsed += Time.unscaledDeltaTime;
				yield return null;
			}
			if (!isFinished() && onTimeoutFail != null)
			{
				Debug.LogWarning("[AdsManager] 激励视频超时无回调");
				onTimeoutFail();
			}
		}

		public static bool isRewardedVideoPlacementCapped(string placementid)
		{
			return false;
		}

		/// <summary>
		/// 展示原生广告（抖音等平台会落到插屏）。
		/// </summary>
		public static void ShowNative(NativeType nativeType = NativeType.Other)
		{
			Initialize();
			if (!isInitialized || AdMgr.Instance == null)
			{
				return;
			}
			try
			{
				Debug.Log("[AdsManager] ShowNative type=" + nativeType);
				AdMgr.Instance.ShowNative(nativeType);
			}
			catch (Exception ex)
			{
				Debug.LogError("[AdsManager] ShowNative failed: " + ex);
			}
		}

		public static void ShowBannerBottom(bool smartBanner = false)
		{
			ShowBannerBottom("default", smartBanner);
		}

		public static void ShowBannerBottom(string placementId, bool smartBanner = false)
		{
			Initialize();
			if (!isInitialized)
			{
				return;
			}
			try
			{
				AdMgr.Instance.ShowBanner(AdSlotType.Banner);
				haveVisibleBanner = true;
				if (onBannerEvent != null)
				{
					onBannerEvent(BannerEvent.Loaded);
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("[AdsManager] ShowBanner failed: " + ex);
				if (onBannerEvent != null)
				{
					onBannerEvent(BannerEvent.LoadFailed);
				}
			}
		}

		public static void ShowBannerTop(bool smartBanner = false)
		{
			ShowBannerBottom(smartBanner);
		}

		public static void ShowBannerTop(string placementId, bool smartBanner = false)
		{
			ShowBannerBottom(placementId, smartBanner);
		}

		public static void HideBanner()
		{
			haveVisibleBanner = false;
			if (isInitialized && AdMgr.Instance != null)
			{
				AdMgr.Instance.CancelLoopBanner();
			}
			if (onBannerEvent != null)
			{
				onBannerEvent(BannerEvent.Dismissed);
			}
		}

		public static void ResetTimer()
		{
			s_lastInterstitialRealtime = Time.realtimeSinceStartup;
		}
	}
}
