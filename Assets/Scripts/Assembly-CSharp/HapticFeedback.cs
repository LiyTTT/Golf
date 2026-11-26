using LBT.AdFrame;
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

	public static bool IsSupported
	{
		get
		{
#if UNITY_EDITOR
			return true;
#elif UNITY_WEBGL && WEB_WEIXIN
			return AdMgr.CurSdk is WxSdk;
#elif UNITY_WEBGL && WEB_TT
			return AdMgr.CurSdk is TTSdk;
#elif UNITY_ANDROID
			return AdMgr.CurSdk is AndroidApkSdk;
#else
			return false;
#endif
		}
	}

	public void DoNotificationHapticError()
	{
		DoHaptic(NotificationType.Error);
	}

	public void DoNotificationHapticSuccess()
	{
		DoHaptic(NotificationType.Success);
	}

	public void DoNotificationHapticWarning()
	{
		DoHaptic(NotificationType.Warning);
	}

	public void DoSelectionHaptic()
	{
		DoHaptic(HapticForce.Light);
	}

	public void DoLightImapactHaptic()
	{
		DoHaptic(HapticForce.Light);
	}

	public void DoMediumImapactHaptic()
	{
		DoHaptic(HapticForce.Medium);
	}

	public void DoHeavyImapactHaptic()
	{
		DoHaptic(HapticForce.Heavy);
	}

	public static void DoHaptic()
	{
		DoHaptic(HapticForce.Medium);
	}

	public static void DoHaptic(HapticForce type)
	{
		if (!AdMgr.VirbeToggleIsOn || !IsSupported)
		{
			return;
		}

		long milliseconds = 50;
		switch (type)
		{
			case HapticForce.Light:
				milliseconds = 30;
				break;
			case HapticForce.Heavy:
				milliseconds = 75;
				break;
		}
#if UNITY_EDITOR
		Debug.Log($"[HapticFeedback] Editor preview: {milliseconds} ms");
#else
		AdMgr.Instance.Vibrate(milliseconds);
#endif
	}

	public static void DoHaptic(NotificationType type)
	{
		DoHaptic(type == NotificationType.Error ? HapticForce.Heavy : HapticForce.Medium);
	}

	public static void DoFallbackHapticNope()
	{
		DoHaptic();
	}
}
