using System.Collections.Generic;
using UnityEngine;

#if UNITY_WEBGL && WEB_TIKTOK && !UNITY_EDITOR
using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using LBT.AdFrame;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine.Networking;
#endif

namespace Game.Net
{
	public sealed class MiniGameTrackMgr : MonoBehaviour
	{
		private readonly struct ConfigEntry
		{
			internal readonly string value;
			internal readonly int? state;

			internal ConfigEntry(string value, int? state)
			{
				this.value = value;
				this.state = state;
			}
		}

		private static MiniGameTrackMgr s_instance = null;
		private readonly Dictionary<string, ConfigEntry> m_config = new Dictionary<string, ConfigEntry>();
		private string m_openId = string.Empty;
		private string m_cachedOpenId = string.Empty;

		// Only the current session's successful server response establishes a login.
		public static bool IsLoggedIn => !string.IsNullOrEmpty(GetOpenId());

		public static string GetOpenId() => s_instance != null ? s_instance.m_openId ?? string.Empty : string.Empty;

		public static string GetCachedOpenId() => s_instance != null ? s_instance.m_cachedOpenId ?? string.Empty : string.Empty;

		public static string GetConfigValue(string key, string defaultValue = "")
		{
			return s_instance != null && !string.IsNullOrEmpty(key) && s_instance.m_config.TryGetValue(key, out var entry)
				? entry.value ?? defaultValue : defaultValue;
		}

		public static int GetConfigState(string key, int defaultValue = 0)
		{
			return s_instance != null && !string.IsNullOrEmpty(key) && s_instance.m_config.TryGetValue(key, out var entry)
				? entry.state ?? defaultValue : defaultValue;
		}

#if UNITY_WEBGL && WEB_TIKTOK && !UNITY_EDITOR
		private const float PlatformLoginTimeout = 20f;
		private const int BackendLoginTimeout = 20;
		private static readonly float[] RetryDelays = { 0.5f, 1.5f };

		[Serializable]
		private struct LoginRequest
		{
			public string code;
			public string game_id;
			public int channel;
		}

		private TikTokSdk m_sdk;
		private string m_openIdCacheKey;
		private bool m_loginRunning, m_recoveryRequested;
		private double m_lastLoginStarted = double.NegativeInfinity;
		private bool m_monitorStarted;

		internal static void Init(TikTokSdk sdk)
		{
			if (s_instance != null)
			{
				return;
			}

			var instance = new GameObject(nameof(MiniGameTrackMgr)).AddComponent<MiniGameTrackMgr>();
			s_instance = instance;
			DontDestroyOnLoad(instance.gameObject);
			instance.m_sdk = sdk;
			sdk.SdkReady += instance.OnSdkReady;
			if (sdk.IsSdkReady)
			{
				instance.OnSdkReady();
			}
		}

		private void OnSdkReady()
		{
			m_sdk.SdkReady -= OnSdkReady;
			if (!m_monitorStarted) {
				m_monitorStarted = true;
				m_sdk.ReturnedFromBackground += OnReturned;
				StartCoroutine(MonitorRecovery());
			}
			try
			{
				if (!m_sdk.CanRequestLoginCode)
				{
					Debug.LogWarning("[TikTokLogin] Platform login is unavailable.");
					TikTokAnalytics.Identity(null, null);
					return;
				}
			}
			catch (Exception)
			{
				Debug.LogWarning("[TikTokLogin] Platform login availability check failed.");
				TikTokAnalytics.Identity(null, null);
				return;
			}

			string appId = m_sdk.GameAppId?.Trim();
			if (!string.IsNullOrEmpty(appId))
			{
				m_openIdCacheKey = $"minigame:tiktok:{MiniGameServerConfig.TikTokGameId}:{MiniGameServerConfig.ChannelTikTok}:{appId}:openid";
				try
				{
					m_cachedOpenId = PlayerPrefs.GetString(m_openIdCacheKey, string.Empty).Trim();
				}
				catch (Exception)
				{
					Debug.LogWarning("[TikTokLogin] OpenID cache could not be read.");
				}
			}

			TryStartLogin();
		}

		private void TryStartLogin()
		{
			if (m_loginRunning || IsLoggedIn || Time.realtimeSinceStartupAsDouble - m_lastLoginStarted < 30d) return;
			m_recoveryRequested = false;
			m_loginRunning = true;
			m_lastLoginStarted = Time.realtimeSinceStartupAsDouble;
			StartCoroutine(Login());
		}
		private void OnReturned(double hiddenAt, double away) { m_recoveryRequested = true; }
		private IEnumerator MonitorRecovery()
		{
			var wait = new WaitForSecondsRealtime(2f);
			while (!IsLoggedIn) {
				yield return wait;
				if (TikTokAnalytics.ConsumeLoginRecovery()) m_recoveryRequested = true;
				if (m_recoveryRequested) TryStartLogin();
			}
		}

		private IEnumerator Login()
		{
			for (int attempt = 0; attempt <= RetryDelays.Length; attempt++)
			{
				double startedAt = Time.realtimeSinceStartupAsDouble;
				string code = null;
				string result = null;
				bool retryable = true;
				yield return FetchLoginCode((value, status) =>
				{
					code = value;
					result = status;
				});

				if (!string.IsNullOrEmpty(code))
				{
					yield return PostLogin(code, (status, canRetry) =>
					{
						result = status;
						retryable = canRetry;
					});
				}

				double elapsed = Time.realtimeSinceStartupAsDouble - startedAt;
				Debug.Log($"[TikTokLogin] Attempt {attempt + 1}: {result} ({elapsed:F2}s).");
				TikTokAnalytics.Track("login_diagnostic", new {attempt=attempt+1, status=result, ms=(int)(elapsed*1000), success=IsLoggedIn});
				if (IsLoggedIn || !retryable || attempt == RetryDelays.Length)
				{
					m_loginRunning = false;
					if (!IsLoggedIn) TikTokAnalytics.Identity(null, null);
					yield break;
				}

				yield return new WaitForSecondsRealtime(RetryDelays[attempt]);
			}
		}

		private IEnumerator FetchLoginCode(Action<string, string> done)
		{
			double deadline = Time.realtimeSinceStartupAsDouble + PlatformLoginTimeout;
			bool waiting = true;
			string code = null;
			try
			{
				m_sdk.RequestLoginCode(value =>
				{
					if (waiting && Time.realtimeSinceStartupAsDouble < deadline)
					{
						code = value?.Trim();
						waiting = false;
					}
				});
			}
			catch (Exception)
			{
				waiting = false;
			}

			while (waiting && Time.realtimeSinceStartupAsDouble < deadline)
			{
				yield return null;
			}

			bool timedOut = waiting;
			waiting = false;
			done(code, timedOut ? "platform_login_timeout" : string.IsNullOrEmpty(code) ? "platform_login_failed" : "platform_login_ok");
		}

		private IEnumerator PostLogin(string code, Action<string, bool> done)
		{
			using (var request = new UnityWebRequest(MiniGameServerConfig.TikTokLoginUrl, UnityWebRequest.kHttpVerbPOST))
			{
				UnityWebRequestAsyncOperation send = null;
				double deadline = Time.realtimeSinceStartupAsDouble + BackendLoginTimeout;
				try
				{
					var payload = new LoginRequest
					{
						code = code,
						game_id = MiniGameServerConfig.TikTokGameId,
						channel = MiniGameServerConfig.ChannelTikTok
					};
					request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(JsonUtility.ToJson(payload)));
					request.downloadHandler = new DownloadHandlerBuffer();
					request.SetRequestHeader("Content-Type", "application/json");
					request.timeout = BackendLoginTimeout;
					request.redirectLimit = 0;
					send = request.SendWebRequest();
				}
				catch (Exception)
				{
					done("server_request_failed", true);
				}

				if (send == null)
				{
					yield break;
				}

				while (!send.isDone && Time.realtimeSinceStartupAsDouble < deadline)
				{
					yield return null;
				}

				if (!send.isDone)
				{
					request.Abort();
					done("server_request_timeout", true);
					yield break;
				}

				long status = request.responseCode;
				if (request.result != UnityWebRequest.Result.Success || status < 200 || status >= 300)
				{
					bool retryable = status == 429 || (status >= 500 && status < 600) ||
						request.result == UnityWebRequest.Result.ConnectionError;
					done($"server_request_failed (HTTP {status})", retryable);
					yield break;
				}

				done(ApplyLoginResponse(request.downloadHandler.text), false);
			}
		}

		private string ApplyLoginResponse(string json)
		{
			if (string.IsNullOrWhiteSpace(json))
			{
				return "server_empty_response";
			}

			JObject body;
			try
			{
				using (var reader = new JsonTextReader(new StringReader(json.TrimStart('\uFEFF'))))
				{
					reader.DateParseHandling = DateParseHandling.None;
					body = JObject.Load(reader);
					// Advance once to reject an additional root value.
					reader.Read();
				}
			}
			catch (JsonException)
			{
				return "server_invalid_json";
			}

			int? businessCode = ReadInteger(body["code"]);
			if (businessCode != 0)
			{
				return businessCode.HasValue ? $"server_login_rejected (code {businessCode})" : "server_missing_code";
			}

			string openId = ReadString((body["data"] as JObject)?["openid"])?.Trim();
			if (string.IsNullOrEmpty(openId))
			{
				openId = ReadString(body["openid"])?.Trim();
			}
			if (string.IsNullOrEmpty(openId))
			{
				return "server_missing_openid";
			}

			if (body["config"] is JArray config)
			{
				foreach (JToken item in config)
				{
					if (item is JObject row)
					{
						string key = ReadString(row["configuration_key"]);
						if (!string.IsNullOrWhiteSpace(key))
						{
							m_config[key] = new ConfigEntry(ReadString(row["configuration_value"]), ReadInteger(row["state"]));
						}
					}
				}
			}

			TikTokRuntimeConfig.QueueLoginConfig(body["config"] as JArray);
			m_openId = openId;
			TikTokAnalytics.Identity(openId, ReadBoolean(body["isNew"]) ?? ReadBoolean((body["data"] as JObject)?["isNew"]));
			if (m_openIdCacheKey != null && openId != m_cachedOpenId)
			{
				try
				{
					PlayerPrefs.SetString(m_openIdCacheKey, openId);
					PlayerPrefs.Save();
					m_cachedOpenId = openId;
				}
				catch (Exception)
				{
					Debug.LogWarning("[TikTokLogin] OpenID cache could not be saved.");
				}
			}
			return "server_login_ok";
		}

		private static string ReadString(JToken token) => token?.Type == JTokenType.String ? token.Value<string>() : null;

		private static bool? ReadBoolean(JToken token)
		{
			if (token == null) return null;
			string value = token.ToString().Trim().ToLowerInvariant();
			if (value == "true" || value == "1") return true;
			if (value == "false" || value == "0") return false;
			return null;
		}

		private static int? ReadInteger(JToken token)
		{
			if ((token?.Type == JTokenType.Integer || token?.Type == JTokenType.String) &&
				int.TryParse(token.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
			{
				return value;
			}
			return null;
		}

		private void OnDestroy()
		{
			if (m_sdk != null)
			{
				m_sdk.SdkReady -= OnSdkReady;
				m_sdk.ReturnedFromBackground -= OnReturned;
			}
			if (s_instance == this)
			{
				s_instance = null;
			}
		}
#endif
	}
}
