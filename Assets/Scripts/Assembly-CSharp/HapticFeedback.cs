using UnityEngine;

public class HapticFeedback : MonoBehaviour
{
	public enum HapticForce
	{
		Light = 0,
		Medium = 1,
		Heavy = 2
	}

	public enum NotificationType
	{
		Error = 0,
		Success = 1,
		Warning = 2
	}

	public void DoNotificationHapticError()
	{
		Debug.Log("HapticFeedback is not support on this platform");
	}

	public void DoNotificationHapticSuccess()
	{
		Debug.Log("HapticFeedback is not support on this platform");
	}

	public void DoNotificationHapticWarning()
	{
		Debug.Log("HapticFeedback is not support on this platform");
	}

	public void DoSelectionHaptic()
	{
		Debug.Log("HapticFeedback is not support on this platform");
	}

	public void DoLightImapactHaptic()
	{
		Debug.Log("HapticFeedback is not support on this platform");
	}

	public void DoMediumImapactHaptic()
	{
		Debug.Log("HapticFeedback is not support on this platform");
	}

	public void DoHeavyImapactHaptic()
	{
		Debug.Log("HapticFeedback is not support on this platform");
	}

	public static void DoHaptic()
	{
		Debug.Log("HapticFeedback is not support on this platform");
	}

	public static void DoHaptic(HapticForce type)
	{
		Debug.Log("HapticFeedback is not support on this platform");
	}

	public static void DoHaptic(NotificationType type)
	{
		Debug.Log("HapticFeedback is not support on this platform");
	}

	public static void DoFallbackHapticNope()
	{
		Debug.Log("HapticFeedback is not support on this platform");
	}
}
