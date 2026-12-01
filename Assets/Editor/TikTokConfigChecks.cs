using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using Game;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>Focused regressions; runs in Edit Mode, does not log in or touch cloud saves.</summary>
public static class TikTokConfigChecks
{
	private static int s_checks;
	private static JArray s_liveRows;
	private const BindingFlags StaticPrivate = BindingFlags.Static | BindingFlags.NonPublic;
	private static void Check(bool condition, string description)
	{
		if (!condition) throw new InvalidOperationException("TikTok regression failed: " + description);
		s_checks++;
	}
	private static JObject Row(string key, string value, int state = 1) => new JObject {
		["configuration_key"] = key, ["configuration_value"] = value, ["state"] = state
	};
	private static void SetConfig(JArray rows)
	{
		typeof(TikTokRuntimeConfig).GetField("s_editorPreview", StaticPrivate).SetValue(null, true);
		TikTokRuntimeConfig.QueueLoginConfig(rows);
		TikTokRuntimeConfig.ApplyPendingAtLobby();
	}
	[MenuItem("Tools/Golf/Run TikTok Config Checks")]
	public static void RunMenu() { Debug.Log(Run()); }
	/// <summary>Validate a captured real login response without logging in again or changing server settings.</summary>
	public static string RunLive(string responseJson)
	{
		var body = JObject.Parse(responseJson);
		if ((int?)body["code"] != 0 || string.IsNullOrWhiteSpace((string)body["data"]?["openid"]) ||
			(string)body["data"]?["game_id"] != "KLT-1010" || (int?)body["data"]?["channel"] != 19 || !(body["config"] is JArray rows))
			throw new InvalidOperationException("Expected a successful KLT-1010/channel19 login response with config[].");
		try { s_liveRows = rows; return Run(); }
		finally { s_liveRows = null; }
	}
	public static string Run()
	{
		if (Application.isPlaying) throw new InvalidOperationException("Run configuration checks outside Play Mode.");
		s_checks = 0;
		var fields = new Dictionary<FieldInfo, object>();
		foreach (string name in new[] { "s_editorPreview", "s_enablePreviewOnApply", "s_current", "s_pending", "s_interstitials", "Changed" }) {
			FieldInfo field = typeof(TikTokRuntimeConfig).GetField(name, StaticPrivate);
			fields[field] = field.GetValue(null);
		}
		// Real economic counters are backed up and restored; temporary fixtures have unique keys.
		string fixture = "__GolfConfigCheck_" + Guid.NewGuid().ToString("N");
		string[] keys = { fixture, fixture + "_Day", fixture + "_LocalDayV2",
			"Econ_RewardedCoins", "Econ_RewardedCoins_Day", "Econ_RewardedCoins_LocalDayV2",
			"Econ_RewardedDiamonds", "Econ_RewardedDiamonds_Day", "Econ_RewardedDiamonds_LocalDayV2" };
		var prefs = new Dictionary<string, int?>();
		foreach (string key in keys) prefs[key] = PlayerPrefs.HasKey(key) ? (int?)PlayerPrefs.GetInt(key) : null;
		CultureInfo culture = CultureInfo.CurrentCulture;
		try {
			// Do not deliver preview events to any scene left open in the Editor.
			typeof(TikTokRuntimeConfig).GetField("Changed", StaticPrivate).SetValue(null, null);
			var defaults = TikTokRuntimeConfig.Parse(null);
			Check(defaults.Int("rewarded.gem_plus.amount") == 50, "overseas package gem default");
			Check(defaults.Int("rewarded.coin_plus.daily_cap") == 10, "coin cap default");
			Check(defaults.GetUpgradePrice(0, 1) == 50 && defaults.GetUpgradePrice(10, 1) == 202, "default early price curve");
			Check(defaults.GetUpgradePrice(20, 1) == 1252 && defaults.GetUpgradePrice(21, 1) == 1566, "tier boundaries");
			Check(defaults.GetUpgradePrice(10000, 1) == int.MaxValue, "high prices saturate");
			var parsed = TikTokRuntimeConfig.Parse(new JArray(
				Row("rewarded.gem_plus.amount", "80"), Row("rewarded.gem_plus.amount", "60"),
				Row("rewarded.gem_plus.amount", "999", 0), Row("ads_enabled", "false"),
				Row("rewarded.coin_plus.daily_cap", "0"), Row("unknown.key", "1"),
				Row("offline.rate_of_avg_shot", "NaN"), Row("interstitial.cooldown_seconds", "1"),
				Row("interstitial.every_n_shots", "1"), Row("rewarded.free_upgrade.daily_cap_per_stat", "-5")));
			Check(parsed.Int("rewarded.gem_plus.amount") == 60, "last enabled duplicate, disabled row ignored");
			Check(!parsed.Bool("ads_enabled"), "boolean false parsed");
			Check(parsed.Int("rewarded.coin_plus.daily_cap") == 0, "zero cap accepted");
			Check(parsed.Number("offline.rate_of_avg_shot") == 0.5f, "NaN rejected");
			Check(parsed.Number("interstitial.cooldown_seconds") == 30, "unsafe cooldown rejected");
			Check(parsed.Int("interstitial.every_n_shots") == 3, "too frequent interstitial rejected");
			Check(parsed.Int("rewarded.free_upgrade.daily_cap_per_stat") == 5, "negative count rejected");
			Check(TikTokRuntimeConfig.Parse(new JArray(Row("ads_enabled", "0", 0))).Bool("ads_enabled"), "disabled record uses default");
			Check(TikTokRuntimeConfig.Parse(new JArray(new JObject { ["configuration_key"] = "ads_enabled", ["configuration_value"] = "0" })).Bool("ads_enabled"), "missing state uses default");
			Check(TikTokRuntimeConfig.Parse(new JArray(Row("rewarded.gem_plus.amount", ""))).Int("rewarded.gem_plus.amount") == 50, "empty input uses default");
			Check(TikTokRuntimeConfig.Parse(new JArray(Row("rewarded.gem_plus.amount", "80"), Row("rewarded.gem_plus.amount", "bad"))).Int("rewarded.gem_plus.amount") == 50, "last invalid enabled row falls back");
			foreach (string invalid in new[] { "[]", "bad json", "[{\"from_level\":1,\"x\":2}]", "[{\"from_level\":0,\"x\":2},{\"from_level\":0,\"x\":3}]", "[{\"from_level\":0,\"x\":-1}]" })
				Check(TikTokRuntimeConfig.Parse(new JArray(Row("economy.upgrade_price_tiers", invalid))).GetUpgradePrice(1, 1) == 58, "invalid price tier fallback");
			CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
			Check(TikTokRuntimeConfig.Parse(new JArray(Row("offline.rate_of_avg_shot", "0.75"))).Number("offline.rate_of_avg_shot") == 0.75f, "decimal independent of device locale");
			Check(TikTokRuntimeConfig.Parse(new JArray(Row("economy.upgrade_price_tiers", "[{\"from_level\":0,\"x\":1.5}]"))).GetUpgradePrice(1, 1) == 75, "tier decimals independent of locale");
			CultureInfo.CurrentCulture = culture;

			SetConfig(new JArray(Row("ads_enabled", "0")));
			int rewards = 0, failures = 0;
			AdsManagement.AdsManager.ShowRewardedVideo("R6", e => { if (e == AdsManagement.RewardedVideoEvent.Rewarded) rewards++; if (e == AdsManagement.RewardedVideoEvent.Failed) failures++; });
			Check(rewards == 0 && failures == 1 && !AdsManagement.AdsManager.isRewardedVideoAvailable(), "global switch blocks Editor simulated ad");
			SetConfig(new JArray(Row("rewarded.gem_plus.enabled", "0")));
			AdsManagement.AdsManager.ShowRewardedVideo("R7", e => { if (e == AdsManagement.RewardedVideoEvent.Rewarded) rewards++; });
			Check(rewards == 0 && !EconomyRules.CanClaimRewardedDiamonds, "placement switch blocks grant");
			SetConfig(new JArray(Row("rewarded.coin_plus.daily_cap", "1")));
			LocalDailyCounter.Set("Econ_RewardedCoins", 0);
			Check(EconomyRules.CanClaimRewardedCoins, "first coin reward allowed");
			EconomyRules.RecordRewardedCoins();
			Check(!EconomyRules.CanClaimRewardedCoins, "coin cap reached");
			SetConfig(new JArray(Row("rewarded.coin_plus.daily_cap", "0")));
			Check(!EconomyRules.CanClaimRewardedCoins && LocalDailyCounter.Get("Econ_RewardedCoins") == 1, "lowering cap preserves usage");
			SetConfig(null);
			Check(EconomyRules.RewardedDiamondAmount == 50, "preview defaults use overseas amount");
			int snapshotAmount = EconomyRules.RewardedDiamondAmount;
			TikTokRuntimeConfig.QueueLoginConfig(new JArray(Row("rewarded.gem_plus.amount", "75")));
			Check(TikTokRuntimeConfig.HasPending && EconomyRules.RewardedDiamondAmount == 50, "queued login cannot change active offer");
			TikTokRuntimeConfig.ApplyPendingAtLobby();
			Check(EconomyRules.RewardedDiamondAmount == 75 && snapshotAmount == 50, "apply updates future offers only");
			TikTokRuntimeConfig.QueueLoginConfig(null); TikTokRuntimeConfig.ApplyPendingAtLobby();
			Check(EconomyRules.RewardedDiamondAmount == 50, "new empty response replaces previous overrides");

			MethodInfo getDay = typeof(LocalDailyCounter).GetMethod("GetAtDay", StaticPrivate | BindingFlags.Public);
			Func<int, int> countAt = day => (int)getDay.Invoke(null, new object[] { fixture, day });
			PlayerPrefs.SetInt(fixture, 4); PlayerPrefs.SetInt(fixture + "_Day", 20200101);
			Check(countAt(20261130) == 4 && countAt(20261130) == 4, "migration preserves old usage once, survives reads");
			Check(countAt(20261201) == 0, "local date boundary resets counter");
			PlayerPrefs.SetInt(fixture, 2);
			Check(countAt(20261201) == 2, "same local date preserves usage");
			Check(LocalDailyCounter.Day(new DateTime(2026, 12, 1, 0, 0, 0)) == 20261201, "local midnight encoding");
			Check(TikTokRuntimeConfig.ClampCoins((double)int.MaxValue * 10) == int.MaxValue, "reward multiplication cannot overflow");
			TestInterstitials();
			if (s_liveRows != null) TestLiveConfiguration(s_liveRows);
			TestEconomy(s_liveRows);
			return "PASS: " + s_checks + " TikTok configuration/counter/ad-policy checks; prefs restored; no network or cloud save.";
		} finally {
			CultureInfo.CurrentCulture = culture;
			foreach (var pref in prefs) { if (pref.Value.HasValue) PlayerPrefs.SetInt(pref.Key, pref.Value.Value); else PlayerPrefs.DeleteKey(pref.Key); }
			PlayerPrefs.Save();
			foreach (var entry in fields) entry.Key.SetValue(null, entry.Value);
		}
	}
	private static void TestLiveConfiguration(JArray rows)
	{
		Check(rows.Count == TikTokRuntimeConfig.Definitions.Count, "live login has all registered keys");
		var expected = new Dictionary<string, string>();
		foreach (JObject row in rows) {
			string key = (string)row["configuration_key"];
			Check((int?)row["state"] == 1 && !expected.ContainsKey(key), "live record enabled and unique: " + key);
			expected[key] = (string)row["configuration_value"];
		}
		SetConfig(new JArray(Row("rewarded.gem_plus.amount", "77")));
		TikTokRuntimeConfig.QueueLoginConfig(rows);
		Check(TikTokRuntimeConfig.HasPending && EconomyRules.RewardedDiamondAmount == 77, "real response remains pending before lobby apply");
		Check(TikTokRuntimeConfig.ApplyPendingAtLobby() && !TikTokRuntimeConfig.HasPending, "real response applied at lobby entry point");
		foreach (var spec in TikTokRuntimeConfig.Definitions) {
			Check(expected.ContainsKey(spec.key), "live response contains " + spec.key);
			CheckSnapshotValue(spec, expected[spec.key]);
		}
		Check(EconomyRules.RewardedDiamondAmount == 50 && EconomyRules.RewardedDiamondDailyCap == 5 &&
			EconomyRules.RewardedCoinDailyCap == 10 && EconomyRules.FreeUpgradeDailyCapPerStat == 5, "live values reach economy consumers");
		var policy = (TikTokInterstitialSettings)typeof(TikTokRuntimeConfig).GetField("s_interstitials", StaticPrivate).GetValue(null);
		Check(policy.protectedShots == 5 && policy.startupForegroundSeconds == 60 && policy.settlementEveryShots == 3 &&
			policy.globalCooldownSeconds == 30 && policy.dailyLimit == 50 && policy.sessionLimit == 25, "live values reach interstitial settings");
		// Every key receives a different, valid value in memory; never send these probes to the server.
		var probes = (JArray)rows.DeepClone();
		foreach (var spec in TikTokRuntimeConfig.Definitions) {
			string probe = spec.type == "bool" ? (expected[spec.key] == "1" ? "0" : "1") :
				spec.type == "tiers" ? "[{\"from_level\":0,\"x\":1.5}]" :
				(double.Parse(expected[spec.key], CultureInfo.InvariantCulture) + 1).ToString(CultureInfo.InvariantCulture);
			foreach (JObject row in probes) if ((string)row["configuration_key"] == spec.key) row["configuration_value"] = probe;
		}
		SetConfig(probes);
		foreach (var spec in TikTokRuntimeConfig.Definitions) {
			foreach (JObject row in probes) if ((string)row["configuration_key"] == spec.key) CheckSnapshotValue(spec, (string)row["configuration_value"]);
		}
		Check(EconomyRules.RewardedDiamondAmount == 51 && !TikTokRuntimeConfig.AdsAllowed &&
			!TikTokRuntimeConfig.IsRewardEnabled("R3") && !TikTokRuntimeConfig.IsRewardEnabled("R9"), "non-default probes reach business gates");
		policy = (TikTokInterstitialSettings)typeof(TikTokRuntimeConfig).GetField("s_interstitials", StaticPrivate).GetValue(null);
		Check(!policy.enabled && !policy.i1Enabled && !policy.i2Enabled && !policy.i3Enabled && !policy.i4Enabled &&
			policy.protectedShots == 6 && policy.startupForegroundSeconds == 61 && policy.settlementEveryShots == 4 &&
			policy.globalCooldownSeconds == 31 && policy.rewardedCooldownSeconds == 21 && policy.clubReturnEveryVisits == 4 &&
			policy.clubReturnCooldownSeconds == 46 && policy.backgroundThresholdSeconds == 61 && policy.sessionLimit == 26 && policy.dailyLimit == 51,
			"non-default probes reach all interstitial consumer fields");
		SetConfig(rows);
	}
	private static void CheckSnapshotValue(TikTokRuntimeConfig.Definition spec, string expected)
	{
		var current = TikTokRuntimeConfig.Current;
		if (spec.type == "bool") Check(current.Bool(spec.key) == (expected == "1" || expected == "true"), "applied bool: " + spec.key);
		else if (spec.type == "int") Check(current.Int(spec.key) == int.Parse(expected, CultureInfo.InvariantCulture), "applied int: " + spec.key);
		else if (spec.type == "float") Check(current.Number(spec.key) == float.Parse(expected, CultureInfo.InvariantCulture), "applied number: " + spec.key);
		else {
			// Round as a Unity float, rather than widening an intermediate product to double.
			int firstPrice = Mathf.RoundToInt(current.Int("economy.upgrade_base_cost") * (float)JArray.Parse(expected)[0]["x"]);
			Check(current.GetUpgradePrice(1, 1) == firstPrice, "applied price tiers");
		}
	}
	private static void TestEconomy(JArray liveRows = null)
	{
		PropertyInfo singleton = typeof(ApplicationManager).GetProperty("singleton", StaticPrivate);
		object originalApp = singleton.GetValue(null, null);
		var go = new GameObject("__TikTokConfigCheck");
		go.hideFlags = HideFlags.HideAndDontSave;
		go.SetActive(false);
		var app = go.AddComponent<ApplicationManager>();
		var config = ScriptableObject.CreateInstance<GameConfig>();
		config.application = new GameConfig.ApplicationConfig();
		config.game = new GameConfig.GameSettings();
		var data = ScriptableObject.CreateInstance<GameDatas>();
		bool hadAverage = PlayerPrefs.HasKey("Econ_AvgShotCoins");
		float average = PlayerPrefs.GetFloat("Econ_AvgShotCoins");
		var prefs = new Dictionary<string, int?>();
		foreach (string key in new[] { "Econ_FirstUpgradeUsed", "Econ_FreeUpgrade_0", "Econ_FreeUpgrade_0_Day", "Econ_FreeUpgrade_0_LocalDayV2", "Econ_FreeUpgrade_1", "Econ_FreeUpgrade_1_Day", "Econ_FreeUpgrade_1_LocalDayV2" })
			prefs[key] = PlayerPrefs.HasKey(key) ? (int?)PlayerPrefs.GetInt(key) : null;
		try {
			typeof(ApplicationManager).GetField("m_gameConfig", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(app, config);
			typeof(ApplicationManager).GetField("m_gameDatas", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(app, data);
			singleton.SetValue(null, app, null);
			SetConfig(liveRows);
			PlayerPrefs.SetInt("Econ_FirstUpgradeUsed", 0);
			Check(EconomyRules.IsFirstUpgradeFree, "fresh player first upgrade free");
			EconomyRules.MarkFirstUpgradeUsed();
			Check(!EconomyRules.IsFirstUpgradeFree, "free upgrade cannot be claimed twice");
			PlayerPrefs.SetInt("Econ_FirstUpgradeUsed", 0);
			SetConfig(new JArray(Row("economy.first_upgrade_free", "0")));
			Check(!EconomyRules.IsFirstUpgradeFree, "first free switch off");
			SetConfig(null);
			Check(EconomyRules.RewardedCoinAmount == 200, "minimum coin reward");
			foreach (Game.UI.UIShopButton.UpgradeType type in new[] { Game.UI.UIShopButton.UpgradeType.Strength, Game.UI.UIShopButton.UpgradeType.Speed, Game.UI.UIShopButton.UpgradeType.Bounce }) data.SetUpgradeLevel(type, 10);
			Check(EconomyRules.RewardedCoinAmount == 404, "coin reward follows actual next upgrade price");
			SetConfig(new JArray(Row("rewarded.coin_plus.reward_x_next_upgrade_cost", "3")));
			Check(EconomyRules.RewardedCoinAmount == 606, "remote coin multiplier");
			SetConfig(new JArray(Row("rewarded.free_upgrade.daily_cap_per_stat", "1")));
			LocalDailyCounter.Set("Econ_FreeUpgrade_0", 0); LocalDailyCounter.Set("Econ_FreeUpgrade_1", 0);
			EconomyRules.RecordFreeUpgrade(Game.UI.UIShopButton.UpgradeType.Strength);
			Check(!EconomyRules.CanFreeUpgrade(Game.UI.UIShopButton.UpgradeType.Strength) && EconomyRules.CanFreeUpgrade(Game.UI.UIShopButton.UpgradeType.Speed), "free upgrade counters independent per stat");
			PlayerPrefs.SetFloat("Econ_AvgShotCoins", 100);
			Check(EconomyRules.GetOfflineCoins(299) == 0 && EconomyRules.GetOfflineCoins(300) == 250, "offline five minute boundary and amount");
			Check(EconomyRules.GetOfflineCoins(10800) == 6000, "offline two hour maximum");
			SetConfig(new JArray(Row("offline.rate_of_avg_shot", "1"), Row("offline.max_hours", "1")));
			Check(EconomyRules.GetOfflineCoins(10800) == 6000, "remote offline rate and cap");
			SetConfig(new JArray(Row("offline.enabled", "0")));
			Check(EconomyRules.GetOfflineCoins(10800) == 0, "offline switch off");
		} finally {
			singleton.SetValue(null, originalApp, null);
			if (hadAverage) PlayerPrefs.SetFloat("Econ_AvgShotCoins", average); else PlayerPrefs.DeleteKey("Econ_AvgShotCoins");
			foreach (var pref in prefs) { if (pref.Value.HasValue) PlayerPrefs.SetInt(pref.Key, pref.Value.Value); else PlayerPrefs.DeleteKey(pref.Key); }
			PlayerPrefs.Save();
			UnityEngine.Object.DestroyImmediate(go); UnityEngine.Object.DestroyImmediate(config); UnityEngine.Object.DestroyImmediate(data);
		}
	}
	private static void TestInterstitials()
	{
		Type type = typeof(TikTokInterstitialSettings).Assembly.GetType("Game.TikTokInterstitialPolicy");
		Type placement = typeof(TikTokInterstitialSettings).Assembly.GetType("Game.TikTokInterstitialPlacement");
		var policy = Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.NonPublic, null, new object[] { 20261130, 0 }, CultureInfo.InvariantCulture);
		Func<string, object[], object> call = (method, args) => type.GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(policy, args);
		var settings = new TikTokInterstitialSettings();
		object i1 = Enum.Parse(placement, "I1"), i2 = Enum.Parse(placement, "I2"), i3 = Enum.Parse(placement, "I3");
		Func<int, double, double, double, int, object> debug = (shots, now, fg, reward, day) =>
			call("GetDebugState", new object[] {settings, shots, now, fg, reward, day});
		Func<object, string, double> number = (state, name) => Convert.ToDouble(state.GetType().GetField(name).GetValue(state));
		var initial = debug(0, 0, 0, double.NegativeInfinity, 20261130);
		Check(!(bool)initial.GetType().GetField("lobbyClockStarted").GetValue(initial) && number(initial,"protectedRounds")==6,
			"debug HUD waits for lobby and six completed rounds without consuming opportunities");
		call("MarkLobbyReady", new object[] { 0d });
		var startup = debug(6, 10, 10, double.NegativeInfinity, 20261130);
		Check(number(startup,"seconds")==50 && number(startup,"clubSeconds")==50, "HUD countdown includes foreground startup protection");
		Check(number(startup,"nextSettlementShot")==6 && number(debug(6,10,10,double.NegativeInfinity,20261130),"nextSettlementShot")==6,
			"repeated HUD reads retain current settlement opportunity");
		Func<object, int, double, double, double, int, bool> can = (p, shots, now, fg, reward, day) => (bool)call("CanShow", new object[] { p, settings, shots, now, fg, reward, day });
		Check(!can(i1, 5, 100, 100, -100, 20261130), "five protected shots");
		Check(!can(i1, 6, 100, 59, -100, 20261130), "startup foreground protection");
		Check((bool)call("TakeSettlementOpportunity", new object[] { i1, 6, settings }), "existing I1 opportunity at shot six");
		Check(number(debug(6,100,100,-100,20261130),"nextSettlementShot")==9, "HUD next I1 advances after opportunity was consumed");
		Check(!(bool)call("TakeSettlementOpportunity", new object[] { i1, 7, settings }), "existing I1 interval retained");
		Check((bool)call("TakeSettlementOpportunity", new object[] { i1, 9, settings }), "next existing I1 opportunity");
		Check(can(i2, 10, 100, 100, -100, 20261130), "eligible unlock placement");
		settings.i2Enabled = false;
		Check(!can(i2, 10, 100, 100, -100, 20261130), "independent I2 switch");
		call("RecordImpression", new object[] { 100d, 20261130 });
		var cooling = debug(10, 110, 110, 105, 20261130);
		Check(number(cooling,"seconds")==20 && number(cooling,"clubSeconds")==35, "HUD shows real global and Club cooldowns using largest overlapping timer");
		Check(number(debug(10,150,150,149,20261130),"seconds")==19, "HUD includes latest rewarded completion cooldown");
		call("TakeClubReturnOpportunity", new object[] {settings});
		Check(number(debug(10,150,150,-100,20261130),"clubReturns")==2, "HUD reports remaining Club returns without consuming a visit");
		Check(!can(i1, 10, 129, 129, -100, 20261130) && can(i1, 10, 130, 130, -100, 20261130), "30 second cooldown boundary");
		Check(!can(i3, 10, 140, 140, -100, 20261130), "club return longer cooldown");
		Check(!can(i1, 10, 150, 150, 140, 20261130), "rewarded cooldown");
		settings.dailyLimit = 1;
		Check((bool)debug(10,200,200,-100,20261130).GetType().GetField("capped").GetValue(debug(10,200,200,-100,20261130)), "HUD exposes daily cap instead of promising ad at CD zero");
		Check(!(bool)debug(10,200,200,-100,20261201).GetType().GetField("capped").GetValue(debug(10,200,200,-100,20261201)), "HUD daily cap resets on the same day boundary as policy");
		Check(!can(i1, 10, 200, 200, -100, 20261130) && can(i1, 10, 200, 200, -100, 20261201), "daily cap and next local day");
		settings.sessionLimit = 1;
		Check(!can(i1, 10, 200, 200, -100, 20261201), "session cap survives midnight");
	}
}
