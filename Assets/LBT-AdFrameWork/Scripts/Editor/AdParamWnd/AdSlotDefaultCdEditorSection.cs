#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace LBT.AdFrame.Editor {
	public static class AdSlotDefaultCdEditorSection {
		public static VisualElement Build(
			VisualElement parent,
			SerializedProperty ruleProp,
			AdSlotType slotType,
			Action onSummaryUpdate) {
			if (parent == null || ruleProp == null) {
				return null;
			}

			var section = new VisualElement();
			section.AddToClassList("slot-rule-default-cd-section");
			parent.Add(section);

			var header = new Label("默认内置 CD");
			header.AddToClassList("slot-rules-list-header");
			section.Add(header);

			var hint = new Label(AdSlotTypeUtility.IsLoopSlot(slotType)
				? "展示后冷却；与下方「循环间隔」不同。填 0 或 -1 表示无冷却；启用 GG 档位后，档位 CD 优先。"
				: "填 0 或 -1 表示无冷却；启用 GG 档位细分后，档位 CD 优先于此处。");
			hint.AddToClassList("slot-rules-hint");
			section.Add(hint);

			var useSlotCdProp = ruleProp.FindPropertyRelative("useSlotCd");
			var secondsProp = ruleProp.FindPropertyRelative("slotCdSeconds");
			var secondsField = AddCompactField(section, secondsProp, "内置CD(秒)");

			void SyncEnabled() {
				if (useSlotCdProp != null) {
					useSlotCdProp.boolValue = true;
				}
			}

			secondsField?.RegisterValueChangeCallback(_ => {
				SyncEnabled();
				onSummaryUpdate?.Invoke();
			});
			SyncEnabled();

			return section;
		}

		public static string GetSummary(SerializedProperty ruleProp, AdSlotType slotType, SerializedProperty adLimitParaProp = null) {
			if (ruleProp == null) return null;
			bool ruleGg = ruleProp.FindPropertyRelative("useGgType")?.boolValue ?? false;
			bool globalGg = adLimitParaProp == null ||
				adLimitParaProp.FindPropertyRelative("useGgType").boolValue;
			bool ggActive = ruleGg && globalGg;
			var useTierProp = ruleProp.FindPropertyRelative("useGgTierSettings");
			var tierProp = ruleProp.FindPropertyRelative("ggTierSettings");
			bool tierActive = useTierProp != null && useTierProp.boolValue &&
				tierProp != null && tierProp.arraySize > 0 &&
				(!AdSlotTypeUtility.IsLoopSlot(slotType) || ggActive);
			if (tierActive) {
				return null;
			}
			var secondsProp = ruleProp.FindPropertyRelative("slotCdSeconds");
			if (secondsProp == null) return null;
			float sec = secondsProp.floatValue;
			return sec <= 0f ? null : $"默认CD{Mathf.RoundToInt(sec)}s";
		}

		static PropertyField AddCompactField(VisualElement parent, SerializedProperty property, string label) {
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
	}
}
#endif
