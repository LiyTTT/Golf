#if UNITY_EDITOR
using UnityEditor;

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
			};

			AdLimitPresetRegistry.Apply(preset, limitPara, adParam);
			CopyLimitParaToProperty(limitPara, adLimitParaProp);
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
			ruleProp.FindPropertyRelative("ggValue").intValue = rule.ggValue;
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
			return new AdSlotLimitRule {
				slotType = (AdSlotType)ruleProp.FindPropertyRelative("slotType").enumValueIndex,
				useBlackWhite = ruleProp.FindPropertyRelative("useBlackWhite").boolValue,
				blackWhiteOpen = ruleProp.FindPropertyRelative("blackWhiteOpen").boolValue,
				useLimitTime = ruleProp.FindPropertyRelative("useLimitTime").boolValue,
				useWorkingTime = ruleProp.FindPropertyRelative("useWorkingTime").boolValue,
				useLocation = ruleProp.FindPropertyRelative("useLocation").boolValue,
				useGgType = ruleProp.FindPropertyRelative("useGgType").boolValue,
				indexOfGG = ruleProp.FindPropertyRelative("indexOfGG").intValue,
				ggValue = ruleProp.FindPropertyRelative("ggValue").intValue,
			};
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
	}
}
#endif
