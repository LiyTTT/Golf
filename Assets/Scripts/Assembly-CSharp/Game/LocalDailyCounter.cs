using System;
using UnityEngine;

namespace Game
{
	/// <summary>v2 local-calendar counters; old UTC counts are carried once, never replenished on migration.</summary>
	public static class LocalDailyCounter
	{
		public static int Day(DateTime date) => date.Year * 10000 + date.Month * 100 + date.Day;
		public static int Today => Day(DateTime.Now);
		public static int Get(string key)
		{
			return GetAtDay(key, Today);
		}
		internal static int GetAtDay(string key, int today)
		{
			string localDayKey = key + "_LocalDayV2";
			if (!PlayerPrefs.HasKey(localDayKey)) {
				int legacyCount = Math.Max(0, PlayerPrefs.GetInt(key, 0));
				PlayerPrefs.SetInt(key, legacyCount);
				PlayerPrefs.SetInt(localDayKey, today);
				PlayerPrefs.Save();
				return legacyCount;
			}
			if (PlayerPrefs.GetInt(localDayKey) != today) {
				PlayerPrefs.SetInt(key, 0);
				PlayerPrefs.SetInt(localDayKey, today);
				PlayerPrefs.Save();
			}
			return Math.Max(0, PlayerPrefs.GetInt(key, 0));
		}
		public static void Increment(string key)
		{
			PlayerPrefs.SetInt(key, Get(key) + 1);
			PlayerPrefs.Save();
		}
		public static void Set(string key, int count)
		{
			PlayerPrefs.SetInt(key, Math.Max(0, count));
			PlayerPrefs.SetInt(key + "_LocalDayV2", Today);
			PlayerPrefs.Save();
		}
	}
}
