using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_WEBGL && WEB_TIKTOK
using TTSDK;
using TTSDK.UNBridgeLib.LitJson;
#endif

namespace LBT.AdFrame {
	/// <summary>
	/// TikTok Minis 中间事件回传（reportEvent）。
	/// 文档：loading_complete / complete_section / gain_credits / player_leave
	/// 可单独拷贝到其他项目使用。
	/// </summary>
	public static class TikTokReportEvent {
		public const string EventLoadingComplete = "loading_complete";
		public const string EventCompleteSection = "complete_section";
		public const string EventGainCredits = "gain_credits";
		public const string EventPlayerLeave = "player_leave";

		private const string LogTag = "[TikTokReportEvent]";
		private static bool s_inited;
		private static bool s_loadingReported;
		private static float s_sessionStartRealtime;

#if UNITY_WEBGL && WEB_TIKTOK
		private static TTAppLifeCycle.OnAppHideEvent s_onHideHandler;
#endif

		/// <summary>
		/// 初始化：注册玩家离开（onHide）监听。建议在 TT.InitSDK 成功后调用。
		/// </summary>
		public static void Init() {
			if (s_inited) return;
			s_inited = true;
			s_sessionStartRealtime = Time.realtimeSinceStartup;

#if UNITY_WEBGL && WEB_TIKTOK
			try {
				s_onHideHandler = OnAppHide;
				TT.GetAppLifeCycle().OnHide += s_onHideHandler;
				Debug.Log($"{LogTag} Init ok, reportEvent canIUse={CanIUse.ReportEvent}");
			}
			catch (Exception e) {
				Debug.LogWarning($"{LogTag} Init failed: {e.Message}");
			}
#else
			Debug.Log($"{LogTag} Init (editor/non-TikTok stub). Real report only on WEBGL+WEB_TIKTOK.");
#endif
		}

		public static void Dispose() {
			if (!s_inited) return;
#if UNITY_WEBGL && WEB_TIKTOK
			try {
				if (s_onHideHandler != null) {
					TT.GetAppLifeCycle().OnHide -= s_onHideHandler;
					s_onHideHandler = null;
				}
			}
			catch (Exception e) {
				Debug.LogWarning($"{LogTag} Dispose failed: {e.Message}");
			}
#endif
			s_inited = false;
			s_loadingReported = false;
		}

		/// <summary>游戏加载完成</summary>
		public static void ReportLoadingComplete(float? loadDurationSec = null) {
			if (s_loadingReported) {
				Debug.Log($"{LogTag} loading_complete already reported, skip");
				return;
			}
			s_loadingReported = true;

			var extras = new Dictionary<string, object>();
			if (loadDurationSec.HasValue) {
				extras["load_duration"] = Math.Round(loadDurationSec.Value, 2);
			}
			else if (s_sessionStartRealtime > 0f) {
				extras["load_duration"] = Math.Round(Time.realtimeSinceStartup - s_sessionStartRealtime, 2);
			}
			Report(EventLoadingComplete, extras);
		}

		/// <summary>完成关卡 / section</summary>
		public static void ReportCompleteSection(int sectionId, string sectionName = null) {
			var extras = new Dictionary<string, object> {
				["section_id"] = sectionId,
			};
			if (!string.IsNullOrEmpty(sectionName)) {
				extras["section_name"] = sectionName;
			}
			Report(EventCompleteSection, extras);
		}

		/// <summary>获取奖励 / credits</summary>
		public static void ReportGainCredits(int amount, string creditType = null) {
			if (amount <= 0) return;
			var extras = new Dictionary<string, object> {
				["amount"] = amount,
			};
			if (!string.IsNullOrEmpty(creditType)) {
				extras["credit_type"] = creditType;
			}
			Report(EventGainCredits, extras);
		}

		/// <summary>玩家离开游戏（也可手动调用；默认在 onHide 时自动上报）</summary>
		public static void ReportPlayerLeave(string reason = null) {
			var extras = new Dictionary<string, object> {
				["play_duration"] = Math.Round(Time.realtimeSinceStartup - s_sessionStartRealtime, 2),
			};
			if (!string.IsNullOrEmpty(reason)) {
				extras["reason"] = reason;
			}
			Report(EventPlayerLeave, extras);
		}

		/// <summary>通用事件上报</summary>
		public static void Report(string eventName, Dictionary<string, object> extras = null) {
			if (string.IsNullOrEmpty(eventName)) {
				Debug.LogWarning($"{LogTag} eventName is empty");
				return;
			}

#if UNITY_WEBGL && WEB_TIKTOK
			if (!CanIUse.ReportEvent) {
				Debug.LogWarning($"{LogTag} canIUse(reportEvent)=false, skip event={eventName}. Need TikTok client >= 40.9.0 / SDK with reportEvent.");
				return;
			}

			JsonData paramsJson = new JsonData();
			paramsJson.SetJsonType(JsonType.Object);
			if (extras != null) {
				foreach (var kv in extras) {
					if (kv.Value == null) continue;
					paramsJson[kv.Key] = ToJsonData(kv.Value);
				}
			}

			string paramsPreview = paramsJson.ToJson();
			Debug.Log($"{LogTag} Report start event={eventName} params={paramsPreview}");

			var param = new ReportEventParam {
				eventName = eventName,
				@params = paramsJson,
				success = () => {
					Debug.Log($"{LogTag} Report SUCCESS event={eventName} params={paramsPreview}");
				},
				fail = () => {
					Debug.LogWarning($"{LogTag} Report FAIL event={eventName} params={paramsPreview}");
				},
				complete = () => {
					Debug.Log($"{LogTag} Report COMPLETE event={eventName}");
				},
			};
			try {
				TT.ReportEvent(param);
			}
			catch (Exception e) {
				Debug.LogError($"{LogTag} Report exception event={eventName}: {e}");
			}
#else
			string extrasLog = extras == null ? "{}" : string.Join(", ", extras);
			Debug.Log($"{LogTag} (stub) would report event={eventName} extras=[{extrasLog}]");
#endif
		}

#if UNITY_WEBGL && WEB_TIKTOK
		private static void OnAppHide() {
			Debug.Log($"{LogTag} OnHide received -> player_leave");
			ReportPlayerLeave("onHide");
		}

		private static JsonData ToJsonData(object value) {
			switch (value) {
				case string s:
					return s;
				case bool b:
					return b;
				case int i:
					return i;
				case long l:
					return l;
				case float f:
					return f;
				case double d:
					return d;
				case JsonData jd:
					return jd;
				default:
					return value.ToString();
			}
		}
#endif
	}
}
