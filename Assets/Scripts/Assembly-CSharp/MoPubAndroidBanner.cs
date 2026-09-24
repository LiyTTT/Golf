using UnityEngine;

public class MoPubAndroidBanner
{
	private readonly AndroidJavaObject _bannerPlugin;

	public MoPubAndroidBanner(string adUnitId)
	{
#if UNITY_EDITOR || !UNITY_ANDROID
		_bannerPlugin = null;
#else
		_bannerPlugin = new AndroidJavaObject("com.mopub.unity.MoPubBannerUnityPlugin", adUnitId);
#endif
	}

	public void CreateBanner(MoPubBase.AdPosition position)
	{
#if !UNITY_EDITOR && UNITY_ANDROID
		if (_bannerPlugin != null)
		{
			_bannerPlugin.Call("createBanner", (int)position);
		}
#endif
	}

	public void ShowBanner(bool shouldShow)
	{
#if !UNITY_EDITOR && UNITY_ANDROID
		if (_bannerPlugin != null)
		{
			_bannerPlugin.Call("hideBanner", !shouldShow);
		}
#endif
	}

	public void RefreshBanner(string keywords, string userDataKeywords = "")
	{
#if !UNITY_EDITOR && UNITY_ANDROID
		if (_bannerPlugin != null)
		{
			_bannerPlugin.Call("refreshBanner", keywords, userDataKeywords);
		}
#endif
	}

	public void DestroyBanner()
	{
#if !UNITY_EDITOR && UNITY_ANDROID
		if (_bannerPlugin != null)
		{
			_bannerPlugin.Call("destroyBanner");
		}
#endif
	}

	public void SetAutorefresh(bool enabled)
	{
#if !UNITY_EDITOR && UNITY_ANDROID
		if (_bannerPlugin != null)
		{
			_bannerPlugin.Call("setAutorefreshEnabled", enabled);
		}
#endif
	}

	public void ForceRefresh()
	{
#if !UNITY_EDITOR && UNITY_ANDROID
		if (_bannerPlugin != null)
		{
			_bannerPlugin.Call("forceRefresh");
		}
#endif
	}
}
