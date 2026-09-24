#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace LBT.AdFrame {
	public static class AdLimitPresetEditorUtility {
		public static Platform ReadPlatform(SerializedProperty paramProperty) {
			if (paramProperty == null) return Platform.VivoRpk;
			var platformProp = paramProperty.FindPropertyRelative("platform");
			if (platformProp == null) return Platform.VivoRpk;
			return (Platform)platformProp.intValue;
		}

		public static AdLimitPresetContext CreateContext(SerializedProperty paramProperty) {
			if (paramProperty == null) {
				return default;
			}
			return new AdLimitPresetContext {
				Platform = ReadPlatform(paramProperty),
				PackType = (PackType)paramProperty.FindPropertyRelative("PackType").enumValueIndex,
			};
		}

		public static void ApplyPresetToProperty(IAdLimitPreset preset, SerializedProperty adLimitParaProp, SerializedProperty paramProperty) {
			if (preset == null || adLimitParaProp == null) return;

			var limitPara = new AdLimitPara();
			var adParam = new AdParam {
				platform = paramProperty != null ? ReadPlatform(paramProperty) : Platform.VivoRpk,
				PackType = paramProperty != null ? (PackType)paramProperty.FindPropertyRelative("PackType").enumValueIndex : PackType.正常包,
				HKT_PKG = paramProperty?.FindPropertyRelative("HKT_PKG")?.stringValue ?? string.Empty,
				Changle = paramProperty?.FindPropertyRelative("Changle")?.stringValue ?? string.Empty,
				playTiming = ReadPlayTimingFromProperty(paramProperty?.FindPropertyRelative("playTiming")),
			};

			AdLimitPresetRegistry.Apply(preset, limitPara, adParam);
			CopyLimitParaToProperty(limitPara, adLimitParaProp);
			if (paramProperty != null) {
				CopyPlayTimingToProperty(adParam.playTiming, paramProperty.FindPropertyRelative("playTiming"));
			}
		}

		public static AdPlayTimingPara ReadPlayTimingFromProperty(SerializedProperty playTimingProp) {
			if (playTimingProp == null) return new AdPlayTimingPara();
			var timing = new AdPlayTimingPara {
				loopNativeInterval = playTimingProp.FindPropertyRelative("loopNativeInterval").floatValue,
				loopBannerInterval = playTimingProp.FindPropertyRelative("loopBannerInterval").floatValue,
				useInsertCd = playTimingProp.FindPropertyRelative("useInsertCd").boolValue,
				insertCdSeconds = playTimingProp.FindPropertyRelative("insertCdSeconds").floatValue,
				shareInsertLoopNativeCd = playTimingProp.FindPropertyRelative("shareInsertLoopNativeCd").boolValue,
				sharedCdSeconds = playTimingProp.FindPropertyRelative("sharedCdSeconds").floatValue,
				useLoopCd = playTimingProp.FindPropertyRelative("useLoopCd").boolValue,
				loopCdSeconds = playTimingProp.FindPropertyRelative("loopCdSeconds").floatValue,
				useGgTierPlayStrategy = playTimingProp.FindPropertyRelative("useGgTierPlayStrategy").boolValue,
				ggTierStrategies = new System.Collections.Generic.List<GgTierPlayStrategy>(),
			};
			var tiersProp = playTimingProp.FindPropertyRelative("ggTierStrategies");
			if (tiersProp != null) {
				for (int i = 0; i < tiersProp.arraySize; i++) {
					timing.ggTierStrategies.Add(ReadGgTierFromProperty(tiersProp.GetArrayElementAtIndex(i)));
				}
			}
			return timing;
		}

		public static void CopyPlayTimingToProperty(AdPlayTimingPara source, SerializedProperty playTimingProp) {
			if (source == null || playTimingProp == null) return;
			playTimingProp.FindPropertyRelative("loopNativeInterval").floatValue = source.loopNativeInterval;
			playTimingProp.FindPropertyRelative("loopBannerInterval").floatValue = source.loopBannerInterval;
			playTimingProp.FindPropertyRelative("useInsertCd").boolValue = source.useInsertCd;
			playTimingProp.FindPropertyRelative("insertCdSeconds").floatValue = source.insertCdSeconds;
			playTimingProp.FindPropertyRelative("shareInsertLoopNativeCd").boolValue = source.shareInsertLoopNativeCd;
			playTimingProp.FindPropertyRelative("sharedCdSeconds").floatValue = source.sharedCdSeconds;
			playTimingProp.FindPropertyRelative("useLoopCd").boolValue = source.useLoopCd;
			playTimingProp.FindPropertyRelative("loopCdSeconds").floatValue = source.loopCdSeconds;
			playTimingProp.FindPropertyRelative("useGgTierPlayStrategy").boolValue = source.useGgTierPlayStrategy;
			var tiersProp = playTimingProp.FindPropertyRelative("ggTierStrategies");
			tiersProp.ClearArray();
			if (source.ggTierStrategies == null) return;
			for (int i = 0; i < source.ggTierStrategies.Count; i++) {
				tiersProp.InsertArrayElementAtIndex(i);
				CopyGgTierToProperty(tiersProp.GetArrayElementAtIndex(i), source.ggTierStrategies[i]);
			}
		}

		static GgTierPlayStrategy ReadGgTierFromProperty(SerializedProperty tierProp) {
			if (tierProp == null) return new GgTierPlayStrategy();
			var tier = new GgTierPlayStrategy {
				ggLevel = tierProp.FindPropertyRelative("ggLevel").intValue,
				mechanisms = new System.Collections.Generic.List<GgPlayMechanism>(),
			};
			var mechProp = tierProp.FindPropertyRelative("mechanisms");
			if (mechProp == null) return tier;
			for (int i = 0; i < mechProp.arraySize; i++) {
				var item = mechProp.GetArrayElementAtIndex(i);
				tier.mechanisms.Add(new GgPlayMechanism {
					mechanismType = (GgPlayMechanismType)item.FindPropertyRelative("mechanismType").enumValueIndex,
					cdOrIntervalSeconds = item.FindPropertyRelative("cdOrIntervalSeconds").floatValue,
				});
			}
			return tier;
		}

		static void CopyGgTierToProperty(SerializedProperty tierProp, GgTierPlayStrategy tier) {
			if (tierProp == null || tier == null) return;
			tierProp.FindPropertyRelative("ggLevel").intValue = tier.ggLevel;
			var mechProp = tierProp.FindPropertyRelative("mechanisms");
			mechProp.ClearArray();
			if (tier.mechanisms == null) return;
			for (int i = 0; i < tier.mechanisms.Count; i++) {
				mechProp.InsertArrayElementAtIndex(i);
				var item = mechProp.GetArrayElementAtIndex(i);
				item.FindPropertyRelative("mechanismType").enumValueIndex = (int)tier.mechanisms[i].mechanismType;
				item.FindPropertyRelative("cdOrIntervalSeconds").floatValue = tier.mechanisms[i].cdOrIntervalSeconds;
			}
		}

		public static AdLimitPara ReadLimitParaFromProperty(SerializedProperty adLimitParaProp) {
			if (adLimitParaProp == null) return new AdLimitPara();

			var para = new AdLimitPara {
				useLimitTime = adLimitParaProp.FindPropertyRelative("useLimitTime").boolValue,
				limitTime = ReadSerializableDateTime(adLimitParaProp.FindPropertyRelative("limitTime")),
				useWorkingTime = adLimitParaProp.FindPropertyRelative("useWorkingTime").boolValue,
				limitStrategy = ReadLimitStrategy(adLimitParaProp.FindPropertyRelative("limitStrategy")),
				useLocation = adLimitParaProp.FindPropertyRelative("useLocation").boolValue,
				limitLocationType = (AdLocal)adLimitParaProp.FindPropertyRelative("limitLocationType").enumValueIndex,
				useGgType = adLimitParaProp.FindPropertyRelative("useGgType").boolValue,
				slotRules = new System.Collections.Generic.List<AdSlotLimitRule>(),
			};

			var slotRulesProp = adLimitParaProp.FindPropertyRelative("slotRules");
			for (int i = 0; i < slotRulesProp.arraySize; i++) {
				para.slotRules.Add(ReadSlotRuleFromProperty(slotRulesProp.GetArrayElementAtIndex(i)));
			}
			return para;
		}

		public static void CopyLimitParaToProperty(AdLimitPara source, SerializedProperty adLimitParaProp) {
			if (source == null || adLimitParaProp == null) return;

			adLimitParaProp.FindPropertyRelative("useLimitTime").boolValue = source.useLimitTime;
			CopySerializableDateTime(adLimitParaProp.FindPropertyRelative("limitTime"), source.limitTime);
			adLimitParaProp.FindPropertyRelative("useWorkingTime").boolValue = source.useWorkingTime;
			CopyLimitStrategy(adLimitParaProp.FindPropertyRelative("limitStrategy"), source.limitStrategy);
			adLimitParaProp.FindPropertyRelative("useLocation").boolValue = source.useLocation;
			adLimitParaProp.FindPropertyRelative("limitLocationType").enumValueIndex = (int)source.limitLocationType;
			adLimitParaProp.FindPropertyRelative("useGgType").boolValue = source.useGgType;

			var slotRulesProp = adLimitParaProp.FindPropertyRelative("slotRules");
			slotRulesProp.ClearArray();
			if (source.slotRules == null) return;
			for (int i = 0; i < source.slotRules.Count; i++) {
				slotRulesProp.InsertArrayElementAtIndex(i);
				CopySlotRuleToProperty(slotRulesProp.GetArrayElementAtIndex(i), source.slotRules[i]);
			}
		}

		static void CopySlotRuleToProperty(SerializedProperty ruleProp, AdSlotLimitRule rule) {
			if (ruleProp == null || rule == null) return;
			ruleProp.FindPropertyRelative("slotType").enumValueIndex = (int)rule.slotType;
			ruleProp.FindPropertyRelative("useBlackWhite").boolValue = rule.useBlackWhite;
			ruleProp.FindPropertyRelative("blackWhiteOpen").boolValue = rule.blackWhiteOpen;
			ruleProp.FindPropertyRelative("useLimitTime").boolValue = rule.useLimitTime;
			ruleProp.FindPropertyRelative("useWorkingTime").boolValue = rule.useWorkingTime;
			ruleProp.FindPropertyRelative("useLocation").boolValue = rule.useLocation;
			ruleProp.FindPropertyRelative("useGgType").boolValue = rule.useGgType;
			ruleProp.FindPropertyRelative("indexOfGG").intValue = rule.indexOfGG;
			ruleProp.FindPropertyRelative("useGgTierSettings").boolValue = rule.useGgTierSettings;
			CopyGgTierSettingsToProperty(ruleProp.FindPropertyRelative("ggTierSettings"), rule.ggTierSettings);
			ruleProp.FindPropertyRelative("slotCdSeconds").floatValue = rule.slotCdSeconds;
			ruleProp.FindPropertyRelative("useLoopInterval").boolValue = rule.useLoopInterval;
			ruleProp.FindPropertyRelative("loopIntervalSeconds").floatValue = rule.loopIntervalSeconds;
		}

		static void CopyGgTierSettingsToProperty(SerializedProperty listProp, System.Collections.Generic.List<AdSlotGgTierSetting> settings) {
			if (listProp == null) return;
			listProp.ClearArray();
			if (settings == null) return;
			for (int i = 0; i < settings.Count; i++) {
				listProp.InsertArrayElementAtIndex(i);
				var item = listProp.GetArrayElementAtIndex(i);
				item.FindPropertyRelative("ggLevel").intValue = settings[i].ggLevel;
				item.FindPropertyRelative("allowShow").boolValue = settings[i].allowShow;
				item.FindPropertyRelative("slotCdSeconds").floatValue = settings[i].slotCdSeconds;
				item.FindPropertyRelative("useLoopInterval").boolValue = settings[i].useLoopInterval;
				item.FindPropertyRelative("loopIntervalSeconds").floatValue = settings[i].loopIntervalSeconds;
			}
		}

		static void CopySerializableDateTime(SerializedProperty prop, SerializableDateTime value) {
			if (prop == null || value == null) return;
			prop.FindPropertyRelative("year").intValue = value.year;
			prop.FindPropertyRelative("month").intValue = value.month;
			prop.FindPropertyRelative("day").intValue = value.day;
			prop.FindPropertyRelative("hour").intValue = value.hour;
			prop.FindPropertyRelative("minute").intValue = value.minute;
			prop.FindPropertyRelative("second").intValue = value.second;
		}

		static SerializableDateTime ReadSerializableDateTime(SerializedProperty prop) {
			if (prop == null) return new SerializableDateTime();
			return new SerializableDateTime {
				year = prop.FindPropertyRelative("year").intValue,
				month = prop.FindPropertyRelative("month").intValue,
				day = prop.FindPropertyRelative("day").intValue,
				hour = prop.FindPropertyRelative("hour").intValue,
				minute = prop.FindPropertyRelative("minute").intValue,
				second = prop.FindPropertyRelative("second").intValue,
			};
		}

		static LimitStrategy ReadLimitStrategy(SerializedProperty prop) {
			if (prop == null) return new LimitStrategy();
			var start = prop.FindPropertyRelative("start");
			var end = prop.FindPropertyRelative("end");
			return new LimitStrategy {
				start = new time_h_m(
					start.FindPropertyRelative("hour").intValue,
					start.FindPropertyRelative("minute").intValue),
				end = new time_h_m(
					end.FindPropertyRelative("hour").intValue,
					end.FindPropertyRelative("minute").intValue),
			};
		}

		static AdSlotLimitRule ReadSlotRuleFromProperty(SerializedProperty ruleProp) {
			if (ruleProp == null) return new AdSlotLimitRule();
			var rule = new AdSlotLimitRule {
				slotType = (AdSlotType)ruleProp.FindPropertyRelative("slotType").enumValueIndex,
				useBlackWhite = ruleProp.FindPropertyRelative("useBlackWhite").boolValue,
				blackWhiteOpen = ruleProp.FindPropertyRelative("blackWhiteOpen").boolValue,
				useLimitTime = ruleProp.FindPropertyRelative("useLimitTime").boolValue,
				useWorkingTime = ruleProp.FindPropertyRelative("useWorkingTime").boolValue,
				useLocation = ruleProp.FindPropertyRelative("useLocation").boolValue,
				useGgType = ruleProp.FindPropertyRelative("useGgType").boolValue,
				indexOfGG = ruleProp.FindPropertyRelative("indexOfGG").intValue,
				useGgTierSettings = ruleProp.FindPropertyRelative("useGgTierSettings").boolValue,
				slotCdSeconds = ruleProp.FindPropertyRelative("slotCdSeconds").floatValue,
				useLoopInterval = ruleProp.FindPropertyRelative("useLoopInterval").boolValue,
				loopIntervalSeconds = ruleProp.FindPropertyRelative("loopIntervalSeconds").floatValue,
				ggTierSettings = new System.Collections.Generic.List<AdSlotGgTierSetting>(),
			};
			var tierProp = ruleProp.FindPropertyRelative("ggTierSettings");
			if (tierProp != null) {
				for (int i = 0; i < tierProp.arraySize; i++) {
					var item = tierProp.GetArrayElementAtIndex(i);
					rule.ggTierSettings.Add(new AdSlotGgTierSetting {
						ggLevel = item.FindPropertyRelative("ggLevel").intValue,
						allowShow = item.FindPropertyRelative("allowShow").boolValue,
						slotCdSeconds = item.FindPropertyRelative("slotCdSeconds").floatValue,
						useLoopInterval = item.FindPropertyRelative("useLoopInterval").boolValue,
						loopIntervalSeconds = item.FindPropertyRelative("loopIntervalSeconds").floatValue,
					});
				}
			}
			return rule;
		}

		static void CopyLimitStrategy(SerializedProperty prop, LimitStrategy value) {
			if (prop == null || value == null) return;
			var start = prop.FindPropertyRelative("start");
			var end = prop.FindPropertyRelative("end");
			if (value.start != null) {
				start.FindPropertyRelative("hour").intValue = value.start.hour;
				start.FindPropertyRelative("minute").intValue = value.start.minute;
			}
			if (value.end != null) {
				end.FindPropertyRelative("hour").intValue = value.end.hour;
				end.FindPropertyRelative("minute").intValue = value.end.minute;
			}
		}

		public static void LoadAppliedPresetSelection(
			SerializedProperty paramProperty,
			ref AdLimitPresetGroup group,
			ref string presetId) {
			if (paramProperty == null) return;

			var groupProp = paramProperty.FindPropertyRelative("appliedPresetGroup");
			var idProp = paramProperty.FindPropertyRelative("appliedPresetId");
			if (groupProp != null && groupProp.intValue >= 0) {
				group = (AdLimitPresetGroup)groupProp.intValue;
			}
			if (idProp != null && !string.IsNullOrEmpty(idProp.stringValue)) {
				presetId = idProp.stringValue;
			}
		}

		public static string CapturePresetSnapshot(SerializedProperty adLimitParaProp, SerializedProperty playTimingProp) {
			var state = new AdLimitPresetCompareState {
				limitPara = ReadLimitParaFromProperty(adLimitParaProp),
				playTiming = ReadPlayTimingFromProperty(playTimingProp),
			};
			return JsonUtility.ToJson(state);
		}

		public static bool IsModifiedFromAppliedPreset(SerializedProperty paramProperty, SerializedProperty adLimitParaProp) {
			if (paramProperty == null || adLimitParaProp == null) return false;
			string baseline = paramProperty.FindPropertyRelative("appliedPresetSnapshot")?.stringValue;
			if (string.IsNullOrEmpty(baseline)) return false;
			var playTimingProp = paramProperty.FindPropertyRelative("playTiming");
			return CapturePresetSnapshot(adLimitParaProp, playTimingProp) != baseline;
		}

		public static string GetAppliedPresetDisplayText(SerializedProperty paramProperty, SerializedProperty adLimitParaProp) {
			if (paramProperty == null) return "当前预设：未应用";

			string id = paramProperty.FindPropertyRelative("appliedPresetId")?.stringValue;
			if (string.IsNullOrEmpty(id)) return "当前预设：未应用";

			string presetName;
			if (AdLimitPresetRegistry.IsNoPlatformMatchSelection(id)) {
				presetName = $"{AdLimitPresetRegistry.GetDefaultThreeDayFallback().DisplayName}（默认）";
			}
			else {
				var preset = AdLimitPresetRegistry.FindById(id);
				presetName = preset?.DisplayName ?? id;
			}

			int groupInt = paramProperty.FindPropertyRelative("appliedPresetGroup")?.intValue ?? -1;
			string groupPart = groupInt >= 0
				? AdLimitPresetGroupUtility.GetDisplayName((AdLimitPresetGroup)groupInt)
				: string.Empty;
			string suffix = IsModifiedFromAppliedPreset(paramProperty, adLimitParaProp) ? " (修改版)" : "";

			return string.IsNullOrEmpty(groupPart)
				? $"当前预设：{presetName}{suffix}"
				: $"当前预设：{groupPart} / {presetName}{suffix}";
		}

		public static void BindAppliedPreset(
			SerializedProperty paramProperty,
			string presetId,
			AdLimitPresetGroup group,
			SerializedProperty adLimitParaProp) {
			if (paramProperty == null) return;

			var idProp = paramProperty.FindPropertyRelative("appliedPresetId");
			var groupProp = paramProperty.FindPropertyRelative("appliedPresetGroup");
			var snapshotProp = paramProperty.FindPropertyRelative("appliedPresetSnapshot");
			if (idProp != null) idProp.stringValue = presetId ?? string.Empty;
			if (groupProp != null) groupProp.intValue = (int)group;
			if (snapshotProp != null) {
				var playTimingProp = paramProperty.FindPropertyRelative("playTiming");
				snapshotProp.stringValue = CapturePresetSnapshot(adLimitParaProp, playTimingProp);
			}
		}
	}
}
#endif
