using System;
using AdsManagement;
using LBT.AdFrame;

namespace Game
{
	public static class AdsManager
	{
		public static bool isInitialized
		{
			get
			{
				return AdsManagement.AdsManager.isInitialized;
			}
		}

		public static bool haveAdAgent
		{
			get
			{
				return AdsManagement.AdsManager.haveAdAgent;
			}
		}

		public static bool haveVisibleBanner
		{
			get
			{
				return AdsManagement.AdsManager.haveVisibleBanner;
			}
		}

		public static float timeSinceLastInterstitial
		{
			get
			{
				return AdsManagement.AdsManager.timeSinceLastInterstitial;
			}
		}

		public static float timeSinceLastRewardedVideo
		{
			get
			{
				return AdsManagement.AdsManager.timeSinceLastRewardedVideo;
			}
		}

		public static bool isTabletFormat
		{
			get
			{
				return AdsManagement.AdsManager.isTabletFormat;
			}
		}

		private static Action<InterstitialEvent> interstitialCallback { get; set; }

		private static Action<RewardedVideoEvent> rewardedVideoCallback { get; set; }

		public static bool isInterstitialReady()
		{
			return AdsManagement.AdsManager.isInterstitialReady();
		}

		public static bool isRewardedVideoAvailable()
		{
			return AdsManagement.AdsManager.isRewardedVideoAvailable();
		}

		public static bool ShouldSimulateRewardedReward()
		{
			return AdsManagement.AdsManager.ShouldSimulateRewardedReward();
		}

		public static void Initialize()
		{
			if (AdsManagement.AdsManager.isInitialized)
			{
				return;
			}
			AdsManagement.AdsManager.Initialize();
			ApplicationManager.config.ads.isFirstInterstitial = true;
			AdsManagement.AdsManager.onBannerEvent += OnBannerEvent;
		}

		public static void ShowNative(NativeType nativeType = NativeType.Other)
		{
			AdsManagement.AdsManager.ShowNative(nativeType);
		}

		public static void ShowInterstitial(Action<InterstitialEvent> onEvent)
		{
			if (ApplicationManager.config.ads.isFirstInterstitial)
			{
				ApplicationManager.config.ads.isFirstInterstitial = false;
			}
			interstitialCallback = onEvent;
			AdsManagement.AdsManager.ShowInterstitial(OnInterstitialEvent);
		}

		public static void ShowInterstitial(string placementId, Action<InterstitialEvent> onEvent)
		{
			interstitialCallback = onEvent;
			AdsManagement.AdsManager.ShowInterstitial(placementId, OnInterstitialEvent);
		}

		public static bool isInterstitialPlacementCapped(string placementid)
		{
			return AdsManagement.AdsManager.isInterstitialPlacementCapped(placementid);
		}

		private static void OnInterstitialEvent(InterstitialEvent AdEvent)
		{
			switch (AdEvent)
			{
			case InterstitialEvent.Opened:
				ApplicationManager.MuteSound();
				break;
			case InterstitialEvent.Closed:
				ApplicationManager.UnMuteSound();
				break;
			}
			interstitialCallback(AdEvent);
		}

		public static void ShowRewardedVideo(Action<RewardedVideoEvent> onEvent)
		{
			rewardedVideoCallback = onEvent;
			AdsManagement.AdsManager.ShowRewardedVideo(OnRewardedVideoEvent);
		}

		public static void ShowRewardedVideo(string placementId, Action<RewardedVideoEvent> onEvent)
		{
			rewardedVideoCallback = onEvent;
			AdsManagement.AdsManager.ShowRewardedVideo(placementId, OnRewardedVideoEvent);
		}

		public static bool isRewardedVideoPlacementCapped(string placementid)
		{
			return AdsManagement.AdsManager.isRewardedVideoPlacementCapped(placementid);
		}

		private static void OnRewardedVideoEvent(RewardedVideoEvent AdEvent)
		{
			switch (AdEvent)
			{
			case RewardedVideoEvent.Opened:
				ApplicationManager.MuteSound();
				break;
			case RewardedVideoEvent.Closed:
				ApplicationManager.UnMuteSound();
				break;
			}
			rewardedVideoCallback(AdEvent);
		}

		public static void ShowBannerBottom(bool smartBanner = false)
		{
			AdsManagement.AdsManager.ShowBannerBottom(smartBanner);
		}

		public static void ShowBannerBottom(string placementId, bool smartBanner = false)
		{
			AdsManagement.AdsManager.ShowBannerBottom(placementId, smartBanner);
		}

		public static void ShowBannerTop(bool smartBanner = false)
		{
			AdsManagement.AdsManager.ShowBannerTop(smartBanner);
		}

		public static void ShowBannerTop(string placementId, bool smartBanner = false)
		{
			AdsManagement.AdsManager.ShowBannerTop(placementId, smartBanner);
		}

		public static void HideBanner()
		{
			AdsManagement.AdsManager.HideBanner();
		}

		public static void ResetTimer()
		{
			AdsManagement.AdsManager.ResetTimer();
		}

		private static void OnBannerEvent(BannerEvent AdEvent)
		{
			switch (AdEvent)
			{
			case BannerEvent.Loaded:
				break;
			case BannerEvent.LoadFailed:
				break;
			case BannerEvent.Clicked:
				break;
			case BannerEvent.Dismissed:
				break;
			}
		}
	}
}
