mergeInto(LibraryManager.library, {
  // MoPub iOS/Binding stubs for WebGL — satisfy IL2CPP DllImport("__Internal") links.
  // Game ads already go through LBT AdMgr; MoPub is unused on WebGL.

  _moPubInitializeSdk: function (adUnitId, advancedBiddersString, mediationSettingsJson, networksToInitString) {},
  _moPubIsSdkInitialized: function () { return 0; },
  _moPubSetAdvancedBiddingEnabled: function (advancedBiddingEnabled) {},
  _moPubIsAdvancedBiddingEnabled: function () { return 0; },
  _moPubGetSDKVersion: function () {
    return allocate(intArrayFromString("WebGL-stub"), "i8", ALLOC_NORMAL);
  },
  _moPubEnableLocationSupport: function (shouldUseLocation) {},
  _moPubGetLogLevel: function () { return 0; },
  _moPubSetLogLevel: function (logLevel) {},
  _moPubForceWKWebView: function (shouldForce) {},
  _moPubReportApplicationOpen: function (iTunesAppId) {},
  _moPubCanCollectPersonalInfo: function () { return 0; },
  _moPubCurrentConsentStatus: function () { return 0; },
  _moPubIsGDPRApplicable: function () { return 0; },
  _moPubForceGDPRApplicable: function () { return 0; },
  _moPubShouldShowConsentDialog: function () { return 0; },
  _moPubIsConsentDialogLoaded: function () { return 0; },
  _moPubLoadConsentDialog: function () {},
  _moPubShowConsentDialog: function () {},
  _moPubCurrentConsentPrivacyPolicyUrl: function (isoLanguageCode) {
    return allocate(intArrayFromString(""), "i8", ALLOC_NORMAL);
  },
  _moPubCurrentConsentVendorListUrl: function (isoLanguageCode) {
    return allocate(intArrayFromString(""), "i8", ALLOC_NORMAL);
  },
  _moPubGrantConsent: function () {},
  _moPubRevokeConsent: function () {},
  _moPubCurrentConsentIabVendorListFormat: function () {
    return allocate(intArrayFromString(""), "i8", ALLOC_NORMAL);
  },
  _moPubCurrentConsentPrivacyPolicyVersion: function () {
    return allocate(intArrayFromString(""), "i8", ALLOC_NORMAL);
  },
  _moPubCurrentConsentVendorListVersion: function () {
    return allocate(intArrayFromString(""), "i8", ALLOC_NORMAL);
  },
  _moPubPreviouslyConsentedIabVendorListFormat: function () {
    return allocate(intArrayFromString(""), "i8", ALLOC_NORMAL);
  },
  _moPubPreviouslyConsentedPrivacyPolicyVersion: function () {
    return allocate(intArrayFromString(""), "i8", ALLOC_NORMAL);
  },
  _moPubPreviouslyConsentedVendorListVersion: function () {
    return allocate(intArrayFromString(""), "i8", ALLOC_NORMAL);
  },

  _moPubCreateBanner: function (bannerType, position, adUnitId) {},
  _moPubDestroyBanner: function (adUnitId) {},
  _moPubShowBanner: function (adUnitId, shouldShow) {},
  _moPubRefreshBanner: function (adUnitId, keywords, userDataKeywords) {},
  _moPubSetAutorefreshEnabled: function (adUnitId, enabled) {},
  _moPubForceRefresh: function (adUnitId) {},
  _moPubRequestInterstitialAd: function (adUnitId, keywords, userDataKeywords) {},
  _moPubIsInterstitialReady: function (adUnitId) { return 0; },
  _moPubShowInterstitialAd: function (adUnitId) {},
  _moPubDestroyInterstitialAd: function (adUnitId) {},
  _moPubRequestRewardedVideo: function (adUnitId, json, keywords, userDataKeywords, latitude, longitude, customerId) {},
  _mopubHasRewardedVideo: function (adUnitId) { return 0; },
  _mopubGetAvailableRewards: function (adUnitId) {
    return allocate(intArrayFromString(""), "i8", ALLOC_NORMAL);
  },
  _moPubShowRewardedVideo: function (adUnitId, currencyName, currencyAmount, customData) {}
});
