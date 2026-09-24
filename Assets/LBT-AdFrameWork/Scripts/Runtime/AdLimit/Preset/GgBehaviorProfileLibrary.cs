using System.Collections.Generic;

namespace LBT.AdFrame {
	/// <summary>
	/// 可复用的 GG 玩法档位：普通 / 小邓 / 小韦。
	/// 屏蔽（哪些广告位在 GG1/2/3 展示）与玩法（CD、自弹）分离，可叠加到地区/日期屏蔽上。
	/// </summary>
	public enum GgBehaviorProfileKind {
		Standard,
		XiaoDeng,
		XiaoWei,
	}

	public static class GgBehaviorProfileLibrary {
		public static string GetDisplayName(GgBehaviorProfileKind kind) {
			switch (kind) {
				case GgBehaviorProfileKind.Standard: return "GG档位·普通";
				case GgBehaviorProfileKind.XiaoDeng: return "GG档位·小邓";
				case GgBehaviorProfileKind.XiaoWei: return "GG档位·小韦";
				default: return kind.ToString();
			}
		}

		public static string GetDescription(GgBehaviorProfileKind kind) {
			switch (kind) {
				case GgBehaviorProfileKind.Standard:
					return "GG1审核无宝箱/Banner/Other；GG2提AP；GG3提激励宝箱。";
				case GgBehaviorProfileKind.XiaoDeng:
					return "暂停/结算=PauseNative+ResultNative；Other=OtherNative（非Insert）。VIVO：GG1暂停结算原生CD60无自弹；GG2/3 Other原生+循环自弹。OPPO：GG1暂停结算原生CD60；GG2 Other原生CD60+100s自弹(最小20s间隔)。";
				case GgBehaviorProfileKind.XiaoWei:
					return "暂停/结算=PauseNative+ResultNative；Other=OtherNative（非Insert）。VIVO：GG1暂停结算原生无CD；GG2/3 Other原生+40s自弹；GG3宝箱。OPPO：GG1暂停结算原生CD90；GG2/3 90s自弹+暂停结算/Other原生。";
				default: return string.Empty;
			}
		}

		public static void ApplyShield(
			AdLimitPara para,
			GgBehaviorProfileKind kind,
			bool preserveGlobalShields = false,
			Platform platform = Platform.VivoRpk) {
			if (para == null) return;
			if (!preserveGlobalShields) {
				AdLimitPresetBuilder.ClearGlobalShields(para);
			}
			AdLimitPresetBuilder.ApplyGgTierStandard(para);
			if (kind == GgBehaviorProfileKind.XiaoDeng || kind == GgBehaviorProfileKind.XiaoWei) {
				ApplyNativeGgTierOverrides(para, kind, platform);
			}
		}

		public static void ApplyPlayTiming(AdPlayTimingPara timing, GgBehaviorProfileKind kind, Platform platform = Platform.VivoRpk) {
			if (timing == null) return;
			switch (kind) {
				case GgBehaviorProfileKind.Standard:
					timing.useGgTierPlayStrategy = false;
					timing.useLoopCd = false;
					timing.useInsertCd = false;
					break;
				case GgBehaviorProfileKind.XiaoDeng:
					timing.useGgTierPlayStrategy = true;
					timing.useInsertCd = false;
					timing.useLoopCd = IsOppoPlatform(platform);
					timing.loopCdSeconds = IsOppoPlatform(platform) ? 20f : 0f;
					timing.ggTierStrategies = CreateXiaoDengPlayTiers(platform);
					break;
				case GgBehaviorProfileKind.XiaoWei:
					timing.useGgTierPlayStrategy = true;
					timing.useLoopCd = false;
					timing.useInsertCd = false;
					timing.ggTierStrategies = CreateXiaoWeiPlayTiers(platform);
					break;
			}
			SyncLoopIntervalFromProfile(timing, kind, platform);
		}

		public static void ApplyLocationThreeDayWithGgShield(
			AdLimitPara para,
			GgBehaviorProfileKind ggProfile,
			Platform platform = Platform.VivoRpk) {
			AdLimitPresetBuilder.ApplyLocationPartialThreeDayWithGgStandard(para);
			if (ggProfile == GgBehaviorProfileKind.XiaoDeng || ggProfile == GgBehaviorProfileKind.XiaoWei) {
				ApplyNativeGgTierOverrides(para, ggProfile, platform);
			}
		}

		public static void ApplyFull(
			AdLimitPara limitPara,
			AdPlayTimingPara playTiming,
			GgBehaviorProfileKind kind,
			bool preserveGlobalShields = false,
			Platform platform = Platform.VivoRpk) {
			ApplyShield(limitPara, kind, preserveGlobalShields, platform);
			ApplyPlayTiming(playTiming, kind, platform);
			ApplyLoopIntervalToSlots(limitPara, kind, platform);
		}

		static bool IsOppoPlatform(Platform platform) {
			return platform == Platform.OppoRpk || platform == Platform.OppoApk;
		}

		static void ApplyNativeGgTierOverrides(AdLimitPara para, GgBehaviorProfileKind kind, Platform platform) {
			var pauseResultSettings = GetPauseResultTierSettings(kind, platform);
			ApplyTierSettingsToSlot(para, AdSlotType.PauseNative, pauseResultSettings);
			ApplyTierSettingsToSlot(para, AdSlotType.ResultNative, pauseResultSettings);
			ApplyTierSettingsToSlot(para, AdSlotType.OtherNative, GetOtherNativeTierSettings(kind, platform));
		}

		static void ApplyTierSettingsToSlot(AdLimitPara para, AdSlotType slot, List<AdSlotGgTierSetting> settings) {
			if (settings == null || settings.Count == 0) return;
			var rule = AdLimitPresetBuilder.FindOrCreateSlotRule(para, slot);
			rule.useBlackWhite = false;
			rule.useLimitTime = false;
			rule.useWorkingTime = false;
			rule.useLocation = false;
			rule.useGgType = true;
			rule.indexOfGG = 0;
			rule.useGgTierSettings = true;
			rule.ggTierSettings = CloneTierSettings(settings);
		}

		static List<AdSlotGgTierSetting> CloneTierSettings(List<AdSlotGgTierSetting> source) {
			var list = new List<AdSlotGgTierSetting>(source.Count);
			for (int i = 0; i < source.Count; i++) {
				list.Add(new AdSlotGgTierSetting {
					ggLevel = source[i].ggLevel,
					allowShow = source[i].allowShow,
					slotCdSeconds = source[i].slotCdSeconds,
					useLoopInterval = source[i].useLoopInterval,
					loopIntervalSeconds = source[i].loopIntervalSeconds,
				});
			}
			return list;
		}

		static List<AdSlotGgTierSetting> GetPauseResultTierSettings(GgBehaviorProfileKind kind, Platform platform) {
			switch (kind) {
				case GgBehaviorProfileKind.XiaoDeng:
					return new List<AdSlotGgTierSetting> {
						Tier(1, true, 60f),
						Tier(2, true, 0f),
						Tier(3, true, 0f),
					};
				case GgBehaviorProfileKind.XiaoWei:
					if (IsOppoPlatform(platform)) {
						return new List<AdSlotGgTierSetting> {
							Tier(1, true, 90f),
							Tier(2, true, 0f),
							Tier(3, true, 0f),
						};
					}
					return new List<AdSlotGgTierSetting> {
						Tier(1, true, 0f),
						Tier(2, true, 0f),
						Tier(3, true, 0f),
					};
				default:
					return null;
			}
		}

		static List<AdSlotGgTierSetting> GetOtherNativeTierSettings(GgBehaviorProfileKind kind, Platform platform) {
			if (IsOppoPlatform(platform) && kind == GgBehaviorProfileKind.XiaoDeng) {
				return new List<AdSlotGgTierSetting> {
					Tier(1, false, 0f),
					Tier(2, true, 60f),
					Tier(3, true, 0f),
				};
			}
			return new List<AdSlotGgTierSetting> {
				Tier(1, false, 0f),
				Tier(2, true, 0f),
				Tier(3, true, 0f),
			};
		}

		static AdSlotGgTierSetting Tier(int level, bool allowShow, float seconds) {
			return new AdSlotGgTierSetting {
				ggLevel = level,
				allowShow = allowShow,
				slotCdSeconds = seconds,
			};
		}

		static List<GgTierPlayStrategy> CreateXiaoDengPlayTiers(Platform platform) {
			if (IsOppoPlatform(platform)) {
				return new List<GgTierPlayStrategy> {
					new GgTierPlayStrategy {
						ggLevel = 1,
						mechanisms = new List<GgPlayMechanism> {
							new GgPlayMechanism { mechanismType = GgPlayMechanismType.PauseResultNativeCd, cdOrIntervalSeconds = 60f },
						},
					},
					new GgTierPlayStrategy {
						ggLevel = 2,
						mechanisms = new List<GgPlayMechanism> {
							new GgPlayMechanism { mechanismType = GgPlayMechanismType.PauseResultNativeCd, cdOrIntervalSeconds = 0f },
							new GgPlayMechanism { mechanismType = GgPlayMechanismType.OtherNativeOnOpenCd, cdOrIntervalSeconds = 60f },
							new GgPlayMechanism { mechanismType = GgPlayMechanismType.LoopNativeAutoPoll, cdOrIntervalSeconds = 100f },
						},
					},
					new GgTierPlayStrategy {
						ggLevel = 3,
						mechanisms = new List<GgPlayMechanism> {
							new GgPlayMechanism { mechanismType = GgPlayMechanismType.PauseResultNativeCd, cdOrIntervalSeconds = 0f },
							new GgPlayMechanism { mechanismType = GgPlayMechanismType.OtherNativeOnOpenCd, cdOrIntervalSeconds = 0f },
							new GgPlayMechanism { mechanismType = GgPlayMechanismType.LoopNativeAutoPoll, cdOrIntervalSeconds = 30f },
						},
					},
				};
			}
			return new List<GgTierPlayStrategy> {
				new GgTierPlayStrategy {
					ggLevel = 1,
					mechanisms = new List<GgPlayMechanism> {
						new GgPlayMechanism { mechanismType = GgPlayMechanismType.PauseResultNativeCd, cdOrIntervalSeconds = 60f },
					},
				},
				new GgTierPlayStrategy {
					ggLevel = 2,
					mechanisms = new List<GgPlayMechanism> {
						new GgPlayMechanism { mechanismType = GgPlayMechanismType.PauseResultNativeCd, cdOrIntervalSeconds = 0f },
						new GgPlayMechanism { mechanismType = GgPlayMechanismType.OtherNativeOnOpenCd, cdOrIntervalSeconds = 0f },
						new GgPlayMechanism { mechanismType = GgPlayMechanismType.LoopNativeAutoPoll, cdOrIntervalSeconds = 60f },
					},
				},
				new GgTierPlayStrategy {
					ggLevel = 3,
					mechanisms = new List<GgPlayMechanism> {
						new GgPlayMechanism { mechanismType = GgPlayMechanismType.PauseResultNativeCd, cdOrIntervalSeconds = 0f },
						new GgPlayMechanism { mechanismType = GgPlayMechanismType.OtherNativeOnOpenCd, cdOrIntervalSeconds = 0f },
						new GgPlayMechanism { mechanismType = GgPlayMechanismType.LoopNativeAutoPoll, cdOrIntervalSeconds = 30f },
					},
				},
			};
		}

		static List<GgTierPlayStrategy> CreateXiaoWeiPlayTiers(Platform platform) {
			if (IsOppoPlatform(platform)) {
				return new List<GgTierPlayStrategy> {
					new GgTierPlayStrategy {
						ggLevel = 1,
						mechanisms = new List<GgPlayMechanism> {
							new GgPlayMechanism { mechanismType = GgPlayMechanismType.PauseResultNativeCd, cdOrIntervalSeconds = 90f },
						},
					},
					new GgTierPlayStrategy {
						ggLevel = 2,
						mechanisms = new List<GgPlayMechanism> {
							new GgPlayMechanism { mechanismType = GgPlayMechanismType.PauseResultNativeCd, cdOrIntervalSeconds = 0f },
							new GgPlayMechanism { mechanismType = GgPlayMechanismType.OtherNativeOnOpenCd, cdOrIntervalSeconds = 0f },
							new GgPlayMechanism { mechanismType = GgPlayMechanismType.LoopNativeAutoPoll, cdOrIntervalSeconds = 90f },
						},
					},
					new GgTierPlayStrategy {
						ggLevel = 3,
						mechanisms = new List<GgPlayMechanism> {
							new GgPlayMechanism { mechanismType = GgPlayMechanismType.PauseResultNativeCd, cdOrIntervalSeconds = 0f },
							new GgPlayMechanism { mechanismType = GgPlayMechanismType.OtherNativeOnOpenCd, cdOrIntervalSeconds = 0f },
							new GgPlayMechanism { mechanismType = GgPlayMechanismType.LoopNativeAutoPoll, cdOrIntervalSeconds = 90f },
						},
					},
				};
			}
			return new List<GgTierPlayStrategy> {
				new GgTierPlayStrategy {
					ggLevel = 1,
					mechanisms = new List<GgPlayMechanism> {
						new GgPlayMechanism { mechanismType = GgPlayMechanismType.PauseResultNativeCd, cdOrIntervalSeconds = 0f },
					},
				},
				new GgTierPlayStrategy {
					ggLevel = 2,
					mechanisms = new List<GgPlayMechanism> {
						new GgPlayMechanism { mechanismType = GgPlayMechanismType.PauseResultNativeCd, cdOrIntervalSeconds = 0f },
						new GgPlayMechanism { mechanismType = GgPlayMechanismType.OtherNativeOnOpenCd, cdOrIntervalSeconds = 0f },
						new GgPlayMechanism { mechanismType = GgPlayMechanismType.LoopNativeAutoPoll, cdOrIntervalSeconds = 40f },
					},
				},
				new GgTierPlayStrategy {
					ggLevel = 3,
					mechanisms = new List<GgPlayMechanism> {
						new GgPlayMechanism { mechanismType = GgPlayMechanismType.PauseResultNativeCd, cdOrIntervalSeconds = 0f },
						new GgPlayMechanism { mechanismType = GgPlayMechanismType.OtherNativeOnOpenCd, cdOrIntervalSeconds = 0f },
						new GgPlayMechanism { mechanismType = GgPlayMechanismType.LoopNativeAutoPoll, cdOrIntervalSeconds = 40f },
					},
				},
			};
		}

		static void SyncLoopIntervalFromProfile(AdPlayTimingPara timing, GgBehaviorProfileKind kind, Platform platform) {
			if (timing == null || kind == GgBehaviorProfileKind.Standard) return;

			float interval = 30f;
			switch (kind) {
				case GgBehaviorProfileKind.XiaoDeng:
					interval = IsOppoPlatform(platform) ? 100f : 60f;
					break;
				case GgBehaviorProfileKind.XiaoWei:
					interval = IsOppoPlatform(platform) ? 90f : 40f;
					break;
			}
			timing.loopNativeInterval = interval;
			timing.loopBannerInterval = interval;
		}

		static void ApplyLoopIntervalToSlots(AdLimitPara para, GgBehaviorProfileKind kind, Platform platform) {
			if (para == null || kind == GgBehaviorProfileKind.Standard) return;

			switch (kind) {
				case GgBehaviorProfileKind.XiaoDeng:
					if (IsOppoPlatform(platform)) {
						SetLoopNativeGgTierIntervals(para,
							TierLoop(1, 0f),
							TierLoop(2, 100f),
							TierLoop(3, 30f));
					}
					else {
						SetLoopNativeGgTierIntervals(para,
							TierLoop(1, 0f),
							TierLoop(2, 60f),
							TierLoop(3, 30f));
					}
					SetLoopBannerInterval(para, IsOppoPlatform(platform) ? 100f : 60f);
					break;
				case GgBehaviorProfileKind.XiaoWei:
					float interval = IsOppoPlatform(platform) ? 90f : 40f;
					SetLoopNativeGgTierIntervals(para,
						TierLoop(1, 0f),
						TierLoop(2, interval),
						TierLoop(3, interval));
					SetLoopBannerInterval(para, interval);
					break;
			}
		}

		static AdSlotGgTierSetting TierLoop(int level, float seconds) {
			return new AdSlotGgTierSetting {
				ggLevel = level,
				allowShow = true,
				useLoopInterval = true,
				loopIntervalSeconds = seconds,
			};
		}

		static void SetLoopNativeGgTierIntervals(AdLimitPara para, params AdSlotGgTierSetting[] tiers) {
			var rule = AdLimitPresetBuilder.FindOrCreateSlotRule(para, AdSlotType.LoopNative);
			rule.useGgType = true;
			rule.indexOfGG = 0;
			rule.useGgTierSettings = true;
			rule.useLoopInterval = false;
			rule.ggTierSettings = CloneTierSettings(new List<AdSlotGgTierSetting>(tiers));
		}

		static void SetLoopBannerInterval(AdLimitPara para, float seconds) {
			var rule = AdLimitPresetBuilder.FindOrCreateSlotRule(para, AdSlotType.LoopBanner);
			rule.useGgTierSettings = false;
			rule.useLoopInterval = true;
			rule.loopIntervalSeconds = seconds;
		}
	}
}
