using System;
using UnityEngine;

namespace Game
{
	[CreateAssetMenu(fileName = "GameConfig", menuName = "Game/GameConfig", order = 1)]
	public class GameConfig : ScriptableObject
	{
		[Serializable]
		public class ApplicationConfig
		{
			public string version = "1.0";

			public int targetFrameRate = 60;

			public int splashScreenDuration;

			public bool enableRemoteSettings;

			public bool enablePurchasing;

			public bool enableAnalytics;

			public bool enableAds;

			public bool enableFacebook;

			public bool enableAmplitude;
		}

		[Serializable]
		public sealed class AdsSettings
		{
			public enum Banner
			{
				None = 0,
				Bottom = 1,
				Top = 2
			}

			[Min(0f)]
			public float delayFirstInterstitial;

			[Min(0f)]
			public float delayBetweenInterstitials;

			[Min(0f)]
			public int lifeTimeShotBeforeInterstitial;

			public bool isFirstInterstitial = true;

			public Banner banner;

			public bool useSmartBanner;
		}

		[Serializable]
		public sealed class GameSettings
		{
			[Serializable]
			public enum WheelGiftType
			{
				Diamond = 0,
				Gold = 1,
				GoldenBall = 2,
				RedBall = 3,
				BlueBall = 4,
				VioletBall = 5,
				OrangeBall = 6
			}

			[Serializable]
			public class BallsCost
			{
				public int coinsPrice;

				public int gemPrice;

				public bool useVideo;
			}

			[Serializable]
			public class PriceMultiplier
			{
				public int startLevel;

				public float multiplier;
			}

			[Serializable]
			public class PowerBonuses
			{
				public int startLevel;

				public float bonus;
			}

			[Serializable]
			public class JackpotGain
			{
				public int chance;

				public int multiplier;
			}

			[Serializable]
			public class IAP
			{
				public int handfullOfGemsAmount = 200;

				public int pileOfGems = 600;

				public int cupOfGemsAmount = 1500;

				public int chestOfGemsAmount = 10000;
			}

			[Serializable]
			public class WheelGift
			{
				public WheelGiftType type;

				public int amount;
			}

			public float baseCoinMultiplier = 0.2f;

			public BallsCost[] ballCosts;

			public float worldDifficultyMultiplier = 1.25f;

			public int worldEndedGoldMultiplier = 3;

			public float[] characterUnlockDistance;

			public int upgradeBasePrice = 50;

			public PriceMultiplier[] priceMultipliers;

			public float powerBase = 75f;

			public float powerPerLevel = 2.5f;

			public float powerLevelMultiplier = 0.8f;

			public PowerBonuses[] powerBonuses;

			public float minBounciness = 0.1f;

			public float maxBounciness = 0.8f;

			public int gamesForJackpot = 10;

			public JackpotGain[] jackpotMultipliers;

			public int[] holescoreMultipliers;

			public int puttType;

			public int planetDifficulty = 1;

			public float moneyMultiplier = 1f;

			public float upgradePriceMultiplier = 1f;

			public float upgradeValueMultiplier = 1f;

			public float ballSqrSpeedToDestroyObstacles = 100f;

			public float minPerfectAngle = 28f;

			public float maxPerfectAngle = 34f;

			public IAP iap;

			public WheelGift[] wheelGifts;

			public bool enableStartAnimation;

			public bool testOldUI = true;

			public int GetJackpotMultiplier(int randValue)
			{
				int num = 0;
				for (int i = 0; i < jackpotMultipliers.Length; i++)
				{
					num += jackpotMultipliers[i].chance;
					if (randValue < num)
					{
						return jackpotMultipliers[i].multiplier;
					}
				}
				return jackpotMultipliers[0].multiplier;
			}

			public int GetUpgradePrice(int level)
			{
				if (TikTokRuntimeConfig.IsActive)
				{
					return TikTokRuntimeConfig.Current.GetUpgradePrice(level, upgradePriceMultiplier);
				}
				// Each level uses the last price tier whose startLevel it has reached.
				// (The old code indexed with powerBonuses and skipped the first tier.)
				float num = upgradeBasePrice;
				int num2 = 0;
				for (int i = 0; i < level; i++)
				{
					while (num2 < priceMultipliers.Length - 1 && i >= priceMultipliers[num2 + 1].startLevel)
					{
						num2++;
					}
					num *= priceMultipliers[num2].multiplier;
				}
				return Mathf.RoundToInt(num * upgradePriceMultiplier);
			}

			public float GetPower(int level)
			{
				float num = powerBase;
				for (int i = 0; i < level; i++)
				{
					num += powerPerLevel;
					num += (float)level * powerLevelMultiplier;
				}
				return num * upgradeValueMultiplier;
			}

			public float GetBonusPower(int level)
			{
				float num = 0f;
				for (int i = 0; i < level; i++)
				{
					num += powerPerLevel;
					num += (float)level * powerLevelMultiplier;
				}
				return num * upgradeValueMultiplier;
			}

			public float GetBounciness(int level)
			{
				return minBounciness + (-1f / Mathf.Pow(Mathf.Exp(level), 0.1f) + 1f) * (maxBounciness - minBounciness);
			}
		}

		public ApplicationConfig application;

		public AdsSettings ads;

		[SerializeField]
		private TikTokInterstitialSettings m_tikTokInterstitials = new TikTokInterstitialSettings();

		private TikTokInterstitialSettings m_tikTokInterstitialOverride;

		public TikTokInterstitialSettings TikTokInterstitials => TikTokRuntimeConfig.IsActive
			? TikTokRuntimeConfig.Interstitials : m_tikTokInterstitialOverride ?? m_tikTokInterstitials;

		public void ApplyTikTokInterstitialSettings(TikTokInterstitialSettings settings)
		{
			m_tikTokInterstitialOverride = settings?.Copy();
		}

		public GameSettings game;

		public Action onDataLoaded;

		public void Inititialize()
		{
			if (application.enableRemoteSettings)
			{
				RemoteSettings.Updated += OnRemoteSettingsUpdate;
			}
		}

		private void OnDisable()
		{
			if (application.enableRemoteSettings)
			{
				RemoteSettings.Updated -= OnRemoteSettingsUpdate;
			}
		}

		public void LoadData()
		{
			game.puttType = RemoteSettings.GetInt("putt_type", 0);
			game.planetDifficulty = RemoteSettings.GetInt("planet_difficulty", 0);
			game.moneyMultiplier = RemoteSettings.GetFloat("money_earning_multiplier", 3f);
			game.upgradePriceMultiplier = RemoteSettings.GetFloat("stat_upgrade_price_multiplier", 1f);
			game.upgradeValueMultiplier = RemoteSettings.GetFloat("stat_upgrade_value_multiplier", 1f);
			ads.delayBetweenInterstitials = RemoteSettings.GetInt("interstitials_frequecy", 30);
			ads.lifeTimeShotBeforeInterstitial = RemoteSettings.GetInt("interstitials_lifetime_shots", 2);
			ads.delayFirstInterstitial = RemoteSettings.GetInt("interstitials_time_after_start", 0);
			application.enableAmplitude = RemoteSettings.GetBool("use_amplitude", true);
			switch (RemoteSettings.GetInt("ad_cohort", -1))
			{
			case -1:
				Amplitude.Instance.unsetUserProperty("ads_type");
				break;
			case 0:
				Amplitude.Instance.setUserProperty("ads_type", "agressive");
				break;
			case 1:
				Amplitude.Instance.setUserProperty("ads_type", "medium");
				break;
			case 2:
				Amplitude.Instance.setUserProperty("ads_type", "friendly");
				break;
			}
			switch (RemoteSettings.GetInt("progression_cohort", -1))
			{
			case -1:
				Amplitude.Instance.unsetUserProperty("progression");
				break;
			case 0:
				Amplitude.Instance.setUserProperty("progression", "fast");
				break;
			case 1:
				Amplitude.Instance.setUserProperty("progression", "slow");
				break;
			}
			switch (RemoteSettings.GetInt("putt_cohort", -1))
			{
			case -1:
				Amplitude.Instance.unsetUserProperty("putt_type");
				break;
			case 0:
				Amplitude.Instance.setUserProperty("putt_type", "curve");
				break;
			case 1:
				Amplitude.Instance.setUserProperty("putt_type", "line");
				break;
			}
			switch (RemoteSettings.GetInt("planet_cohort", -1))
			{
			case -1:
				Amplitude.Instance.unsetUserProperty("planet_difficulty");
				break;
			case 0:
				Amplitude.Instance.setUserProperty("planet_difficulty", "easy");
				break;
			case 1:
				Amplitude.Instance.setUserProperty("planet_difficulty", "medium");
				break;
			case 2:
				Amplitude.Instance.setUserProperty("planet_difficulty", "hard");
				break;
			}
		}

		private void OnRemoteSettingsUpdate()
		{
			Debug.Log("GameConfig - OnRemoteSettingsUpdate()");
			if (onDataLoaded != null)
			{
				onDataLoaded();
			}
		}
	}
}
