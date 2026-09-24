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
			int minShowLevel = 2) {
			var rule = AdSlotLimitRuleDefaults.CreateDefaultRule(slot);
			rule.useBlackWhite = true;
			rule.blackWhiteOpen = true;
			rule.useLimitTime = limitTime;
			rule.useWorkingTime = workingTime;
			rule.useLocation = location;
			if (useGg) {
				bool isLoopSlot = slot == AdSlotType.LoopNative || slot == AdSlotType.LoopBanner;
				rule.useGgType = true;
				rule.indexOfGG = ggIndex;
				rule.useGgTierSettings = true;
				rule.ggTierSettings = AdSlotGgTierSettingUtility.CreateMinLevelShowTiers(minShowLevel, isLoopSlot, 30f);
			}
			return rule;
		}

		public static AdSlotLimitRule CreateGgRule(AdSlotType slot, int ggIndex, int minShowLevel) {
			bool isLoopSlot = slot == AdSlotType.LoopNative || slot == AdSlotType.LoopBanner;
			var rule = AdSlotLimitRuleDefaults.CreateDefaultRule(slot);
			rule.useBlackWhite = false;
			rule.useLimitTime = false;
			rule.useWorkingTime = false;
			rule.useLocation = false;
			rule.useGgType = true;
			rule.indexOfGG = ggIndex;
			rule.useGgTierSettings = true;
			rule.ggTierSettings = AdSlotGgTierSettingUtility.CreateMinLevelShowTiers(minShowLevel, isLoopSlot, 30f);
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
			para.slotRules = BuildGgTierStandardRules();
		}

		public static void MergeGgTierStandardRules(AdLimitPara para) {
			if (para == null) return;
			para.useGgType = true;
			UpsertSlotRules(para, BuildGgTierStandardRules());
		}

		public static void RemoveSlotRules(AdLimitPara para, params AdSlotType[] slots) {
			if (para?.slotRules == null || slots == null || slots.Length == 0) return;
			para.slotRules.RemoveAll(rule => {
				for (int i = 0; i < slots.Length; i++) {
					if (rule.slotType == slots[i]) return true;
				}
				return false;
			});
		}

		static List<AdSlotLimitRule> BuildGgTierStandardRules() {
			return BuildRules(
				CreateGgRule(AdSlotType.Banner, 0, 2),
				CreateGgRule(AdSlotType.LoopBanner, 0, 2),
				CreateGgRule(AdSlotType.LoopNative, 0, 2),
				CreateGgRule(AdSlotType.OtherNative, 0, 2),
				CreateGgRule(AdSlotType.StartTreasure, 0, 3),
				CreateGgRule(AdSlotType.ResultTreasure, 0, 3)
			);
		}

		/// <summary>少量地区 + 3工作日 + GG三档（Banner/Other 同时受日期/地区/GG 控制）。</summary>
		public static void ApplyLocationPartialThreeDayWithGgStandard(AdLimitPara para) {
			if (para == null) return;
			SetOpenDateAfterWorkdays(para, 3);
			SetLocationShield(para, AdLocal.少量地区屏蔽加部分屏蔽);
			para.useGgType = true;
			para.slotRules = BuildRules(
				CreateShieldRule(AdSlotType.Banner, true, false, true, true, 0, 2),
				CreateShieldRule(AdSlotType.OtherNative, true, false, true, true, 0, 2),
				CreateShieldRule(AdSlotType.LoopBanner, false, false, false, true, 0, 2),
				CreateShieldRule(AdSlotType.LoopNative, false, false, false, true, 0, 2),
				CreateGgRule(AdSlotType.StartTreasure, 0, 3),
				CreateGgRule(AdSlotType.ResultTreasure, 0, 3)
			);
		}

		public static AdSlotLimitRule FindOrCreateSlotRule(AdLimitPara para, AdSlotType slot) {
			if (para.slotRules == null) {
				para.slotRules = new List<AdSlotLimitRule>();
			}
			for (int i = 0; i < para.slotRules.Count; i++) {
				if (para.slotRules[i].slotType == slot) {
					return para.slotRules[i];
				}
			}
			var rule = CreateDefaultRule(slot);
			para.slotRules.Add(rule);
			return rule;
		}

		static AdSlotLimitRule CreateDefaultRule(AdSlotType slot) {
			return AdSlotLimitRuleDefaults.CreateDefaultRule(slot);
		}

		static void UpsertSlotRules(AdLimitPara para, List<AdSlotLimitRule> rules) {
			if (para == null || rules == null) return;
			if (para.slotRules == null) {
				para.slotRules = new List<AdSlotLimitRule>(rules);
				return;
			}
			for (int i = 0; i < rules.Count; i++) {
				bool replaced = false;
				for (int j = 0; j < para.slotRules.Count; j++) {
					if (para.slotRules[j].slotType == rules[i].slotType) {
						para.slotRules[j] = rules[i];
						replaced = true;
						break;
					}
				}
				if (!replaced) {
					para.slotRules.Add(rules[i]);
				}
			}
		}

		public static void ApplyGgTierYeZi(AdLimitPara para) {
			ApplyYeZiVivoRpkSwitch(para);
		}

		/// <summary>烨子 VIVO RPK 正规包：无 Banner/自弹/宝箱，开放日期+工作时段最大屏蔽。</summary>
		public static void ApplyYeZiFormalVivoRpk(AdLimitPara para) {
			if (para == null) return;
			SetOpenDateAfterWorkdays(para, 3);
			SetWorkingTimeShield(para);
			para.useGgType = false;
			para.slotRules = BuildRules(
				CreateAlwaysBlockRule(AdSlotType.Banner),
				CreateAlwaysBlockRule(AdSlotType.LoopBanner),
				CreateAlwaysBlockRule(AdSlotType.LoopNative),
				CreateAlwaysBlockRule(AdSlotType.StartTreasure),
				CreateAlwaysBlockRule(AdSlotType.ResultTreasure),
				CreateShieldRule(AdSlotType.OtherNative, true, true, false)
			);
		}

		/// <summary>烨子 VIVO RPK 开关0/1/2：0正规无Other/宝箱；1提AP有Other；2提激励有Other+宝箱。无Banner/自弹。</summary>
		public static void ApplyYeZiVivoRpkSwitch(AdLimitPara para) {
			if (para == null) return;
			ClearGlobalShields(para);
			para.useGgType = true;
			para.slotRules = BuildRules(
				CreateAlwaysBlockRule(AdSlotType.Banner),
				CreateAlwaysBlockRule(AdSlotType.LoopBanner),
				CreateAlwaysBlockRule(AdSlotType.LoopNative),
				CreateGgRuleWithTiers(AdSlotType.OtherNative, 0, YeZiGgTiers(false, true, true)),
				CreateGgRuleWithTiers(AdSlotType.StartTreasure, 0, YeZiGgTiers(false, false, true)),
				CreateGgRuleWithTiers(AdSlotType.ResultTreasure, 0, YeZiGgTiers(false, false, true))
			);
		}

		/// <summary>烨子 OPPO RPK 新包(不接开关)：无屏蔽；Pause/Result 默认放行；Other 无屏蔽；禁 Banner/自弹/宝箱。</summary>
		public static void ApplyYeZiOppoRpkNoSwitch(AdLimitPara para) {
			if (para == null) return;
			ClearGlobalShields(para);
			para.useGgType = false;
			para.slotRules = BuildRules(
				CreateAlwaysBlockRule(AdSlotType.Banner),
				CreateAlwaysBlockRule(AdSlotType.LoopBanner),
				CreateAlwaysBlockRule(AdSlotType.LoopNative),
				CreateAlwaysBlockRule(AdSlotType.StartTreasure),
				CreateAlwaysBlockRule(AdSlotType.ResultTreasure),
				CreateOpenRule(AdSlotType.OtherNative)
			);
		}

		/// <summary>烨子 OPPO RPK 开关0/1/2：0正规；1/2 正规+Other+激励。无自弹、无Banner、无宝箱。</summary>
		public static void ApplyYeZiOppoRpkSwitch(AdLimitPara para) {
			if (para == null) return;
			ClearGlobalShields(para);
			para.useGgType = true;
			para.slotRules = BuildRules(
				CreateAlwaysBlockRule(AdSlotType.Banner),
				CreateAlwaysBlockRule(AdSlotType.LoopBanner),
				CreateAlwaysBlockRule(AdSlotType.LoopNative),
				CreateAlwaysBlockRule(AdSlotType.StartTreasure),
				CreateAlwaysBlockRule(AdSlotType.ResultTreasure),
				CreateGgRuleWithTiers(AdSlotType.OtherNative, 0, YeZiGgTiers(false, true, true))
			);
		}

		static AdSlotLimitRule CreateGgRuleWithTiers(AdSlotType slot, int ggIndex, List<AdSlotGgTierSetting> tiers) {
			var rule = AdSlotLimitRuleDefaults.CreateDefaultRule(slot);
			rule.useBlackWhite = false;
			rule.useLimitTime = false;
			rule.useWorkingTime = false;
			rule.useLocation = false;
			rule.useGgType = true;
			rule.indexOfGG = ggIndex;
			rule.useGgTierSettings = true;
			rule.ggTierSettings = tiers;
			return rule;
		}

		static List<AdSlotGgTierSetting> YeZiGgTiers(bool showAt0, bool showAt1, bool showAt2) {
			return new List<AdSlotGgTierSetting> {
				YeZiTier(0, showAt0),
				YeZiTier(1, showAt1),
				YeZiTier(2, showAt2),
			};
		}

		static AdSlotGgTierSetting YeZiTier(int ggLevel, bool allowShow) {
			return new AdSlotGgTierSetting {
				ggLevel = ggLevel,
				allowShow = allowShow,
				slotCdSeconds = 0f,
			};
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
				CreateGgRule(AdSlotType.LoopNative, 1, 1)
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
				CreateGgRule(AdSlotType.LoopNative, 0, 1)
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
