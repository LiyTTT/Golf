using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization.Formatters.Binary;
using Game;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

public static class TikTokSecondBatchChecks
{
	private const BindingFlags PrivateStatic = BindingFlags.NonPublic | BindingFlags.Static;
	private const BindingFlags PrivateInstance = BindingFlags.NonPublic | BindingFlags.Instance;
	private static int s_checks;
	private static void Check(bool value, string name) { if (!value) throw new InvalidOperationException("Second batch: " + name); s_checks++; }
	private static JObject Row(string key, string value) => new JObject { ["configuration_key"] = key, ["configuration_value"] = value, ["state"] = 1 };
	private static void Config(params JObject[] rows)
	{
		typeof(TikTokRuntimeConfig).GetField("s_editorPreview", PrivateStatic).SetValue(null, true);
		TikTokRuntimeConfig.QueueLoginConfig(new JArray(rows));
		TikTokRuntimeConfig.ApplyPendingAtLobby();
	}
	[MenuItem("Tools/Golf/Run TikTok Second Batch Checks")]
	public static void RunMenu() { Debug.Log(Run()); }
	public static string Run()
	{
		if (Application.isPlaying) throw new InvalidOperationException("Run outside Play Mode.");
		s_checks = 0;
		var state = new Dictionary<FieldInfo, object>();
		foreach (string name in new[] { "s_editorPreview", "s_enablePreviewOnApply", "s_current", "s_pending", "s_interstitials", "Changed" }) {
			var field = typeof(TikTokRuntimeConfig).GetField(name, PrivateStatic); state[field] = field.GetValue(null);
		}
		var trial = ApplicationManager.GolferTrial;
		var trialState = new Dictionary<FieldInfo, object>();
		foreach (var field in typeof(GolferTrialSession).GetFields(PrivateInstance)) trialState[field] = field.GetValue(trial);
		var noticeField = typeof(ApplicationManager).GetField("s_trialExpiredNotice", PrivateStatic);
		object notice = noticeField.GetValue(null);
		var singleton = typeof(ApplicationManager).GetProperty("singleton", PrivateStatic);
		object previousApp = singleton.GetValue(null, null);
		var root = new GameObject("__SecondBatchCheck"); root.hideFlags = HideFlags.HideAndDontSave; root.SetActive(false);
		var app = root.AddComponent<ApplicationManager>();
		var data = ScriptableObject.CreateInstance<GameDatas>();
		var config = ScriptableObject.CreateInstance<GameConfig>(); config.application = new GameConfig.ApplicationConfig(); config.game = new GameConfig.GameSettings();
		string previewKey = (string)typeof(TikTokRuntimeConfig).GetField("EditorPreviewOnPlayKey", PrivateStatic).GetRawConstantValue();
		bool? previewPreference = EditorPrefs.HasKey(previewKey) ? (bool?)TikTokRuntimeConfig.EditorPreviewOnPlay : null;
		try {
			typeof(TikTokRuntimeConfig).GetField("Changed", PrivateStatic).SetValue(null, null);
			typeof(GolferTrialSession).GetField("Changed", PrivateInstance).SetValue(trial, null);
			trial.Cancel();
			typeof(ApplicationManager).GetField("m_gameDatas", PrivateInstance).SetValue(app, data);
			typeof(ApplicationManager).GetField("m_gameConfig", PrivateInstance).SetValue(app, config);
			typeof(ApplicationManager).GetField("m_gameAssets", PrivateInstance).SetValue(app, AssetDatabase.LoadAssetAtPath<GameAssets>("Assets/ScriptableObjects/GameAssets.asset"));
			singleton.SetValue(null, app, null);
			EditorPrefs.DeleteKey(previewKey);
			Check(TikTokRuntimeConfig.EditorPreviewOnPlay, "direct Play preview defaults on without manual activation");
			typeof(TikTokRuntimeConfig).GetMethod("ResetSession", PrivateStatic).Invoke(null, null);
			Check(TikTokRuntimeConfig.IsActive && ApplicationManager.TrialShotCount == 3 && !TikTokRuntimeConfig.HasPending, "Play initialization activates 3-round package defaults");
			TikTokRuntimeConfig.EditorPreviewOnPlay = false;
			typeof(TikTokRuntimeConfig).GetMethod("ResetSession", PrivateStatic).Invoke(null, null);
			Check(!TikTokRuntimeConfig.IsActive && ApplicationManager.TrialShotCount == 1, "Editor can opt out on next Play");
			Config();
			Check(ApplicationManager.TrialShotCount == 3 && GiftWheelRules.CooldownSeconds == 14400, "package defaults");
			Check(ApplicationManager.CanTryGolfer(1, false), "locked golfer can be tried");
			ApplicationManager.BeginCharacterFreeTry(1, false);
			Check(trial.Active && trial.RemainingShots == 3 && ApplicationManager.ActiveGolferId == 1, "trial activated");
			Check(data.selectedCharacterId == 0 && !data.isSelectedCharacterPremium, "permanent selection unchanged");
			Check(!ApplicationManager.CanTryGolfer(1, false), "same active trial cannot be refreshed");
			Check(!trial.CompleteRound() && !ApplicationManager.EndCharacterFreeTry(), "UI resets without a shot cost nothing");
			trial.BeginRound(); trial.BeginRound();
			Check(trial.CompleteRound() && trial.RemainingShots == 2 && !trial.CompleteRound(), "one completed round, duplicate ignored");
			Check(!ApplicationManager.EndCharacterFreeTry() && trial.Active && trial.RemainingShots == 2, "remaining trial retained on tee reset");
			trial.BeginRound(); trial.AbandonRound();
			Check(!trial.CompleteRound() && trial.RemainingShots == 2, "aborted round/planet transition not counted");
			for (int i = 0; i < 2; i++) { trial.BeginRound(); trial.CompleteRound(); }
			Check(trial.Active && trial.RemainingShots == 0, "last trial model held through settlement");
			Check(ApplicationManager.EndCharacterFreeTry() && !trial.Active && ApplicationManager.ActiveGolferId == 0, "expiry restores owned golfer");
			Check(ApplicationManager.TakeTrialExpiredNotice() && !ApplicationManager.TakeTrialExpiredNotice(), "expiry notice exactly once");
			ApplicationManager.BeginCharacterFreeTry(1, false);
			var saved = typeof(GameDatas).GetField("m_savedDatas", PrivateInstance).GetValue(data);
			using (var stream = new MemoryStream()) {
				var formatter = new BinaryFormatter(); formatter.Serialize(stream, saved); stream.Position = 0;
				var loaded = (GameDatas.SavedDatas)formatter.Deserialize(stream);
				Check(loaded.selectedCharacterId == 0 && !loaded.isSelectedCharacterPremium, "serialized save never contains trial choice");
			}
			ApplicationManager.CancelPremiumCharacterTryFlag();
			Check(!trial.Active && ApplicationManager.ActiveGolferId == 0, "explicit owned choice cancels trial");
			ApplicationManager.BeginCharacterFreeTry(1, false);
			ApplicationManager.BeginCharacterFreeTry(0, true);
			Check(trial.IsTarget(0, true) && trial.RemainingShots == 3 && data.selectedCharacterId == 0, "new target replaces without stacking");
			Config(Row("rewarded.golfer_trial.shots", "5"));
			Check(trial.RemainingShots == 3, "config change cannot rewrite granted trial");
			ApplicationManager.CancelPremiumCharacterTryFlag(); ApplicationManager.BeginCharacterFreeTry(1, false);
			Check(trial.RemainingShots == 5, "next trial gets remote count");
			Config(Row("rewarded.golfer_trial.enabled", "0"));
			Check(!ApplicationManager.CanTryGolfer(0, true) && trial.RemainingShots == 5, "disabled entry preserves existing entitlement");
			ApplicationManager.CancelPremiumCharacterTryFlag();
			Check(!trial.Active, "session cancellation clears entitlement");

			Check(GiftWheelRules.Remaining(100000, 0, 14400) == 0, "new account free spin ready");
			Check(GiftWheelRules.Remaining(100000, 100000, 14400) == 14400, "cooldown starts at award");
			Check(GiftWheelRules.Remaining(114399, 100000, 14400) == 1 && GiftWheelRules.Remaining(114400, 100000, 14400) == 0, "cooldown boundary");
			Check(GiftWheelRules.Remaining(200000, 100000, 14400) == 0, "overdue cooldown cannot wrap unsigned");
			Check(GiftWheelRules.Remaining(99999, 100000, 14400) == 14400, "backward time bounded");
			uint half = GiftWheelRules.HalvedTimestamp(101000, 100000, 14400);
			Check(GiftWheelRules.Remaining(101000, half, 14400) == 6700, "ad halves remaining wait");
			Check(GiftWheelRules.HalvedTimestamp(120000, 100000, 14400) == 100000, "ready wheel not shifted by reduce callback");
			Check(GiftWheelRules.Remaining(100001, GiftWheelRules.HalvedTimestamp(100001, 100000, 60), 60) == 30, "odd remaining rounds up");
			Config(Row("gift_wheel.cooldown_seconds", "180")); data.lastFreeGiftTime = ApplicationManager.utcTime;
			Check(GiftWheelRules.CooldownSeconds == 180 && GiftWheelRules.RemainingSeconds == 180, "remote cooldown consumed by game helper");
			Config(Row("gift_wheel.cooldown_seconds", "0"), Row("rewarded.golfer_trial.shots", "0"));
			Check(GiftWheelRules.CooldownSeconds == 14400 && ApplicationManager.TrialShotCount == 3, "invalid parameters fall back");
			Config(Row("rewarded.gift_wheel_respin.enabled", "0"));
			Check(!TikTokRuntimeConfig.IsRewardEnabled("R5_respin") && TikTokRuntimeConfig.IsRewardEnabled("R5_reduce"), "independent wheel ad switches");
			Config(Row("ads_enabled", "0"));
			Check(!TikTokRuntimeConfig.IsRewardEnabled("R4") && !TikTokRuntimeConfig.IsRewardEnabled("R5_respin") && !TikTokRuntimeConfig.IsRewardEnabled("R5_reduce"), "global ad switch covers new placements");
			typeof(TikTokRuntimeConfig).GetField("s_editorPreview", PrivateStatic).SetValue(null, false);
			Check(ApplicationManager.TrialShotCount == 1 && GiftWheelRules.CooldownSeconds == 14400, "domestic defaults preserved");
			return "PASS: " + s_checks + " second-batch trial/save/cooldown/config checks; no save-file or network writes.";
		} finally {
			if (previewPreference.HasValue) TikTokRuntimeConfig.EditorPreviewOnPlay = previewPreference.Value;
			else EditorPrefs.DeleteKey(previewKey);
			singleton.SetValue(null, previousApp, null);
			foreach (var entry in trialState) entry.Key.SetValue(trial, entry.Value);
			noticeField.SetValue(null, notice);
			foreach (var entry in state) entry.Key.SetValue(null, entry.Value);
			UnityEngine.Object.DestroyImmediate(root); UnityEngine.Object.DestroyImmediate(data); UnityEngine.Object.DestroyImmediate(config);
		}
	}
}
