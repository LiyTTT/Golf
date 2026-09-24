using System;
using System.Collections.Generic;
using UnityEngine;

namespace LBT.AdFrame {
	public class OhosSdk : BaseSdk {
#if UNITY_OPENHARMONY
		public static OpenHarmonyJSObject OHKitLoginManagerObj { get; private set; } = null;
		public static OpenHarmonyJSObject OHKitAdsManagerObj { get; private set; } = null;
		public static OpenHarmonyJSObject OHNativeBradgeObj { get; private set; } = null;

		private static OpenHarmonyJSCallback _OHKitManagerCallback;
		public static Action<string, string> OHKitHelperCallBack = null;
		public Action rewardAction;
		public static bool rewarded = false;
		public static bool splashed = false;
		public static string oaid = "";
		public static OpenHarmonyJSObject CreateOHKitAdsManager() {
			var OHKitAdsManager = new OpenHarmonyJSClass("OHKitAdsManager");
			var _OHKitAdsManagerObj = OHKitAdsManager.CallStatic<OpenHarmonyJSObject>("getInstance");
			if (_OHKitAdsManagerObj == null) {
				Debug.LogError("CreateOHKitManager:OHKitAdsManagerObj is null");
			}
			Debug.Log($"CreateOHKitManager:OHKitManagerObj={OHKitAdsManager}");
			Debug.Log($"CreateOHKitManager:OHKitGetDataManagerObj={_OHKitAdsManagerObj}");
			_OHKitAdsManagerObj.Call("OaidInit");
			return _OHKitAdsManagerObj;
		}
		public static OpenHarmonyJSObject CreateOHKitLoginManager() {
			var OHKitLoginManager = new OpenHarmonyJSClass("OHKitLoginManager");
			var _OHKitLoginManagerObj = OHKitLoginManager.CallStatic<OpenHarmonyJSObject>("getInstance");
			if (_OHKitLoginManagerObj == null) {
				Debug.LogError("CreateOHKitManager:OHKitLoginManagerObj is null");
			}
			Debug.Log($"CreateOHKitManager:OHKitManagerObj={OHKitLoginManager}");
			Debug.Log($"CreateOHKitManager:OHKitLoginManagerObj={_OHKitLoginManagerObj}");
			return _OHKitLoginManagerObj;
		}
		public static OpenHarmonyJSObject CreateNativeBradge() {
			var OHNativeBradge = new OpenHarmonyJSClass("NativeBridge");
			var _OHNativeBradgeObj = OHNativeBradge.CallStatic<OpenHarmonyJSObject>("getInstance");
			if (_OHNativeBradgeObj == null) {
				Debug.LogError("CreateNativeBradge:OHKitLoginManager is null");
			}
			return _OHNativeBradgeObj;
		}

		public override void OnInit(AdParam _param) {
			base.OnInit(_param);
			GameObject signalRevicedGo = new GameObject("SignalReceive");
			//add AdsStatusSignal at first and listen to the status of ads.
			signalRevicedGo.AddComponent<AdsStatusSignalHandle>();
			DontDestroyOnLoad(signalRevicedGo);
#if UNITY_EDITOR
			string testOaid = "test_oaid_" + Guid.NewGuid().ToString("N").Substring(0, 16);
			GameBehaviorMgr.StaticReceiveOaid(testOaid);
#endif
#if UNITY_EDITOR
			Debug.Log("Ohos Sdk OnInit in Editor");
			return;
#endif
			_OHKitManagerCallback = new OpenHarmonyJSCallback(OHKitManagerCallback);
			OHKitLoginManagerObj = CreateOHKitLoginManager();
			OHKitAdsManagerObj = CreateOHKitAdsManager();
			OHNativeBradgeObj = CreateNativeBradge();
			OHKitHelperCallBack += Received;
			OHKitLoginManagerObj.Call("GamePlayerInitOnUI", _OHKitManagerCallback);
			Debug.Log("Ohos Sdk OnInit");
		}
		public override void Login() {
			base.Login();
			OHThirdAccountInfo accountInfo = new OHThirdAccountInfo();
			string strAccountInfo = JsonUtility.ToJson(accountInfo);
			if (string.IsNullOrEmpty(strAccountInfo)) {
				strAccountInfo = "";
			}
#if UNITY_EDITOR
			AdMgr.OnLoginSuccess?.Invoke();
			return;
#endif
			OHKitLoginManagerObj.Call("LoginOnUI", strAccountInfo, true, 0, true, false, _OHKitManagerCallback);
		}

		public override void LoginAgain() {
			this.Login();
		}

		public override void ShowSplashAd() {
			base.ShowSplashAd();
			if (string.IsNullOrEmpty(SplashId)) {
				Debug.LogWarning("SplashId is null or empty, cannot show splash ad.");
				return;
			}

			AdRequestParams adRequestParams = new AdRequestParams();
			adRequestParams.adType = (int)AdType.Splash;
			adRequestParams.adId = AdMgr.Instance.Platform == Platform.OhosTestId ? "testq6zq98hecj" : SplashId;
			adRequestParams.oaid = oaid;
			AdOptions adOptions = new AdOptions();
			string adRequestParamsJson = JsonUtility.ToJson(adRequestParams);
			string adOptionsJson = JsonUtility.ToJson(adOptions);
			Debug.Log("adRequestParamsJson : " + adRequestParamsJson);
			Debug.Log("adOptionsJson : " + adOptionsJson);
#if UNITY_EDITOR
			Debug.Log("OhosSdk Splash in Editor");
			return;
#endif
			OHKitAdsManagerObj.Call("LoadAdsOnUI", adRequestParamsJson, adOptionsJson, _OHKitManagerCallback);
		}
		public override void ShowBannerAd() {
			base.ShowBannerAd();
			if (string.IsNullOrEmpty(curBannerId)) {
				Debug.LogWarning("curBannerId is null or empty, cannot show banner ad.");
				return;
			}
			if (!canShowBanner) {
				Debug.LogWarning("Banner广告冷却中，禁止重复调用。");
				return;
			}
			if (!splashed)
				return;
			canShowBanner = false;
			if (OHKitAdsManagerObj != null) {
				AdRequestParams adRequestParams = new AdRequestParams();
				adRequestParams.adType = (int)AdType.Banner;
				adRequestParams.adId = AdMgr.Instance.Platform == Platform.OhosTestId ? "testw6vs28auh3" : curBannerId;
				adRequestParams.oaid = oaid;
				adRequestParams.adWidth = 360;
				adRequestParams.adHeight = 57;
				AdOptions adOptions = new AdOptions();

				AdDisplayOptions adDisplayOptions = new AdDisplayOptions();
				// adDisplayOptions.refreshTime = (int)AdMgr.LoopBannerTime * 1000;
				string adRequestParamsJson = JsonUtility.ToJson(adRequestParams);
				string adOptionsJson = JsonUtility.ToJson(adOptions);
				string adDisplayOptionsJson = JsonUtility.ToJson(adDisplayOptions);
				Debug.Log("adRequestParamsJson : " + adRequestParamsJson);
				Debug.Log("adOptionsJson : " + adOptionsJson);
#if UNITY_EDITOR
				return;
#endif
				OHKitAdsManagerObj.Call("LoadBannerOnUI", adRequestParamsJson, adOptionsJson, adDisplayOptionsJson, _OHKitManagerCallback);
			}
		}
		public override void ShowNativeAd(NativeType _nativeType = NativeType.Other) {
			base.ShowNativeAd(_nativeType);
			ShowInsertAd();
			return;
		}
		public override void Reward(Action _rewardSuccess = null) {
			base.Reward(_rewardSuccess);
			if (string.IsNullOrEmpty(RewardVideoId)) {
				Debug.LogWarning("RewardVideoID is null or empty, cannot show reward ad.");
				return;
			}
			rewardAction = _rewardSuccess;
			AdRequestParams adRequestParams = new AdRequestParams();
			adRequestParams.adType = (int)AdType.Reward;
			adRequestParams.adId = AdMgr.Instance.Platform == Platform.OhosTestId ? "testx9dtjwj8hp" : RewardVideoId;
			adRequestParams.oaid = oaid;
			AdOptions adOptions = new AdOptions();
			string adRequestParamsJson = JsonUtility.ToJson(adRequestParams);
			string adOptionsJson = JsonUtility.ToJson(adOptions);
			Debug.Log("adRequestParamsJson : " + adRequestParamsJson);
			Debug.Log("adOptionsJson : " + adOptionsJson);
#if UNITY_EDITOR
			Debug.Log("OhosSdk Reward in Editor");
			_rewardSuccess?.Invoke();
			return;
#endif
			if (!canShowVideoAd) {
				Debug.LogWarning("激励视频广告冷却中，禁止重复调用。");
				Toast.MakeToast(new ToastObj() {
					text = "激励视频准备中，禁止重复调用。",
					duration = 1f,
					pos = ToastPos.BOTTOM,
					length = ToastLength.LENGTH_LONG
				});
				return;
			}
			canShowVideoAd = false;
			OHKitAdsManagerObj.Call("LoadAdsOnUI", adRequestParamsJson, adOptionsJson, _OHKitManagerCallback);
		}

		private bool canShowBanner = true;
		private bool canShowInsertAd = true;
		private bool canShowVideoAd = true;

		public override void ShowInsertAd() {
			base.ShowInsertAd();
			if (string.IsNullOrEmpty(InsertId)) {
				Debug.LogWarning("InsertId is null or empty, cannot show insert ad.");
				return;
			}
			if (!canShowInsertAd) {
				Debug.LogWarning("插屏广告冷却中，禁止重复调用。");
				return;
			}
			canShowInsertAd = false;
			if (OHKitAdsManagerObj != null) {
				AdRequestParams adRequestParams = new AdRequestParams();
				adRequestParams.adType = (int)AdType.Interstitial;
				adRequestParams.adId = AdMgr.Instance.Platform == Platform.OhosTestId ? "testb4znbuh3n2" : curInsertId;
				adRequestParams.oaid = oaid;
				AdOptions adOptions = new AdOptions();
				string adRequestParamsJson = JsonUtility.ToJson(adRequestParams);
				string adOptionsJson = JsonUtility.ToJson(adOptions);
				Debug.Log("adRequestParamsJson : " + adRequestParamsJson);
				Debug.Log("adOptionsJson : " + adOptionsJson);
				OHKitAdsManagerObj.Call("LoadAdsOnUI", adRequestParamsJson, adOptionsJson, _OHKitManagerCallback);
			}
		}
		private static object OHKitManagerCallback(params OpenHarmonyJSObject[] args) {
			Debug.Log("OHKitManagerCallback called with " + args.Length + " arguments." + args[0].ToString());
			if (args.Length > 0) {
				string type = args[0].As<string>();
				string data = args[1].As<string>();
				OHKitHelperCallBack?.Invoke(type, data);
			}
			return true;
		}
		public void Received(string type, string data) {
			string className = type;
			string classContent = data;
			Debug.Log("Tuanjie Receive Message Content : " + " type{" + type + "}" + " content{" + classContent + "}");
			Type signalType = Type.GetType("LBT.AdFrame." + className);
			if (signalType == null) {
				signalType = Type.GetType("LBT.AdFrame." + className + "Signal");
				if (signalType == null) {
					Debug.LogError("Failed to Parse Signal Type " + className + ". Please check signal type.");
					return;
				}
			}
			SignalBase signalBase = (SignalBase)JsonUtility.FromJson(classContent, signalType);
			if (signalBase is AdsLoadSignal) {
				OnLoadAdsTrigger(signalBase);
			}
			else if (signalBase is AdsShowSignal) {
				OnShowAdsTrigger(signalBase);
			}
			else if (signalBase is AdsStatusSignal) {
				OnAdsStatusTrigger(signalBase);
			}
			else if (signalBase is LoginSignal) {
				OnLoginTrigger(signalBase);
			}
			else if (signalBase is LogoutSignal) {
				OnLogoutTrigger(signalBase);
			}
			else if (signalBase is Login_VerifySignal) {
				OnLoginVerifyTrigger(signalBase);
			}
			else if (signalBase is OaidSignal) {
				OnOaidTrigger(signalBase);
			}
			else if (signalBase is GamePlayerInitSignal) {
				OnGamePlayerInit(signalBase);
			}
			else {
				Debug.LogWarning("Unhandled Signal Type : " + signalType.FullName);
			}
		}
		public void OnLoadAdsTrigger(SignalBase signal) {
			if (!signal.hasError()) {
				AdsLoadSignal targetSignal = (AdsLoadSignal)signal;
				Debug.Log("ads[0] unique id is" + targetSignal.ads[0].uniqueId);
				if (targetSignal.ads[0].adType == (int)AdType.Splash) {
					ShowSplash(targetSignal.ads[0]);
				}
				else {
					ShowAds(targetSignal.ads[0]);
				}
			}
			else if (int.Parse(signal.code) == 0) {
				Debug.Log("[LoadAds Success ] " + "\n " + "Code : " + signal.code + " \n Message : " + signal.message + "\n");
			}
			else {
				canShowVideoAd = true;
				canShowBanner = true;
				canShowInsertAd = true;
				Debug.Log("[LoadAds Error ] " + "\n " + "Code : " + signal.code + " \n Message : " + signal.message + "\n");
			}
		}
		public void OnShowAdsTrigger(SignalBase signal) {
			if (!signal.hasError()) {
				AdsShowSignal targetSignal = (AdsShowSignal)signal;
				Debug.Log("Ad Show Status : " + "\n " + "Code : " + signal.code + " \n Message : " + signal.message + "\n" +
					" AdType : " + targetSignal.adType + "\n UniqueId : " + targetSignal.uniqueId +
					"\n Rewarded : " + targetSignal.rewarded + "\n Shown : " + targetSignal.shown + "\n Clicked : " + targetSignal.clicked);
			}
			else {
				canShowVideoAd = true;
				canShowBanner = true;
				canShowInsertAd = true;
			}
		}
		public void OnAdsStatusTrigger(SignalBase signal) {
			if (!signal.hasError()) {
				AdsStatusSignal targetSignal = (AdsStatusSignal)signal;
				if (targetSignal.AdType == 1) {//开屏广告
					switch (targetSignal.AdStatus) {
						case "onAdOpen":
							AudioListener.pause = true;
							break;
						case "onAdClose":
							AudioListener.pause = false;
							splashed = true;
							break;
						case "onAdFail":
							splashed = true;
							break;
					}
				}
				else if (targetSignal.AdType == 7) {//激励视频
					switch (targetSignal.AdStatus) {
						case "onAdOpen":
							rewarded = false;
							AudioListener.pause = true;
							AdMgr.InvokeOnRewardShow();
							break;
						case "onAdReward":
							rewarded = true;
							break;
						case "onAdClose":
							AudioListener.pause = false;
							if (rewarded) {
								rewardAction?.Invoke();
								AdMgr.InvokeOnRewardFinish();
							}
							else {
								AdMgr.InvokeOnRewardClose();
							}
							canShowVideoAd = true;
							break;
						case "onAdFail":
							canShowVideoAd = true;
							break;
						case "onAdClick":
							AdMgr.InvokeOnRewardClick();
							break;
					}
				}
				else if (targetSignal.AdType == 8) {//Banner
					switch (targetSignal.AdStatus) {
						case "onAdOpen":
							canShowBanner = false;
							AdMgr.InvokeOnBannerShow();
							break;
						case "onAdClose":
							canShowBanner = true;
							AdMgr.InvokeOnBannerClose();
							break;
						case "onAdFail":
							canShowBanner = true;
							break;
						case "onAdClick":
							AdMgr.InvokeOnBannerClick();
							break;
					}
				}
				else if (targetSignal.AdType == 12) {//插屏
					switch (targetSignal.AdStatus) {
						case "onAdOpen":
							canShowInsertAd = false;
							AdMgr.InvokeOnNativeShow();
							break;
						case "onAdClose":
							canShowInsertAd = true;
							break;
						case "onAdFail":
							canShowInsertAd = true;
							break;
						case "onAdClick":
							AdMgr.InvokeOnNativeClick();
							break;
					}
				}

				Debug.Log("Ad Status : " + "\n " + "Code : " + signal.code + " \n Message : " + signal.message + "\n" +
					" AdType : " + targetSignal.AdType + "\n AdStatus : " + targetSignal.AdStatus);
			}
			else {
				canShowVideoAd = true;
			}
		}
		public void OnLoginTrigger(SignalBase signal) {
			if (!signal.hasError()) {
				LoginSignal targetSignal = (LoginSignal)signal;
				//TODO:检测未成年
				var thirdUserInfo = new ThirdUserInfo();
				var thirdUserInfoJson = JsonUtility.ToJson(thirdUserInfo);
				OHKitLoginManagerObj.Call("VerifyCheckOnUI", thirdUserInfoJson, _OHKitManagerCallback);

				Debug.Log("Login Success : " + "\n " + "Code : " + signal.code + " \n Message : " + signal.message + "\n" +
					" AccountName : " + targetSignal.accountName + "\n NeedBinding : " + targetSignal.needBinding);
			}
			else {
				AdMgr.OnLoginFail?.Invoke();
				Debug.Log("Login Failed : " + "\n " + "Code : " + signal.code + " \n Message : " + signal.message + "\n");
			}
		}
		public void OnLogoutTrigger(SignalBase signal) {
			if (!signal.hasError()) {
				LogoutSignal targetSignal = (LogoutSignal)signal;
				Debug.Log("Logout Success : " + "\n " + "Code : " + signal.code + " \n Message : " + signal.message + "\n" +
					" State : " + targetSignal.state);
			}
			else {
				Debug.Log("Logout Failed : " + "\n " + "Code : " + signal.code + " \n Message : " + signal.message + "\n");
			}
		}
		public void OnLoginVerifyTrigger(SignalBase signal) {
			if (!signal.hasError()) {
				Login_VerifySignal targetSignal = (Login_VerifySignal)signal;
				AdMgr.OnLoginSuccess?.Invoke();
				Debug.Log("Logout Success : " + "\n " + "Code : " + targetSignal.code + " \n Message : " + targetSignal.message + "\n");
			}
			else {
				Debug.Log("Logout Failed : " + "\n " + "Code : " + signal.code + " \n Message : " + signal.message + "\n");
			}

		}
		public void OnOaidTrigger(SignalBase signal) {
			if (!signal.hasError()) {
				OaidSignal targetSignal = (OaidSignal)signal;
				oaid = targetSignal.oaid;
				GameBehaviorMgr.StaticReceiveOaid(oaid);
				Debug.Log("Oaid Success : " + "\n " + "Code : " + signal.code + " \n Message : " + signal.message + "\n" +
					" Oaid : " + targetSignal.oaid);
			}
		}
		public void OnGamePlayerInit(SignalBase signal) {
			if (!signal.hasError()) {
				GamePlayerInitSignal targetSignal = (GamePlayerInitSignal)signal;
				Debug.Log("OnGamePlayerInit : " + "\n " + "Code : " + signal.code + " \n Message : " + signal.message + "\n");
			}
		}
		public void ShowAds(Advertisement advertisement) {
			Debug.Log("Show Ads with UniqueId : " + advertisement.uniqueId);
			AdDisplayOptions adOptions = new AdDisplayOptions();
			string advertisementJson = JsonUtility.ToJson(advertisement);
			string adDisplayOptionsJson = JsonUtility.ToJson(adOptions);

			if (OHKitAdsManagerObj != null) {

				OHKitAdsManagerObj.Call("ShowAdsOnUI", advertisementJson, adDisplayOptionsJson, _OHKitManagerCallback);
			}
		}

		public void ShowSplash(Advertisement advertisement) {
			Debug.Log("Show Ads with UniqueId : " + advertisement.uniqueId);
			advertisement.isFullScreen = true;
			AdDisplayOptions adOptions = new AdDisplayOptions();
			string advertisementJson = JsonUtility.ToJson(advertisement);
			string adDisplayOptionsJson = JsonUtility.ToJson(adOptions);
			OHKitAdsManagerObj.Call("ShowSplashAdsOnUI", advertisementJson, adDisplayOptionsJson, "", "", _OHKitManagerCallback);
		}

		public static void SendMessageToPlatform(int code, string data) {
			Debug.Log("SendMessageToPlatform code : " + code + " data : " + data);
			if (OHNativeBradgeObj != null) {
				OHNativeBradgeObj.Call("IntFunc", code, data, _OHKitManagerCallback);
			}
		}
#endif
	}
	[System.Serializable]
	public class OHThirdAccountInfo {
		/// <summary>
		/// 游戏官方账号图标资源信息。总和最大支持35KB
		/// 当前仅支持media目录下的图片
		/// 例如："app.media.icon"
		/// 后续转换会自动增加$r标记
		/// </summary>
		public string accountIcon = "";
		/// <summary>
		/// 游戏开放给玩家接入的账号类型名字，例如“官方账号”、“xx账号”等，并不是具体某个玩家ID或开发者ID。最大长度19个字符。
		/// </summary>
		public string accountName = "";
	}
	[Serializable]
	public class AdDisplayOptions {
		public string customData = "";

		public string userId = "";

		public bool useMobileDataReminder;

		public bool mute;

		public int audioFocusType;

		public int refreshTime = 30000;
	}
	[Serializable]
	public class AdRequestParams {
		public string adId = string.Empty;
		public int adType;
		public int adCount = 1;
		public int adWidth = 360;
		public int adHeight = 57;
		public string adSearchKeyword;
		public bool isPreload;
		public bool enableDirectReturnVideoAd;
		public string oaid;
	}

	[Serializable]
	public class OaidSignal : SignalBase {
		public string oaid;
	}


	[Serializable]
	public class AdOptions {
		public int tagForChildProtection = -1;
		public string adContentClassification = "A";
		public int nonPersonalizedAd;
		public int totalDuration;
		public string placementAdCountDownDesc;
		public int allowMobileTraffic = 1;
		public int tagForUnderAgeOfPromise = -1;
	}
	[System.Serializable]
	public class AdsLoadSignal : SignalBase {
		public List<Advertisement> ads;
	}
	[System.Serializable]
	public class AdsShowSignal : SignalBase {
		public int adType = 0;
		public string uniqueId = "";
		public bool rewarded = false;
		public bool shown = false;
		public bool clicked = false;
	}
	[System.Serializable]
	public class AdsStatusSignal : SignalBase {
		/// <summary>
		/// 广告类型
		/// </summary>
		public int AdType;
		/// <summary>
		/// 广告状态
		/// </summary>
		public string AdStatus;
	}
	public class LoginSignal : SignalBase {
		public string accountName = "";
		public bool needBinding = false;
		// public BoundPlayerInfo boundPlayerInfo = new BoundPlayerInfo();
		// public GSKLocalPlayer localPlayer = new GSKLocalPlayer();
		public string authorizationCode = "";
		public string idToken = "";
		public string openID = "";
		public string avatarUri = "";
		public string nickName = "";
		public string email = "";
		public List<string> authorizedScopes = new List<string>();
		public bool showLoginDialog = false;
	}
	[System.Serializable]
	public class ThirdUserInfo {
		/// <summary>
		///  游戏官方账号ID。最大长度128个字符。如无，则传空字符串""
		/// </summary>
		public string thirdOpenId = "testPlayerThirdId";
		/// <summary>
		/// 玩家是否实名
		/// </summary>
		public bool isRealName;
		/// <summary>
		/// 玩家账号实名认证是否为成年人
		/// </summary>
		public bool isAdult;
		/// <summary>
		/// 玩家当前年龄段信息
		/// </summary>
		public ThirdUserAgeRange ageRange;
	}
	/// <summary>
	/// 游戏官方账号的年龄信息枚举
	/// </summary>
	public enum ThirdUserAgeRange {
		/// <summary>
		/// 玩家实名认证年龄小于8周岁
		/// </summary>
		AGE_RANGE_8 = 1,
		/// <summary>
		/// 玩家实名认证年龄大于等于8周岁，且小于16周岁
		/// </summary>
		AGE_RANGE_16 = 2,
		/// <summary>
		/// 玩家实名认证年龄大于等于16周岁，且小于18周岁
		/// </summary>
		AGE_RANGE_18 = 3,
		/// <summary>
		/// 玩家实名认证年龄大于等于18周岁
		/// </summary>
		AGE_RANGE_ADULT = 4,
	}
	public class GamePlayerInitSignal : SignalBase {
		public string successMessage = "";
	}
	public class LogoutSignal : SignalBase {
		public string state = "";
	}

	public class Login_VerifySignal : SignalBase {
		public string thirdOpenId = "";

		public string isRealName = "";

	}
	/// <summary>
	/// 请求的广告内容
	/// </summary>
	[System.Serializable]
	public class Advertisement {
		/// <summary>
		/// 广告类型
		/// </summary>
		public int adType;
		/// <summary>
		/// 广告唯一标识
		/// </summary>
		public string uniqueId;
		/// <summary>
		/// 广告是否获得奖励
		/// </summary>
		public bool rewarded;
		/// <summary>
		/// 广告是否展示
		/// </summary>
		public bool shown;
		/// <summary>
		/// 广告是否被点击
		/// </summary>
		public bool clicked;
		public RewardVerifyConfig rewardVerifyConfig = new RewardVerifyConfig();
		/// <summary>
		/// 开屏广告自定义参数，用于标识返回的广告是否为全屏
		/// </summary>
		public bool isFullScreen = true;
	}

	[System.Serializable]
	public class RewardVerifyConfig {
		public string customData = "";
		public string userId = "";
	}

	[System.Serializable]
	public class SignalBase {
		public string code = "";
		public string message = "";
		public string Identify {
			get {
				return this.GetType().FullName;
			}
		}
		public bool hasError() {
			return !string.IsNullOrEmpty(code);
		}
	}
}