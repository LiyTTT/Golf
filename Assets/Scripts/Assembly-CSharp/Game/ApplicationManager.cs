using System;
using System.Collections;
using System.Globalization;
using AdsManagement;
using Game.Scene;
using Game.Types;
using Game.UI;
using I2.Loc;
using PaperPlaneTools;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game
{
	[DisallowMultipleComponent]
	public partial class ApplicationManager : MonoBehaviour
	{
		public class GlobalParams : ILocalizationParamsManager
		{
			public string GetParameterValue(string Param)
			{
				switch (Param)
				{
				case "WEEKLY_PRICE":
				{
					string text = PurchasingManager.getProductPriceString("com.gpp.golforbit.weeklypremiumsubscription2");
					if (text == null)
					{
						text = ((!ShouldAskConsent()) ? "$7.99" : "€8,49");
					}
					return text;
				}
				case "new_planet":
				{
					int nextWorld = datas.selectedWorldId + 1;
					if (assets.planets == null || assets.planets.Length == 0)
					{
						return string.Empty;
					}
					if (nextWorld < 0 || nextWorld >= assets.planets.Length)
					{
						nextWorld = assets.planets.Length - 1;
					}
					return LocalizationManager.GetTermTranslation(assets.planets[nextWorld].name);
				}
				case "leaving_planet":
				{
					int worldId = datas.selectedWorldId;
					if (assets.planets == null || assets.planets.Length == 0)
					{
						return string.Empty;
					}
					if (worldId < 0 || worldId >= assets.planets.Length)
					{
						worldId = 0;
					}
					return LocalizationManager.GetTermTranslation(assets.planets[worldId].name);
				}
				case "distance_unit_abreviation":
					return LocalizationManager.GetTermTranslation("distance_unit_abreviation");
				default:
					return null;
				}
			}
		}

		public class GPGAdsDelegate : GPCManager.GPCDelegate
		{
		public void SdkReady()
		{
			isGpgCrossPromoReady = true;
			if (singleton.m_gpcManager != null)
			{
				CreatePlacements();
			}
		}

			public void PlacementReady(GPCPlacement readyPlacement)
			{
				Debug.Log("Placement " + readyPlacement.GetName() + " is ready");
			}

			public void WillShowAd(GPCPlacement placement)
			{
				Debug.Log("Ad " + placement.GetName() + " will be displayed");
				if (singleton.m_interstitialCallback != null)
				{
					singleton.m_interstitialCallback(InterstitialEvent.Opened);
				}
			}

			public void DidShowAd(GPCPlacement placement)
			{
				Debug.Log("Ad " + placement.GetName() + " is displayed");
				if (singleton.m_interstitialCallback != null)
				{
					singleton.m_interstitialCallback(InterstitialEvent.Closed);
				}
				AdsManager.ResetTimer();
			}

			public void DidClickOnAd(GPCPlacement placement)
			{
				Debug.Log("User clicked on ad " + placement.GetName());
				if (singleton.m_interstitialCallback != null)
				{
					singleton.m_interstitialCallback(InterstitialEvent.Closed);
				}
				AdsManager.ResetTimer();
			}

			public void DidCloseAd(GPCPlacement placement)
			{
				Debug.Log("User cancelled ad " + placement.GetName());
				if (singleton.m_interstitialCallback != null)
				{
					singleton.m_interstitialCallback(InterstitialEvent.Closed);
				}
				AdsManager.ResetTimer();
			}
		}

		[SerializeField]
		private GameConfig m_gameConfig;

		[SerializeField]
		private GameAssets m_gameAssets;

		[SerializeField]
		private GameDatas m_gameDatas;

		[SerializeField]
		private RateBoxPrefabScript m_rateBoxPrefab;

		[SerializeField]
		private GPCManager m_gpcManager;

		public static Action<bool> onNetworkReachabilityChange;

		private static readonly string[] gdpr_zones = new string[30]
		{
			"AT", "BE", "BG", "CH", "CY", "CZ", "DE", "DK", "EE", "ES",
			"FI", "FR", "GR", "HR", "HU", "IE", "IT", "LT", "LU", "LV",
			"MT", "NL", "PL", "PT", "RO", "SE", "SI", "SK", "UK", "GB"
		};

		private bool m_purchasingInitialised;

		private bool lastNetworkReachable;

		private GPCPlacement m_gameEndPlacement;

		private GPCPlacement m_gameEndSquarePlacement;

		private Action<InterstitialEvent> m_interstitialCallback;

		private static ApplicationManager singleton { get; set; }

		public static bool isInitialized
		{
			get
			{
				return singleton != null;
			}
		}

		public static ASceneManager currentSceneManager { get; private set; }

		public static bool networkReachable
		{
			get
			{
				return Application.internetReachability != NetworkReachability.NotReachable;
			}
		}

		public static bool isAnalyticsEnabled
		{
			get
			{
				return config.application.enableAnalytics;
			}
		}

		public static string applicationVersion
		{
			get
			{
				return config.application.version;
			}
		}

		public static GameDatas datas
		{
			get
			{
				return singleton.m_gameDatas;
			}
		}

		public static GameConfig config
		{
			get
			{
				return singleton.m_gameConfig;
			}
		}

		public static GameAssets assets
		{
			get
			{
				return singleton.GetActiveGameAssets();
			}
		}

		public static string currentScene
		{
			get
			{
				return SceneManager.GetActiveScene().name;
			}
		}

		public static bool playerLostVIP { get; private set; }

		/// <summary>Remember the selected golfer before starting an ad-supported trial.</summary>
		public static int characterIdBeforePremiumTry { get; private set; }

		public static bool wasPremiumBeforeCharacterTry { get; private set; }

		public static bool hasPremiumCharacterTry { get; private set; }

		public static bool freeTryTargetIsPremium { get; private set; }

		public static bool isAdsEnabled
		{
			get
			{
				return config.application.enableAds && TikTokRuntimeConfig.AdsAllowed;
			}
		}

		public static int canWatchInterstitial
		{
			get
			{
				if (!isAdsEnabled)
				{
					return 0;
				}
				if (datas.noAds)
				{
					return 0;
				}
				if (datas.vip)
				{
					return 0;
				}
				if (datas.lifetimeShots <= config.ads.lifeTimeShotBeforeInterstitial)
				{
					return 0;
				}
				if (AdsManager.timeSinceLastInterstitial > 0f)
				{
					if (AdsManager.timeSinceLastInterstitial < config.ads.delayBetweenInterstitials)
					{
						return 0;
					}
					if (config.ads.isFirstInterstitial && AdsManager.timeSinceLastInterstitial < config.ads.delayFirstInterstitial)
					{
						return 0;
					}
				}
				else if (AdsManager.timeSinceLastInterstitial < 0f && Time.realtimeSinceStartup < config.ads.delayFirstInterstitial)
				{
					return 0;
				}
				if (AdsManager.haveAdAgent && AdsManager.isInterstitialReady())
				{
					return 1;
				}
				if (isGpgCrossPromoReady && singleton.m_gpcManager.IsReady())
				{
					return 2;
				}
				return 0;
			}
		}

		public static bool canWatchRewardedVideo
		{
			get
			{
				if (!TikTokRuntimeConfig.AdsAllowed) return false;
				// Simulate ad availability and rewards in Editor mode.
				if (AdsManager.ShouldSimulateRewardedReward())
				{
					return true;
				}
				if (!isAdsEnabled)
				{
					return false;
				}
				if (!AdsManager.haveAdAgent)
				{
					return false;
				}
				return AdsManager.isRewardedVideoAvailable();
			}
		}

		public static CultureInfo currentCulture { get; } = CultureInfo.GetCultureInfo("en-US");

		public static Language language
		{
			get
			{
				return datas.language;
			}
			set
			{
				datas.language = value;
			}
		}

		public static bool utcInitialized { get; set; }

		public static uint lastUtcLaunchTime { get; private set; }

		public static uint utcLaunchTime { get; private set; }

		public static uint utcTime
		{
			get
			{
				return utcLaunchTime + (uint)Time.realtimeSinceStartup;
			}
		}

		public static uint utcTomorrow { get; private set; }

		public static bool newDay { get; set; }

		public static bool isPurchasingEnabled
		{
			get
			{
				return config.application.enablePurchasing;
			}
		}

		public static bool isFacebookEnabled
		{
			get
			{
				// Facebook SDK removed from project.
				return false;
			}
		}

		public static bool isGpgCrossPromoReady { get; private set; }

		public static GPCManager gpcManager
		{
			get
			{
				return singleton.m_gpcManager;
			}
		}

		public static bool ShouldAskConsent()
		{
			string region = PreciseLocale.GetRegion();
			return Array.IndexOf(gdpr_zones, region) >= 0;
		}

		private void Awake()
		{
			if (singleton != null)
			{
				UnityEngine.Object.Destroy(base.gameObject);
				return;
			}
			singleton = this;
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			SceneManager.sceneLoaded += OnSceneLoaded;
			ASceneManager.onSceneReady += OnSceneReady;
			LoadingScreen.Show();
			LoadingScreen.ShowSplashScreen();
			LoadingScreen.HideSplashScreen();
			LocalizationManager.ParamManagers.Add(new GlobalParams());
			if (config.application.enableRemoteSettings && Application.isEditor)
			{
				singleton.m_gameConfig = UnityEngine.Object.Instantiate(config);
			}
			config.Inititialize();
#if !(UNITY_WEBGL && WEB_TIKTOK)
			if (m_gpcManager != null && (Application.platform != RuntimePlatform.Android || !AdsManager.ShouldSimulateRewardedReward()))
			{
				m_gpcManager.Init(new GPGAdsDelegate());
			}
#endif
		}

		public static IEnumerator ContinueLoading()
		{
			yield return singleton.Load();
		}

		private IEnumerator Load()
		{
			if (isPurchasingEnabled)
			{
				PurchasingManager.Initialize(OnPurchasingManagerInitializationComplete, OnProductBought);
			}
			if (!m_purchasingInitialised && networkReachable)
			{
				yield return null;
			}
			m_rateBoxPrefab.minCustomEventsCount = RemoteSettings.GetInt("ratebox_shot_count", 11);
			m_rateBoxPrefab.postponeCooldownInHours = RemoteSettings.GetInt("ratebox_time_between_show", 8);
			m_rateBoxPrefab.delayAfterLaunchInHours = (float)RemoteSettings.GetInt("ratebox_time_before_show", 2) / 60f;
			m_rateBoxPrefab.Init();
			if (isAdsEnabled)
			{
				AdsManager.Initialize();
			}
			if (isAnalyticsEnabled)
			{
				BaseTenjin instance = Tenjin.getInstance("Q2VWXVRY1DWGVPZGTJENMPVHXEJAFQRX");
				instance.Connect();
				instance.OptIn();
			}
			datas.sessionCount++;
			datas.LoadSettings();
			Application.targetFrameRate = config.application.targetFrameRate;
			QualitySettings.vSyncCount = 1;
			Time.fixedDeltaTime = 1f / (float)Application.targetFrameRate;
			// Use local UTC as launch baseline (remote timestamp host removed).
			DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			utcLaunchTime = (uint)(DateTime.UtcNow - epoch).TotalSeconds;
			lastUtcLaunchTime = datas.lastApplicationLaunchTime;
			datas.lastApplicationLaunchTime = utcLaunchTime;
			utcTomorrow = (uint)(new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, DateTime.UtcNow.Day, 0, 0, 0, DateTimeKind.Utc).AddDays(1.0) - epoch).TotalSeconds;
			utcInitialized = true;
		}

		private void OnApplicationPause(bool pause)
		{
			if (!pause && Application.isPlaying && isAnalyticsEnabled)
			{
				BaseTenjin instance = Tenjin.getInstance("Q2VWXVRY1DWGVPZGTJENMPVHXEJAFQRX");
				instance.Connect();
			}
		}

		private void OnDestroy()
		{
			try { SaveGameDatas(); }
			finally { ReleaseSeasonalGameAssets(); }
		}

		public static void SetCurrentSceneManager(ASceneManager current)
		{
			currentSceneManager = current;
		}

		public static void LoadScene(ASceneManager.Scene scene)
		{
			LoadScene(scene.ToString());
		}

		private static void LoadScene(string name)
		{
			SaveGameDatas();
			LoadingScreen.Show(string.Empty);
			SceneManager.LoadSceneAsync(name);
		}

		public static void MuteSound()
		{
			assets.audioMixer.SetFloat("Master", -80f);
		}

		public static void UnMuteSound()
		{
			assets.audioMixer.SetFloat("Master", (!singleton.m_gameDatas.isSoundActive) ? (-80f) : 0f);
		}

		private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode)
		{
			if (mode == LoadSceneMode.Additive)
			{
			}
		}

		private void OnSceneReady()
		{
			LoadingScreen.Hide();
		}

		public static void SaveGameDatas()
		{
			datas.SaveDatas();
		}

		public static void Quit()
		{
			Application.Quit();
		}

		private IEnumerator CheckForAdBanner()
		{
			while (!AdsManager.isRewardedVideoAvailable())
			{
				yield return new WaitForSeconds(5f);
			}
			while (base.isActiveAndEnabled && !AdsManager.haveVisibleBanner && !datas.noAds)
			{
				switch (config.ads.banner)
				{
				case GameConfig.AdsSettings.Banner.Bottom:
					AdsManager.ShowBannerBottom(config.ads.useSmartBanner);
					break;
				case GameConfig.AdsSettings.Banner.Top:
					AdsManager.ShowBannerTop(config.ads.useSmartBanner);
					break;
				}
				if (!base.isActiveAndEnabled || AdsManager.haveVisibleBanner || datas.noAds)
				{
					break;
				}
				yield return new WaitForSeconds(10f);
			}
		}

		private IEnumerator CheckNetworkReachability()
		{
			WaitForSeconds checkTime = new WaitForSeconds(1f);
			while (true)
			{
				if (lastNetworkReachable != networkReachable)
				{
					lastNetworkReachable = networkReachable;
					if (onNetworkReachabilityChange != null)
					{
						onNetworkReachabilityChange(networkReachable);
					}
				}
				yield return checkTime;
			}
		}

		private static void OnPurchasingManagerInitializationComplete(bool isInitialized)
		{
			singleton.m_purchasingInitialised = true;
			if (isInitialized)
			{
				CheckVIP();
			}
		}

		private static void CheckVIP()
		{
			bool vip = datas.vip;
			datas.vip = PurchasingManager.isSubscriptionActive("com.gpp.golforbit.weeklypremiumsubscription2") || PurchasingManager.isSubscriptionActive("com.gpp.golforbit.monthlypremiumsubscription2") || PurchasingManager.isSubscriptionActive("com.gpp.golforbit.yearlypremiumsubscription2");
			if (!datas.vip)
			{
				if (vip)
				{
					playerLostVIP = true;
				}
				if (datas.isSelectedCharacterPremium && !datas.vip)
				{
					EndCharacterFreeTry(true);
				}
				else if (hasPremiumCharacterTry && !datas.vip)
				{
					EndCharacterFreeTry(true);
				}
				if (datas.selectedBallId == 1 && datas.GetBallCount(datas.selectedBallId) == 0)
				{
					datas.selectedBallId = 0;
				}
			}
			else if (!vip && datas.selectedBallId == 0)
			{
				datas.selectedBallId = 1;
			}
			datas.SaveDatas();
		}

		public static void BeginPremiumCharacterTry(int premiumCharacterId)
		{
			BeginCharacterFreeTry(premiumCharacterId, true);
		}

		public static void BeginCharacterFreeTry(int characterId, bool isPremium)
		{
			if (TikTokRuntimeConfig.IsActive) {
				if (CanTryGolfer(characterId, isPremium)) { s_trialExpiredNotice = false; GolferTrial.Begin(characterId, isPremium, TrialShotCount); }
				return;
			}
			if (!hasPremiumCharacterTry)
			{
				characterIdBeforePremiumTry = datas.selectedCharacterId;
				wasPremiumBeforeCharacterTry = datas.isSelectedCharacterPremium && datas.vip;
				if (datas.isSelectedCharacterPremium && !datas.vip)
				{
					characterIdBeforePremiumTry = 0;
					wasPremiumBeforeCharacterTry = false;
				}
				else if (!datas.isSelectedCharacterPremium && !datas.IsCharacterUnlocked(datas.selectedCharacterId))
				{
					characterIdBeforePremiumTry = 0;
					wasPremiumBeforeCharacterTry = false;
				}
			}
			hasPremiumCharacterTry = true;
			freeTryTargetIsPremium = isPremium;
			datas.selectedCharacterId = characterId;
			datas.isSelectedCharacterPremium = isPremium;
			datas.SaveDatas();
		}

		public static bool EndPremiumCharacterTry(bool force = false)
		{
			return EndCharacterFreeTry(force);
		}

		/// <summary>
		/// Restore the selected golfer after the trial.
		/// </summary>
		public static bool EndCharacterFreeTry(bool force = false)
		{
			if (TikTokRuntimeConfig.IsActive || GolferTrial.Active) {
				if (force) { bool active = GolferTrial.Active; GolferTrial.Cancel(); NormalizeOwnedGolferSelection(); return active; }
				return FinishGolferTrialRound();
			}
			if (!force && !hasPremiumCharacterTry)
			{
				return false;
			}
			if (!hasPremiumCharacterTry && !force)
			{
				return false;
			}
			// Keep permanently unlocked VIP golfers after the trial.
			if (datas.vip && datas.isSelectedCharacterPremium && freeTryTargetIsPremium && !hasPremiumCharacterTry)
			{
				return false;
			}
			if (datas.vip && freeTryTargetIsPremium && wasPremiumBeforeCharacterTry)
			{
				hasPremiumCharacterTry = false;
				return false;
			}
			int restoreId = characterIdBeforePremiumTry;
			bool restorePremium = wasPremiumBeforeCharacterTry && datas.vip;
			if (restorePremium)
			{
				if (assets.premiumGolfers == null || restoreId < 0 || restoreId >= assets.premiumGolfers.Length)
				{
					restoreId = 0;
					restorePremium = false;
				}
			}
			else if (assets.golfers == null || restoreId < 0 || restoreId >= assets.golfers.Length || !datas.IsCharacterUnlocked(restoreId))
			{
				restoreId = 0;
				restorePremium = false;
			}
			datas.selectedCharacterId = restoreId;
			datas.isSelectedCharacterPremium = restorePremium;
			hasPremiumCharacterTry = false;
			freeTryTargetIsPremium = false;
			datas.SaveDatas();
			return true;
		}

		public static void CancelPremiumCharacterTryFlag()
		{
			GolferTrial.Cancel();
			s_trialExpiredNotice = false;
			hasPremiumCharacterTry = false;
			freeTryTargetIsPremium = false;
		}

		private static void OnProductBought(string productId)
		{
			switch (productId)
			{
			case "com.gpp.gosmalliap":
				datas.diamonds += config.game.iap.handfullOfGemsAmount;
				SaveGameDatas();
				AnalyticsManager.NewDesignEvent("1.99_bought", false, true);
				AnalyticsManager.NewDesignEvent("IAP", "type", "1.99_bought");
				break;
			case "com.gpp.gomediumiap":
				datas.diamonds += config.game.iap.pileOfGems;
				SaveGameDatas();
				AnalyticsManager.NewDesignEvent("4.99_bought", false, true);
				AnalyticsManager.NewDesignEvent("IAP", "type", "4.99_bought");
				break;
			case "com.gpp.gobigiap":
				datas.diamonds += config.game.iap.cupOfGemsAmount;
				SaveGameDatas();
				AnalyticsManager.NewDesignEvent("9.99_bought", false, true);
				AnalyticsManager.NewDesignEvent("IAP", "type", "9.99_bought");
				break;
			case "com.gpp.gogiganticiap":
				datas.diamonds += config.game.iap.chestOfGemsAmount;
				SaveGameDatas();
				AnalyticsManager.NewDesignEvent("49.99_bought", false, true);
				AnalyticsManager.NewDesignEvent("IAP", "type", "49.99_bought");
				break;
			case "com.gpp.golforbit.weeklypremiumsubscription2":
				UnlockVIP("weekly_sub");
				break;
			case "com.gpp.golforbit.monthlypremiumsubscription2":
				UnlockVIP("monthly_sub");
				break;
			case "com.gpp.golforbit.yearlypremiumsubscription2":
				UnlockVIP("yearly_sub");
				break;
			}
		}

		private static void UnlockVIP(string subscriptionDuration)
		{
			datas.vip = true;
			if (datas.selectedBallId == 0)
			{
				datas.selectedBallId = 1;
			}
			SaveGameDatas();
			AnalyticsManager.NewDesignEvent(subscriptionDuration, false, true);
			AnalyticsManager.NewDesignEvent("IAP", "type", subscriptionDuration);
		}

		/// <summary>
		/// Unlock VIP benefits through a rewarded ad, including the Golden Ball, ad removal, and VIP golfers.
		/// </summary>
		public static void GrantVipFromRewarded()
		{
			UnlockVIP("rewarded_video");
		}

		private static void OnFacebookInitialized()
		{
		}

		private static void OnFacebookHideUnity(bool isGameShown)
		{
		}

		public static void CreatePlacements()
		{
			singleton.m_gameEndPlacement = singleton.m_gpcManager.CreateFullscreenPlacement("gameend");
			singleton.m_gameEndSquarePlacement = singleton.m_gpcManager.CreateSquareVideoPlacement("homescreen_square");
		}

		public static bool ShowCrossPromoInterstitial(Action<InterstitialEvent> onEvent)
		{
			return singleton.ShowCrossPromoInternal(onEvent);
		}

		public bool ShowCrossPromoInternal(Action<InterstitialEvent> onEvent)
		{
			m_interstitialCallback = onEvent;
			return m_gpcManager.ShowInterstitial(m_gameEndPlacement);
		}

		public static GPCPlacement.SquareInfos ShowSquareVideo()
		{
			return singleton.ShowSquareVideoInternal();
		}

		private GPCPlacement.SquareInfos ShowSquareVideoInternal()
		{
			if (m_gameEndSquarePlacement == null)
			{
				return null;
			}
			return m_gpcManager.GetSquareVideoInfos(m_gameEndSquarePlacement);
		}
	}
}
