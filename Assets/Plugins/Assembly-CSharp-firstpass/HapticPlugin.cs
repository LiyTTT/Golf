using UnityEngine;

public class HapticPlugin
{
	public enum Type
	{
		None = 0,
		NotificationError = 1,
		NotificationSuccess = 2,
		NotificationWarning = 3,
		Selection = 4,
		ImpactLight = 5,
		ImpactMedium = 6,
		ImpactHeavy = 7
	}

	public static bool IsHapticAvailable()
	{
		return true;
	}

	public static void Prepare()
	{
	}

	public static void Play(Type type)
	{
		if (PlayerPrefs.HasKey("Settings.Haptics") && PlayerPrefs.GetInt("Settings.Haptics") != 1)
		{
		}
	}
}
