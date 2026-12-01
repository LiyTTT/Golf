using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

#if UNITY_WEBGL && WEB_TIKTOK
using TTSDK;
using TTSDK.UNBridgeLib.LitJson;
#endif

namespace LBT.AdFrame
{
	public class TikTokSdk : BaseSdk
	{
		//从短视频刷到游戏页签进入
		public static bool GameLiveIn = false;
		//短视频获客true 复访问false
		public static bool FeedEnterIn = false;
		/// <summary>直流进入时直接进入游戏，可订阅此事件做跳转</summary>
		public static event Action OnFeedDirectEnterGame;
#if UNITY_WEBGL && WEB_TIKTOK
		TTBannerAd m_bannerAd = null;
		TTSystemInfo tTSystemInfo = null;
		TTBannerStyle m_style = new TTBannerStyle();

		private const float AdCallbackTimeoutSeconds = 120f;
		private TTAppLifeCycle m_lifecycle;
		private bool m_sdkReady;
		private double m_foregroundSince;
		private double m_foregroundElapsed;
		private double? m_backgroundSince;
		private DateTime m_backgroundUtc;
		private bool m_adWasActiveOnHide;
		private int m_rewardRequests;
		private TTInterstitialAd m_interstitial;
		private AdCloseDelegate m_interstitialClose;
		private AdErrorDelegate m_interstitialError;
		private Action<bool> m_interstitialCompleted;
		private Coroutine m_interstitialWatchdog;
		private string m_interstitialTD;
		private bool m_interstitialShown;
		internal string InterstitialUnavailableReason { get; private set; }
#if !UNITY_EDITOR
		[System.Runtime.InteropServices.DllImport("__Internal")]
		private static extern int LBT_CanCreateTikTokInterstitial();
#endif

		internal bool IsForeground => !m_backgroundSince.HasValue;
		internal bool IsFullscreenAdActive => m_interstitial != null || m_rewardRequests > 0;
		internal double LastRewardedCompletionTime { get; private set; } = double.NegativeInfinity;
		internal double ForegroundTime => m_foregroundElapsed +
			(IsForeground ? Time.realtimeSinceStartupAsDouble - m_foregroundSince : 0d);

		internal event Action<double, double> ReturnedFromBackground;

#if !UNITY_EDITOR
		internal bool IsSdkReady => m_sdkReady;
		internal string GameAppId { get; private set; }
		internal bool CanRequestLoginCode => TT.InContainerEnv && CanIUse.Login;
		internal event Action SdkReady;

		internal void RequestLoginCode(Action<string> onCompleted)
		{
			// The bundled SDK logs the full login callback at Info level.
			TTSDKLog.LogLevel = Math.Max(TTSDKLog.LogLevel, (int)TTSDKLog.LogType.WARNING);
			TTSDK.UNBridgeLib.LogUtils.DEBUG = false;
			TT.Login(code => onCompleted(code), _ => onCompleted(null));
		}
#endif

		/// <summary>游戏复访问进入、就绪状态ID</summary>
		private static string[] feedGameIdArr = { "CONTENT13183949314" };

		/// <summary>游戏获客ID</summary>
		private static string[] customFeedIdArr = { "CONTENT13265210370" };

		private static string TTLastFeedTimeKey = "TTFeedTime";
		public static int sceneId = 3;
		public override void OnInit(AdParam _param)
		{
			base.OnInit(_param);
			feedGameIdArr = (adParam.FeedGameIds ?? string.Empty).Split(',');
			customFeedIdArr = (adParam.CustomFeedIds ?? string.Empty).Split(',');
		}

		void Start()
		{
			m_foregroundSince = Time.realtimeSinceStartupAsDouble;
			TT.InitSDK((code, env) =>
			{
				if (this == null || code != 0)
				{
					Debug.LogWarning($"[TikTokSdk] InitSDK did not succeed ({code}).");
					return;
				}

				m_sdkReady = true;
#if !UNITY_EDITOR
				GameAppId = env?.GameAppId;
				try
				{
					m_lifecycle = TT.GetAppLifeCycle();
					if (m_lifecycle != null)
					{
						m_lifecycle.OnHide += OnHostHide;
						m_lifecycle.OnShow += OnHostShow;
					}
				}
				catch (Exception error)
				{
					Debug.LogWarning($"[TikTokSdk] Host lifecycle unavailable: {error.Message}");
				}
				SdkReady?.Invoke();
#endif
				GetLaunchInfoAndCheckSession();
			});
			GetSystemInfo();
		}

		private void OnHostHide()
		{
			if (m_backgroundSince.HasValue)
			{
				return;
			}

			double now = Time.realtimeSinceStartupAsDouble;
			m_foregroundElapsed += now - m_foregroundSince;
			m_backgroundSince = now;
			m_backgroundUtc = DateTime.UtcNow;
			m_adWasActiveOnHide = IsFullscreenAdActive;
		}

		private void OnHostShow(Dictionary<string, object> options)
		{
			if (!m_backgroundSince.HasValue)
			{
				return;
			}

			double hiddenAt = m_backgroundSince.Value;
			m_backgroundSince = null;
			m_foregroundSince = Time.realtimeSinceStartupAsDouble;
			if (!m_adWasActiveOnHide && !IsFullscreenAdActive)
			{
				ReturnedFromBackground?.Invoke(hiddenAt, (DateTime.UtcNow - m_backgroundUtc).TotalSeconds);
			}
		}

		private void OnDestroy()
		{
			if (m_lifecycle != null)
			{
				m_lifecycle.OnHide -= OnHostHide;
				m_lifecycle.OnShow -= OnHostShow;
			}

			CancelInterstitial();
		}

		public override void Login()
		{
			base.Login();
			if (LoginSuccess) return;
		}

		#region Banner广告

		public override void ShowBannerAd()
		{
			if (!Game.TikTokRuntimeConfig.AdsAllowed) return;
			base.ShowBannerAd();
#if UNITY_EDITOR
			Debug.Log("当前为编辑器");
			return;
#endif
			PlatFormBannerAd(curBannerId);
		}

		#endregion


		private void PlatFormBannerAd(string adId)
		{
			// if (m_bannerAd != null) {
			// 	m_bannerAd.Destroy();
			// 	m_bannerAd = null;
			// }

			// if (m_bannerAd == null) {
			// 	m_style.width = (Screen.width * 1);
			// 	m_style.left = 0;
			// 	m_style.top = Screen.height - 100;
			// 	CreateBannerAdParam bannerAdParam = new CreateBannerAdParam {
			// 		BannerAdId = adId,
			// 		Style = m_style
			// 	};
			// 	m_bannerAd = TT.CreateBannerAd(bannerAdParam);
			// }
			// else {
			// 	m_bannerAd.Show();
			// }
		}

		internal bool TryShowInterstitial(Action onRequestStarted, Action<bool> onCompleted, string placement = "interstitial")
		{
			InterstitialUnavailableReason = null;
			if (!Game.TikTokRuntimeConfig.AdsAllowed) { InterstitialUnavailableReason = "ads_disabled"; return false; }
#if UNITY_EDITOR
			InterstitialUnavailableReason = "editor";
			return false;
#else
			try
			{
				if (!m_sdkReady) InterstitialUnavailableReason = "sdk_not_ready";
				else if (!IsForeground) InterstitialUnavailableReason = "background";
				else if (IsFullscreenAdActive) InterstitialUnavailableReason = "ad_in_flight";
				else if (string.IsNullOrWhiteSpace(InsertId)) InterstitialUnavailableReason = "missing_ad_unit";
				else if (LBT_CanCreateTikTokInterstitial() == 0) InterstitialUnavailableReason = "host_unsupported";
				if (InterstitialUnavailableReason != null)
				{
					return false;
				}

				m_interstitialTD = Game.TikTokAnalytics.BeginAd(placement, "interstitial");
				TTInterstitialAd ad = TT.CreateInterstitialAd(new CreateInterstitialAdParam { InterstitialAdId = InsertId });
				if (ad == null)
				{
					InterstitialUnavailableReason = "create_failed";
					Game.TikTokAnalytics.EndAd(m_interstitialTD, false, true);
					return false;
				}

				BindInterstitialCallbacks(ad, onCompleted);
				onRequestStarted();
				ad.Show();
				if (ReferenceEquals(m_interstitial, ad))
				{
					m_interstitialWatchdog = StartCoroutine(WatchInterstitial(ad));
				}

				return true;
			}
			catch (Exception error)
			{
				InterstitialUnavailableReason = "request_failed";
				Debug.LogWarning($"[TikTokSdk] Interstitial request failed: {error.Message}");
				Game.TikTokAnalytics.EndAd(m_interstitialTD, false, true);
				CancelInterstitial();
				return false;
			}
#endif
		}

		private void BindInterstitialCallbacks(TTInterstitialAd ad, Action<bool> onCompleted)
		{
			m_interstitial = ad;
			m_interstitialShown = false;
			m_interstitialCompleted = onCompleted;
			// Verified in the bundled SDK: this fires after native onClose succeeds;
			// request/show errors use OnError. Cooldown must not depend on TD hooks.
			m_interstitialClose = () => CompleteInterstitial(ad, true, false);
			m_interstitialError = (code, message) =>
			{
				Debug.LogWarning($"[TikTokSdk] Interstitial failed ({code}): {message}");
				CompleteInterstitial(ad, false, false);
			};
			ad.OnClose += m_interstitialClose;
			ad.OnError += m_interstitialError;
			Game.TikTokAnalytics.ObserveAd(m_interstitialTD, (type, ended, shown) => {
				if (!ReferenceEquals(m_interstitial, ad)) return;
				if (type == "show") m_interstitialShown = true;
				else if (type == "error") CompleteInterstitial(ad, false, true);
				else if (type == "close") CompleteInterstitial(ad, true, false);
			});
		}

		internal void CancelInterstitial()
		{
			CompleteInterstitial(m_interstitial, false, true);
		}

		private IEnumerator WatchInterstitial(TTInterstitialAd ad)
		{
			double deadline = ForegroundTime + AdCallbackTimeoutSeconds;
			while (ReferenceEquals(m_interstitial, ad) && ForegroundTime < deadline)
			{
				yield return null;
			}

			m_interstitialWatchdog = null;
			if (ReferenceEquals(m_interstitial, ad))
			{
				Debug.LogWarning("[TikTokSdk] Interstitial callback timed out.");
				CompleteInterstitial(ad, false, true);
			}
		}

		private void CompleteInterstitial(TTInterstitialAd ad, bool shown, bool destroy)
		{
			if (ad == null || !ReferenceEquals(m_interstitial, ad))
			{
				return;
			}

			// A confirmed display still consumes frequency quota if a later error or
			// watchdog ends the request. Never count a request with no display/close.
			shown |= m_interstitialShown;
			m_interstitialShown = false;
			m_interstitial = null;
			Game.TikTokAnalytics.EndAd(m_interstitialTD, false, destroy);
			m_interstitialTD = null;
			Action<bool> completed = m_interstitialCompleted;
			m_interstitialCompleted = null;
			ad.OnClose -= m_interstitialClose;
			ad.OnError -= m_interstitialError;
			m_interstitialClose = null;
			m_interstitialError = null;
			if (m_interstitialWatchdog != null)
			{
				StopCoroutine(m_interstitialWatchdog);
				m_interstitialWatchdog = null;
			}

			try
			{
				if (destroy)
				{
					ad.Destroy();
				}
			}
			catch (Exception error)
			{
				Debug.LogWarning($"[TikTokSdk] Interstitial cleanup failed: {error.Message}");
			}
			finally
			{
				completed?.Invoke(shown);
			}
		}

		#region 激励视频广告

		public override void CreateVideoAd()
		{
			base.CreateVideoAd();
			Debug.Log("激励视频ID：" + RewardVideoId);
#if UNITY_EDITOR
			return;
#endif
		}

		public void ShowRewardVideoAd()
		{
			if (!m_loadRewardVideoAdSuccess)
			{
				Toast.MakeToast(new ToastObj() { text = "广告尚未准备好，请稍后再试！" });
				return;
			}
		}

		public override void Reward(System.Action _rewardSuccess = null)
		{
			if (!Game.TikTokRuntimeConfig.AdsAllowed) return;

#if UNITY_EDITOR
			Debug.Log("编辑器直接奖励");
			_rewardSuccess?.Invoke();
#else
			string tdRequest = Game.TikTokAnalytics.PendingRewardRequest;
			TTRewardedVideoAd rewardedVideoAd = TT.CreateRewardedVideoAd(new CreateRewardedVideoAdParam { AdUnitId = RewardVideoId });
			bool observing = true;
			Coroutine watchdog = null;

			void EndObservation(bool end, bool failed)
			{
				if (!observing)
				{
					return;
				}

				observing = false;
				Game.TikTokAnalytics.EndAd(tdRequest, end, failed);
				m_rewardRequests--;
				if (watchdog != null)
				{
					StopCoroutine(watchdog);
					watchdog = null;
				}
				try { rewardedVideoAd?.Destroy(); } catch (Exception) { Debug.LogWarning("[TikTokSdk] Rewarded cleanup failed."); }
				if (failed) AdMgr.InvokeOnRewardError();
				else {
					if (end) {
						LastRewardedCompletionTime = Time.realtimeSinceStartupAsDouble;
						_rewardSuccess?.Invoke();
					}
					AdMgr.InvokeOnRewardClose();
				}
			}

			rewardedVideoAd.OnClose += (bool end) =>
			{
				Game.TikTokAnalytics.Pump();
				EndObservation(end, false);
			};

			// 监听错误事件
			rewardedVideoAd.OnError += (errorCode, errorMessage) =>
			{
				EndObservation(false, true);
				Debug.LogWarning($"[TikTokSdk] Rewarded ad failed ({errorCode}).");
			};
			m_rewardRequests++;
			Game.TikTokAnalytics.ObserveAd(tdRequest, (type, end, shown) => {
				if (!observing) return;
				if (type == "show") AdMgr.InvokeOnRewardShow();
				else if (type == "error") EndObservation(false, true);
				else if (type == "close") EndObservation(end, false);
			});
			watchdog = StartCoroutine(WatchRewardRequest(() =>
			{
				watchdog = null;
				EndObservation(false, true);
			}));
			try
			{
				rewardedVideoAd.Show();
			}
			catch
			{
				EndObservation(false, true);
				throw;
			}
#endif
		}

		private IEnumerator WatchRewardRequest(Action onTimeout)
		{
			yield return new WaitForSecondsRealtime(AdCallbackTimeoutSeconds);
			onTimeout();
		}

		#endregion

		#region 其它

		public void Share()
		{
		}

		public void AddCommonUse()
		{
			Debug.Log("调用TT.AddCommonUse");
		}

		public void CheckCommonUse()
		{
			Debug.Log("调用TT.CheckCommonUse");
		}

		public void AddShortcut()
		{
			Debug.Log("调用TT.AddShortcut");
			TT.AddShortcut((bool install) => { Debug.Log("调用S.AddShortcut结果" + install); });
		}

		public void CheckShortcut()
		{
			Debug.Log("调用TT.CheckShortcut");
			// TT.CheckShortcut((bool install) => { Debug.Log("调用当前桌面是否添加icon结果" + install); });
		}

		public void GetSystemInfo()
		{
			TTSystemInfo tTSystemInfo = TT.GetSystemInfo();
			Debug.Log("TT.GetSystemInfoSync" + JsonUtility.ToJson(tTSystemInfo));
		}

		public void GetAppInfo()
		{
		}

		/// <summary>直流和复访问都走此逻辑，根据返回的 feedEnterIn 区分</summary>
		void GetLaunchInfoAndCheckSession()
		{
			LaunchOption launchOption = TT.GetLaunchOptionsSync();
			string feed_game_content_id = null;
			launchOption.Query?.TryGetValue("feed_game_content_id", out feed_game_content_id);
			if (!string.IsNullOrEmpty(launchOption.Scene) && launchOption.Scene.Contains("3041"))
			{
				GameLiveIn = true;

				TT.OnFeedStatusChange((OnFeedStatusChangeResult res) =>
				{
					switch (res.Type)
					{
						case FeedStatusEnum.FeedEnter:
							Debug.Log("触发从Feed流进入小游戏事件回调");
							break;
						case FeedStatusEnum.FeedExit:
							Debug.Log("触发从小游戏退回到Feed流事件回调");
							break;
						default:
							Debug.Log("触发Feed流状态变化事件回调" + res.Type);
							break;
					}
				});
				if (Array.Exists(customFeedIdArr, item => item == feed_game_content_id))
				{
					FeedEnterIn = true;
				}
			}
		}

		private void OnCheckSessionResult()
		{
			// 查询用户直玩订阅的授权情况
			JsonData checkFeedParam = new JsonData();
			checkFeedParam["type"] = "play";
			checkFeedParam["scene"] = sceneId;
			CheckFeedSub(sceneId, (int _resCode) =>
			{
				switch (_resCode)
				{
					case 0:
						Debug.Log("用户未订阅");
						break;
					case 1:
						Debug.Log("用户已订阅");
						break;
					default:
						Debug.Log("查询用户订阅状态失败");
						break;
				}
			});

			if (GameLiveIn)
			{
				//直流进入直接进入游戏
				OnFeedDirectEnterGame?.Invoke();
				JsonData param = new JsonData();
				int id = 7001;
				long time = 100;
				param["sceneId"] = id;
				param["costTime"] = time;
				TT.ReportScene(param, (res) =>
				{
					Debug.Log("上报场景成功回调" + res);
				}, (code, err) =>
				{
					Debug.LogWarning($"上报场景失败回调: {code} {err}");
				});
				// 获取游戏是否直玩就绪状态数据
				GetFeedDataParam getFeedParam = new GetFeedDataParam
				{
					Scene = sceneId,
					ContentID = feedGameIdArr[0],
					Complete = () =>
					{
						if (!FeedEnterIn)
						{
							Debug.Log("游戏直玩就绪状态回调，当前用户未订阅，且未从feed流进入，建议在此处引导用户订阅或进入feed流");
							// SettingMgr.Instance.showModel({
							//     title: '体力恢复',
							//     btnNo: '继续游戏',
							//     btnYes: '已知晓',
							//     context: '体力已恢复'
							// });
						}
					},
					Success = (res) =>
					{
						Debug.Log("获取游戏直玩就绪状态回调 " + res?.ToString() ?? "null");
					},
					Fail = (ErrorInfo) => { Debug.LogWarning($"[TTSdk] GetFeedData fail: {ErrorInfo.ErrorCode} {ErrorInfo.ErrMsg}"); },
				};
				// TT.GetFeedData(getFeedParam);
				StoreFeedData();
			}
		}

		public static void StoreFeedData()
		{
			// DateTimeOffset currentTime = DateTimeOffset.UtcNow;
			// long milliseconds = currentTime.ToUnixTimeMilliseconds();
			// string lastFeedTime = PlayerPrefs.GetString(TTLastFeedTimeKey, milliseconds.ToString());
			// long feedTime = 10 * 1000;
			// long timeStamp = long.Parse(lastFeedTime);
			// if (timeStamp <= milliseconds) {
			// 	timeStamp = milliseconds + feedTime;
			// }
			// PlayerPrefs.SetString(TTLastFeedTimeKey, $"{timeStamp}");
			// StoreFeedDataParam storeFeedData = new StoreFeedDataParam() {
			// 	Scene = TTSdk.sceneId,
			// 	ContentID = feedGameIdArr[0],
			// 	LeftValue = "timeStampMs",
			// 	Operator = ">=",
			// 	RightValue = timeStamp.ToString(),
			// 	Status = 1,
			// 	Extra = "ExtraInfo",
			// 	Success = (res) => {
			// 		Debug.Log($"StoreFeedData success.");
			// 	},
			// 	Complete = () => {
			// 		Debug.Log("storeFeedData complete");
			// 	},
			// 	Fail = (res) => {
			// 		Debug.Log("storeFeedData Fail" + res);
			// 	}
			// };
			// TT.StoreFeedData(storeFeedData);
		}

		public override void Vibrate(long milliseconds = 0)
		{
			base.Vibrate(milliseconds);
			if (milliseconds > 1000)
			{
				VibrateLong();
			}
			else
			{
				VibrateShort();
			}
		}

		public void VibrateShort()
		{
#if UNITY_EDITOR
			Debug.Log("编辑器震动");
			return;
#endif
			TT.VibrateShort(new VibrateShortParam()
			{
				Success = (res) =>
				{
					Debug.Log("TT.VibrateShort Success");
				},
				Fail = (errInfo) =>
				{
					Debug.Log($"TT.VibrateShort Fail, {errInfo.ToString()}");
				},
				Complete = () =>
				{
					Debug.Log("TT.VibrateShort Complete");
				}
			});
		}

		public void VibrateLong()
		{
			TT.VibrateLong(new VibrateLongParam()
			{
				Success = (res) =>
				{
					Debug.Log("TT.VibrateLong Success");
				},
				Fail = (errInfo) =>
				{
					Debug.Log($"TT.VibrateLong Fail, {errInfo.ToString()}");
				},
				Complete = () =>
				{
					Debug.Log("TT.VibrateLong Complete");
				}
			});
		}

		/// <summary>
		/// 请求 feed 订阅（适用于 Unity），用户自定义参数为 sceneId 和 callback
		/// 内部构造 JsonData 参数，传递给原生方法
		/// </summary>
		/// <param name="sceneId">场景ID</param>
		/// <param name="callback">回调, int: 0成功, -1失败</param>
		public static void RequestFeedSubscribe(int sceneId, Action<int> callback)
		{
#if UNITY_WEBGL && WEB_TIKTOK
			JsonData optionJson = new JsonData();
			optionJson["type"] = "play";

			bool allScene = false; // 可在此处自定义处理
			if (allScene)
			{
				optionJson["allScene"] = true;
			}
			else
			{
				optionJson["scene"] = sceneId;
				JsonData contentIdArrJson = new JsonData();
				foreach (var id in feedGameIdArr)
				{
					contentIdArrJson.Add(id);
				}
				optionJson["contentIDs"] = contentIdArrJson;
			}
			Action<JsonData> callBackSuccess = (res) =>
			{
				if ((bool)res["success"] == true)
				{
					callback?.Invoke(1);
				}
				else
				{
					callback?.Invoke(0);
				}

			};
			Action<int, string> callBackFail = (errCode, errMsg) =>
			{
				Debug.LogWarning($"请求 feed 订阅失败: {errCode} {errMsg}");
				switch (errCode)
				{
					case 10301:
						Toast.MakeToast(new ToastObj()
						{
							text = "请检查通知设置",
							pos = ToastPos.CENTER,
							length = ToastLength.LENGTH_SHORT
						});
						break;
					case 21100:
						Toast.MakeToast(new ToastObj()
						{
							text = "请检查App版本和通知设置",
							pos = ToastPos.CENTER,
							length = ToastLength.LENGTH_SHORT
						});
						break;
					case 21101:
						Toast.MakeToast(new ToastObj()
						{
							text = "该游戏当前未开通订阅权限",
							pos = ToastPos.CENTER,
							length = ToastLength.LENGTH_SHORT
						});
						break;
					case 10601:
						Toast.MakeToast(new ToastObj()
						{
							text = "订阅失败:未登录",
							pos = ToastPos.CENTER,
							length = ToastLength.LENGTH_SHORT
						});
						break;
					case 20001:
						// Toast.MakeToast(new ToastObj() {
						// 	text = "开发者传参错误",
						// 	pos = ToastPos.CENTER,
						// 	length = ToastLength.LENGTH_SHORT
						// });
						break;
					case 21102:
						Toast.MakeToast(new ToastObj()
						{
							text = "网络异常，请检查网络后重试",
							pos = ToastPos.CENTER,
							length = ToastLength.LENGTH_SHORT
						});
						break;
					case 21103:
						Toast.MakeToast(new ToastObj()
						{
							text = "网络请求失败",
							pos = ToastPos.CENTER,
							length = ToastLength.LENGTH_SHORT
						});
						break;
					case 21104:
						Toast.MakeToast(new ToastObj()
						{
							text = "弹窗跳转失败",
							pos = ToastPos.CENTER,
							length = ToastLength.LENGTH_SHORT
						});
						break;
					case 21105:
						Toast.MakeToast(new ToastObj()
						{
							text = "请求过于频繁,请稍后再试",
							pos = ToastPos.CENTER,
							length = ToastLength.LENGTH_SHORT
						});
						break;
					default:
						Toast.MakeToast(new ToastObj()
						{
							text = $"订阅失败",
							pos = ToastPos.CENTER,
							length = ToastLength.LENGTH_SHORT
						});
						break;
				}
				callback?.Invoke(-1);
			};
			// TT.RequestFeedSubscribe(optionJson, callBackSuccess, callBackFail);
#endif
		}

		public static void CheckFeedSub(int sceneId, Action<int> callback)
		{
#if UNITY_WEBGL && WEB_TIKTOK
			JsonData optionJson = new JsonData();
			optionJson["type"] = "play";
			bool allScene = false; // 可在此处自定义处理
			if (allScene)
			{
				optionJson["allScene"] = true;
			}
			else
			{
				optionJson["scene"] = sceneId;
			}
			// TT.CheckFeedSubscribeStatus(
			// 	param: optionJson,
			// 	success: (res) => {
			// 		if (res["status"].ToString().Equals("true", StringComparison.OrdinalIgnoreCase)) {
			// 			callback?.Invoke(1);
			// 		}
			// 		else {
			// 			callback?.Invoke(0);
			// 			Debug.Log(res["errMsg"]);
			// 		}
			// 	},
			//  	failed: (errCode, errMsg) => {
			// 		 callback?.Invoke(-1);
			// 		 Debug.LogWarning($"查询用户订阅状态失败: {errCode} {errMsg}");
			// 	 }
			// );
#endif
		}

		#endregion

#endif
	}
}
