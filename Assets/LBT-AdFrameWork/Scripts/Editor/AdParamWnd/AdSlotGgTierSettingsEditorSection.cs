#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace LBT.AdFrame.Editor {
	public static class AdSlotGgTierSettingsEditorSection {
		public static void Build(
			VisualElement parent,
			SerializedProperty ruleProp,
			SerializedObject serializedObject,
			Action onDirty,
			Action onSummaryUpdate,
			bool showLoopIntervalFields = false,
			bool ggValidationMode = false) {
			if (parent == null || ruleProp == null) return;

			var useGgTierProp = ruleProp.FindPropertyRelative("useGgTierSettings");
			if (useGgTierProp == null) {
				Debug.LogWarning("AdSlotLimitRule 缺少 useGgTierSettings 字段，请重新编译脚本。");
				return;
			}

			PropertyField useGgTierField = null;
			if (!ggValidationMode) {
				useGgTierField = AddCompactField(parent, useGgTierProp, serializedObject, "按档位分别配置");
			}

			var tierSettingsContainer = new VisualElement();
			tierSettingsContainer.AddToClassList("slot-gg-tier-settings");
			parent.Add(tierSettingsContainer);

			var tierSettingsProp = ruleProp.FindPropertyRelative("ggTierSettings");

			void RefreshTierList() {
				tierSettingsContainer.Clear();
				if (!ggValidationMode && !useGgTierProp.boolValue) return;
				if (ggValidationMode && tierSettingsProp.arraySize == 0) return;

				var listHeader = new Label(showLoopIntervalFields
					? "各 GG 档位设置（展示 / CD / 循环间隔）"
					: "各 GG 档位设置（展示 / CD）");
				listHeader.AddToClassList("slot-rules-list-header");
				tierSettingsContainer.Add(listHeader);

				for (int i = 0; i < tierSettingsProp.arraySize; i++) {
					tierSettingsContainer.Add(CreateTierSettingItem(
						tierSettingsProp,
						i,
						serializedObject,
						showLoopIntervalFields,
						onDirty,
						RefreshTierList,
						onSummaryUpdate));
				}

				var buttonRow = new VisualElement();
				buttonRow.AddToClassList("slot-rules-button-row");
				tierSettingsContainer.Add(buttonRow);

				var addBtn = new Button(() => {
					serializedObject.ApplyModifiedProperties();
					serializedObject.Update();
					int idx = tierSettingsProp.arraySize;
					tierSettingsProp.InsertArrayElementAtIndex(idx);
					var item = tierSettingsProp.GetArrayElementAtIndex(idx);
					item.FindPropertyRelative("ggLevel").intValue = GetNextGgLevel(tierSettingsProp);
					item.FindPropertyRelative("allowShow").boolValue = true;
					item.FindPropertyRelative("slotCdSeconds").floatValue = 0f;
					item.FindPropertyRelative("useLoopInterval").boolValue = showLoopIntervalFields;
					item.FindPropertyRelative("loopIntervalSeconds").floatValue = 30f;
					serializedObject.ApplyModifiedProperties();
					onDirty?.Invoke();
					RefreshTierList();
					onSummaryUpdate?.Invoke();
				}) { text = "添加档位" };
				addBtn.AddToClassList("top-button");
				addBtn.AddToClassList("copy-button");
				buttonRow.Add(addBtn);

				var initBtn = new Button(() => {
					ApplyDefaultThreeTierSettings(tierSettingsProp, showLoopIntervalFields);
					serializedObject.ApplyModifiedProperties();
					onDirty?.Invoke();
					RefreshTierList();
					onSummaryUpdate?.Invoke();
				}) { text = "初始化GG1/2/3" };
				initBtn.AddToClassList("top-button");
				initBtn.AddToClassList("copy-button");
				buttonRow.Add(initBtn);
			}

			void UpdateVisibility() {
				if (ggValidationMode) {
					useGgTierProp.boolValue = true;
					tierSettingsContainer.style.display = DisplayStyle.Flex;
				}
				else {
					bool useTier = useGgTierProp.boolValue;
					tierSettingsContainer.style.display = useTier ? DisplayStyle.Flex : DisplayStyle.None;
				}
				RefreshTierList();
			}

			useGgTierField?.RegisterValueChangeCallback(_ => {
				UpdateVisibility();
				onSummaryUpdate?.Invoke();
			});

			UpdateVisibility();
		}

		static VisualElement CreateTierSettingItem(
			SerializedProperty tierSettingsProp,
			int index,
			SerializedObject serializedObject,
			bool showLoopIntervalFields,
			Action onDirty,
			Action rebuild,
			Action onSummaryUpdate) {
			var itemProp = tierSettingsProp.GetArrayElementAtIndex(index);
			var ggLevelProp = itemProp.FindPropertyRelative("ggLevel");
			var allowShowProp = itemProp.FindPropertyRelative("allowShow");
			var useSlotCdProp = itemProp.FindPropertyRelative("useSlotCd");
			var secondsProp = itemProp.FindPropertyRelative("slotCdSeconds");
			var useLoopIntervalProp = itemProp.FindPropertyRelative("useLoopInterval");
			var loopSecondsProp = itemProp.FindPropertyRelative("loopIntervalSeconds");
			int capturedIndex = index;

			var card = new VisualElement();
			card.AddToClassList("slot-gg-tier-item");

			var titleRow = new VisualElement();
			titleRow.AddToClassList("slot-rule-title-row");
			var title = new Label($"GG {ggLevelProp.intValue}");
			title.AddToClassList("slot-rule-title");
			titleRow.Add(title);

			var removeBtn = new Button(() => {
				if (!SerializedPropertyArrayEditorUtility.TryDeleteArrayElementAt(serializedObject, tierSettingsProp, capturedIndex)) {
					return;
				}
				onDirty?.Invoke();
				rebuild();
				onSummaryUpdate?.Invoke();
			}) { text = "移除" };
			removeBtn.AddToClassList("top-button");
			removeBtn.AddToClassList("delete-button");
			titleRow.Add(removeBtn);
			card.Add(titleRow);

			var ggField = AddCompactField(card, ggLevelProp, serializedObject, "GG档位");
			ggField?.RegisterValueChangeCallback(_ => title.text = $"GG {ggLevelProp.intValue}");

			var allowShowField = AddCompactField(card, allowShowProp, serializedObject, "允许展示");
			var cdGroup = CreateSubFields(card);
			var secondsField = AddCompactField(cdGroup, secondsProp, serializedObject, "内置CD(秒)");

			VisualElement loopGroup = null;
			VisualElement loopSecondsContainer = null;
			PropertyField useLoopField = null;
			if (showLoopIntervalFields) {
				loopGroup = CreateSubFields(card);
				useLoopField = AddCompactField(loopGroup, useLoopIntervalProp, serializedObject, "循环间隔");
				loopSecondsContainer = CreateSubFields(loopGroup);
				AddCompactField(loopSecondsContainer, loopSecondsProp, serializedObject, "间隔(秒)");
			}

			void UpdateCdVisibility() {
				bool allow = allowShowProp.boolValue;
				cdGroup.style.display = allow ? DisplayStyle.Flex : DisplayStyle.None;
				if (loopGroup != null) {
					loopGroup.style.display = allow ? DisplayStyle.Flex : DisplayStyle.None;
					loopSecondsContainer.style.display = allow && useLoopIntervalProp.boolValue
						? DisplayStyle.Flex
						: DisplayStyle.None;
				}
			}



			allowShowField?.RegisterValueChangeCallback(_ => {
				UpdateCdVisibility();
				onSummaryUpdate?.Invoke();
			});
			useLoopField?.RegisterValueChangeCallback(_ => {
				UpdateCdVisibility();
				onSummaryUpdate?.Invoke();
			});
			secondsField?.RegisterValueChangeCallback(_ => {
				onSummaryUpdate?.Invoke();
			});
			UpdateCdVisibility();

			return card;
		}

		public static void ApplyDefaultThreeTierSettings(SerializedProperty tierSettingsProp, bool withLoopInterval = false) {
			ApplyMinLevelShowTierSettings(tierSettingsProp, 1, withLoopInterval);
		}

		public static void ApplyMinLevelShowTierSettings(
			SerializedProperty tierSettingsProp,
			int minShowLevel,
			bool withLoopInterval = false,
			float loopSeconds = 30f) {
			if (tierSettingsProp == null) return;
			tierSettingsProp.ClearArray();
			var tiers = AdSlotGgTierSettingUtility.CreateMinLevelShowTiers(minShowLevel, withLoopInterval, loopSeconds);
			for (int i = 0; i < tiers.Count; i++) {
				AddTierSetting(
					tierSettingsProp,
					tiers[i].ggLevel,
					tiers[i].allowShow,
					tiers[i].slotCdSeconds,
					tiers[i].useLoopInterval,
					tiers[i].loopIntervalSeconds);
			}
		}

		static void AddTierSetting(
			SerializedProperty tierSettingsProp,
			int ggLevel,
			bool allowShow,
			float seconds,
			bool useLoopInterval,
			float loopSeconds) {
			int idx = tierSettingsProp.arraySize;
			tierSettingsProp.InsertArrayElementAtIndex(idx);
			var item = tierSettingsProp.GetArrayElementAtIndex(idx);
			item.FindPropertyRelative("ggLevel").intValue = ggLevel;
			item.FindPropertyRelative("allowShow").boolValue = allowShow;
			item.FindPropertyRelative("useSlotCd").boolValue = true;
			item.FindPropertyRelative("slotCdSeconds").floatValue = seconds;
			item.FindPropertyRelative("useLoopInterval").boolValue = useLoopInterval;
			item.FindPropertyRelative("loopIntervalSeconds").floatValue = loopSeconds;
		}

		static int GetNextGgLevel(SerializedProperty tierSettingsProp) {
			int max = 0;
			for (int i = 0; i < tierSettingsProp.arraySize; i++) {
				int level = tierSettingsProp.GetArrayElementAtIndex(i).FindPropertyRelative("ggLevel").intValue;
				if (level > max) max = level;
			}
			return max + 1;
		}

		static VisualElement CreateSubFields(VisualElement parent) {
			var container = new VisualElement();
			container.AddToClassList("slot-rule-sub-fields");
			parent.Add(container);
			return container;
		}

		static PropertyField AddCompactField(
			VisualElement parent,
			SerializedProperty property,
			SerializedObject serializedObject,
			string label) {
			if (property == null) return null;
			var field = new PropertyField(property, label);
			field.AddToClassList("param-field");
			field.AddToClassList("slot-rule-compact-field");
			field.style.marginTop = 0;
			field.style.marginBottom = 0;
			field.BindProperty(property);
			parent.Add(field);
			return field;
		}

		public static string GetSummary(
			SerializedProperty ruleProp,
			bool includeLoopInterval = false,
			SerializedProperty adLimitParaProp = null) {
			if (ruleProp == null) return null;

			var slotProp = ruleProp.FindPropertyRelative("slotType");
			var slot = slotProp != null ? (AdSlotType)slotProp.enumValueIndex : AdSlotType.OtherNative;
			bool isLoopSlot = AdSlotTypeUtility.IsLoopSlot(slot);
			bool ruleGg = ruleProp.FindPropertyRelative("useGgType")?.boolValue ?? false;
			bool globalGg = adLimitParaProp == null ||
				adLimitParaProp.FindPropertyRelative("useGgType").boolValue;
			bool ggActive = ruleGg && globalGg;
			bool useTier = ruleProp.FindPropertyRelative("useGgTierSettings")?.boolValue ?? false;
			bool showTierSummary = useTier && (!isLoopSlot || ggActive);

			if (showTierSummary) {
				return GetTierSummary(
					ruleProp.FindPropertyRelative("ggTierSettings"),
					includeLoopInterval && ggActive);
			}
			if (includeLoopInterval) {
				return GetRuleLoopIntervalSummary(ruleProp);
			}
			return null;
		}

		static string GetRuleLoopIntervalSummary(SerializedProperty ruleProp) {
			var useLoopProp = ruleProp.FindPropertyRelative("useLoopInterval");
			if (useLoopProp == null || !useLoopProp.boolValue) return null;
			var loopSecondsProp = ruleProp.FindPropertyRelative("loopIntervalSeconds");
			int sec = loopSecondsProp != null ? Mathf.RoundToInt(loopSecondsProp.floatValue) : 0;
			return sec > 0 ? $"Loop{sec}s" : "Loop关";
		}

		static string GetTierSummary(SerializedProperty tierSettingsProp, bool includeLoopInterval) {
			if (tierSettingsProp == null || tierSettingsProp.arraySize == 0) {
				return "档位细分";
			}
			var parts = new List<string>();
			for (int i = 0; i < tierSettingsProp.arraySize; i++) {
				var item = tierSettingsProp.GetArrayElementAtIndex(i);
				int level = item.FindPropertyRelative("ggLevel").intValue;
				if (!item.FindPropertyRelative("allowShow").boolValue) {
					parts.Add($"G{level}隐藏");
					continue;
				}
				if (includeLoopInterval && item.FindPropertyRelative("useLoopInterval").boolValue) {
					int loopSec = Mathf.RoundToInt(item.FindPropertyRelative("loopIntervalSeconds").floatValue);
					parts.Add(loopSec > 0 ? $"G{level}Loop{loopSec}s" : $"G{level}Loop关");
					continue;
				}
				float sec = item.FindPropertyRelative("slotCdSeconds").floatValue;
				if (sec <= 0f) {
					parts.Add($"G{level}无CD");
				}
				else {
					parts.Add($"G{level}CD{Mathf.RoundToInt(sec)}s");
				}
			}
			return parts.Count > 0 ? string.Join("/", parts) : "档位细分";
		}
	}
}
#endif
