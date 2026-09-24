#if UNITY_EDITOR
using System.Collections.Generic;

namespace LBT.AdFrame.Editor {
	/// <summary>根据当前广告参数生成运营用摘要文字。</summary>
	public static class AdParamSummaryTextBuilder {
		public static string Build(AdParam param) {
			if (param == null) return string.Empty;

			var lines = new List<string>();
			lines.Add($"{param.projectName} {FormatPlatform(param.platform)}");

			var shieldTags = CollectShieldTags(param);
			if (shieldTags.Count > 0) {
				lines.Add("+" + string.Join(" ", shieldTags));
			}

			foreach (string feature in CollectFeatureTags(param)) {
				lines.Add("+" + feature);
			}

			return string.Join("\n", lines);
		}

		static string FormatPlatform(Platform platform) {
			string name = platform.ToString();
			if (name.EndsWith("Rpk")) {
				return name.Substring(0, name.Length - 3).ToLowerInvariant() + " rpk";
			}
			if (name.EndsWith("Apk")) {
				return name.Substring(0, name.Length - 3).ToLowerInvariant() + " apk";
			}
			return name.ToLowerInvariant();
		}

		static List<string> CollectShieldTags(AdParam param) {
			var tags = new List<string>();
			var limit = param.AdLimitPara;
			if (limit == null) return tags;

			if (param.PackType == PackType.买量包 || limit.useGgType || AnySlotRule(limit, r => r.useGgType)) {
				tags.Add("买量屏蔽");
			}
			if (limit.useWorkingTime && AnySlotRule(limit, r => r.useWorkingTime)) {
				tags.Add("工作时间屏蔽");
			}
			if (limit.useLocation && AnySlotRule(limit, r => r.useLocation)) {
				tags.Add("地区屏蔽");
			}
			if (limit.useLimitTime && AnySlotRule(limit, r => r.useLimitTime)) {
				tags.Add("开放日期屏蔽");
			}

			return tags;
		}

		static List<string> CollectFeatureTags(AdParam param) {
			var tags = new List<string>();
			if (HasTreasureFeature(param)) {
				tags.Add("有宝箱");
			}
			return tags;
		}

		static bool HasTreasureFeature(AdParam param) {
			var limit = param?.AdLimitPara;
			if (limit?.slotRules == null || limit.slotRules.Count == 0) {
				return true;
			}

			return IsTreasureSlotEnabled(limit, AdSlotType.StartTreasure)
				|| IsTreasureSlotEnabled(limit, AdSlotType.ResultTreasure);
		}

		static bool IsTreasureSlotEnabled(AdLimitPara limit, AdSlotType slot) {
			AdSlotLimitRule rule = FindRule(limit, slot);
			if (rule == null) return false;
			if (rule.useBlackWhite && !rule.blackWhiteOpen) return false;
			return true;
		}

		static AdSlotLimitRule FindRule(AdLimitPara limit, AdSlotType slot) {
			if (limit?.slotRules == null) return null;
			for (int i = 0; i < limit.slotRules.Count; i++) {
				if (limit.slotRules[i].slotType == slot) {
					return limit.slotRules[i];
				}
			}
			return null;
		}

		static bool AnySlotRule(AdLimitPara limit, System.Func<AdSlotLimitRule, bool> predicate) {
			if (limit?.slotRules == null || limit.slotRules.Count == 0) {
				return true;
			}
			for (int i = 0; i < limit.slotRules.Count; i++) {
				if (predicate(limit.slotRules[i])) return true;
			}
			return false;
		}
	}
}
#endif
