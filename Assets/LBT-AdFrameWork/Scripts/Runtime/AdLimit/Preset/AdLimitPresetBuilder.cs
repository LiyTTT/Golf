using System;
using System.Collections.Generic;

namespace LBT.AdFrame {
	public static class AdLimitPresetBuilder {
		public static readonly AdSlotType[] BannerAndOtherNative = {
			AdSlotType.Banner,
			AdSlotType.OtherNative,
		};

		public static readonly AdSlotType[] BannerOtherAndLoop = {
			AdSlotType.Banner,
			AdSlotType.OtherNative,
			AdSlotType.LoopBanner,
			AdSlotType.LoopNative,
		};

		public static void ClearGlobalShields(AdLimitPara para) {
			if (para == null) return;
			para.useLimitTime = false;
			para.useWorkingTime = false;
			para.useLocation = false;
			para.useGgType = false;
		}

		public static void SetOpenDateAfterWorkdays(AdLimitPara para, int workingDays, int hour = 19, int minute = 0) {
			if (para == null) return;
			para.useLimitTime = true;
			var date = AdLimit.AddWorkingDaysFrom(DateTime.Now, workingDays);
			para.limitTime = new SerializableDateTime(date) {
				hour = hour,
				minute = minute,
				second = 0,
			};
		}

		public static void SetWorkingTimeShield(AdLimitPara para, int startHour = 7, int startMinute = 0, int endHour = 19, int endMinute = 0) {
			if (para == null) return;
			para.useWorkingTime = true;
			para.limitStrategy = new LimitStrategy {
				start = new time_h_m(startHour, startMinute),
				end = new time_h_m(endHour, endMinute),
			};
		}

		public static void SetLocationShield(AdLimitPara para, AdLocal locationType) {
			if (para == null) return;
			para.useLocation = true;
			para.limitLocationType = locationType;
		}

		public static AdSlotLimitRule CreateShieldRule(
			AdSlotType slot,
			bool limitTime,
			bool workingTime,
			bool location,
			bool useGg = false,
			int ggIndex = 0,
			int ggValue = 2) {
			var rule = AdSlotLimitRuleDefaults.CreateDefaultRule(slot);
			rule.useBlackWhite = true;
			rule.blackWhiteOpen = true;
			rule.useLimitTime = limitTime;
			rule.useWorkingTime = workingTime;
			rule.useLocation = location;
			rule.useGgType = useGg;
			rule.indexOfGG = ggIndex;
			rule.ggValue = ggValue;
			return rule;
		}

		public static AdSlotLimitRule CreateGgRule(AdSlotType slot, int ggIndex, int ggValue) {
			var rule = AdSlotLimitRuleDefaults.CreateDefaultRule(slot);
			rule.useBlackWhite = false;
			rule.useLimitTime = false;
			rule.useWorkingTime = false;
			rule.useLocation = false;
			rule.useGgType = true;
			rule.indexOfGG = ggIndex;
			rule.ggValue = ggValue;
			return rule;
		}

		public static AdSlotLimitRule CreateAlwaysBlockRule(AdSlotType slot) {
			return new AdSlotLimitRule {
				slotType = slot,
				useBlackWhite = true,
				blackWhiteOpen = false,
				useLimitTime = false,
				useWorkingTime = false,
				useLocation = false,
				useGgType = false,
				indexOfGG = 0,
				ggValue = 0,
			};
		}

		public static AdSlotLimitRule CreateOpenRule(AdSlotType slot) {
			return AdSlotLimitRuleDefaults.CreateDefaultRule(slot);
		}

		public static List<AdSlotLimitRule> BuildRules(params AdSlotLimitRule[] rules) {
			return new List<AdSlotLimitRule>(rules);
		}

		public static void ApplyGgTierStandard(AdLimitPara para) {
			if (para == null) return;
			ClearGlobalShields(para);
			para.useGgType = true;
			para.slotRules = BuildRules(
				CreateGgRule(AdSlotType.Banner, 0, 2),
				CreateGgRule(AdSlotType.LoopBanner, 0, 2),
				CreateGgRule(AdSlotType.LoopNative, 0, 2),
				CreateGgRule(AdSlotType.OtherNative, 0, 2),
				CreateGgRule(AdSlotType.Insert, 0, 2),
				CreateGgRule(AdSlotType.Splash, 0, 2),
				CreateGgRule(AdSlotType.Reward, 0, 2),
				CreateGgRule(AdSlotType.StartTreasure, 0, 3),
				CreateGgRule(AdSlotType.ResultTreasure, 0, 3),
				CreateOpenRule(AdSlotType.PauseNative),
				CreateOpenRule(AdSlotType.ResultNative)
			);
		}

		public static void ApplyGgTierYeZi(AdLimitPara para) {
			if (para == null) return;
			ClearGlobalShields(para);
			para.useGgType = true;
			para.slotRules = BuildRules(
				CreateGgRule(AdSlotType.Banner, 0, 1),
				CreateGgRule(AdSlotType.LoopBanner, 0, 1),
				CreateGgRule(AdSlotType.LoopNative, 0, 1),
				CreateGgRule(AdSlotType.OtherNative, 0, 1),
				CreateGgRule(AdSlotType.StartTreasure, 0, 2),
				CreateGgRule(AdSlotType.ResultTreasure, 0, 2),
				CreateOpenRule(AdSlotType.PauseNative),
				CreateOpenRule(AdSlotType.ResultNative)
			);
		}

		public static void ApplyLuPingVivoGg(AdLimitPara para) {
			if (para == null) return;
			ClearGlobalShields(para);
			para.useGgType = true;
			para.slotRules = BuildRules(
				CreateGgRule(AdSlotType.StartTreasure, 0, 1),
				CreateGgRule(AdSlotType.ResultTreasure, 0, 1),
				CreateGgRule(AdSlotType.Banner, 1, 1),
				CreateGgRule(AdSlotType.LoopBanner, 1, 1),
				CreateGgRule(AdSlotType.OtherNative, 1, 1),
				CreateGgRule(AdSlotType.LoopNative, 1, 1),
				CreateOpenRule(AdSlotType.PauseNative),
				CreateOpenRule(AdSlotType.ResultNative)
			);
		}

		public static void ApplyLuPingOppoGg(AdLimitPara para) {
			if (para == null) return;
			ClearGlobalShields(para);
			para.useGgType = true;
			para.slotRules = BuildRules(
				CreateGgRule(AdSlotType.Banner, 0, 1),
				CreateGgRule(AdSlotType.LoopBanner, 0, 1),
				CreateGgRule(AdSlotType.OtherNative, 0, 1),
				CreateGgRule(AdSlotType.LoopNative, 0, 1),
				CreateOpenRule(AdSlotType.PauseNative),
				CreateOpenRule(AdSlotType.ResultNative)
			);
		}

		public static void ApplyLocationPartialThreeDayBannerOther(AdLimitPara para) {
			if (para == null) return;
			ClearGlobalShields(para);
			SetOpenDateAfterWorkdays(para, 3);
			SetLocationShield(para, AdLocal.少量地区屏蔽加部分屏蔽);
			para.useGgType = false;
			para.slotRules = BuildRules(
				CreateShieldRule(AdSlotType.Banner, true, false, true),
				CreateShieldRule(AdSlotType.OtherNative, true, false, true)
			);
		}

		public static void ApplyThreeDayBannerOther(AdLimitPara para) {
			if (para == null) return;
			ClearGlobalShields(para);
			SetOpenDateAfterWorkdays(para, 3);
			para.useGgType = false;
			para.slotRules = BuildRules(
				CreateShieldRule(AdSlotType.Banner, true, false, false),
				CreateShieldRule(AdSlotType.OtherNative, true, false, false)
			);
		}

		public static void ApplyWorkingTimeBannerOther(AdLimitPara para) {
			if (para == null) return;
			ClearGlobalShields(para);
			SetWorkingTimeShield(para);
			para.useGgType = false;
			para.slotRules = BuildRules(
				CreateShieldRule(AdSlotType.Banner, false, true, false),
				CreateShieldRule(AdSlotType.OtherNative, false, true, false)
			);
		}

		public static void ApplyLocationPartialBannerOther(AdLimitPara para) {
			if (para == null) return;
			ClearGlobalShields(para);
			SetLocationShield(para, AdLocal.少量地区屏蔽加部分屏蔽);
			para.useGgType = false;
			para.slotRules = BuildRules(
				CreateShieldRule(AdSlotType.Banner, false, false, true),
				CreateShieldRule(AdSlotType.OtherNative, false, false, true)
			);
		}

		public static void ApplyLocationSmallBannerOther(AdLimitPara para) {
			if (para == null) return;
			ClearGlobalShields(para);
			SetLocationShield(para, AdLocal.少量地区屏蔽);
			para.useGgType = false;
			para.slotRules = BuildRules(
				CreateShieldRule(AdSlotType.Banner, false, false, true),
				CreateShieldRule(AdSlotType.OtherNative, false, false, true)
			);
		}

		public static void ApplyLocationLargeBannerOther(AdLimitPara para) {
			if (para == null) return;
			ClearGlobalShields(para);
			SetLocationShield(para, AdLocal.大量地区屏蔽);
			para.useGgType = false;
			para.slotRules = BuildRules(
				CreateShieldRule(AdSlotType.Banner, false, false, true),
				CreateShieldRule(AdSlotType.OtherNative, false, false, true)
			);
		}

		public static void ApplyFormalBlockBannerOther(AdLimitPara para) {
			if (para == null) return;
			ClearGlobalShields(para);
			para.slotRules = BuildRules(
				CreateAlwaysBlockRule(AdSlotType.Banner),
				CreateAlwaysBlockRule(AdSlotType.OtherNative),
				CreateAlwaysBlockRule(AdSlotType.LoopBanner),
				CreateAlwaysBlockRule(AdSlotType.LoopNative)
			);
		}

		public static void ApplyYeZiFormalVivoRpk(AdLimitPara para) {
			if (para == null) return;
			SetOpenDateAfterWorkdays(para, 3);
			para.useGgType = false;
			para.slotRules = BuildRules(
				CreateAlwaysBlockRule(AdSlotType.Banner),
				CreateAlwaysBlockRule(AdSlotType.LoopBanner),
				CreateAlwaysBlockRule(AdSlotType.LoopNative),
				CreateAlwaysBlockRule(AdSlotType.StartTreasure),
				CreateAlwaysBlockRule(AdSlotType.ResultTreasure),
				CreateShieldRule(AdSlotType.OtherNative, true, false, false),
				CreateOpenRule(AdSlotType.PauseNative),
				CreateOpenRule(AdSlotType.ResultNative)
			);
		}

		public static void ApplyYeZiOppoRpkNoSwitch(AdLimitPara para) {
			if (para == null) return;
			ClearGlobalShields(para);
			para.useGgType = false;
			para.slotRules = BuildRules(
				CreateOpenRule(AdSlotType.PauseNative),
				CreateOpenRule(AdSlotType.ResultNative),
				CreateOpenRule(AdSlotType.OtherNative)
			);
		}

		public static void ApplyNone(AdLimitPara para) {
			if (para == null) return;
			ClearGlobalShields(para);
			para.slotRules = new List<AdSlotLimitRule>();
		}

		public static void ApplyFiveDayBannerOther(AdLimitPara para) {
			if (para == null) return;
			ClearGlobalShields(para);
			SetOpenDateAfterWorkdays(para, 5);
			para.slotRules = BuildRules(
				CreateShieldRule(AdSlotType.Banner, true, false, false),
				CreateShieldRule(AdSlotType.OtherNative, true, false, false)
			);
		}

		public static void ApplySpecialKwai(AdLimitPara para) {
			if (para == null) return;
			SetOpenDateAfterWorkdays(para, 3);
			para.slotRules = BuildRules(
				CreateShieldRule(AdSlotType.OtherNative, true, false, false),
				CreateAlwaysBlockRule(AdSlotType.LoopNative),
				CreateAlwaysBlockRule(AdSlotType.LoopBanner)
			);
		}

		public static void ApplySpecialWxWhitePackage(AdLimitPara para) {
			if (para == null) return;
			ClearGlobalShields(para);
			para.slotRules = BuildRules(
				CreateAlwaysBlockRule(AdSlotType.Banner),
				CreateAlwaysBlockRule(AdSlotType.OtherNative),
				CreateAlwaysBlockRule(AdSlotType.LoopBanner),
				CreateAlwaysBlockRule(AdSlotType.LoopNative),
				CreateAlwaysBlockRule(AdSlotType.StartTreasure),
				CreateAlwaysBlockRule(AdSlotType.ResultTreasure),
				CreateOpenRule(AdSlotType.Reward)
			);
		}

		public static void ApplySpecialTtViolation(AdLimitPara para) {
			ApplyFormalBlockBannerOther(para);
		}

		public static void ApplyWuQiLeSpecialNoLocation(AdLimitPara para) {
			if (para == null) return;
			ClearGlobalShields(para);
			SetOpenDateAfterWorkdays(para, 3);
			para.slotRules = BuildRules(
				CreateShieldRule(AdSlotType.Banner, true, false, false),
				CreateShieldRule(AdSlotType.OtherNative, true, false, false)
			);
		}
	}
}
