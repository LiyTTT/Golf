using UnityEngine;

public class GPCLogs
{
	public enum LogLevel
	{
		NONE = 0,
		ALL_EVENTS = 1,
		SOME_EVENTS = 2,
		FEW_EVENTS = 3
	}

	private static LogLevel levelToDisplay = LogLevel.SOME_EVENTS;

	public static void SetLevel(LogLevel newLevel)
	{
		levelToDisplay = newLevel;
	}

	internal static void Log(string log, LogLevel eventLevel)
	{
		if (levelToDisplay != LogLevel.NONE && eventLevel >= levelToDisplay)
		{
			Debug.Log(log);
		}
	}

	internal static void LogWarning(string log)
	{
		if (levelToDisplay >= LogLevel.SOME_EVENTS)
		{
			Debug.LogWarning(log);
		}
	}

	internal static void LogError(string log)
	{
		if (levelToDisplay != LogLevel.NONE)
		{
			Debug.LogError(log);
		}
	}
}
