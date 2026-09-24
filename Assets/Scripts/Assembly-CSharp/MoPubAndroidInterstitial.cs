using UnityEngine;

public class MoPubAndroidInterstitial
{
	private readonly AndroidJavaObject _interstitialPlugin;

	public bool IsInterstitialReady
	{
		get
		{
#if UNITY_EDITOR || !UNITY_ANDROID
			return false;
#else
			return _interstitialPlugin != null && _interstitialPlugin.Call<bool>("isReady", new object[0]);
#endif
		}
	}

	public MoPubAndroidInterstitial(string adUnitId)
	{
#if UNITY_EDITOR || !UNITY_ANDROID
		_interstitialPlugin = null;
#else
		_interstitialPlugin = new AndroidJavaObject("com.mopub.unity.MoPubInterstitialUnityPlugin", adUnitId);
#endif
	}

	public void RequestInterstitialAd(string keywords = "", string userDataKeywords = "")
	{
#if !UNITY_EDITOR && UNITY_ANDROID
		if (_interstitialPlugin != null)
		{
			_interstitialPlugin.Call("request", keywords, userDataKeywords);
		}
#endif
	}

	public void ShowInterstitialAd()
	{
#if !UNITY_EDITOR && UNITY_ANDROID
		if (_interstitialPlugin != null)
		{
			_interstitialPlugin.Call("show");
		}
#endif
	}

	public void DestroyInterstitialAd()
	{
#if !UNITY_EDITOR && UNITY_ANDROID
		if (_interstitialPlugin != null)
		{
			_interstitialPlugin.Call("destroy");
		}
#endif
	}
}
