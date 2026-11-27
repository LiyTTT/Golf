using System;

namespace Game
{
	[Serializable]
	public sealed class TikTokInterstitialSettings
	{
		public bool enabled = true;
		public int protectedShots = 5;
		public float startupForegroundSeconds = 60f;
		public int settlementEveryShots = 3;
		public int clubReturnEveryVisits = 3;
		public float globalCooldownSeconds = 30f;
		public float clubReturnCooldownSeconds = 45f;
		public float rewardedCooldownSeconds = 20f;
		public float backgroundThresholdSeconds = 60f;
		public int sessionLimit = 25;
		public int dailyLimit = 50;

		internal TikTokInterstitialSettings Copy()
		{
			return (TikTokInterstitialSettings)MemberwiseClone();
		}
	}

	internal enum TikTokInterstitialPlacement
	{
		I1,
		I2,
		I3,
		I4
	}

	internal sealed class TikTokInterstitialPolicy
	{
		private int m_lastSettlementShot = -1;
		private int m_clubReturns;
		private int m_sessionImpressions;
		private double m_firstLobbyForegroundTime = double.PositiveInfinity;
		private double m_lastClosedTime = double.NegativeInfinity;

		internal int utcDay { get; private set; }
		internal int dailyImpressions { get; private set; }

		internal TikTokInterstitialPolicy(int savedUtcDay, int savedDailyImpressions)
		{
			utcDay = savedUtcDay;
			dailyImpressions = Math.Max(0, savedDailyImpressions);
		}

		internal void MarkLobbyReady(double foregroundTime)
		{
			m_firstLobbyForegroundTime = Math.Min(m_firstLobbyForegroundTime, foregroundTime);
		}

		internal bool TakeSettlementOpportunity(TikTokInterstitialPlacement placement, int lifetimeShots, TikTokInterstitialSettings settings)
		{
			if (lifetimeShots <= m_lastSettlementShot)
			{
				return false;
			}

			m_lastSettlementShot = lifetimeShots;
			int protectedShots = Math.Max(0, settings.protectedShots);
			return placement == TikTokInterstitialPlacement.I2 ||
				(lifetimeShots > protectedShots &&
					(lifetimeShots - protectedShots - 1) % Math.Max(1, settings.settlementEveryShots) == 0);
		}

		internal bool TakeClubReturnOpportunity(TikTokInterstitialSettings settings)
		{
			return ++m_clubReturns % Math.Max(1, settings.clubReturnEveryVisits) == 0;
		}

		internal bool CanShow(TikTokInterstitialPlacement placement, TikTokInterstitialSettings settings, int lifetimeShots,
			double now, double foregroundTime, double lastRewardCompleted, int currentUtcDay)
		{
			double cooldown = Math.Max(30f, settings.globalCooldownSeconds);
			if (placement == TikTokInterstitialPlacement.I3)
			{
				cooldown = Math.Max(cooldown, settings.clubReturnCooldownSeconds);
			}

			return settings.enabled &&
				lifetimeShots > Math.Max(0, settings.protectedShots) &&
				foregroundTime - m_firstLobbyForegroundTime >= Math.Max(0f, settings.startupForegroundSeconds) &&
				now - m_lastClosedTime >= cooldown &&
				now - lastRewardCompleted >= Math.Max(0f, settings.rewardedCooldownSeconds) &&
				m_sessionImpressions < settings.sessionLimit &&
				(currentUtcDay > utcDay ? 0 : dailyImpressions) < settings.dailyLimit;
		}

		internal void RecordImpression(double now, int currentUtcDay)
		{
			if (currentUtcDay > utcDay)
			{
				utcDay = currentUtcDay;
				dailyImpressions = 0;
			}

			dailyImpressions++;
			m_sessionImpressions++;
			m_lastClosedTime = now;
		}
	}
}
