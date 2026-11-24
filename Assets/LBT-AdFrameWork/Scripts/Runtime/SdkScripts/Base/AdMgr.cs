using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Serialization;

namespace LBT.AdFrame {
	public partial class AdMgr : MonoBehaviour {
		private static AdMgr instance;
		public static AdMgr Instance {
			get {
				if (instance == null) {
					lock (lockObj) {
						instance = FindObjectOfType<AdMgr>();
						if (instance == null) {
							//如果没有找到
							instance = new GameObject("AdMgr").AddComponent<AdMgr>();
						}
						DontDestroyOnLoad(instance);
						if (instance != null) instance.OnInit();
					}
				}
				return instance;
			}
		}
		public static readonly object lockObj = new object();
		public static BaseSdk CurSdk;
		public static AdLimit CurLimit;
		public static PackType CurPackType = PackType.正常包;
		public Platform Platform = Platform.VivoApk;
		private SelectedDatesScriptObject selectedDatesSO;
		public static float LoopNativeTime = 75f;
		public static float LoopBannerTime = 30f;
		public static Action OnLoginSuccess;
		public static Action OnLoginFail;
		public static event Action OnLevelComplete;
		public static event Action OnBannerShow;
		public static event Action OnBannerError;
		public static event Action OnBannerClose;
		public static event Action OnBannerClick;
		public static event Action OnNativeShow;
		public static event Action OnNativeError;
		public static event Action OnNativeClose;
		public static event Action OnNativeClick;
		public static event Action OnRewardShow;
		public static event Action OnRewardError;
		public static event Action OnRewardClose;
		public static event Action OnRewardClick;
		public static event Action OnRewardFinish;

		public static void InvokeOnLevelComplete() => OnLevelComplete?.Invoke();
		public static void InvokeOnBannerShow() => OnBannerShow?.Invoke();
		public static void InvokeOnBannerError() => OnBannerError?.Invoke();
		public static void InvokeOnBannerClose() => OnBannerClose?.Invoke();
		public static void InvokeOnBannerClick() => OnBannerClick?.Invoke();
		public static void InvokeOnNativeShow() => OnNativeShow?.Invoke();
		public static void InvokeOnNativeError() => OnNativeError?.Invoke();
		public static void InvokeOnNativeClose() => OnNativeClose?.Invoke();
		public static void InvokeOnNativeClick() => OnNativeClick?.Invoke();
		public static void InvokeOnRewardShow() => OnRewardShow?.Invoke();
		public static void InvokeOnRewardError() => OnRewardError?.Invoke();
		public static void InvokeOnRewardClose() => OnRewardClose?.Invoke();
		public static void InvokeOnRewardClick() => OnRewardClick?.Invoke();
		public static void InvokeOnRewardFinish() => OnRewardFinish?.Invoke();

		public static bool HasLoopBanner = false;
		public static bool HasLoopNative = false;

		public static AdParamScriptObject s_adParamSO;

		public const string VirbeToggleKey = "VibrateToggleState";
		public static bool VirbeToggleIsOn = true; // 振动开关状态，默认开启

		public static AdParam GetStaticAdParam() {
			if (s_adParamSO == null) {
				s_adParamSO = Resources.Load<AdParamScriptObject>("广告参数SO");
				if (s_adParamSO == null) {
					Debug.LogError("广告参数SO没找到");
					return null;
				}
			}
			return s_adParamSO.GetAdParam();
		}
		void Awake() {
			OnInit();
		}

		private static bool hasInit;

		public virtual void OnInit() {
			if (hasInit) return;
			if (instance != null && instance != this) {
				Destroy(this.gameObject);
				return;
			}
			else {
				instance = this;
				DontDestroyOnLoad(gameObject);
			}

			ParamInit(out bool isParamInit);
			GetStaticAdParam();

			if (selectedDatesSO == null) {
				selectedDatesSO = Resources.Load<SelectedDatesScriptObject>("特殊屏蔽SO");
			}
			GetParamData();
			Platform sdkPlatform = Platform;
#if UNITY_EDITOR && !UNITY_WEBGL
			// 渠道登录实现需要对应的构建目标，桌面预览走现有 EditorSdk。
			sdkPlatform = Platform.Editor;
#endif
			switch (sdkPlatform) {
				case Platform.VivoRpk:
					CurSdk = gameObject.AddComponent<VivoRpkSdk>();
					break;
				case Platform.HwRpk:
					CurSdk = gameObject.AddComponent<HwRpkSdk>();
					break;
				case Platform.OppoRpk:
					CurSdk = gameObject.AddComponent<OppoRpkSdk>();
					break;
				case Platform.Kwai:
					CurSdk = gameObject.AddComponent<KwaiSdk>();
					break;
				case Platform.HonorRpk:
					CurSdk = gameObject.AddComponent<HonorRpkSdk>();
					break;
				case Platform.TT:
					CurSdk = gameObject.AddComponent<TTSdk>();
					break;
				case Platform.XmRpk:
					CurSdk = gameObject.AddComponent<XmRpkSdk>();
					break;
				case Platform.Ohos:
					CurSdk = gameObject.AddComponent<OhosSdk>();
					break;
				case Platform.Wx:
					CurSdk = gameObject.AddComponent<WxSdk>();
					break;
				case Platform.Blibli:
					CurSdk = gameObject.AddComponent<BlibliSdk>();
					break;
				case Platform.Editor:
					CurSdk = gameObject.AddComponent<EditorSdk>();
					break;
				case Platform.HwApk:
					CurSdk = gameObject.AddComponent<HwApkSdk>();
					break;
				case Platform.HonorApk:
					CurSdk = gameObject.AddComponent<HonorApkSdk>();
					break;
				case Platform.XmApk:
					CurSdk = gameObject.AddComponent<XmApkSdk>();
					break;
				case Platform.VivoApk:
				case Platform.OppoApk:
					CurSdk = gameObject.AddComponent<AndroidApkSdk>();
					break;
				default:
					CurSdk = gameObject.AddComponent<EditorSdk>();
					break;
			}
			CurSdk.OnInit(GetStaticAdParam());
			if (CurLimit == null) {
				CurLimit = gameObject.AddComponent<AdLimit>();
			}
			CurLimit.OnInit(GetStaticAdParam(), selectedDatesSO);
			ApplyPlayTimingFromParam(GetStaticAdParam());
			CurPackType = GetStaticAdParam().PackType;
			switch (CurPackType) {
				case PackType.正常包:
					break;
				case PackType.买量包:
					gameObject.AddComponent<GameBehaviorMgr>();
					break;
				default:
					break;
			}
			WebGLPlatformChecker.OnInit();
			hasInit = true;
		}

		public virtual string GetAppName() {
			if (GetStaticAdParam() == null) {
				return "";
			}
			return GetStaticAdParam().projectName;
		}

		void ParamInit(out bool isParamInit) {
			isParamInit = false;
			if (GetStaticAdParam() == null) {
				Debug.LogError("广告参数SO没找到==无法初始化广告参数");
				return;
			}
			isParamInit = true;
		}

		void GetParamData() {
			Platform = GetStaticAdParam().platform;
			Debug.Log("==获取广告参数，当前广告参数==>" +
					GetStaticAdParam().projectName +
					"==当前平台==>" +
					GetStaticAdParam().platform);
		}

		public virtual void LoadData() {
			VirbeToggleIsOn = PlayerPrefs.GetInt(VirbeToggleKey, 1) == 1; // 默认开启振动
		}
		public virtual void Login() {
			// 部分平台需要登录
		}

		// 创建视频广告
		public virtual void CreateVideoAd() {
			// 创建视频广告
		}

		static void ApplyPlayTimingFromParam(AdParam adParam) {
			if (adParam == null) return;
			AdPlayTimingController.Init(adParam.playTiming);
			RefreshLoopTimes();
		}

		static void RefreshLoopTimes() {
			var adParam = GetStaticAdParam();
			if (Instance != null && CurLimit != null) {
				LoopNativeTime = CurLimit.GetLoopInterval(AdSlotType.LoopNative);
				LoopBannerTime = CurLimit.GetLoopInterval(AdSlotType.LoopBanner);
				return;
			}
			LoopNativeTime = GgTierPlayStrategyResolver.ResolveLoopNativeInterval(adParam?.playTiming);
			LoopBannerTime = AdPlayTimingController.LoopBannerInterval;
		}

		public static void RefreshPlayTimingForCurrentGg() {
			ApplyPlayTimingFromParam(GetStaticAdParam());
		}

		public void LoopBanner() {
#if WEB_TT || WEB_WEIXIN // 不支持LOOPBANNER的平台
			return;
#endif
			RefreshLoopTimes();
			if (CurLimit != null && !CurLimit.IsLoopPollEnabled(AdSlotType.LoopBanner)) {
				HasLoopBanner = true;
				Invoke(nameof(LoopBanner), LoopBannerTime);
				return;
			}
			if (CurLimit != null && !TryPassLoopSlotCd(AdSlotType.LoopBanner, LoopBannerTime, nameof(LoopBanner))) {
				return;
			}
			ShowBanner(AdSlotType.LoopBanner);
			if (CurLimit != null) {
				MarkLoopSlotCdShown(AdSlotType.LoopBanner);
			}
			HasLoopBanner = true;
			Invoke(nameof(LoopBanner), LoopBannerTime);
		}

		bool TryPassLoopSlotCd(AdSlotType slot, float retrySeconds, string invokeMethod) {
			var resolved = CurLimit.GetResolvedSlotCd(slot);
			if (resolved.cd.HasCooldown) {
				if (!AdPlayTimingController.CanShowSlotCd(slot, resolved.cd.useSlotCd, resolved.cd.slotCdSeconds, resolved.group)) {
					Debug.Log($"{Const.AdFrameName} {slot} 内置CD({resolved.cd.slotCdSeconds}s)冷却中，跳过展示");
					ScheduleLoopRetry(invokeMethod, retrySeconds);
					return false;
				}
				return true;
			}
			if (slot == AdSlotType.LoopNative && !AdPlayTimingController.CanShowLoopCd()) {
				Debug.Log($"{Const.AdFrameName} LoopNative 全局CD冷却中，跳过展示");
				ScheduleLoopRetry(invokeMethod, retrySeconds);
				return false;
			}
			return true;
		}

		void MarkLoopSlotCdShown(AdSlotType slot) {
			var resolved = CurLimit.GetResolvedSlotCd(slot);
			if (resolved.cd.HasCooldown) {
				AdPlayTimingController.MarkSlotShown(slot, resolved.cd.useSlotCd, resolved.cd.slotCdSeconds, resolved.group);
				return;
			}
			if (slot == AdSlotType.LoopNative) {
				AdPlayTimingController.MarkLoopShown();
			}
		}

		void ScheduleLoopRetry(string invokeMethod, float retrySeconds) {
			if (invokeMethod == nameof(LoopNative)) {
				HasLoopNative = true;
				Invoke(nameof(LoopNative), retrySeconds);
				return;
			}
			HasLoopBanner = true;
			Invoke(nameof(LoopBanner), retrySeconds);
		}

		public void CancelLoopBanner() {
			HasLoopBanner = false;
			CancelInvoke(nameof(LoopBanner));
			Debug.Log("CancelLoopBanner");
		}

		private static bool hasEyeTip = false;
		public void LoopNative() {
#if WEB_WEIXIN // 微信仍不支持 LoopNative；抖音 WEB_TT 已开启
			return;
#endif
			if (!hasEyeTip && Time.time > 3 * 60) {
				hasEyeTip = true;
			}
			var adParam = GetStaticAdParam();
			RefreshLoopTimes();
			bool loopPollEnabled = CurLimit != null
				? CurLimit.IsLoopPollEnabled(AdSlotType.LoopNative)
				: GgTierPlayStrategyResolver.IsLoopAutoPollEnabled(adParam?.playTiming);
			if (!loopPollEnabled) {
				HasLoopNative = true;
				Invoke(nameof(LoopNative), LoopNativeTime);
				return;
			}
			if (CurLimit != null && !CurLimit.CanShowSlot(AdSlotType.LoopNative)) {
				HasLoopNative = true;
				Invoke(nameof(LoopNative), LoopNativeTime);
				return;
			}
			if (CurLimit != null && !TryPassLoopSlotCd(AdSlotType.LoopNative, LoopNativeTime, nameof(LoopNative))) {
				return;
			}
			CurSdk.ShowNativeAd(NativeType.Loop);
			if (CurLimit != null) {
				MarkLoopSlotCdShown(AdSlotType.LoopNative);
			}
			else {
				AdPlayTimingController.MarkLoopShown();
			}
			HasLoopNative = true;
			Invoke(nameof(LoopNative), LoopNativeTime);
		}

		public void CancelLoopNative() {
			HasLoopNative = false;
			CancelInvoke(nameof(LoopNative));
			Debug.Log("CancelLoopNative");
		}

		public void ShowBanner(AdSlotType slot = AdSlotType.Banner) {
			if (CurLimit == null || !CurLimit.CanShowSlot(slot)) {
				return;
			}
			if (!TryPassSlotCd(slot)) {
				return;
			}
			CurSdk.ShowBannerAd();
		}

		#region 其他原生
		public static int OtherNativeShowTimer = 0; //其他原生显示次数
		public void ShowNative(NativeType _nativeType = NativeType.Other) {
			Debug.Log($"{Const.AdFrameName} {_nativeType} Native ");
			var slot = AdSlotTypeUtility.FromNativeType(_nativeType);
			if (CurLimit == null || !CurLimit.CanShowSlot(slot)) {
				return;
			}
			if (slot == AdSlotType.LoopNative) {
				if (CurLimit != null) {
					var loopSlotCd = CurLimit.GetResolvedSlotCd(AdSlotType.LoopNative);
					if (loopSlotCd.cd.HasCooldown) {
						if (!AdPlayTimingController.CanShowSlotCd(
							AdSlotType.LoopNative, loopSlotCd.cd.useSlotCd, loopSlotCd.cd.slotCdSeconds, loopSlotCd.group)) {
							Debug.Log($"{Const.AdFrameName} LoopNative 内置CD({loopSlotCd.cd.slotCdSeconds}s)冷却中，跳过展示");
							return;
						}
						AdPlayTimingController.MarkSlotShown(
							AdSlotType.LoopNative, loopSlotCd.cd.useSlotCd, loopSlotCd.cd.slotCdSeconds, loopSlotCd.group);
					}
					else if (!AdPlayTimingController.CanShowLoopCd()) {
						Debug.Log($"{Const.AdFrameName} LoopNative 全局CD冷却中，跳过展示");
						return;
					}
					else {
						AdPlayTimingController.MarkLoopShown();
					}
				}
				else if (!AdPlayTimingController.CanShowLoopCd()) {
					Debug.Log($"{Const.AdFrameName} LoopNative 全局CD冷却中，跳过展示");
					return;
				}
				else {
					AdPlayTimingController.MarkLoopShown();
				}
				CurSdk.ShowNativeAd(_nativeType);
				return;
			}
			var resolved = CurLimit.GetResolvedSlotCd(slot);
			if (!AdPlayTimingController.CanShowSlotCd(slot, resolved.cd.useSlotCd, resolved.cd.slotCdSeconds, resolved.group)) {
				Debug.Log($"{Const.AdFrameName} {_nativeType} 广告位CD({resolved.cd.slotCdSeconds}s)冷却中，跳过展示");
				return;
			}
			AdPlayTimingController.MarkSlotShown(slot, resolved.cd.useSlotCd, resolved.cd.slotCdSeconds, resolved.group);
			CurSdk.ShowNativeAd(_nativeType);
		}
		#endregion

		public void ShowReward(Action _rewardSuccess = null) {
			if (CurLimit != null && !CurLimit.CanShowSlot(AdSlotType.Reward)) {
				return;
			}
			if (!TryPassSlotCd(AdSlotType.Reward)) {
				return;
			}
			CurSdk.Reward(_rewardSuccess);
		}
		public void ShowInsert() {
			if (CurLimit != null && !CurLimit.CanShowSlot(AdSlotType.Insert)) {
				Debug.Log($"{Const.AdFrameName} ShowInsert 被限制策略拦截，跳过展示");
				return;
			}
			if (CurLimit != null) {
				var resolved = CurLimit.GetResolvedSlotCd(AdSlotType.Insert);
				if (resolved.cd.HasCooldown) {
					if (!AdPlayTimingController.CanShowSlotCd(AdSlotType.Insert, resolved.cd.useSlotCd, resolved.cd.slotCdSeconds, resolved.group)) {
						Debug.Log($"{Const.AdFrameName} 插屏 CD({resolved.cd.slotCdSeconds}s)冷却中，跳过展示");
						return;
					}
					AdPlayTimingController.MarkSlotShown(AdSlotType.Insert, resolved.cd.useSlotCd, resolved.cd.slotCdSeconds, resolved.group);
				}
				else if (!AdPlayTimingController.CanShowInsert()) {
					Debug.Log($"{Const.AdFrameName} 插屏 CD 冷却中，跳过展示");
					return;
				}
				else {
					AdPlayTimingController.MarkInsertShown();
				}
			}
			else if (!AdPlayTimingController.CanShowInsert()) {
				Debug.Log($"{Const.AdFrameName} 插屏 CD 冷却中，跳过展示");
				return;
			}
			else {
				AdPlayTimingController.MarkInsertShown();
			}
			CurSdk.ShowInsertAd();
		}

		public void ShowSplash() {
			if (CurLimit != null && !CurLimit.CanShowSlot(AdSlotType.Splash)) {
				return;
			}
			if (!TryPassSlotCd(AdSlotType.Splash)) {
				return;
			}
			CurSdk.ShowSplashAd();
		}

		bool TryPassSlotCd(AdSlotType slot) {
			if (CurLimit == null) {
				return true;
			}
			var slotCd = CurLimit.GetResolvedSlotCd(slot);
			if (!slotCd.cd.HasCooldown) {
				return true;
			}
			if (!AdPlayTimingController.CanShowSlotCd(
				slot, slotCd.cd.useSlotCd, slotCd.cd.slotCdSeconds, slotCd.group)) {
				Debug.Log($"{Const.AdFrameName} {AdSlotTypeUtility.GetDisplayName(slot)} 内置CD({slotCd.cd.slotCdSeconds}s)冷却中，跳过展示");
				return false;
			}
			AdPlayTimingController.MarkSlotShown(
				slot, slotCd.cd.useSlotCd, slotCd.cd.slotCdSeconds, slotCd.group);
			return true;
		}

		public void Vibrate(long milliseconds = 100) {
			if (VirbeToggleIsOn)
				CurSdk.Vibrate(milliseconds);
		}

		public bool CanShowTreasure(AdSlotType slot = AdSlotType.StartTreasure) {
			if (CurLimit != null) {
				return CurLimit.CanShowSlot(slot);
			}
			return false;
		}

		/// <summary>添加桌面快捷方式。</summary>
		public void AddShortcut() {
			if (CurSdk == null) {
				Debug.LogWarning($"{Const.AdFrameName} AddShortcut: CurSdk 为空");
				return;
			}
			CurSdk.AddShortcut();
		}

		/// <summary>检查是否已添加桌面。</summary>
		public void CheckShortcut(Action<bool> onResult = null) {
			if (CurSdk == null) {
				onResult?.Invoke(false);
				return;
			}
			CurSdk.CheckShortcut(onResult);
		}
	}
}