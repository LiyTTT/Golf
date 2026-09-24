using System.Collections.Generic;

namespace LBT.AdFrame {
	public static class AdSlotLimitRuleDefaults {
		public static SlotCdConfig GetDefaultSlotCd(AdSlotType slot) {
			return SlotCdConfigUtility.FromSeconds(0f);
		}

		public static float GetDefaultSlotCdSeconds(AdSlotType slot) {
			return 0f;
		}

		public static void ApplyDefaultGlobalSettings(AdLimitPara para) {
			if (para == null) return;
			para.useLimitTime = true;
			para.limitTime = new SerializableDateTime {
				year = 2026,
				month = 1,
				day = 1,
				hour = 19,
				minute = 0,
				second = 0
			};
			para.useWorkingTime = true;
			para.limitStrategy = new LimitStrategy();
			para.useLocation = false;
			para.limitLocationType = AdLocal.少量地区屏蔽加部分屏蔽;
			para.useGgType = true;
		}

		public static List<AdSlotLimitRule> CreateLegacyNormalRules() {
			return new List<AdSlotLimitRule> {
				CreateNormalAdRule(AdSlotType.Banner),
				CreateNormalAdRule(AdSlotType.LoopBanner),
				CreateNormalAdRule(AdSlotType.LoopNative),
				CreateNormalAdRule(AdSlotType.OtherNative),
				CreateTreasureAdRule(AdSlotType.StartTreasure),
				CreateTreasureAdRule(AdSlotType.ResultTreasure),
				CreateNormalAdRule(AdSlotType.Insert),
			};
		}

		public static AdSlotLimitRule CreateDefaultRule(AdSlotType slot) {
			switch (slot) {
				case AdSlotType.StartTreasure:
				case AdSlotType.ResultTreasure:
					return CreateTreasureAdRule(slot);
				case AdSlotType.PauseNative:
				case AdSlotType.ResultNative:
					return CreateOpenRule(slot);
				default:
					return CreateNormalAdRule(slot);
			}
		}

		static AdSlotLimitRule CreateNormalAdRule(AdSlotType slot) {
			bool isLoopSlot = slot == AdSlotType.LoopNative || slot == AdSlotType.LoopBanner;
			var rule = new AdSlotLimitRule {
				slotType = slot,
				useBlackWhite = true,
				blackWhiteOpen = true,
				useLimitTime = true,
				useWorkingTime = true,
				useLocation = false,
				useGgType = true,
				indexOfGG = 0,
				useGgTierSettings = true,
				ggTierSettings = AdSlotGgTierSettingUtility.CreateMinLevelShowTiers(2, isLoopSlot, 30f),
				slotCdSeconds = GetDefaultSlotCdSeconds(slot),
			};
			if (isLoopSlot) {
				rule.useLoopInterval = true;
				rule.loopIntervalSeconds = 30f;
			}
			return rule;
		}

		static AdSlotLimitRule CreateTreasureAdRule(AdSlotType slot) {
			return new AdSlotLimitRule {
				slotType = slot,
				useBlackWhite = true,
				blackWhiteOpen = true,
				useLimitTime = true,
				useWorkingTime = true,
				useLocation = false,
				useGgType = true,
				indexOfGG = 0,
				useGgTierSettings = true,
				ggTierSettings = AdSlotGgTierSettingUtility.CreateMinLevelShowTiers(3),
				slotCdSeconds = 0f,
			};
		}

		static AdSlotLimitRule CreateOpenRule(AdSlotType slot) {
			return new AdSlotLimitRule {
				slotType = slot,
				useBlackWhite = false,
				blackWhiteOpen = true,
				useLimitTime = false,
				useWorkingTime = false,
				useLocation = false,
				useGgType = false,
				indexOfGG = 0,
				slotCdSeconds = GetDefaultSlotCdSeconds(slot),
			};
		}
	}
}
