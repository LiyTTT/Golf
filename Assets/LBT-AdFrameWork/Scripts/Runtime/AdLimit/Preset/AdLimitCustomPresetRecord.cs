using System;
using System.Collections.Generic;
using UnityEngine;

namespace LBT.AdFrame {
	[Serializable]
	public class AdLimitCustomPresetCollection {
		public List<AdLimitCustomPresetRecord> presets = new List<AdLimitCustomPresetRecord>();
	}

	/// <summary>自定义预设 JSON 记录，可提交到 Git 与同事共享。</summary>
	[Serializable]
	public class AdLimitCustomPresetRecord {
		public string id;
		public string displayName;
		public string description;
		public int platform;
		public int packType;
		public AdLimitPara limitPara;
		public string author;
		public string createdAt;
	}

	[Serializable]
	public class AdLimitPresetCompareState {
		public AdLimitPara limitPara;
		public AdPlayTimingPara playTiming;
	}

	public static class AdLimitParaCloneUtility {
		public static AdLimitPara Clone(AdLimitPara source) {
			if (source == null) return new AdLimitPara();
			return JsonUtility.FromJson<AdLimitPara>(JsonUtility.ToJson(source));
		}

		public static void CopyTo(AdLimitPara source, AdLimitPara target) {
			if (source == null || target == null) return;
			var clone = Clone(source);
			target.useLimitTime = clone.useLimitTime;
			target.limitTime = clone.limitTime;
			target.useWorkingTime = clone.useWorkingTime;
			target.limitStrategy = clone.limitStrategy;
			target.useLocation = clone.useLocation;
			target.limitLocationType = clone.limitLocationType;
			target.useGgType = clone.useGgType;
			target.slotRules = clone.slotRules ?? new List<AdSlotLimitRule>();
		}
	}

	public sealed class AdLimitCustomPreset : IAdLimitPreset {
		readonly AdLimitCustomPresetRecord _record;

		public AdLimitCustomPreset(AdLimitCustomPresetRecord record) {
			_record = record;
		}

		public AdLimitCustomPresetRecord Record => _record;

		public string Id => _record?.id ?? string.Empty;
		public string DisplayName => _record?.displayName ?? string.Empty;
		public string Description => _record?.description ?? string.Empty;
		public AdLimitPresetGroup Group => AdLimitPresetGroup.Custom;

		public bool Matches(AdLimitPresetContext context) {
			if (_record == null) return false;
			return context.Platform == (Platform)_record.platform;
		}

		public void Apply(AdLimitPara limitPara, AdParam adParam) {
			if (limitPara == null || _record?.limitPara == null) return;
			AdLimitParaCloneUtility.CopyTo(_record.limitPara, limitPara);
		}
	}
}
