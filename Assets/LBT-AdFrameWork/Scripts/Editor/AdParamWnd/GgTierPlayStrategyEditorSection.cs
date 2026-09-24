#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace LBT.AdFrame.Editor {
	public static class GgTierPlayStrategyEditorSection {
		public static void Build(VisualElement parent, SerializedProperty playTimingProp, Action onDirty) {
			if (playTimingProp == null) return;

			var header = new Label("GG 档位策略");
			header.AddToClassList("slot-rules-list-header");
			parent.Add(header);

			var section = new VisualElement();
			section.AddToClassList("gg-tier-strategy-section");
			parent.Add(section);

			var hint = new Label("开启后按当前 GG 值匹配档位，读取机制列表覆盖广告位 CD。各档位可配置不同机制与时长。");
			hint.AddToClassList("slot-rules-hint");
			section.Add(hint);

			var useProp = playTimingProp.FindPropertyRelative("useGgTierPlayStrategy");
			var useField = new PropertyField(useProp, "启用 GG 档位策略");
			useField.AddToClassList("param-field");
			section.Add(useField);

			var tiersProp = playTimingProp.FindPropertyRelative("ggTierStrategies");
			var tiersContainer = new VisualElement();
			tiersContainer.AddToClassList("gg-tier-list");
			section.Add(tiersContainer);

			var buttonRow = new VisualElement();
			buttonRow.AddToClassList("slot-rules-button-row");
			section.Add(buttonRow);

			var initBtn = new Button(() => {
				ApplyDefaultThreeTiers(tiersProp);
				onDirty?.Invoke();
				RefreshTierList(tiersContainer, tiersProp, onDirty);
			}) { text = "初始化默认三档" };
			initBtn.AddToClassList("top-button");
			initBtn.AddToClassList("copy-button");
			buttonRow.Add(initBtn);

			var addTierBtn = new Button(() => {
				int nextLevel = GetNextGgLevel(tiersProp);
				int index = tiersProp.arraySize;
				tiersProp.InsertArrayElementAtIndex(index);
				var tierProp = tiersProp.GetArrayElementAtIndex(index);
				tierProp.FindPropertyRelative("ggLevel").intValue = nextLevel;
				tierProp.FindPropertyRelative("mechanisms").ClearArray();
				onDirty?.Invoke();
				RefreshTierList(tiersContainer, tiersProp, onDirty);
			}) { text = "添加 GG 档位" };
			addTierBtn.AddToClassList("top-button");
			addTierBtn.AddToClassList("copy-button");
			buttonRow.Add(addTierBtn);

			void UpdateVisibility() {
				bool visible = useProp.boolValue;
				tiersContainer.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
				buttonRow.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
			}

			UpdateVisibility();
			useField.RegisterValueChangeCallback(_ => UpdateVisibility());
			RefreshTierList(tiersContainer, tiersProp, onDirty);
		}

		static void RefreshTierList(VisualElement container, SerializedProperty tiersProp, Action onDirty) {
			container.Clear();
			if (tiersProp == null) return;

			for (int i = 0; i < tiersProp.arraySize; i++) {
				container.Add(CreateTierCard(tiersProp, i, () => {
					onDirty?.Invoke();
					RefreshTierList(container, tiersProp, onDirty);
				}));
			}
		}

		static VisualElement CreateTierCard(SerializedProperty tiersProp, int tierIndex, Action rebuild) {
			var tierProp = tiersProp.GetArrayElementAtIndex(tierIndex);
			var ggLevelProp = tierProp.FindPropertyRelative("ggLevel");
			var mechanismsProp = tierProp.FindPropertyRelative("mechanisms");

			var card = new VisualElement();
			card.AddToClassList("slot-rule-card");

			var titleRow = new VisualElement();
			titleRow.AddToClassList("slot-rule-title-row");

			var title = new Label($"GG {ggLevelProp.intValue}");
			title.AddToClassList("slot-rule-title");
			titleRow.Add(title);

			var removeBtn = new Button(() => {
				tiersProp.DeleteArrayElementAtIndex(tierIndex);
				rebuild();
			}) { text = "移除" };
			removeBtn.AddToClassList("top-button");
			removeBtn.AddToClassList("delete-button");
			titleRow.Add(removeBtn);
			card.Add(titleRow);

			var body = new VisualElement();
			body.AddToClassList("slot-rule-body");
			card.Add(body);

			var ggField = new PropertyField(ggLevelProp, "GG档位");
			ggField.AddToClassList("param-field");
			ggField.AddToClassList("slot-rule-compact-field");
			ggField.RegisterValueChangeCallback(_ => title.text = $"GG {ggLevelProp.intValue}");
			body.Add(ggField);

			var mechHeader = new Label("机制列表");
			mechHeader.AddToClassList("slot-rules-list-header");
			body.Add(mechHeader);

			var mechList = new VisualElement();
			mechList.AddToClassList("gg-mechanism-list");
			body.Add(mechList);

			void RefreshMechanisms() {
				mechList.Clear();
				for (int j = 0; j < mechanismsProp.arraySize; j++) {
					mechList.Add(CreateMechanismItem(mechanismsProp, j, RefreshMechanisms));
				}
			}

			var addMechBtn = new Button(() => {
				int idx = mechanismsProp.arraySize;
				mechanismsProp.InsertArrayElementAtIndex(idx);
				var mechProp = mechanismsProp.GetArrayElementAtIndex(idx);
				mechProp.FindPropertyRelative("mechanismType").enumValueIndex = (int)GgPlayMechanismType.PauseResultNativeCd;
				mechProp.FindPropertyRelative("cdOrIntervalSeconds").floatValue = 60f;
				RefreshMechanisms();
			}) { text = "添加机制" };
			addMechBtn.AddToClassList("top-button");
			addMechBtn.AddToClassList("copy-button");
			body.Add(addMechBtn);

			RefreshMechanisms();
			return card;
		}

		static VisualElement CreateMechanismItem(SerializedProperty mechanismsProp, int index, Action rebuild) {
			var mechProp = mechanismsProp.GetArrayElementAtIndex(index);
			var typeProp = mechProp.FindPropertyRelative("mechanismType");
			var secondsProp = mechProp.FindPropertyRelative("cdOrIntervalSeconds");

			var row = new VisualElement();
			row.AddToClassList("gg-mechanism-item");

			var choices = GetMechanismChoiceLabels();
			int typeIndex = Mathf.Clamp(typeProp.enumValueIndex, 0, choices.Count - 1);
			var typePopup = new PopupField<string>("机制类型", choices, choices[typeIndex]);
			typePopup.AddToClassList("param-field");
			typePopup.AddToClassList("slot-rule-compact-field");
			row.Add(typePopup);

			var currentType = (GgPlayMechanismType)typeIndex;
			var secondsField = new PropertyField(secondsProp, GetSecondsLabel(currentType));
			secondsField.AddToClassList("param-field");
			secondsField.AddToClassList("slot-rule-compact-field");
			row.Add(secondsField);

			typePopup.RegisterValueChangedCallback(evt => {
				int idx = choices.IndexOf(evt.newValue);
				if (idx < 0) return;
				typeProp.enumValueIndex = idx;
				secondsField.label = GetSecondsLabel((GgPlayMechanismType)idx);
			});

			var removeBtn = new Button(() => {
				mechanismsProp.DeleteArrayElementAtIndex(index);
				rebuild();
			}) { text = "移除" };
			removeBtn.AddToClassList("top-button");
			removeBtn.AddToClassList("delete-button");
			row.Add(removeBtn);

			return row;
		}

		static List<string> GetMechanismChoiceLabels() {
			return new List<string> {
				GgPlayMechanismUtility.GetDisplayName(GgPlayMechanismType.PauseResultNativeCd),
				GgPlayMechanismUtility.GetDisplayName(GgPlayMechanismType.OtherNativeOnOpenCd),
				GgPlayMechanismUtility.GetDisplayName(GgPlayMechanismType.LoopNativeAutoPoll),
			};
		}

		static string GetSecondsLabel(GgPlayMechanismType type) {
			return type == GgPlayMechanismType.LoopNativeAutoPoll ? "间隔(秒)" : "CD/间隔(秒)";
		}

		static int GetNextGgLevel(SerializedProperty tiersProp) {
			int max = 0;
			for (int i = 0; i < tiersProp.arraySize; i++) {
				int level = tiersProp.GetArrayElementAtIndex(i).FindPropertyRelative("ggLevel").intValue;
				if (level > max) max = level;
			}
			return max + 1;
		}

		public static void ApplyDefaultThreeTiers(SerializedProperty tiersProp) {
			if (tiersProp == null) return;
			var defaults = GgTierPlayStrategyDefaults.CreateDefaultThreeTiers();
			tiersProp.ClearArray();
			for (int i = 0; i < defaults.Count; i++) {
				tiersProp.InsertArrayElementAtIndex(i);
				CopyTierToProperty(tiersProp.GetArrayElementAtIndex(i), defaults[i]);
			}
		}

		static void CopyTierToProperty(SerializedProperty tierProp, GgTierPlayStrategy tier) {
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

		public static void ApplyDefaults(SerializedProperty playTimingProp) {
			if (playTimingProp == null) return;
			playTimingProp.FindPropertyRelative("useGgTierPlayStrategy").boolValue = true;
			ApplyDefaultThreeTiers(playTimingProp.FindPropertyRelative("ggTierStrategies"));
		}

		public static void ApplyFromRuntime(SerializedProperty playTimingProp, AdPlayTimingPara timing) {
			if (playTimingProp == null || timing == null) return;
			AdLimitPresetEditorUtility.CopyPlayTimingToProperty(timing, playTimingProp);
		}
	}
}
#endif
