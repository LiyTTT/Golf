using System;

namespace Game
{
	[Serializable]
	public sealed class TikTokInterstitialSettings
	{
		public bool enabled = true;
		public bool i1Enabled = true;
		public bool i2Enabled = true;
		public bool i3Enabled = true;
		public bool i4Enabled = true;

		internal bool IsPlacementEnabled(TikTokInterstitialPlacement placement)
		{
			switch (placement) {
				case TikTokInterstitialPlacement.I1: return i1Enabled;
				case TikTokInterstitialPlacement.I2: return i2Enabled;
				case TikTokInterstitialPlacement.I3: return i3Enabled;
				case TikTokInterstitialPlacement.I4: return i4Enabled;
				default: return false;
			}
		}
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
			return SkipReason(placement, settings, lifetimeShots, now, foregroundTime, lastRewardCompleted, currentUtcDay) == null;
		}

		internal struct DebugState
		{
			public double seconds, clubSeconds;
			public int protectedRounds, nextSettlementShot, clubReturns;
			public bool lobbyClockStarted, capped;
		}

		// Read-only: observing the test HUD must not consume an advertising opportunity.
		internal DebugState GetDebugState(TikTokInterstitialSettings settings, int lifetimeShots,
			double now, double foregroundTime, double lastRewardCompleted, int currentUtcDay)
		{
			bool started = !double.IsPositiveInfinity(m_firstLobbyForegroundTime);
			double startup = started ? Math.Max(0, settings.startupForegroundSeconds - (foregroundTime - m_firstLobbyForegroundTime)) : 0;
			double rewarded = Math.Max(0, settings.rewardedCooldownSeconds - (now - lastRewardCompleted));
			double common = Math.Max(30, settings.globalCooldownSeconds);
			int first = Math.Max(0, settings.protectedShots) + 1;
			int interval = Math.Max(1, settings.settlementEveryShots);
			int next = Math.Max(first, Math.Max(lifetimeShots, m_lastSettlementShot + 1));
			int remainder = (next - first) % interval;
			if (remainder != 0) next += interval - remainder;
			int visits = Math.Max(1, settings.clubReturnEveryVisits);
			return new DebugState {
				seconds = Math.Max(startup, Math.Max(rewarded, Math.Max(0, common - (now - m_lastClosedTime)))),
				clubSeconds = Math.Max(startup, Math.Max(rewarded, Math.Max(0, Math.Max(common, settings.clubReturnCooldownSeconds) - (now - m_lastClosedTime)))),
				protectedRounds = Math.Max(0, first - lifetimeShots), nextSettlementShot = next,
				clubReturns = visits - m_clubReturns % visits, lobbyClockStarted = started,
				capped = m_sessionImpressions >= settings.sessionLimit || (currentUtcDay == utcDay ? dailyImpressions : 0) >= settings.dailyLimit
			};
		}

		internal string SkipReason(TikTokInterstitialPlacement placement, TikTokInterstitialSettings settings, int lifetimeShots,
			double now, double foregroundTime, double lastRewardCompleted, int currentUtcDay)
		{
			double cooldown = Math.Max(30f, settings.globalCooldownSeconds);
			if (placement == TikTokInterstitialPlacement.I3)
			{
				cooldown = Math.Max(cooldown, settings.clubReturnCooldownSeconds);
			}

			if (!settings.enabled || !settings.IsPlacementEnabled(placement)) return "disabled";
			if (lifetimeShots <= Math.Max(0, settings.protectedShots) ||
				foregroundTime - m_firstLobbyForegroundTime < Math.Max(0f, settings.startupForegroundSeconds)) return "newbie";
			if (now - m_lastClosedTime < cooldown) return "cooldown";
			if (now - lastRewardCompleted < Math.Max(0f, settings.rewardedCooldownSeconds)) return "after_rewarded";
			if (m_sessionImpressions >= settings.sessionLimit || (currentUtcDay != utcDay ? 0 : dailyImpressions) >= settings.dailyLimit) return "cap";
			return null;
		}

		internal void RecordImpression(double now, int currentUtcDay)
		{
			if (currentUtcDay != utcDay)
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
