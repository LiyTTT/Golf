using System;
using System.Collections.Generic;
using UnityEngine;

namespace LBT.AdFrame {
	/// <summary>GG 档位玩法机制类型（与同事 GG 档位策略 UI 对应）。</summary>
	public enum GgPlayMechanismType {
		PauseResultNativeCd = 0,
		OtherNativeOnOpenCd = 1,
		LoopNativeAutoPoll = 2,
	}

	[Serializable]
	public class GgPlayMechanism {
		public GgPlayMechanismType mechanismType = GgPlayMechanismType.PauseResultNativeCd;
		[Tooltip("CD 或自弹间隔（秒）；CD 类机制填 0 表示无冷却")]
		public float cdOrIntervalSeconds = 60f;
	}

	[Serializable]
	public class GgTierPlayStrategy {
		[Tooltip("GG 档位数值（与服务器 GG 值匹配）")]
		public int ggLevel = 1;
		public List<GgPlayMechanism> mechanisms = new List<GgPlayMechanism>();
	}

	/// <summary>CD 分组：Pause/Result/Insert 等同机制共用冷却。</summary>
	public enum GgCdGroup {
		None = 0,
		PauseResult = 1,
		OtherNative = 2,
	}

	public struct SlotCdConfig {
		public bool useSlotCd;
		public float slotCdSeconds;

		public static SlotCdConfig Disabled => new SlotCdConfig { useSlotCd = false, slotCdSeconds = 60f };

		public bool HasCooldown => useSlotCd && slotCdSeconds > 0f;
	}

	public static class SlotCdConfigUtility {
		/// <summary>内置 CD 默认启用；0 或 -1 表示无冷却，但仍视为已配置。</summary>
		public static SlotCdConfig FromSeconds(float seconds) {
			return new SlotCdConfig { useSlotCd = true, slotCdSeconds = seconds };
		}

		public static SlotCdConfig FromLegacyFields(bool useSlotCd, float seconds) {
			if (!useSlotCd) return SlotCdConfig.Disabled;
			return FromSeconds(seconds);
		}
	}

	public struct ResolvedSlotCd {
		public SlotCdConfig cd;
		public GgCdGroup group;

		public static ResolvedSlotCd FromRule(SlotCdConfig ruleCd) {
			return new ResolvedSlotCd { cd = ruleCd, group = GgCdGroup.None };
		}
	}

	public static class GgPlayMechanismUtility {
		public static string GetDisplayName(GgPlayMechanismType type) {
			switch (type) {
				case GgPlayMechanismType.PauseResultNativeCd: return "暂停/结算原生 + CD(秒)";
				case GgPlayMechanismType.OtherNativeOnOpenCd: return "打开界面Other原生 + CD(秒)";
				case GgPlayMechanismType.LoopNativeAutoPoll: return "自动轮询 Loop 原生 + 间隔(秒)";
				default: return type.ToString();
			}
		}
	}

	public static class GgTierPlayStrategyDefaults {
		public static List<GgTierPlayStrategy> CreateDefaultThreeTiers() {
			return new List<GgTierPlayStrategy> {
				CreateGg1(),
				CreateGg2(),
				CreateGg3(),
			};
		}

		/// <summary>GG1：暂停/结算原生（PauseNative+ResultNative），展示后 60s CD。</summary>
		public static GgTierPlayStrategy CreateGg1() {
			return new GgTierPlayStrategy {
				ggLevel = 1,
				mechanisms = new List<GgPlayMechanism> {
					new GgPlayMechanism {
						mechanismType = GgPlayMechanismType.PauseResultNativeCd,
						cdOrIntervalSeconds = 60f,
					},
				},
			};
		}

		/// <summary>GG2：每页 Other 原生无 CD + 暂停/结算原生 + 60s 自弹 Loop。</summary>
		public static GgTierPlayStrategy CreateGg2() {
			return new GgTierPlayStrategy {
				ggLevel = 2,
				mechanisms = new List<GgPlayMechanism> {
					new GgPlayMechanism {
						mechanismType = GgPlayMechanismType.PauseResultNativeCd,
						cdOrIntervalSeconds = 0f,
					},
					new GgPlayMechanism {
						mechanismType = GgPlayMechanismType.OtherNativeOnOpenCd,
						cdOrIntervalSeconds = 0f,
					},
					new GgPlayMechanism {
						mechanismType = GgPlayMechanismType.LoopNativeAutoPoll,
						cdOrIntervalSeconds = 60f,
					},
				},
			};
		}

		/// <summary>GG3：每页 Other 原生无 CD + 暂停/结算原生 + 30s 自弹 Loop。</summary>
		public static GgTierPlayStrategy CreateGg3() {
			return new GgTierPlayStrategy {
				ggLevel = 3,
				mechanisms = new List<GgPlayMechanism> {
					new GgPlayMechanism {
						mechanismType = GgPlayMechanismType.PauseResultNativeCd,
						cdOrIntervalSeconds = 0f,
					},
					new GgPlayMechanism {
						mechanismType = GgPlayMechanismType.OtherNativeOnOpenCd,
						cdOrIntervalSeconds = 0f,
					},
					new GgPlayMechanism {
						mechanismType = GgPlayMechanismType.LoopNativeAutoPoll,
						cdOrIntervalSeconds = 30f,
					},
				},
			};
		}
	}

	public static class GgTierPlayStrategyResolver {
		public static int GetCurrentGgLevel() {
			return AdLimit.GetGGType(0);
		}

		public static int GetGgLevelForRule(AdSlotLimitRule rule) {
			if (rule == null) return GetCurrentGgLevel();
			return AdLimit.GetGGType(rule.indexOfGG);
		}

		public static AdSlotGgTierSetting FindSlotGgTierSetting(AdSlotLimitRule rule, int ggLevel) {
			if (rule?.ggTierSettings == null || ggLevel < 0) return null;
			for (int i = 0; i < rule.ggTierSettings.Count; i++) {
				if (rule.ggTierSettings[i].ggLevel == ggLevel) {
					return rule.ggTierSettings[i];
				}
			}
			return null;
		}

		public static bool ShouldApplySlotGgTierRule(AdSlotLimitRule rule) {
			if (rule == null || !rule.useGgTierSettings ||
				rule.ggTierSettings == null || rule.ggTierSettings.Count == 0) {
				return false;
			}
			if (AdSlotTypeUtility.IsLoopSlot(rule.slotType)) {
				return rule.useGgType;
			}
			return true;
		}

		public static bool IsSlotAllowedForCurrentGgTier(AdSlotLimitRule rule) {
			if (rule == null) return true;
			int ggLevel = GetGgLevelForRule(rule);
			if (ggLevel < 0) return true;

			if (rule.useGgTierSettings) {
				if (AdSlotTypeUtility.IsLoopSlot(rule.slotType) && !rule.useGgType) {
					return true;
				}
				var setting = FindSlotGgTierSetting(rule, ggLevel);
				if (setting == null) return false;
				return setting.allowShow;
			}
			return true;
		}

		public static GgCdGroup GetCdGroupForSlot(AdSlotType slot) {
			switch (slot) {
				case AdSlotType.PauseNative:
				case AdSlotType.ResultNative:
				case AdSlotType.Insert:
					return GgCdGroup.PauseResult;
				case AdSlotType.OtherNative:
					return GgCdGroup.OtherNative;
				default:
					return GgCdGroup.None;
			}
		}

		public static GgTierPlayStrategy FindTier(AdPlayTimingPara playTiming, int ggLevel) {
			if (playTiming?.ggTierStrategies == null || ggLevel < 0) return null;
			for (int i = 0; i < playTiming.ggTierStrategies.Count; i++) {
				if (playTiming.ggTierStrategies[i].ggLevel == ggLevel) {
					return playTiming.ggTierStrategies[i];
				}
			}
			return null;
		}

		public static GgPlayMechanism FindMechanism(GgTierPlayStrategy tier, GgPlayMechanismType type) {
			if (tier?.mechanisms == null) return null;
			for (int i = 0; i < tier.mechanisms.Count; i++) {
				if (tier.mechanisms[i].mechanismType == type) {
					return tier.mechanisms[i];
				}
			}
			return null;
		}

		public static ResolvedSlotCd ResolveSlotCd(AdPlayTimingPara playTiming, AdSlotType slot, SlotCdConfig ruleCd, AdSlotLimitRule rule = null) {
			int ggLevel = GetGgLevelForRule(rule);

			if (ShouldApplySlotGgTierRule(rule) && ggLevel >= 0) {
				var slotTier = FindSlotGgTierSetting(rule, ggLevel);
				if (slotTier != null) {
					return new ResolvedSlotCd {
						cd = SlotCdConfigUtility.FromSeconds(slotTier.slotCdSeconds),
						group = GetCdGroupForSlot(slot),
					};
				}
			}

			if (playTiming == null || !playTiming.useGgTierPlayStrategy) {
				return ResolvedSlotCd.FromRule(ruleCd);
			}

			if (ggLevel < 0) {
				return ResolvedSlotCd.FromRule(ruleCd);
			}

			var tier = FindTier(playTiming, ggLevel);
			if (tier == null) {
				return ResolvedSlotCd.FromRule(ruleCd);
			}

			switch (slot) {
				case AdSlotType.PauseNative:
				case AdSlotType.ResultNative:
				case AdSlotType.Insert: {
					var mech = FindMechanism(tier, GgPlayMechanismType.PauseResultNativeCd);
					if (mech == null) return ResolvedSlotCd.FromRule(ruleCd);
					return new ResolvedSlotCd {
						cd = ToSlotCd(mech.cdOrIntervalSeconds),
						group = GgCdGroup.PauseResult,
					};
				}
				case AdSlotType.OtherNative: {
					var mech = FindMechanism(tier, GgPlayMechanismType.OtherNativeOnOpenCd);
					if (mech == null) return ResolvedSlotCd.FromRule(ruleCd);
					return new ResolvedSlotCd {
						cd = ToSlotCd(mech.cdOrIntervalSeconds),
						group = GgCdGroup.OtherNative,
					};
				}
				default:
					return ResolvedSlotCd.FromRule(ruleCd);
			}
		}

		public static float ResolveLoopNativeInterval(AdPlayTimingPara playTiming) {
			if (playTiming == null) return 30f;
			if (playTiming.useGgTierPlayStrategy) {
				int ggLevel = GetCurrentGgLevel();
				if (ggLevel >= 0) {
					var tier = FindTier(playTiming, ggLevel);
					var loopMech = FindMechanism(tier, GgPlayMechanismType.LoopNativeAutoPoll);
					if (loopMech != null) {
						return Mathf.Max(loopMech.cdOrIntervalSeconds, 1f);
					}
				}
			}
			return Mathf.Max(playTiming.loopNativeInterval, 1f);
		}

		public static bool IsLoopAutoPollEnabled(AdPlayTimingPara playTiming) {
			if (playTiming == null) return true;
			if (!playTiming.useGgTierPlayStrategy) return true;
			int ggLevel = GetCurrentGgLevel();
			if (ggLevel < 0) return true;
			var tier = FindTier(playTiming, ggLevel);
			if (tier == null) return true;
			return FindMechanism(tier, GgPlayMechanismType.LoopNativeAutoPoll) != null;
		}

		public static float ResolveLoopInterval(AdSlotLimitRule rule, AdPlayTimingPara playTiming, AdSlotType slot) {
			if (slot != AdSlotType.LoopNative && slot != AdSlotType.LoopBanner) {
				return 30f;
			}

			if (ShouldApplySlotGgTierRule(rule)) {
				int ggLevel = GetGgLevelForRule(rule);
				if (ggLevel >= 0) {
					var tierSetting = FindSlotGgTierSetting(rule, ggLevel);
					if (tierSetting != null && tierSetting.useLoopInterval) {
						return tierSetting.loopIntervalSeconds > 0f
							? Mathf.Max(tierSetting.loopIntervalSeconds, 1f)
							: 30f;
					}
				}
			}

			if (rule != null && rule.useLoopInterval) {
				return rule.loopIntervalSeconds > 0f
					? Mathf.Max(rule.loopIntervalSeconds, 1f)
					: 30f;
			}

			if (slot == AdSlotType.LoopNative) {
				return ResolveLoopNativeInterval(playTiming);
			}
			return AdPlayTimingController.LoopBannerInterval;
		}

		public static bool IsLoopPollEnabled(AdSlotLimitRule rule, AdPlayTimingPara playTiming, AdSlotType slot) {
			if (slot != AdSlotType.LoopNative && slot != AdSlotType.LoopBanner) {
				return false;
			}
			if (rule != null && !EvaluateSlotAllowedForLoop(rule)) {
				return false;
			}
			if (ShouldApplySlotGgTierRule(rule)) {
				int ggLevel = GetGgLevelForRule(rule);
				if (ggLevel >= 0) {
					var tierSetting = FindSlotGgTierSetting(rule, ggLevel);
					if (tierSetting != null && tierSetting.useLoopInterval) {
						return tierSetting.allowShow && tierSetting.loopIntervalSeconds > 0f;
					}
				}
			}
			if (rule != null && rule.useLoopInterval) {
				return rule.loopIntervalSeconds > 0f;
			}
			if (slot == AdSlotType.LoopNative) {
				return IsLoopAutoPollEnabled(playTiming);
			}
			return true;
		}

		static bool EvaluateSlotAllowedForLoop(AdSlotLimitRule rule) {
			if (rule == null) return true;
			if (!ShouldApplySlotGgTierRule(rule)) return true;
			return IsSlotAllowedForCurrentGgTier(rule);
		}

		static SlotCdConfig ToSlotCd(float seconds) {
			return SlotCdConfigUtility.FromSeconds(seconds);
		}
	}
}
