using System;
using LBT.AdFrame;
using UnityEngine;

namespace AdsManagement
{
	/// <summary>
	/// Golf Master ad entry points delegate to AdMgr.
	/// </summary>
	public static class AdsManager
	{
		private static float s_lastInterstitialRealtime = -1f;

		private static float s_timeSinceLastRewardedVideo = -1f;

		private static bool s_rewardInFlight;
		public static bool IsRewardInFlight => s_rewardInFlight;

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
			return Game.TikTokRuntimeConfig.AdsAllowed && isInitialized;
		}

		public static bool isRewardedVideoAvailable()
		{
			if (!Game.TikTokRuntimeConfig.AdsAllowed || s_rewardInFlight) return false;
			if (ShouldSimulateRewardedReward())
			{
				return true;
			}
			return isInitialized && !s_rewardInFlight;
		}

		/// <summary>
		/// Simulate rewarded ads when running in Unity Editor or using the Editor ad platform.
		/// </summary>
		public static bool ShouldSimulateRewardedReward()
		{
#if UNITY_WEBGL && WEB_TIKTOK && !UNITY_EDITOR
			// A packaged TikTok game must never inherit an Editor ad-resource simulation flag.
			return false;
#else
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
#endif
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
					// Start the repeating Douyin interstitial through TTSdk.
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
			if (!Game.TikTokRuntimeConfig.AdsAllowed) { onEvent?.Invoke(InterstitialEvent.Failed); return; }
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
				// Most platforms lack a shared close callback. Notify Closed so play can resume.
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
			if (!Game.TikTokRuntimeConfig.IsRewardEnabled(placementId) || s_rewardInFlight)
			{
				Game.TikTokAnalytics.Skip(placementId, s_rewardInFlight ? "busy" : "disabled");
				onEvent?.Invoke(RewardedVideoEvent.Failed);
				onEvent?.Invoke(RewardedVideoEvent.Closed);
				return;
			}
			string tdRequest = Game.TikTokAnalytics.BeginAd(placementId, "rewarded");
			Action<RewardedVideoEvent> originalEvent = onEvent;
			onEvent = evt => {
				if (evt == RewardedVideoEvent.Rewarded) {
					Game.TikTokAnalytics.EndAd(tdRequest, true);
					Game.TikTokAnalytics.Deliver(tdRequest, () => originalEvent?.Invoke(evt), placementId != "R3");
				} else {
					if (evt == RewardedVideoEvent.Failed) Game.TikTokAnalytics.EndAd(tdRequest, false, true);
					if (evt == RewardedVideoEvent.Closed) Game.TikTokAnalytics.EndAd(tdRequest, false);
					originalEvent?.Invoke(evt);
				}
			};
			// Grant the reward immediately in Editor mode.
			if (ShouldSimulateRewardedReward())
			{
				Debug.Log("[AdsManager] Simulated a successful rewarded ad and granted the reward.");
				s_timeSinceLastRewardedVideo = 0f;
				try {
					onEvent?.Invoke(RewardedVideoEvent.Opened);
					onEvent?.Invoke(RewardedVideoEvent.Rewarded);
				} finally { onEvent?.Invoke(RewardedVideoEvent.Closed); }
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
				try { if (gotReward) onEvent?.Invoke(RewardedVideoEvent.Rewarded); }
				finally { onEvent?.Invoke(RewardedVideoEvent.Closed); }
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
				try { onEvent?.Invoke(RewardedVideoEvent.Failed); }
				finally { onEvent?.Invoke(RewardedVideoEvent.Closed); }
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
					// Editor and some SDKs send only the success callback.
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
				Debug.LogWarning("[AdsManager] Rewarded ad callback timed out.");
				onTimeoutFail();
			}
		}

		public static bool isRewardedVideoPlacementCapped(string placementid)
		{
			return false;
		}

		/// <summary>
		/// Show a native ad. Some platforms, including Douyin, use an interstitial.
		/// </summary>
		public static void ShowNative(NativeType nativeType = NativeType.Other)
		{
			if (!Game.TikTokRuntimeConfig.AdsAllowed) return;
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
			if (!Game.TikTokRuntimeConfig.AdsAllowed) return;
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
