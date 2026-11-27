#if UNITY_IOS || UNITY_WEBGL || UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class MoPubiOS : MoPubBase
{
	public static class PartnerApi
	{
		public static Uri CurrentConsentPrivacyPolicyUrl
		{
			get
			{
				string url = _moPubCurrentConsentPrivacyPolicyUrl(MoPubBase.ConsentLanguageCode);
				return MoPubBase.UrlFromString(url);
			}
		}

		public static Uri CurrentVendorListUrl
		{
			get
			{
				string url = _moPubCurrentConsentVendorListUrl(MoPubBase.ConsentLanguageCode);
				return MoPubBase.UrlFromString(url);
			}
		}

		public static string CurrentConsentIabVendorListFormat
		{
			get
			{
				return _moPubCurrentConsentIabVendorListFormat();
			}
		}

		public static string CurrentConsentPrivacyPolicyVersion
		{
			get
			{
				return _moPubCurrentConsentPrivacyPolicyVersion();
			}
		}

		public static string CurrentConsentVendorListVersion
		{
			get
			{
				return _moPubCurrentConsentVendorListVersion();
			}
		}

		public static string PreviouslyConsentedIabVendorListFormat
		{
			get
			{
				return _moPubPreviouslyConsentedIabVendorListFormat();
			}
		}

		public static string PreviouslyConsentedPrivacyPolicyVersion
		{
			get
			{
				return _moPubPreviouslyConsentedPrivacyPolicyVersion();
			}
		}

		public static string PreviouslyConsentedVendorListVersion
		{
			get
			{
				return _moPubPreviouslyConsentedVendorListVersion();
			}
		}

		public static void GrantConsent()
		{
			_moPubGrantConsent();
		}

		public static void RevokeConsent()
		{
			_moPubRevokeConsent();
		}
	}

	private static readonly Dictionary<string, MoPubBinding> PluginsDict;

	public static bool IsSdkInitialized
	{
		get
		{
			return _moPubIsSdkInitialized();
		}
	}

	public static bool AdvancedBiddingEnabled
	{
		get
		{
			return _moPubIsAdvancedBiddingEnabled();
		}
		set
		{
			_moPubSetAdvancedBiddingEnabled(value);
		}
	}

	public static LogLevel SdkLogLevel
	{
		get
		{
			return (LogLevel)_moPubGetLogLevel();
		}
		set
		{
			_moPubSetLogLevel((int)value);
		}
	}

	public static bool CanCollectPersonalInfo
	{
		get
		{
			return _moPubCanCollectPersonalInfo();
		}
	}

	public static Consent.Status CurrentConsentStatus
	{
		get
		{
			return (Consent.Status)_moPubCurrentConsentStatus();
		}
	}

	public static bool ShouldShowConsentDialog
	{
		get
		{
			return _moPubShouldShowConsentDialog();
		}
	}

	public static bool IsConsentDialogLoaded
	{
		get
		{
			return _moPubIsConsentDialogLoaded();
		}
	}

	public static bool? IsGdprApplicable
	{
		get
		{
			int num = _moPubIsGDPRApplicable();
			return (num == 0) ? ((bool?)null) : ((num <= 0) ? new bool?(false) : new bool?(true));
		}
	}

	static MoPubiOS()
	{
		PluginsDict = new Dictionary<string, MoPubBinding>();
		MoPubBase.InitManager();
	}

	public static void InitializeSdk(string anyAdUnitId)
	{
		MoPubBase.ValidateAdUnitForSdkInit(anyAdUnitId);
		InitializeSdk(new SdkConfiguration
		{
			AdUnitId = anyAdUnitId
		});
	}

	public static void InitializeSdk(SdkConfiguration sdkConfiguration)
	{
		MoPubBase.ValidateAdUnitForSdkInit(sdkConfiguration.AdUnitId);
		_moPubInitializeSdk(sdkConfiguration.AdUnitId, sdkConfiguration.AdvancedBiddersString, sdkConfiguration.MediationSettingsJson, sdkConfiguration.NetworksToInitString);
	}

	public static void LoadBannerPluginsForAdUnits(string[] adUnitIds)
	{
		LoadPluginsForAdUnits(adUnitIds);
	}

	public static void LoadInterstitialPluginsForAdUnits(string[] adUnitIds)
	{
		LoadPluginsForAdUnits(adUnitIds);
	}

	public static void LoadRewardedVideoPluginsForAdUnits(string[] adUnitIds)
	{
		LoadPluginsForAdUnits(adUnitIds);
	}

	public static void EnableLocationSupport(bool shouldUseLocation)
	{
		_moPubEnableLocationSupport(true);
	}

	public static void ReportApplicationOpen(string iTunesAppId = null)
	{
		_moPubReportApplicationOpen(iTunesAppId);
	}

	protected static string GetSdkName()
	{
		return "iOS SDK v" + _moPubGetSDKVersion();
	}

	private static void LoadPluginsForAdUnits(string[] adUnitIds)
	{
		foreach (string text in adUnitIds)
		{
			if (!PluginsDict.ContainsKey(text))
			{
				PluginsDict.Add(text, new MoPubBinding(text));
			}
		}
		Debug.Log(adUnitIds.Length + " AdUnits loaded for plugins:\n" + string.Join(", ", adUnitIds));
	}

	public static void ForceWKWebView(bool shouldForce)
	{
		_moPubForceWKWebView(shouldForce);
	}

	public static void CreateBanner(string adUnitId, AdPosition position, BannerType bannerType = BannerType.Size320x50)
	{
		MoPubBinding value;
		if (PluginsDict.TryGetValue(adUnitId, out value))
		{
			value.CreateBanner(bannerType, position);
		}
		else
		{
			MoPubBase.ReportAdUnitNotFound(adUnitId);
		}
	}

	public static void ShowBanner(string adUnitId, bool shouldShow)
	{
		MoPubBinding value;
		if (PluginsDict.TryGetValue(adUnitId, out value))
		{
			value.ShowBanner(shouldShow);
		}
		else
		{
			MoPubBase.ReportAdUnitNotFound(adUnitId);
		}
	}

	public static void RefreshBanner(string adUnitId, string keywords, string userDataKeywords = "")
	{
		MoPubBinding value;
		if (PluginsDict.TryGetValue(adUnitId, out value))
		{
			value.RefreshBanner(keywords, userDataKeywords);
		}
		else
		{
			MoPubBase.ReportAdUnitNotFound(adUnitId);
		}
	}

	public void SetAutorefresh(string adUnitId, bool enabled)
	{
		MoPubBinding value;
		if (PluginsDict.TryGetValue(adUnitId, out value))
		{
			value.SetAutorefresh(enabled);
		}
		else
		{
			MoPubBase.ReportAdUnitNotFound(adUnitId);
		}
	}

	public void ForceRefresh(string adUnitId)
	{
		MoPubBinding value;
		if (PluginsDict.TryGetValue(adUnitId, out value))
		{
			value.ForceRefresh();
		}
		else
		{
			MoPubBase.ReportAdUnitNotFound(adUnitId);
		}
	}

	public static void DestroyBanner(string adUnitId)
	{
		MoPubBinding value;
		if (PluginsDict.TryGetValue(adUnitId, out value))
		{
			value.DestroyBanner();
		}
		else
		{
			MoPubBase.ReportAdUnitNotFound(adUnitId);
		}
	}

	public static void RequestInterstitialAd(string adUnitId, string keywords = "", string userDataKeywords = "")
	{
		MoPubBinding value;
		if (PluginsDict.TryGetValue(adUnitId, out value))
		{
			value.RequestInterstitialAd(keywords, userDataKeywords);
		}
		else
		{
			MoPubBase.ReportAdUnitNotFound(adUnitId);
		}
	}

	public static void ShowInterstitialAd(string adUnitId)
	{
		MoPubBinding value;
		if (PluginsDict.TryGetValue(adUnitId, out value))
		{
			value.ShowInterstitialAd();
		}
		else
		{
			MoPubBase.ReportAdUnitNotFound(adUnitId);
		}
	}

	public bool IsInterstialReady(string adUnitId)
	{
		MoPubBinding value;
		if (PluginsDict.TryGetValue(adUnitId, out value))
		{
			return value.IsInterstitialReady;
		}
		MoPubBase.ReportAdUnitNotFound(adUnitId);
		return false;
	}

	public void DestroyInterstitialAd(string adUnitId)
	{
		MoPubBinding value;
		if (PluginsDict.TryGetValue(adUnitId, out value))
		{
			value.DestroyInterstitialAd();
		}
		else
		{
			MoPubBase.ReportAdUnitNotFound(adUnitId);
		}
	}

	public static void RequestRewardedVideo(string adUnitId, List<MediationSetting> mediationSettings = null, string keywords = null, string userDataKeywords = null, double latitude = 99999.0, double longitude = 99999.0, string customerId = null)
	{
		MoPubBinding value;
		if (PluginsDict.TryGetValue(adUnitId, out value))
		{
			value.RequestRewardedVideo(mediationSettings, keywords, userDataKeywords, latitude, longitude, customerId);
		}
		else
		{
			MoPubBase.ReportAdUnitNotFound(adUnitId);
		}
	}

	public static void ShowRewardedVideo(string adUnitId, string customData = null)
	{
		MoPubBinding value;
		if (PluginsDict.TryGetValue(adUnitId, out value))
		{
			value.ShowRewardedVideo(customData);
		}
		else
		{
			MoPubBase.ReportAdUnitNotFound(adUnitId);
		}
	}

	public static bool HasRewardedVideo(string adUnitId)
	{
		MoPubBinding value;
		if (PluginsDict.TryGetValue(adUnitId, out value))
		{
			return value.HasRewardedVideo();
		}
		MoPubBase.ReportAdUnitNotFound(adUnitId);
		return false;
	}

	public static List<Reward> GetAvailableRewards(string adUnitId)
	{
		MoPubBinding value;
		if (!PluginsDict.TryGetValue(adUnitId, out value))
		{
			MoPubBase.ReportAdUnitNotFound(adUnitId);
			return null;
		}
		List<Reward> availableRewards = value.GetAvailableRewards();
		Debug.Log(string.Format("GetAvailableRewards found {0} rewards for ad unit {1}", availableRewards.Count, adUnitId));
		return availableRewards;
	}

	public static void SelectReward(string adUnitId, Reward selectedReward)
	{
		MoPubBinding value;
		if (PluginsDict.TryGetValue(adUnitId, out value))
		{
			value.SelectedReward = selectedReward;
		}
		else
		{
			MoPubBase.ReportAdUnitNotFound(adUnitId);
		}
	}

	public static void LoadConsentDialog()
	{
		_moPubLoadConsentDialog();
	}

	public static void ShowConsentDialog()
	{
		_moPubShowConsentDialog();
	}

	public static void ForceGdprApplicable()
	{
		_moPubForceGDPRApplicable();
	}

	[DllImport("__Internal")]
	private static extern void _moPubInitializeSdk(string adUnitId, string advancedBiddersString, string mediationSettingsJson, string networksToInitString);

	[DllImport("__Internal")]
	private static extern bool _moPubIsSdkInitialized();

	[DllImport("__Internal")]
	private static extern void _moPubSetAdvancedBiddingEnabled(bool advancedBiddingEnabled);

	[DllImport("__Internal")]
	private static extern bool _moPubIsAdvancedBiddingEnabled();

	[DllImport("__Internal")]
	private static extern string _moPubGetSDKVersion();

	[DllImport("__Internal")]
	private static extern void _moPubEnableLocationSupport(bool shouldUseLocation);

	[DllImport("__Internal")]
	private static extern int _moPubGetLogLevel();

	[DllImport("__Internal")]
	private static extern void _moPubSetLogLevel(int logLevel);

	[DllImport("__Internal")]
	private static extern void _moPubForceWKWebView(bool shouldForce);

	[DllImport("__Internal")]
	private static extern void _moPubReportApplicationOpen(string iTunesAppId);

	[DllImport("__Internal")]
	private static extern bool _moPubCanCollectPersonalInfo();

	[DllImport("__Internal")]
	private static extern int _moPubCurrentConsentStatus();

	[DllImport("__Internal")]
	private static extern int _moPubIsGDPRApplicable();

	[DllImport("__Internal")]
	private static extern int _moPubForceGDPRApplicable();

	[DllImport("__Internal")]
	private static extern bool _moPubShouldShowConsentDialog();

	[DllImport("__Internal")]
	private static extern bool _moPubIsConsentDialogLoaded();

	[DllImport("__Internal")]
	private static extern void _moPubLoadConsentDialog();

	[DllImport("__Internal")]
	private static extern void _moPubShowConsentDialog();

	[DllImport("__Internal")]
	private static extern string _moPubCurrentConsentPrivacyPolicyUrl(string isoLanguageCode = null);

	[DllImport("__Internal")]
	private static extern string _moPubCurrentConsentVendorListUrl(string isoLanguageCode = null);

	[DllImport("__Internal")]
	private static extern void _moPubGrantConsent();

	[DllImport("__Internal")]
	private static extern void _moPubRevokeConsent();

	[DllImport("__Internal")]
	private static extern string _moPubCurrentConsentIabVendorListFormat();

	[DllImport("__Internal")]
	private static extern string _moPubCurrentConsentPrivacyPolicyVersion();

	[DllImport("__Internal")]
	private static extern string _moPubCurrentConsentVendorListVersion();

	[DllImport("__Internal")]
	private static extern string _moPubPreviouslyConsentedIabVendorListFormat();

	[DllImport("__Internal")]
	private static extern string _moPubPreviouslyConsentedPrivacyPolicyVersion();

	[DllImport("__Internal")]
	private static extern string _moPubPreviouslyConsentedVendorListVersion();
}
#endif
