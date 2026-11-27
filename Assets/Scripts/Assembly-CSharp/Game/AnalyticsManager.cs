using System.Collections.Generic;
using UnityEngine.Analytics;

namespace Game
{
	public static class AnalyticsManager
	{
		public enum ResourceEventType
		{
			Undefined = 0,
			Source = 1,
			Sink = 2
		}

		public enum ProgressionStatus
		{
			Undefined = 0,
			Start = 1,
			Complete = 2,
			Fail = 3
		}

		public static bool useGameAnalytics
		{
			get
			{
				return false;
			}
		}

		public static void NewDesignEvent(string eventName, bool useUnityAnalytics = true, bool useFacebookAnalytics = false, bool useAmplitudeAnalytics = false, bool useTenjinAnalytics = false)
		{
			if (useUnityAnalytics)
			{
				Analytics.CustomEvent(eventName);
			}
			// Facebook SDK removed from project; useFacebookAnalytics is ignored.
			if (useAmplitudeAnalytics && ApplicationManager.config.application.enableAmplitude)
			{
				Amplitude.Instance.logEvent(eventName);
			}
			if (useTenjinAnalytics && ApplicationManager.isAnalyticsEnabled)
			{
				BaseTenjin instance = Tenjin.getInstance("Q2VWXVRY1DWGVPZGTJENMPVHXEJAFQRX");
				instance.SendEvent(eventName);
			}
		}

		public static void NewDesignEvent(string eventName, float value)
		{
			NewDesignEvent(eventName, "value", value);
		}

		public static void NewDesignEvent(string eventName, string valueName, object value)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add(valueName, value);
			Dictionary<string, object> dictionary2 = dictionary;
			Analytics.CustomEvent(eventName, dictionary2);
			if (ApplicationManager.config.application.enableAmplitude)
			{
				Amplitude.Instance.logEvent(eventName, dictionary2);
			}
		}

		public static void NewBusinessEventGooglePlay(string currency, int amount, string itemType, string itemId, string cartType, string receipt, string signature)
		{
		}

		public static void NewBusinessEventIOS(string currency, int amount, string itemType, string itemId, string cartType, string receipt)
		{
		}

		public static void NewResourceEvent(ResourceEventType type, string currency, float amount, string itemType, string itemId)
		{
		}

		public static void NewProgressionEvent(ProgressionStatus status, string name, int score = 0)
		{
		}
	}
}
