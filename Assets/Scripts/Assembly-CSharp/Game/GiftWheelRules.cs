using System;

namespace Game
{
	public static class GiftWheelRules
	{
		public static int CooldownSeconds => TikTokRuntimeConfig.IsActive ? TikTokRuntimeConfig.Current.Int("gift_wheel.cooldown_seconds") : 14400;
		public static int Remaining(uint now, uint lastGift, int duration)
		{
			if (lastGift == 0) return 0;
			long elapsed = Math.Max(0L, (long)now - lastGift);
			return (int)Math.Max(0L, (long)duration - elapsed);
		}
		public static int RemainingSeconds => Remaining(ApplicationManager.utcTime, ApplicationManager.datas.lastFreeGiftTime, CooldownSeconds);
		public static uint HalvedTimestamp(uint now, uint lastGift, int duration)
		{
			int remaining = Remaining(now, lastGift, duration);
			if (remaining == 0) return lastGift;
			return (uint)Math.Max(0L, (long)now - duration + (remaining - remaining / 2));
		}
		public static void HalveRemaining()
		{
			ApplicationManager.datas.lastFreeGiftTime = HalvedTimestamp(ApplicationManager.utcTime, ApplicationManager.datas.lastFreeGiftTime, CooldownSeconds);
			ApplicationManager.SaveGameDatas();
		}
	}
}
