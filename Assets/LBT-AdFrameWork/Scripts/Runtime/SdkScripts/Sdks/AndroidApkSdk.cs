using System;
using LBT.AdFrame;
using UnityEngine;
using Object = UnityEngine.Object;

namespace LBT.AdFrame {
	public class AndroidApkSdk : BaseSdk {
		public const int EVENT_INITAD = 1;        //广告SDK初始化
		public const int EVENT_INITGAMECENTER = 2;//游戏中心初始化
		public const int EVENT_ADBANNER = 3;      //Banner
		public const int EVENT_ADINSERT = 4;      //原生（插屏形式）
		public const int EVENT_ADVIDEO = 5;       //激励视频
		public const int EVENT_ADKAIPING = 6;     //开屏广告ID      
		public const int EVENT_LOGIN = 7;     //登录
		public const int EVENT_ADINSERTVIDEO = 8; //插屏视频ID
		public const int EVENT_ADNATIVEADVERSE = 9; //自渲染原生广告
		public const int EVENT_ADNATIVEBANNER = 10;//原生形式banner广告
		public const int EVENT_ADICON = 11;         //自渲染原生icon形式广告
		public const int EVENT_MORE = 12;          //更多精彩ID
		public const int EVENT_OnInit = 95;        //初始化
		public static Action<int> AdVideoCallback;
		public static Action<int> GameCenterCallback;
		public static Action<int> OnGameCenterResult;
		public static Action<int> AdInitCallback;
		public static Action<int> LoginCallback;

		[System.Serializable]
		protected class CallbackMessage {
			public int iMsgId;
			public int iPararm1;
			public int iPararm2;
			public int iPararm3;
			public string strParam1;
			public string strParam2;
			public string strParam3;
		}

		[System.Serializable]
		protected class PlatformInfo {
			public string mServertype;
			public int mChannel;
			public string mCompany;
			public string mQQ;
		}
		protected static GameObject m_PlatformObject = null; //对接对象
		protected static AndroidJavaObject m_GameHelperJavaClass = null; //对接类
		[HideInInspector] public Android2UnitySignalHandle m_CommonSDKHelper = null; //安卓的回调分发

		public override void OnInit(AdParam _param) {
			base.OnInit(_param);
			string adParamJson = JsonUtility.ToJson(_param);
			if (m_PlatformObject == null) {
				m_PlatformObject = new GameObject("UnityGameObject4Platform");
				m_PlatformObject.hideFlags = HideFlags.HideAndDontSave;
				m_CommonSDKHelper = m_PlatformObject.AddComponent<Android2UnitySignalHandle>();
			}
			LoginCallback += LoginCallbackRecevie;
#if UNITY_EDITOR
			return;
#endif
			m_GameHelperJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
			Debug.Log("Platform Init com.hzklt.minigame.MessageMaster");
			GetPlatformInfo();
			SendUnityMessageToPlatform(EVENT_OnInit, adParamJson);
		}

		public override void Login() {
			AdInit(null, (codeAdInitRes) => {
				if (codeAdInitRes == 1) {
					GameCenterInit(null, GameCenterRes);
				}
				else {
					AndroidAdInitFail();
				}
			});
		}

		public void AdInit(string strJson, Action<int> callback) {
			Debug.Log("Android Ad Init =>" + strJson);
			AdInitCallback = callback;
			if (PlatformMessage.mChannel == PlatformMessage.PLATFORM_EDITOR) {
				AdInitCallback?.Invoke(1);
				return;
			}
			SendUnityMessageToPlatform(GetMessageId(EVENT_INITAD), strJson);
		}

		public void GameCenterInit(string strJson, Action<int> callback) {
			Debug.Log("Android GameCenter Init =>" + strJson);
			GameCenterCallback = callback;
			if (PlatformMessage.mChannel == PlatformMessage.PLATFORM_EDITOR) {
				GameCenterCallback?.Invoke(1);
				return;
			}
			SendUnityMessageToPlatform(GetMessageId(EVENT_INITGAMECENTER), strJson);
		}

		/// <summary>
		/// 游戏中心回调，codeGameCenterInitRes=1为游戏中心初始化成功，其他为失败
		/// </summary>
		/// <param name="code">游戏中心初始化结果 1为成功 其他为失败</param>
		public void GameCenterRes(int code) {
			if (code == 1) {
				if (PlatformMessage.mChannel == PlatformMessage.PLATFORM_HUAWEI || PlatformMessage.mChannel == PlatformMessage.PLATFORM_XiaoMi) {
					SendUnityMessageToPlatform(GetMessageId(EVENT_LOGIN), "Platform Login");
					return;
				}
				OnGameCenterResult?.Invoke(code);
			}
			else {
				AndroidGameCenterInitFail();
			}
		}

		public override void ShowSplashAd() {
			base.ShowSplashAd();
			Debug.Log("UNITY_ANDROID Splash");
#if UNITY_EDITOR
			return;
#endif
			if (string.IsNullOrEmpty(SplashId)) {
				Debug.LogWarning("Unity-内部-开屏Id为空，无法展示开屏");
				return;
			}
			SendUnityMessageToPlatform(EVENT_ADKAIPING, SplashId);
		}
		#region  Banner 广告

		public override void ShowBannerAd() {
			base.ShowBannerAd();
			Debug.Log("UNITY_ANDROID Banner");
#if UNITY_EDITOR
			return;
#endif
			if (string.IsNullOrEmpty(curBannerId)) {
				Debug.LogWarning("Unity-内部-BannerId为空，无法展示Banner");
				return;
			}
			SendUnityMessageToPlatform(EVENT_ADBANNER, curBannerId);
		}
		#endregion

		#region 原生广告
		public override void ShowNativeAd(NativeType _nativeType = NativeType.Other) {
			base.ShowNativeAd(_nativeType);
			Debug.Log("UNITY_ANDROID Native Ad");
#if UNITY_EDITOR
			return;
#endif
			switch (PlatformMessage.mChannel) {
				case PlatformMessage.PLATFORM_OPPO:
				case PlatformMessage.PLATFORM_HUAWEI:
				case PlatformMessage.PLATFORM_XiaoMi:
					SendUnityMessageToPlatform(EVENT_ADINSERT, curNativeId);
					break;
				case PlatformMessage.PLATFORM_VIVO:
					SendUnityMessageToPlatform(EVENT_ADNATIVEBANNER, curNativeId);
					break;
				default:
					SendUnityMessageToPlatform(EVENT_ADINSERT, curNativeId);
					break;
			}
		}
		#endregion
		public override void ShowInsertAd() {
			base.ShowInsertAd();
			Debug.Log("UNITY_ANDROID Insert Ad");
#if UNITY_EDITOR
			return;
#endif
			if (string.IsNullOrEmpty(curInsertId)) {
				Debug.LogWarning("Unity-内部-插屏广告ID为空，无法展示插屏广告");
				return;
			}
			SendUnityMessageToPlatform(EVENT_ADINSERT, curInsertId);
		}
		public override void Reward(Action _rewardSuccess = null) {
			base.Reward(_rewardSuccess);
			CreateVideoAd();
			Debug.Log("UNITY_ANDROID Reward Video");
#if UNITY_EDITOR
			_rewardSuccess?.Invoke();
			return;
#endif
			if (string.IsNullOrEmpty(RewardVideoId)) {
				Debug.LogWarning("Unity-内部-激励Id为空，无法展示激励");
				return;
			}
			AdVideoPlay(str: RewardVideoId, callback: (int code) => {
				if (code == 1) {
					_rewardSuccess?.Invoke();
				}
			});
		}
		public override void CreateVideoAd() {
			base.CreateVideoAd();
		}

		public void AdVideoPlay(string str, Action<int> callback) {
			Debug.Log("video play  =>" + str);
			AdVideoCallback = callback;
			SendUnityMessageToPlatform(EVENT_ADVIDEO, str);
		}
		public static void SendUnityMessageToPlatform(int iMsgId, string strJson) {
#if UNITY_ANDROID
			if (m_GameHelperJavaClass != null) {
				Debug.Log("SendUnityMessageToPlatform in unity:" + iMsgId);
				m_GameHelperJavaClass.Call("SendUnityMessageToPlatform", iMsgId, strJson);
			}
#elif UNITY_IOS
            _SendUnityMessageToPlatform(iMsgId, strJson);
#endif
		}

		public void OnMessageFromPlatform2Unity(string strJson) {
			CallbackMessage msg = JsonUtility.FromJson<CallbackMessage>(strJson);
			if (msg == null) {
				Debug.LogError("Failed to parse JSON: " + strJson);
				return;
			}
			else {
				Debug.Log("OnMessageFromPlatform2Unity received msgId: " + strJson);
			}
			int iMsgId = msg.iMsgId;
			int eventId = iMsgId % 100;
			HandlerCallBack(eventId, msg);
		}

		protected void HandlerCallBack(int eventId, CallbackMessage msg) {
			switch (eventId) {
				case EVENT_INITAD:
					if (AdInitCallback != null)
						AdInitCallback(msg.iPararm1);
					break;
				case EVENT_INITGAMECENTER:
					if (GameCenterCallback != null)
						GameCenterCallback(msg.iPararm1);
					break;
				case EVENT_ADVIDEO:
					if (AdVideoCallback != null)
						AdVideoCallback(msg.iPararm1);
					break;
				case EVENT_LOGIN:
					if (LoginCallback != null)
						LoginCallback(msg.iPararm1);
					break;
				default:
					Debug.LogError("AndroidApkSdk No EventId:" + eventId);
					break;
			}
		}

		protected int GetMessageId(int id) {
			return PlatformMessage.GetPlatformId() * 100 + id;
		}
		public static string GetPlatformInfo() {
			string info = "";
			if (m_GameHelperJavaClass != null) {
				info = m_GameHelperJavaClass.Call<string>("getInfo");
			}
			if (string.IsNullOrEmpty(info)) {
				Debug.LogError("获取平台信息失败");
				return "";
			}
			PlatformInfo platformInfo = JsonUtility.FromJson<PlatformInfo>(info);
			if (platformInfo == null) {
				Debug.LogError("解析平台信息失败: " + info);
				return "";
			}
			PlatformMessage.mServertype = platformInfo.mServertype;
			PlatformMessage.mChannel = platformInfo.mChannel;
			PlatformMessage.mCompany = platformInfo.mCompany;
			PlatformMessage.mQQ = platformInfo.mQQ;
			return info;
		}
		public static void VibratePattern(long[] pattern, int repeat) {
#if UNITY_ANDROID && !UNITY_EDITOR
           AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
           AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
           AndroidJavaObject vibrator = currentActivity.Call<AndroidJavaObject>("getSystemService", "vibrator");
           vibrator.Call("vibrate", pattern, repeat);
#endif
		}

		public virtual void AndroidAdInitFail() {

		}
		public virtual void AndroidGameCenterInitFail() {

		}
		public virtual void AndroidLoginFail() {

		}
		public virtual void LoginCallbackRecevie(int _resCode) {
			if (_resCode == 1) {
				if (LoginSuccess) return;
				LoginSuccess = true;
				AdMgr.OnLoginSuccess?.Invoke();
			}
		}

		public override void Vibrate(long milliseconds = 0) {
			base.Vibrate(milliseconds);
#if UNITY_ANDROID || UNITY_IOS
			AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
			if (currentActivity == null) {
				Handheld.Vibrate();
				Debug.LogError("Vibrate: currentActivity is null");
				return;
			}
			AndroidJavaObject vibrator = currentActivity.Call<AndroidJavaObject>("getSystemService", "vibrator");
			vibrator.Call("vibrate", milliseconds);
#endif
		}
	}
}