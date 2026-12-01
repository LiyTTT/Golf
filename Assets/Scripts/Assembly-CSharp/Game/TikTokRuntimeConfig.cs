using System;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Game
{
	/// <summary>Session-only configuration. Login never delays gameplay or restores stale overrides.</summary>
	public static class TikTokRuntimeConfig
	{
		public sealed class Definition
		{
			public readonly string key, defaultValue, type;
			public readonly double min, max;
			internal Definition(string key, string value, string type = "bool", double min = 0, double max = 1)
			{ this.key = key; defaultValue = value; this.type = type; this.min = min; this.max = max; }
		}

		private const string DefaultTiers = "[{\"from_level\":0,\"x\":1.15},{\"from_level\":10,\"x\":1.2},{\"from_level\":20,\"x\":1.25}]";
		private static readonly Definition[] s_definitions = {
			new Definition("ads_enabled", "1"),
			new Definition("interstitial.enabled", "1"),
			new Definition("interstitial.i1_enabled", "1"), new Definition("interstitial.i2_enabled", "1"),
			new Definition("interstitial.i3_enabled", "1"), new Definition("interstitial.i4_enabled", "1"),
			new Definition("newbie_protect.shots", "5", "int", 0, 10000),
			new Definition("newbie_protect.seconds", "60", "float", 0, 86400),
			new Definition("interstitial.every_n_shots", "3", "int", 2, 10000),
			new Definition("interstitial.cooldown_seconds", "30", "float", 30, 86400),
			new Definition("interstitial.skip_after_rewarded_seconds", "20", "float", 0, 86400),
			new Definition("interstitial.club_return_every_n", "3", "int", 1, 10000),
			new Definition("interstitial.club_return_cooldown_seconds", "45", "float", 0, 86400),
			new Definition("interstitial.on_resume_after_seconds", "60", "float", 0, 86400),
			new Definition("interstitial.max_per_session", "25", "int", 0, 10000),
			new Definition("interstitial.max_per_day", "50", "int", 0, 10000),
			new Definition("rewarded.free_upgrade.enabled", "1"),
			new Definition("rewarded.free_upgrade.daily_cap_per_stat", "5", "int", 0, 10000),
			new Definition("rewarded.shot_coins_x3.enabled", "1"),
			new Definition("rewarded.shot_coins_x3.multiplier", "3", "int", 1, 10),
			new Definition("rewarded.shot_coins_x3.claim_delay_ms", "1500", "int", 0, 10000),
			new Definition("rewarded.coin_plus.enabled", "1"),
			new Definition("rewarded.coin_plus.reward_x_next_upgrade_cost", "2", "int", 1, 10),
			new Definition("rewarded.coin_plus.min_amount", "200", "int", 1, 1000000),
			new Definition("rewarded.coin_plus.daily_cap", "10", "int", 0, 10000),
			new Definition("rewarded.gem_plus.enabled", "1"),
			new Definition("rewarded.gem_plus.amount", "50", "int", 1, 1000000),
			new Definition("rewarded.gem_plus.daily_cap", "5", "int", 0, 10000),
			new Definition("rewarded.offline_x3.enabled", "1"),
			new Definition("rewarded.offline_x3.multiplier", "3", "int", 1, 10),
			new Definition("offline.enabled", "1"),
			new Definition("offline.min_minutes", "5", "float", 0, 1440),
			new Definition("offline.max_hours", "2", "float", 0, 24),
			new Definition("offline.rate_of_avg_shot", "0.5", "float", 0, 10),
			new Definition("economy.first_upgrade_free", "1"),
			new Definition("economy.upgrade_base_cost", "50", "int", 1, 1000000),
			new Definition("economy.upgrade_price_tiers", DefaultTiers, "tiers"),
			new Definition("rewarded.golfer_trial.enabled", "1"),
			new Definition("rewarded.golfer_trial.shots", "3", "int", 1, 20),
			new Definition("gift_wheel.cooldown_seconds", "14400", "int", 60, 604800),
			new Definition("rewarded.gift_wheel_respin.enabled", "1"),
			new Definition("rewarded.gift_wheel_reduce_cooldown.enabled", "1")
		};
		public static IReadOnlyList<Definition> Definitions { get; } = Array.AsReadOnly(s_definitions);

		public sealed class Snapshot
		{
			private readonly Dictionary<string, object> m_values;
			private readonly GameConfig.GameSettings.PriceMultiplier[] m_tiers;
			internal Snapshot(Dictionary<string, object> values, GameConfig.GameSettings.PriceMultiplier[] tiers)
			{ m_values = values; m_tiers = tiers; }
			public bool Bool(string key) => (bool)m_values[key];
			public int Int(string key) => (int)m_values[key];
			public float Number(string key) => (float)m_values[key];
			internal string AnalyticsVersion()
			{
				uint hash = 2166136261;
				foreach (char ch in JsonConvert.SerializeObject(new {values=m_values, tiers=m_tiers})) hash = unchecked((hash ^ ch) * 16777619);
				return "effective-" + hash.ToString("x8", CultureInfo.InvariantCulture);
			}
			public int GetUpgradePrice(int level, float priceMultiplier)
			{
				// Keep float rounding identical to the existing GameConfig price curve.
				float price = Int("economy.upgrade_base_cost");
				int tier = 0;
				for (int i = 0; i < level && price < int.MaxValue; i++)
				{
					while (tier < m_tiers.Length - 1 && i >= m_tiers[tier + 1].startLevel) tier++;
					price *= m_tiers[tier].multiplier;
				}
				return ClampCoins(price * priceMultiplier);
			}
			internal TikTokInterstitialSettings Interstitials => new TikTokInterstitialSettings {
				enabled = Bool("interstitial.enabled"),
				i1Enabled = Bool("interstitial.i1_enabled"), i2Enabled = Bool("interstitial.i2_enabled"),
				i3Enabled = Bool("interstitial.i3_enabled"), i4Enabled = Bool("interstitial.i4_enabled"),
				protectedShots = Int("newbie_protect.shots"), startupForegroundSeconds = Number("newbie_protect.seconds"),
				settlementEveryShots = Int("interstitial.every_n_shots"),
				globalCooldownSeconds = Number("interstitial.cooldown_seconds"),
				rewardedCooldownSeconds = Number("interstitial.skip_after_rewarded_seconds"),
				clubReturnEveryVisits = Int("interstitial.club_return_every_n"),
				clubReturnCooldownSeconds = Number("interstitial.club_return_cooldown_seconds"),
				backgroundThresholdSeconds = Number("interstitial.on_resume_after_seconds"),
				sessionLimit = Int("interstitial.max_per_session"), dailyLimit = Int("interstitial.max_per_day")
			};
		}

		public static bool IsActive {
			get {
#if UNITY_WEBGL && WEB_TIKTOK && !UNITY_EDITOR
				return true;
#elif UNITY_EDITOR
				return s_editorPreview;
#else
				return false;
#endif
			}
		}
		private static bool s_editorPreview;
#if UNITY_EDITOR
		private const string EditorPreviewOnPlayKey = "Golf.TikTokConfigPreview.OnPlay";
		public static bool EditorPreviewOnPlay {
			get => UnityEditor.EditorPrefs.GetBool(EditorPreviewOnPlayKey, true);
			set => UnityEditor.EditorPrefs.SetBool(EditorPreviewOnPlayKey, value);
		}
#endif
		private static bool s_enablePreviewOnApply;
		private static Snapshot s_current = Parse(null);
		private static Snapshot s_pending;
		private static TikTokInterstitialSettings s_interstitials = s_current.Interstitials;
		public static Snapshot Current => s_current;
		internal static TikTokInterstitialSettings Interstitials => s_interstitials;
		public static bool HasPending => s_pending != null;
		public static bool AdsAllowed => !IsActive || Current.Bool("ads_enabled");
		public static event Action Changed;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetSession()
		{
			s_editorPreview = false;
			s_enablePreviewOnApply = false;
			s_current = Parse(null);
			s_interstitials = s_current.Interstitials;
			s_pending = null;
			Changed = null;
#if UNITY_EDITOR
			// Direct Play should exercise the overseas rules without a hidden manual activation step.
			s_editorPreview = EditorPreviewOnPlay;
			if (s_editorPreview) Debug.Log("[TikTokConfig] Editor preview enabled on Play: package defaults, no TikTok login request.");
#endif
		}

		/// <summary>Called only after the current TikTok backend login succeeds.</summary>
		public static void QueueLoginConfig(JArray rows) { if (IsActive) s_pending = Parse(rows); }
		public static bool ApplyPendingAtLobby()
		{
			if ((!IsActive && !s_enablePreviewOnApply) || s_pending == null) return false;
			if (s_enablePreviewOnApply) s_editorPreview = true;
			s_enablePreviewOnApply = false;
			s_current = s_pending;
			TikTokAnalytics.Config(s_current.AnalyticsVersion());
			s_interstitials = s_current.Interstitials;
			s_pending = null;
			Changed?.Invoke();
			Debug.Log("[TikTokConfig] Applied session configuration at lobby.");
			return true;
		}

		public static bool IsRewardEnabled(string placement)
		{
			if (!IsActive) return true;
			if (!AdsAllowed) return false;
			switch (placement) {
				case "R1": return Current.Bool("rewarded.free_upgrade.enabled");
				case "R3": return Current.Bool("rewarded.shot_coins_x3.enabled");
				case "R4": return Current.Bool("rewarded.golfer_trial.enabled");
				case "R5_respin": return Current.Bool("rewarded.gift_wheel_respin.enabled");
				case "R5_reduce": return Current.Bool("rewarded.gift_wheel_reduce_cooldown.enabled");
				case "R6": return Current.Bool("rewarded.coin_plus.enabled");
				case "R7": return Current.Bool("rewarded.gem_plus.enabled");
				case "R9": return Current.Bool("rewarded.offline_x3.enabled");
				default: return true;
			}
		}

		public static int ClampCoins(double amount) => double.IsNaN(amount) || amount <= 0 ? 0 :
			amount >= int.MaxValue ? int.MaxValue : (int)Math.Round(amount);

		/// <summary>Pure parser; useful for Editor preview and regression checks without a login.</summary>
		public static Snapshot Parse(JArray rows)
		{
			var raw = new Dictionary<string, string>(StringComparer.Ordinal);
			if (rows != null) foreach (JToken item in rows) {
				if (!(item is JObject row) || row["configuration_key"]?.Type != JTokenType.String) continue;
				if (!int.TryParse(row["state"]?.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int state) || state != 1) continue;
				raw[(string)row["configuration_key"]] = row["configuration_value"]?.Type == JTokenType.String ? (string)row["configuration_value"] : null;
			}
			var values = new Dictionary<string, object>(StringComparer.Ordinal);
			GameConfig.GameSettings.PriceMultiplier[] tiers = null;
			foreach (Definition spec in s_definitions) {
				raw.TryGetValue(spec.key, out string input);
				if (spec.type == "tiers") {
					tiers = ReadTiers(input) ?? ReadTiers(DefaultTiers);
					continue;
				}
				object value = ReadValue(spec, input);
				values[spec.key] = value ?? ReadValue(spec, spec.defaultValue);
				if (input != null && value == null) Debug.LogWarning("[TikTokConfig] Invalid value, using default: " + spec.key);
			}
			return new Snapshot(values, tiers);
		}

		private static object ReadValue(Definition spec, string input)
		{
			if (string.IsNullOrWhiteSpace(input)) return null;
			input = input.Trim();
			if (spec.type == "bool") {
				if (input == "1") return true;
				if (input == "0") return false;
				return bool.TryParse(input, out bool b) ? (object)b : null;
			}
			if (spec.type == "int") return int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int i) &&
				i >= spec.min && i <= spec.max ? (object)i : null;
			return float.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out float f) &&
				!float.IsNaN(f) && !float.IsInfinity(f) && f >= spec.min && f <= spec.max ? (object)f : null;
		}

		private static GameConfig.GameSettings.PriceMultiplier[] ReadTiers(string input)
		{
			if (string.IsNullOrWhiteSpace(input)) return null;
			try {
				var rows = JArray.Parse(input);
				if (rows.Count == 0 || rows.Count > 32) return null;
				var result = new GameConfig.GameSettings.PriceMultiplier[rows.Count];
				int previous = -1;
				for (int i = 0; i < rows.Count; i++) {
					if (!(rows[i] is JObject row) || row["from_level"]?.Type != JTokenType.Integer ||
						!int.TryParse(row["from_level"].ToString(), out int level) || level <= previous || level > 10000 || (i == 0 && level != 0) ||
						(row["x"]?.Type != JTokenType.Float && row["x"]?.Type != JTokenType.Integer) ||
						!float.TryParse(row["x"].ToString(Formatting.None), NumberStyles.Float, CultureInfo.InvariantCulture, out float multiplier) ||
						float.IsNaN(multiplier) || multiplier < 1 || multiplier > 10) return null;
					result[i] = new GameConfig.GameSettings.PriceMultiplier { startLevel = level, multiplier = multiplier };
					previous = level;
				}
				return result;
			} catch (JsonException) { return null; }
		}

#if UNITY_EDITOR
		// Preview exists only in Editor, uses no network, and is reset on every Play session.
		public static void QueueEditorPreview(JArray rows)
		{
			if (!Application.isPlaying) throw new InvalidOperationException("Enter Play Mode first.");
			s_enablePreviewOnApply = true;
			s_pending = Parse(rows);
		}
#endif
	}
}
