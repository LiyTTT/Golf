using System;
using System.Collections.Generic;

namespace LBT.AdFrame {
	public static class AdLimitPresetRegistry {
		public const string NoPlatformMatchId = "__no_platform_match__";
		public const string NoPlatformMatchLabel = "无相应平台";

		static readonly IAdLimitPreset DefaultThreeDayFallbackPreset = new AdLimitPresetDefinition(
			"default_three_day_shield",
			"默认·开放日期3工作日",
			AdLimitPresetGroup.Common,
			"开放日期前不展示（今天+3工作日），Banner/OtherNative 套用开放日期规则。",
			ctx => true,
			(p, _) => AdLimitPresetBuilder.ApplyThreeDayBannerOther(p));

		static readonly List<IAdLimitPreset> BuiltInPresets = BuildBuiltInPresets();
		static List<IAdLimitPreset> CustomPresets = new List<IAdLimitPreset>();
		static List<IAdLimitPreset> Presets = new List<IAdLimitPreset>();

		static AdLimitPresetRegistry() {
			RebuildPresetList();
		}

		public static IReadOnlyList<IAdLimitPreset> All => Presets;

		public static void ReplaceCustomPresets(IEnumerable<IAdLimitPreset> customs) {
			CustomPresets.Clear();
			if (customs != null) {
				foreach (var preset in customs) {
					if (preset != null) CustomPresets.Add(preset);
				}
			}
			RebuildPresetList();
		}

		static void RebuildPresetList() {
			Presets = new List<IAdLimitPreset>(BuiltInPresets);
			Presets.AddRange(CustomPresets);
		}

		public static IEnumerable<IAdLimitPreset> GetByGroup(AdLimitPresetGroup group) {
			for (int i = 0; i < Presets.Count; i++) {
				if (Presets[i].Group == group) {
					yield return Presets[i];
				}
			}
		}

		public static IEnumerable<IAdLimitPreset> GetByGroupAndContext(AdLimitPresetGroup group, AdLimitPresetContext context) {
			foreach (var preset in GetByGroup(group)) {
				if (preset.Matches(context)) {
					yield return preset;
				}
			}
		}

		public static IAdLimitPreset GetDefaultThreeDayFallback() => DefaultThreeDayFallbackPreset;

		public static bool IsNoPlatformMatchSelection(string id) {
			return id == NoPlatformMatchId;
		}

		public static IAdLimitPreset ResolvePresetForApply(string selectedPresetId) {
			if (IsNoPlatformMatchSelection(selectedPresetId) || string.IsNullOrEmpty(selectedPresetId)) {
				return DefaultThreeDayFallbackPreset;
			}
			var preset = FindById(selectedPresetId);
			return preset ?? DefaultThreeDayFallbackPreset;
		}

		public static IAdLimitPreset FindById(string id) {
			if (string.IsNullOrEmpty(id)) return null;
			if (id == DefaultThreeDayFallbackPreset.Id) return DefaultThreeDayFallbackPreset;
			for (int i = 0; i < Presets.Count; i++) {
				if (Presets[i].Id == id) {
					return Presets[i];
				}
			}
			return null;
		}

		public static IEnumerable<IAdLimitPreset> Match(AdLimitPresetContext context) {
			for (int i = 0; i < Presets.Count; i++) {
				if (Presets[i].Matches(context)) {
					yield return Presets[i];
				}
			}
		}

		public static IAdLimitPreset FindAutoMatch(AdLimitPresetContext context, AdLimitPresetGroup group) {
			IAdLimitPreset fallback = null;
			string platformKey = context.Platform.ToString().ToLowerInvariant();
			foreach (var preset in GetByGroup(group)) {
				if (!preset.Matches(context)) continue;
				if (preset.Id.Contains("_normal") && preset.Id.Contains(platformKey)) {
					return preset;
				}
				if (preset.Id.Contains(platformKey)) {
					fallback = preset;
				}
			}
			return fallback;
		}

		public static void Apply(IAdLimitPreset preset, AdLimitPara limitPara, AdParam adParam) {
			if (preset == null || limitPara == null) return;
			preset.Apply(limitPara, adParam);
		}

		static List<IAdLimitPreset> BuildBuiltInPresets() {
			var list = new List<IAdLimitPreset>();
			list.AddRange(FanZongPresets.All);
			list.AddRange(YeZiPresets.All);
			list.AddRange(LuPingPresets.All);
			list.AddRange(WangYongPresets.All);
			list.AddRange(LiYiFanPresets.All);
			list.AddRange(WangLingYiPresets.All);
			list.AddRange(LaoWanPresets.All);
			list.AddRange(ChenZhiQingPresets.All);
			list.AddRange(ChenZhiWenPresets.All);
			list.AddRange(WuQiLePresets.All);
			list.AddRange(GuoZongPresets.All);
			list.AddRange(ZongKaiPresets.All);
			list.AddRange(YeChenLinPresets.All);
			list.AddRange(SunBoPresets.All);
			list.AddRange(HuanYouPresets.All);
			list.AddRange(CommonPresets.All);
			list.AddRange(SpecialPresets.All);
			return list;
		}
	}

	sealed class AdLimitPresetDefinition : IAdLimitPreset {
		public string Id { get; }
		public string DisplayName { get; }
		public string Description { get; }
		public AdLimitPresetGroup Group { get; }
		readonly Func<AdLimitPresetContext, bool> _matcher;
		readonly Action<AdLimitPara, AdParam> _apply;

		public AdLimitPresetDefinition(
			string id,
			string displayName,
			AdLimitPresetGroup group,
			string description,
			Func<AdLimitPresetContext, bool> matcher,
			Action<AdLimitPara, AdParam> apply) {
			Id = id;
			DisplayName = displayName;
			Group = group;
			Description = description;
			_matcher = matcher;
			_apply = apply;
		}

		public bool Matches(AdLimitPresetContext context) {
			return _matcher != null && _matcher(context);
		}

		public void Apply(AdLimitPara limitPara, AdParam adParam) {
			_apply?.Invoke(limitPara, adParam);
		}
	}

	static class AdLimitPresetMatchers {
		public static Func<AdLimitPresetContext, bool> Platform(params Platform[] platforms) {
			return ctx => Array.IndexOf(platforms, ctx.Platform) >= 0;
		}

		public static Func<AdLimitPresetContext, bool> PlatformAndApk(Platform platform) {
			return ctx => ctx.Platform == platform && ctx.IsApk;
		}

		public static Func<AdLimitPresetContext, bool> PlatformAndRpk(Platform platform) {
			return ctx => ctx.Platform == platform && ctx.IsRpk;
		}
	}
}
