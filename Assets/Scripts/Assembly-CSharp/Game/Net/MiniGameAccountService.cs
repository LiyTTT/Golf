using System;
using System.Collections;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using LBT.AdFrame;
using UnityEngine;
using UnityEngine.Networking;

namespace Game.Net
{
	/// <summary>
	/// Mini-game login and save sync via MiniGame/login and Account/SaveDate.
	/// </summary>
	public class MiniGameAccountService : MonoBehaviour
	{
		private static MiniGameAccountService s_instance;

		public static MiniGameAccountService Instance
		{
			get
			{
				if (s_instance == null)
				{
					GameObject go = new GameObject("MiniGameAccountService");
					s_instance = go.AddComponent<MiniGameAccountService>();
					DontDestroyOnLoad(go);
				}
				return s_instance;
			}
		}

		public static string OpenId { get; private set; }

		public static bool IsLoggedIn => !string.IsNullOrEmpty(OpenId);

		private bool m_loginInFlight;

		private bool m_saveInFlight;

		private float m_nextSaveAllowedTime;

		private string m_pendingSavePayload;

		[Serializable]
		private class LoginRequest
		{
			public string game_id;

			public int channel;

			public string code;

			public string anonymous_code;

			public string openid;
		}

		[Serializable]
		private class LoginResponse
		{
			public int code;

			public string message;

			public GamerUserDto data;

			public GameDateDto gameDate;

			public bool isNew;
		}

		[Serializable]
		private class GamerUserDto
		{
			public int id;

			public string openid;

			public string game_id;

			public int login_num;

			public int channel;
		}

		[Serializable]
		private class GameDateDto
		{
			public string account_id;

			public string game_id;

			public string game_data;

			public int channel;
		}

		[Serializable]
		private class SaveMiniRequest
		{
			public string openid;

			public string game_id;

			public int channel;

			public string data;
		}

		[Serializable]
		private class ApiCodeResponse
		{
			public int code;

			public string message;
		}

		public static string SerializeSavedDatas(GameDatas.SavedDatas data)
		{
			if (data == null)
			{
				return string.Empty;
			}
			using (MemoryStream ms = new MemoryStream())
			{
				new BinaryFormatter().Serialize(ms, data);
				return Convert.ToBase64String(ms.ToArray());
			}
		}

		public static GameDatas.SavedDatas DeserializeSavedDatas(string payload)
		{
			if (string.IsNullOrEmpty(payload))
			{
				return null;
			}
			try
			{
				byte[] bytes = Convert.FromBase64String(payload);
				using (MemoryStream ms = new MemoryStream(bytes))
				{
					return (GameDatas.SavedDatas)new BinaryFormatter().Deserialize(ms);
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[MiniGameAccount] Could not parse save: " + ex.Message);
				return null;
			}
		}

		/// <summary>
		/// Get a Douyin or WeChat login code, log in to the server, and return the cloud save if present.
		/// </summary>
		public void LoginAndFetchSave(Action<GameDatas.SavedDatas> onComplete)
		{
			StartCoroutine(LoginAndFetchSaveCo(onComplete));
		}

		private IEnumerator LoginAndFetchSaveCo(Action<GameDatas.SavedDatas> onComplete)
		{
			if (m_loginInFlight)
			{
				yield return new WaitUntil(() => !m_loginInFlight);
				onComplete?.Invoke(null);
				yield break;
			}

			m_loginInFlight = true;
			string platformCode = string.Empty;
			string anonymousCode = string.Empty;

			yield return StartCoroutine(RequestPlatformCode((ok, code, anon) =>
			{
				// Send an empty code when the host provides none.
				platformCode = string.IsNullOrEmpty(code) ? string.Empty : code;
				anonymousCode = string.IsNullOrEmpty(anon) ? string.Empty : anon;
				if (!ok || string.IsNullOrEmpty(platformCode))
				{
					Debug.LogWarning("[MiniGameAccount] No platform login code received. Logging in with an empty code.");
				}
			}));

			string cachedOpenId = PlayerPrefs.GetString(MiniGameServerConfig.PrefsOpenIdKey, string.Empty);
			// Prefer the cached openid. Otherwise log in with the platform code.
			if (!string.IsNullOrEmpty(cachedOpenId) && string.IsNullOrEmpty(platformCode))
			{
				yield return StartCoroutine(PostLogin(string.Empty, string.Empty, cachedOpenId, onComplete));
			}
			else
			{
				yield return StartCoroutine(PostLogin(platformCode, anonymousCode, null, onComplete));
			}
			m_loginInFlight = false;
		}

		private IEnumerator RequestPlatformCode(Action<bool, string, string> done)
		{
#if UNITY_EDITOR
			// Editor sends an empty platform code to the server.
			Debug.Log("[MiniGameAccount] Editor login uses an empty platform code.");
			done(true, string.Empty, string.Empty);
			yield break;
#elif WEB_TT
			float deadline = Time.realtimeSinceStartup + 15f;
			TTSdk ttSdk = AdMgr.CurSdk as TTSdk;
			while (ttSdk != null && !ttSdk.SdkInitializationCompleted && Time.realtimeSinceStartup < deadline)
			{
				yield return null;
			}
			if (ttSdk != null && Time.realtimeSinceStartup >= deadline)
			{
				Debug.LogWarning("[MiniGameAccount] Douyin SDK initialization timed out.");
				done(false, null, null);
				yield break;
			}

			bool finished = false;
			bool ok = false;
			string code = null;
			Action<bool, string> onLogin = (success, loginCode) =>
			{
				ok = success;
				code = loginCode;
				finished = true;
			};
			try
			{
				if (ttSdk != null)
				{
					ttSdk.TTLoginForServer(onLogin);
				}
				else
				{
					CallTtLoginDirect(onLogin);
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[MiniGameAccount] Douyin login failed: " + ex.Message);
				finished = true;
				ok = false;
			}
			while (!finished && Time.realtimeSinceStartup < deadline)
			{
				yield return null;
			}
			done(ok, code, null);
#elif WEB_WEIXIN
			bool finished = false;
			bool ok = false;
			string code = null;
			try
			{
				WeChatWASM.WX.Login(new WeChatWASM.LoginOption
				{
					success = (res) =>
					{
						ok = true;
						code = res != null ? res.code : null;
						finished = true;
					},
					fail = (res) =>
					{
						ok = false;
						finished = true;
					}
				});
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[MiniGameAccount] WeChat login failed: " + ex.Message);
				finished = true;
			}
			float t = 0f;
			while (!finished && t < 15f)
			{
				t += Time.unscaledDeltaTime;
				yield return null;
			}
			done(ok, code, null);
#else
			done(false, null, null);
			yield break;
#endif
		}

#if WEB_TT
		private static void CallTtLoginDirect(Action<bool, string> done)
		{
#if UNITY_WEBGL && WEB_TT
			TTSDK.TTAccount.OnLoginSuccessCallback success = (string c, string msg, bool isLogin) =>
			{
				Debug.Log("[MiniGameAccount] TT.Login success codeLen=" + (c != null ? c.Length : 0));
				done(true, c);
			};
			TTSDK.TTAccount.OnLoginFailedCallback fail = (string errmsg) =>
			{
				Debug.LogWarning("[MiniGameAccount] TT.Login fail: " + errmsg);
				done(false, null);
			};
			TTSDK.TT.Login(success, fail);
#else
			done(false, null);
#endif
		}
#endif

		private IEnumerator PostLogin(string code, string anonymousCode, string openid, Action<GameDatas.SavedDatas> onComplete)
		{
			LoginRequest req = new LoginRequest
			{
				game_id = MiniGameServerConfig.GameId,
				channel = MiniGameServerConfig.CurrentChannel,
				code = code ?? string.Empty,
				anonymous_code = anonymousCode ?? string.Empty,
				openid = openid ?? string.Empty
			};
			string json = JsonUtility.ToJson(req);
			Debug.Log("[MiniGameAccount] POST login " + MiniGameServerConfig.LoginUrl + " body=" + json);

			using (UnityWebRequest www = new UnityWebRequest(MiniGameServerConfig.LoginUrl, UnityWebRequest.kHttpVerbPOST))
			{
				byte[] body = Encoding.UTF8.GetBytes(json);
				www.uploadHandler = new UploadHandlerRaw(body);
				www.downloadHandler = new DownloadHandlerBuffer();
				www.SetRequestHeader("Content-Type", "application/json");
				www.timeout = 15;
				yield return www.SendWebRequest();

#if UNITY_2020_1_OR_NEWER
				bool netError = www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError;
#else
				bool netError = www.isNetworkError || www.isHttpError;
#endif
				if (netError)
				{
					Debug.LogWarning("[MiniGameAccount] Login network error: " + www.error);
					onComplete?.Invoke(null);
					yield break;
				}

				string text = www.downloadHandler.text;
				Debug.Log("[MiniGameAccount] login resp: " + text);
				LoginResponse resp = null;
				try
				{
					resp = JsonUtility.FromJson<LoginResponse>(text);
				}
				catch (Exception ex)
				{
					Debug.LogWarning("[MiniGameAccount] Could not parse login response: " + ex.Message);
					onComplete?.Invoke(null);
					yield break;
				}

				if (resp == null || resp.code != 0 || resp.data == null || string.IsNullOrEmpty(resp.data.openid))
				{
					Debug.LogWarning("[MiniGameAccount] Login rejected: " + (resp != null ? resp.message : "null"));
					onComplete?.Invoke(null);
					yield break;
				}

				OpenId = resp.data.openid;
				PlayerPrefs.SetString(MiniGameServerConfig.PrefsOpenIdKey, OpenId);
				PlayerPrefs.Save();
				Debug.Log("[MiniGameAccount] Login succeeded. openid=" + OpenId + " isNew=" + resp.isNew);

				GameDatas.SavedDatas cloud = null;
				if (resp.gameDate != null && !string.IsNullOrEmpty(resp.gameDate.game_data))
				{
					cloud = DeserializeSavedDatas(resp.gameDate.game_data);
				}
				onComplete?.Invoke(cloud);
			}
		}

		/// <summary>
		/// Coalesce save uploads while logged in.
		/// </summary>
		public void UploadSave(GameDatas.SavedDatas data, bool force = false)
		{
			if (data == null)
			{
				return;
			}
			if (!IsLoggedIn)
			{
				OpenId = PlayerPrefs.GetString(MiniGameServerConfig.PrefsOpenIdKey, string.Empty);
			}
			if (!IsLoggedIn)
			{
				Debug.Log("[MiniGameAccount] Skipping save upload because the player is signed out.");
				return;
			}

			string payload = SerializeSavedDatas(data);
			m_pendingSavePayload = payload;
			if (!force && Time.unscaledTime < m_nextSaveAllowedTime)
			{
				return;
			}
			if (m_saveInFlight)
			{
				return;
			}
			StartCoroutine(UploadSaveCo(payload));
		}

		private IEnumerator UploadSaveCo(string payload)
		{
			m_saveInFlight = true;
			m_nextSaveAllowedTime = Time.unscaledTime + 2f;
			string sending = payload;
			SaveMiniRequest req = new SaveMiniRequest
			{
				openid = OpenId,
				game_id = MiniGameServerConfig.GameId,
				channel = MiniGameServerConfig.CurrentChannel,
				data = sending
			};
			string json = JsonUtility.ToJson(req);
			Debug.Log("[MiniGameAccount] POST SaveDate openid=" + OpenId + " len=" + (sending != null ? sending.Length : 0));

			using (UnityWebRequest www = new UnityWebRequest(MiniGameServerConfig.SaveDateUrl, UnityWebRequest.kHttpVerbPOST))
			{
				byte[] body = Encoding.UTF8.GetBytes(json);
				www.uploadHandler = new UploadHandlerRaw(body);
				www.downloadHandler = new DownloadHandlerBuffer();
				www.SetRequestHeader("Content-Type", "application/json");
				www.timeout = 15;
				yield return www.SendWebRequest();

#if UNITY_2020_1_OR_NEWER
				bool netError = www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError;
#else
				bool netError = www.isNetworkError || www.isHttpError;
#endif
				if (netError)
				{
					Debug.LogWarning("[MiniGameAccount] SaveDate network error: " + www.error);
				}
				else
				{
					string text = www.downloadHandler.text;
					ApiCodeResponse resp = null;
					try
					{
						resp = JsonUtility.FromJson<ApiCodeResponse>(text);
					}
					catch
					{
					}
					if (resp != null && resp.code == 0)
					{
						Debug.Log("[MiniGameAccount] SaveDate succeeded.");
					}
					else
					{
						Debug.LogWarning("[MiniGameAccount] SaveDate failed: " + text);
					}
				}
			}

			m_saveInFlight = false;
			// Send the latest save if it changed during the upload.
			if (!string.IsNullOrEmpty(m_pendingSavePayload) && m_pendingSavePayload != sending)
			{
				string next = m_pendingSavePayload;
				m_pendingSavePayload = null;
				StartCoroutine(UploadSaveCo(next));
			}
			else
			{
				m_pendingSavePayload = null;
			}
		}
	}
}
