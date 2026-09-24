using UnityEngine;

public class PreciseLocale
{
	private interface PlatformBridge
	{
		string GetRegion();

		string GetLanguage();

		string GetLanguageID();

		string GetCurrencyCode();

		string GetCurrencySymbol();
	}

	private class EditorBridge : PlatformBridge
	{
		public string GetRegion()
		{
			return "US";
		}

		public string GetLanguage()
		{
			return "en";
		}

		public string GetLanguageID()
		{
			return "en_US";
		}

		public string GetCurrencyCode()
		{
			return "USD";
		}

		public string GetCurrencySymbol()
		{
			return "$";
		}
	}

	private class PreciseLocaleAndroid : PlatformBridge
	{
#if !UNITY_EDITOR && UNITY_ANDROID
		private static AndroidJavaClass _preciseLocale = new AndroidJavaClass("com.kokosoft.preciselocale.PreciseLocale");
#else
		private static AndroidJavaClass _preciseLocale = null;
#endif

		public string GetRegion()
		{
#if UNITY_EDITOR || !UNITY_ANDROID
			return "US";
#else
			return _preciseLocale.CallStatic<string>("getRegion", new object[0]);
#endif
		}

		public string GetLanguage()
		{
#if UNITY_EDITOR || !UNITY_ANDROID
			return "en";
#else
			return _preciseLocale.CallStatic<string>("getLanguage", new object[0]);
#endif
		}

		public string GetLanguageID()
		{
#if UNITY_EDITOR || !UNITY_ANDROID
			return "en_US";
#else
			return _preciseLocale.CallStatic<string>("getLanguageID", new object[0]);
#endif
		}

		public string GetCurrencyCode()
		{
#if UNITY_EDITOR || !UNITY_ANDROID
			return "USD";
#else
			return _preciseLocale.CallStatic<string>("getCurrencyCode", new object[0]);
#endif
		}

		public string GetCurrencySymbol()
		{
#if UNITY_EDITOR || !UNITY_ANDROID
			return "$";
#else
			return _preciseLocale.CallStatic<string>("getCurrencySymbol", new object[0]);
#endif
		}
	}

	private static PlatformBridge _platform;

	private static PlatformBridge platform
	{
		get
		{
			if (_platform == null)
			{
#if UNITY_EDITOR || !UNITY_ANDROID
				_platform = new EditorBridge();
#else
				_platform = new PreciseLocaleAndroid();
#endif
			}
			return _platform;
		}
	}

	public static string GetRegion()
	{
		return platform.GetRegion();
	}

	public static string GetLanguageID()
	{
		return platform.GetLanguageID();
	}

	public static string GetLanguage()
	{
		return platform.GetLanguage();
	}

	public static string GetCurrencyCode()
	{
		return platform.GetCurrencyCode();
	}

	public static string GetCurrencySymbol()
	{
		return platform.GetCurrencySymbol();
	}
}
