using System;
using Game.UI;
using UnityEngine;

namespace Game
{
	/// <summary>
	/// D0 economy rules: daily caps for rewarded rewards, first free upgrade,
	/// recent shot income and offline earnings. Values match doc 06/07.
	/// </summary>
	public static class EconomyRules
	{
		// Rewarded "get coins": reward = next cheapest upgrade price x N.
		public static int RewardedCoinUpgradeMultiplier => TikTokRuntimeConfig.IsActive ? TikTokRuntimeConfig.Current.Int("rewarded.coin_plus.reward_x_next_upgrade_cost") : 2;
		public static int RewardedCoinMin => TikTokRuntimeConfig.IsActive ? TikTokRuntimeConfig.Current.Int("rewarded.coin_plus.min_amount") : 200;
		public static int RewardedCoinDailyCap => TikTokRuntimeConfig.IsActive ? TikTokRuntimeConfig.Current.Int("rewarded.coin_plus.daily_cap") : 10;

		// Rewarded "get gems".
		public static int RewardedDiamondDailyCap => TikTokRuntimeConfig.IsActive ? TikTokRuntimeConfig.Current.Int("rewarded.gem_plus.daily_cap") : 5;
		public static int RewardedDiamondAmount => TikTokRuntimeConfig.IsActive ? TikTokRuntimeConfig.Current.Int("rewarded.gem_plus.amount") : 500;

		// Rewarded free upgrade when coins are short, per stat per day.
		public static int FreeUpgradeDailyCapPerStat => TikTokRuntimeConfig.IsActive ? TikTokRuntimeConfig.Current.Int("rewarded.free_upgrade.daily_cap_per_stat") : 5;

		// Offline earnings: coins per minute = recent average shot coins x rate.
		public static float OfflineMinMinutes => TikTokRuntimeConfig.IsActive ? TikTokRuntimeConfig.Current.Number("offline.min_minutes") : 5;
		public static float OfflineMaxHours => TikTokRuntimeConfig.IsActive ? TikTokRuntimeConfig.Current.Number("offline.max_hours") : 2;
		public static float OfflineRatePerMinute => TikTokRuntimeConfig.IsActive ? TikTokRuntimeConfig.Current.Number("offline.rate_of_avg_shot") : 0.5f;
		public static int OfflineRewardedMultiplier => TikTokRuntimeConfig.IsActive ? TikTokRuntimeConfig.Current.Int("rewarded.offline_x3.multiplier") : 3;

		// Recent average shot coins: exponential moving average, ~ last 10 shots.
		private const float ShotAverageAlpha = 0.2f;

		private const string KeyPrefix = "Econ_";
		private const string KeyFirstUpgradeUsed = KeyPrefix + "FirstUpgradeUsed";
		private const string KeyAvgShotCoins = KeyPrefix + "AvgShotCoins";
		private const string KeyRewardedCoins = KeyPrefix + "RewardedCoins";
		private const string KeyRewardedDiamonds = KeyPrefix + "RewardedDiamonds";
		private const string KeyFreeUpgrade = KeyPrefix + "FreeUpgrade_";
		private const string KeyLastActiveUtc = KeyPrefix + "LastActiveUtc";

		private static int UtcDay
		{
			get
			{
				DateTime utc = DateTime.UtcNow;
				return utc.Year * 10000 + utc.Month * 100 + utc.Day;
			}
		}

		private static int GetDailyCount(string key)
		{
			if (TikTokRuntimeConfig.IsActive) return LocalDailyCounter.Get(key);
			if (PlayerPrefs.GetInt(key + "_Day", 0) != UtcDay)
			{
				return 0;
			}
			return PlayerPrefs.GetInt(key, 0);
		}

		private static void IncrementDailyCount(string key)
		{
			if (TikTokRuntimeConfig.IsActive) { LocalDailyCounter.Increment(key); return; }
			int count = GetDailyCount(key) + 1;
			PlayerPrefs.SetInt(key + "_Day", UtcDay);
			PlayerPrefs.SetInt(key, count);
			PlayerPrefs.Save();
		}

		// ---------- Rewarded coins ----------

		public static int RewardedCoinAmount
		{
			get
			{
				if (ApplicationManager.datas == null || ApplicationManager.config == null)
				{
					return RewardedCoinMin;
				}
				GameConfig.GameSettings game = ApplicationManager.config.game;
				int cheapest = int.MaxValue;
				for (int i = 0; i <= (int)UIShopButton.UpgradeType.Bounce; i++)
				{
					int level = ApplicationManager.datas.GetUpgradeLevel((UIShopButton.UpgradeType)i);
					cheapest = Mathf.Min(cheapest, game.GetUpgradePrice(level));
				}
				return Math.Max(RewardedCoinMin, TikTokRuntimeConfig.ClampCoins((double)cheapest * RewardedCoinUpgradeMultiplier));
			}
		}

		public static bool CanClaimRewardedCoins => TikTokRuntimeConfig.IsRewardEnabled("R6") && GetDailyCount(KeyRewardedCoins) < RewardedCoinDailyCap;

		public static void RecordRewardedCoins()
		{
			IncrementDailyCount(KeyRewardedCoins);
		}

		// ---------- Rewarded diamonds ----------

		public static bool CanClaimRewardedDiamonds => TikTokRuntimeConfig.IsRewardEnabled("R7") && GetDailyCount(KeyRewardedDiamonds) < RewardedDiamondDailyCap;

		public static void RecordRewardedDiamonds()
		{
			IncrementDailyCount(KeyRewardedDiamonds);
		}

		// ---------- Rewarded free upgrade ----------

		public static bool CanFreeUpgrade(UIShopButton.UpgradeType type)
		{
			return TikTokRuntimeConfig.IsRewardEnabled("R1") && GetDailyCount(KeyFreeUpgrade + (int)type) < FreeUpgradeDailyCapPerStat;
		}

		public static void RecordFreeUpgrade(UIShopButton.UpgradeType type)
		{
			IncrementDailyCount(KeyFreeUpgrade + (int)type);
		}

		// ---------- First upgrade free ----------

		/// <summary>True for a new player who has not bought any stat upgrade yet.</summary>
		public static bool IsFirstUpgradeFree
		{
			get
			{
				if (TikTokRuntimeConfig.IsActive && !TikTokRuntimeConfig.Current.Bool("economy.first_upgrade_free")) return false;
				if (PlayerPrefs.GetInt(KeyFirstUpgradeUsed, 0) != 0 || ApplicationManager.datas == null)
				{
					return false;
				}
				return ApplicationManager.datas.strengthLevel == 0
					&& ApplicationManager.datas.speedLevel == 0
					&& ApplicationManager.datas.bounceLevel == 0;
			}
		}

		public static void MarkFirstUpgradeUsed()
		{
			PlayerPrefs.SetInt(KeyFirstUpgradeUsed, 1);
			PlayerPrefs.Save();
		}

		// ---------- Shot income & offline earnings ----------

		public static void RecordShotCoins(int coins)
		{
			if (coins <= 0)
			{
				return;
			}
			float avg = PlayerPrefs.GetFloat(KeyAvgShotCoins, 0f);
			avg = avg <= 0f ? coins : Mathf.Lerp(avg, coins, ShotAverageAlpha);
			PlayerPrefs.SetFloat(KeyAvgShotCoins, avg);
		}

		public static float AverageShotCoins => PlayerPrefs.GetFloat(KeyAvgShotCoins, 0f);

		private static long NowUtcSeconds => DateTimeOffset.UtcNow.ToUnixTimeSeconds();

		/// <summary>Remember the last time the player was active (shot or claim).</summary>
		public static void MarkActive()
		{
			PlayerPrefs.SetString(KeyLastActiveUtc, NowUtcSeconds.ToString());
			PlayerPrefs.Save();
		}

		/// <summary>Seconds since the player was last active; 0 for a new player.</summary>
		public static double SecondsSinceLastActive
		{
			get
			{
				long last;
				if (!long.TryParse(PlayerPrefs.GetString(KeyLastActiveUtc, ""), out last) || last <= 0)
				{
					return 0.0;
				}
				return Math.Max(0L, NowUtcSeconds - last);
			}
		}

		/// <summary>Offline coins for the given away time; 0 when under the minimum.</summary>
		public static int GetOfflineCoins(double awaySeconds)
		{
			if (TikTokRuntimeConfig.IsActive && !TikTokRuntimeConfig.Current.Bool("offline.enabled")) return 0;
			if (double.IsNaN(awaySeconds) || awaySeconds < 0) return 0;
			double minutes = awaySeconds / 60.0;
			if (minutes < OfflineMinMinutes)
			{
				return 0;
			}
			minutes = Math.Min(minutes, OfflineMaxHours * 60.0);
			return TikTokRuntimeConfig.ClampCoins(Math.Floor(AverageShotCoins * OfflineRatePerMinute * minutes));
		}
	}
}
