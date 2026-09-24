using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using MoPubInternal.ThirdParty.MiniJSON;
using UnityEngine;

public class MoPubManager : MonoBehaviour
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<string> OnSdkInitalizedEvent__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<string, float> OnAdLoadedEvent__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<string, string> OnAdFailedEvent__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<string> OnAdClickedEvent__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<string> OnAdExpandedEvent__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<string> OnAdCollapsedEvent__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<string> OnInterstitialLoadedEvent__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<string, string> OnInterstitialFailedEvent__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<string> OnInterstitialDismissedEvent__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<string> OnInterstitialExpiredEvent__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<string> OnInterstitialShownEvent__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<string> OnInterstitialClickedEvent__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<string> OnRewardedVideoLoadedEvent__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<string, string> OnRewardedVideoFailedEvent__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<string> OnRewardedVideoExpiredEvent__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<string> OnRewardedVideoShownEvent__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<string> OnRewardedVideoClickedEvent__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<string, string> OnRewardedVideoFailedToPlayEvent__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<string, string, float> OnRewardedVideoReceivedRewardEvent__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<string> OnRewardedVideoClosedEvent__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<string> OnRewardedVideoLeavingApplicationEvent__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<MoPubBase.Consent.Status, MoPubBase.Consent.Status, bool> OnConsentStatusChangedEvent__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action OnConsentDialogLoadedEvent__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<string> OnConsentDialogFailedEvent__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action OnConsentDialogShownEvent__BackingField;

	public static MoPubManager Instance { get; private set; }

	public static event Action<string> OnSdkInitalizedEvent
	{
		add
		{
			Action<string> action = OnSdkInitalizedEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnSdkInitalizedEvent__BackingField, (Action<string>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<string> action = OnSdkInitalizedEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnSdkInitalizedEvent__BackingField, (Action<string>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<string, float> OnAdLoadedEvent
	{
		add
		{
			Action<string, float> action = OnAdLoadedEvent__BackingField;
			Action<string, float> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnAdLoadedEvent__BackingField, (Action<string, float>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<string, float> action = OnAdLoadedEvent__BackingField;
			Action<string, float> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnAdLoadedEvent__BackingField, (Action<string, float>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<string, string> OnAdFailedEvent
	{
		add
		{
			Action<string, string> action = OnAdFailedEvent__BackingField;
			Action<string, string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnAdFailedEvent__BackingField, (Action<string, string>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<string, string> action = OnAdFailedEvent__BackingField;
			Action<string, string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnAdFailedEvent__BackingField, (Action<string, string>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<string> OnAdClickedEvent
	{
		add
		{
			Action<string> action = OnAdClickedEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnAdClickedEvent__BackingField, (Action<string>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<string> action = OnAdClickedEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnAdClickedEvent__BackingField, (Action<string>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<string> OnAdExpandedEvent
	{
		add
		{
			Action<string> action = OnAdExpandedEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnAdExpandedEvent__BackingField, (Action<string>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<string> action = OnAdExpandedEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnAdExpandedEvent__BackingField, (Action<string>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<string> OnAdCollapsedEvent
	{
		add
		{
			Action<string> action = OnAdCollapsedEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnAdCollapsedEvent__BackingField, (Action<string>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<string> action = OnAdCollapsedEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnAdCollapsedEvent__BackingField, (Action<string>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<string> OnInterstitialLoadedEvent
	{
		add
		{
			Action<string> action = OnInterstitialLoadedEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInterstitialLoadedEvent__BackingField, (Action<string>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<string> action = OnInterstitialLoadedEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInterstitialLoadedEvent__BackingField, (Action<string>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<string, string> OnInterstitialFailedEvent
	{
		add
		{
			Action<string, string> action = OnInterstitialFailedEvent__BackingField;
			Action<string, string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInterstitialFailedEvent__BackingField, (Action<string, string>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<string, string> action = OnInterstitialFailedEvent__BackingField;
			Action<string, string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInterstitialFailedEvent__BackingField, (Action<string, string>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<string> OnInterstitialDismissedEvent
	{
		add
		{
			Action<string> action = OnInterstitialDismissedEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInterstitialDismissedEvent__BackingField, (Action<string>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<string> action = OnInterstitialDismissedEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInterstitialDismissedEvent__BackingField, (Action<string>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<string> OnInterstitialExpiredEvent
	{
		add
		{
			Action<string> action = OnInterstitialExpiredEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInterstitialExpiredEvent__BackingField, (Action<string>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<string> action = OnInterstitialExpiredEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInterstitialExpiredEvent__BackingField, (Action<string>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<string> OnInterstitialShownEvent
	{
		add
		{
			Action<string> action = OnInterstitialShownEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInterstitialShownEvent__BackingField, (Action<string>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<string> action = OnInterstitialShownEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInterstitialShownEvent__BackingField, (Action<string>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<string> OnInterstitialClickedEvent
	{
		add
		{
			Action<string> action = OnInterstitialClickedEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInterstitialClickedEvent__BackingField, (Action<string>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<string> action = OnInterstitialClickedEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInterstitialClickedEvent__BackingField, (Action<string>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<string> OnRewardedVideoLoadedEvent
	{
		add
		{
			Action<string> action = OnRewardedVideoLoadedEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnRewardedVideoLoadedEvent__BackingField, (Action<string>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<string> action = OnRewardedVideoLoadedEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnRewardedVideoLoadedEvent__BackingField, (Action<string>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<string, string> OnRewardedVideoFailedEvent
	{
		add
		{
			Action<string, string> action = OnRewardedVideoFailedEvent__BackingField;
			Action<string, string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnRewardedVideoFailedEvent__BackingField, (Action<string, string>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<string, string> action = OnRewardedVideoFailedEvent__BackingField;
			Action<string, string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnRewardedVideoFailedEvent__BackingField, (Action<string, string>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<string> OnRewardedVideoExpiredEvent
	{
		add
		{
			Action<string> action = OnRewardedVideoExpiredEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnRewardedVideoExpiredEvent__BackingField, (Action<string>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<string> action = OnRewardedVideoExpiredEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnRewardedVideoExpiredEvent__BackingField, (Action<string>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<string> OnRewardedVideoShownEvent
	{
		add
		{
			Action<string> action = OnRewardedVideoShownEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnRewardedVideoShownEvent__BackingField, (Action<string>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<string> action = OnRewardedVideoShownEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnRewardedVideoShownEvent__BackingField, (Action<string>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<string> OnRewardedVideoClickedEvent
	{
		add
		{
			Action<string> action = OnRewardedVideoClickedEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnRewardedVideoClickedEvent__BackingField, (Action<string>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<string> action = OnRewardedVideoClickedEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnRewardedVideoClickedEvent__BackingField, (Action<string>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<string, string> OnRewardedVideoFailedToPlayEvent
	{
		add
		{
			Action<string, string> action = OnRewardedVideoFailedToPlayEvent__BackingField;
			Action<string, string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnRewardedVideoFailedToPlayEvent__BackingField, (Action<string, string>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<string, string> action = OnRewardedVideoFailedToPlayEvent__BackingField;
			Action<string, string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnRewardedVideoFailedToPlayEvent__BackingField, (Action<string, string>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<string, string, float> OnRewardedVideoReceivedRewardEvent
	{
		add
		{
			Action<string, string, float> action = OnRewardedVideoReceivedRewardEvent__BackingField;
			Action<string, string, float> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnRewardedVideoReceivedRewardEvent__BackingField, (Action<string, string, float>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<string, string, float> action = OnRewardedVideoReceivedRewardEvent__BackingField;
			Action<string, string, float> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnRewardedVideoReceivedRewardEvent__BackingField, (Action<string, string, float>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<string> OnRewardedVideoClosedEvent
	{
		add
		{
			Action<string> action = OnRewardedVideoClosedEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnRewardedVideoClosedEvent__BackingField, (Action<string>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<string> action = OnRewardedVideoClosedEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnRewardedVideoClosedEvent__BackingField, (Action<string>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<string> OnRewardedVideoLeavingApplicationEvent
	{
		add
		{
			Action<string> action = OnRewardedVideoLeavingApplicationEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnRewardedVideoLeavingApplicationEvent__BackingField, (Action<string>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<string> action = OnRewardedVideoLeavingApplicationEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnRewardedVideoLeavingApplicationEvent__BackingField, (Action<string>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<MoPubBase.Consent.Status, MoPubBase.Consent.Status, bool> OnConsentStatusChangedEvent
	{
		add
		{
			Action<MoPubBase.Consent.Status, MoPubBase.Consent.Status, bool> action = OnConsentStatusChangedEvent__BackingField;
			Action<MoPubBase.Consent.Status, MoPubBase.Consent.Status, bool> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnConsentStatusChangedEvent__BackingField, (Action<MoPubBase.Consent.Status, MoPubBase.Consent.Status, bool>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<MoPubBase.Consent.Status, MoPubBase.Consent.Status, bool> action = OnConsentStatusChangedEvent__BackingField;
			Action<MoPubBase.Consent.Status, MoPubBase.Consent.Status, bool> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnConsentStatusChangedEvent__BackingField, (Action<MoPubBase.Consent.Status, MoPubBase.Consent.Status, bool>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action OnConsentDialogLoadedEvent
	{
		add
		{
			Action action = OnConsentDialogLoadedEvent__BackingField;
			Action action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnConsentDialogLoadedEvent__BackingField, (Action)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action action = OnConsentDialogLoadedEvent__BackingField;
			Action action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnConsentDialogLoadedEvent__BackingField, (Action)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<string> OnConsentDialogFailedEvent
	{
		add
		{
			Action<string> action = OnConsentDialogFailedEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnConsentDialogFailedEvent__BackingField, (Action<string>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<string> action = OnConsentDialogFailedEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnConsentDialogFailedEvent__BackingField, (Action<string>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action OnConsentDialogShownEvent
	{
		add
		{
			Action action = OnConsentDialogShownEvent__BackingField;
			Action action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnConsentDialogShownEvent__BackingField, (Action)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action action = OnConsentDialogShownEvent__BackingField;
			Action action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnConsentDialogShownEvent__BackingField, (Action)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}
		else
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	private void OnDestroy()
	{
		if (Instance == this)
		{
			Instance = null;
		}
	}

	private string[] DecodeArgs(string argsJson, int min)
	{
		bool flag = false;
		List<object> list = Json.Deserialize(argsJson) as List<object>;
		if (list == null)
		{
			UnityEngine.Debug.LogError("Invalid JSON data: " + argsJson);
			list = new List<object>();
			flag = true;
		}
		if (list.Count < min)
		{
			if (!flag)
			{
				UnityEngine.Debug.LogError("Missing one or more values: " + argsJson + " (expected " + min + ")");
			}
			while (list.Count < min)
			{
				list.Add(string.Empty);
			}
		}
		return list.Select((object v) => v.ToString()).ToArray();
	}

	public void EmitSdkInitializedEvent(string argsJson)
	{
		string[] array = DecodeArgs(argsJson, 1);
		string obj = array[0];
		Action<string> onSdkInitalizedEvent__BackingField = OnSdkInitalizedEvent__BackingField;
		if (onSdkInitalizedEvent__BackingField != null)
		{
			onSdkInitalizedEvent__BackingField(obj);
		}
	}

	public void EmitConsentStatusChangedEvent(string argsJson)
	{
		string[] array = DecodeArgs(argsJson, 3);
		MoPubBase.Consent.Status arg = MoPubBase.Consent.FromString(array[0]);
		MoPubBase.Consent.Status arg2 = MoPubBase.Consent.FromString(array[1]);
		bool arg3 = array[2].ToLower() == "true";
		Action<MoPubBase.Consent.Status, MoPubBase.Consent.Status, bool> onConsentStatusChangedEvent__BackingField = OnConsentStatusChangedEvent__BackingField;
		if (onConsentStatusChangedEvent__BackingField != null)
		{
			onConsentStatusChangedEvent__BackingField(arg, arg2, arg3);
		}
	}

	public void EmitConsentDialogLoadedEvent()
	{
		Action onConsentDialogLoadedEvent__BackingField = OnConsentDialogLoadedEvent__BackingField;
		if (onConsentDialogLoadedEvent__BackingField != null)
		{
			onConsentDialogLoadedEvent__BackingField();
		}
	}

	public void EmitConsentDialogFailedEvent(string argsJson)
	{
		string[] array = DecodeArgs(argsJson, 1);
		string obj = array[0];
		Action<string> onConsentDialogFailedEvent__BackingField = OnConsentDialogFailedEvent__BackingField;
		if (onConsentDialogFailedEvent__BackingField != null)
		{
			onConsentDialogFailedEvent__BackingField(obj);
		}
	}

	public void EmitConsentDialogShownEvent()
	{
		Action onConsentDialogShownEvent__BackingField = OnConsentDialogShownEvent__BackingField;
		if (onConsentDialogShownEvent__BackingField != null)
		{
			onConsentDialogShownEvent__BackingField();
		}
	}

	public void EmitAdLoadedEvent(string argsJson)
	{
		string[] array = DecodeArgs(argsJson, 2);
		string arg = array[0];
		string s = array[1];
		Action<string, float> onAdLoadedEvent__BackingField = OnAdLoadedEvent__BackingField;
		if (onAdLoadedEvent__BackingField != null)
		{
			onAdLoadedEvent__BackingField(arg, float.Parse(s));
		}
	}

	public void EmitAdFailedEvent(string argsJson)
	{
		string[] array = DecodeArgs(argsJson, 2);
		string arg = array[0];
		string arg2 = array[1];
		Action<string, string> onAdFailedEvent__BackingField = OnAdFailedEvent__BackingField;
		if (onAdFailedEvent__BackingField != null)
		{
			onAdFailedEvent__BackingField(arg, arg2);
		}
	}

	public void EmitAdClickedEvent(string argsJson)
	{
		string[] array = DecodeArgs(argsJson, 1);
		string obj = array[0];
		Action<string> onAdClickedEvent__BackingField = OnAdClickedEvent__BackingField;
		if (onAdClickedEvent__BackingField != null)
		{
			onAdClickedEvent__BackingField(obj);
		}
	}

	public void EmitAdExpandedEvent(string argsJson)
	{
		string[] array = DecodeArgs(argsJson, 1);
		string obj = array[0];
		Action<string> onAdExpandedEvent__BackingField = OnAdExpandedEvent__BackingField;
		if (onAdExpandedEvent__BackingField != null)
		{
			onAdExpandedEvent__BackingField(obj);
		}
	}

	public void EmitAdCollapsedEvent(string argsJson)
	{
		string[] array = DecodeArgs(argsJson, 1);
		string obj = array[0];
		Action<string> onAdCollapsedEvent__BackingField = OnAdCollapsedEvent__BackingField;
		if (onAdCollapsedEvent__BackingField != null)
		{
			onAdCollapsedEvent__BackingField(obj);
		}
	}

	public void EmitInterstitialLoadedEvent(string argsJson)
	{
		string[] array = DecodeArgs(argsJson, 1);
		string obj = array[0];
		Action<string> onInterstitialLoadedEvent__BackingField = OnInterstitialLoadedEvent__BackingField;
		if (onInterstitialLoadedEvent__BackingField != null)
		{
			onInterstitialLoadedEvent__BackingField(obj);
		}
	}

	public void EmitInterstitialFailedEvent(string argsJson)
	{
		string[] array = DecodeArgs(argsJson, 2);
		string arg = array[0];
		string arg2 = array[1];
		Action<string, string> onInterstitialFailedEvent__BackingField = OnInterstitialFailedEvent__BackingField;
		if (onInterstitialFailedEvent__BackingField != null)
		{
			onInterstitialFailedEvent__BackingField(arg, arg2);
		}
	}

	public void EmitInterstitialDismissedEvent(string argsJson)
	{
		string[] array = DecodeArgs(argsJson, 1);
		string obj = array[0];
		Action<string> onInterstitialDismissedEvent__BackingField = OnInterstitialDismissedEvent__BackingField;
		if (onInterstitialDismissedEvent__BackingField != null)
		{
			onInterstitialDismissedEvent__BackingField(obj);
		}
	}

	public void EmitInterstitialDidExpireEvent(string argsJson)
	{
		string[] array = DecodeArgs(argsJson, 1);
		string obj = array[0];
		Action<string> onInterstitialExpiredEvent__BackingField = OnInterstitialExpiredEvent__BackingField;
		if (onInterstitialExpiredEvent__BackingField != null)
		{
			onInterstitialExpiredEvent__BackingField(obj);
		}
	}

	public void EmitInterstitialShownEvent(string argsJson)
	{
		string[] array = DecodeArgs(argsJson, 1);
		string obj = array[0];
		Action<string> onInterstitialShownEvent__BackingField = OnInterstitialShownEvent__BackingField;
		if (onInterstitialShownEvent__BackingField != null)
		{
			onInterstitialShownEvent__BackingField(obj);
		}
	}

	public void EmitInterstitialClickedEvent(string argsJson)
	{
		string[] array = DecodeArgs(argsJson, 1);
		string obj = array[0];
		Action<string> onInterstitialClickedEvent__BackingField = OnInterstitialClickedEvent__BackingField;
		if (onInterstitialClickedEvent__BackingField != null)
		{
			onInterstitialClickedEvent__BackingField(obj);
		}
	}

	public void EmitRewardedVideoLoadedEvent(string argsJson)
	{
		string[] array = DecodeArgs(argsJson, 1);
		string obj = array[0];
		Action<string> onRewardedVideoLoadedEvent__BackingField = OnRewardedVideoLoadedEvent__BackingField;
		if (onRewardedVideoLoadedEvent__BackingField != null)
		{
			onRewardedVideoLoadedEvent__BackingField(obj);
		}
	}

	public void EmitRewardedVideoFailedEvent(string argsJson)
	{
		string[] array = DecodeArgs(argsJson, 2);
		string arg = array[0];
		string arg2 = array[1];
		Action<string, string> onRewardedVideoFailedEvent__BackingField = OnRewardedVideoFailedEvent__BackingField;
		if (onRewardedVideoFailedEvent__BackingField != null)
		{
			onRewardedVideoFailedEvent__BackingField(arg, arg2);
		}
	}

	public void EmitRewardedVideoExpiredEvent(string argsJson)
	{
		string[] array = DecodeArgs(argsJson, 1);
		string obj = array[0];
		Action<string> onRewardedVideoExpiredEvent__BackingField = OnRewardedVideoExpiredEvent__BackingField;
		if (onRewardedVideoExpiredEvent__BackingField != null)
		{
			onRewardedVideoExpiredEvent__BackingField(obj);
		}
	}

	public void EmitRewardedVideoShownEvent(string argsJson)
	{
		string[] array = DecodeArgs(argsJson, 1);
		string obj = array[0];
		Action<string> onRewardedVideoShownEvent__BackingField = OnRewardedVideoShownEvent__BackingField;
		if (onRewardedVideoShownEvent__BackingField != null)
		{
			onRewardedVideoShownEvent__BackingField(obj);
		}
	}

	public void EmitRewardedVideoClickedEvent(string argsJson)
	{
		string[] array = DecodeArgs(argsJson, 1);
		string obj = array[0];
		Action<string> onRewardedVideoClickedEvent__BackingField = OnRewardedVideoClickedEvent__BackingField;
		if (onRewardedVideoClickedEvent__BackingField != null)
		{
			onRewardedVideoClickedEvent__BackingField(obj);
		}
	}

	public void EmitRewardedVideoFailedToPlayEvent(string argsJson)
	{
		string[] array = DecodeArgs(argsJson, 2);
		string arg = array[0];
		string arg2 = array[1];
		Action<string, string> onRewardedVideoFailedToPlayEvent__BackingField = OnRewardedVideoFailedToPlayEvent__BackingField;
		if (onRewardedVideoFailedToPlayEvent__BackingField != null)
		{
			onRewardedVideoFailedToPlayEvent__BackingField(arg, arg2);
		}
	}

	public void EmitRewardedVideoReceivedRewardEvent(string argsJson)
	{
		string[] array = DecodeArgs(argsJson, 3);
		string arg = array[0];
		string arg2 = array[1];
		string s = array[2];
		Action<string, string, float> onRewardedVideoReceivedRewardEvent__BackingField = OnRewardedVideoReceivedRewardEvent__BackingField;
		if (onRewardedVideoReceivedRewardEvent__BackingField != null)
		{
			onRewardedVideoReceivedRewardEvent__BackingField(arg, arg2, float.Parse(s));
		}
	}

	public void EmitRewardedVideoClosedEvent(string argsJson)
	{
		string[] array = DecodeArgs(argsJson, 1);
		string obj = array[0];
		Action<string> onRewardedVideoClosedEvent__BackingField = OnRewardedVideoClosedEvent__BackingField;
		if (onRewardedVideoClosedEvent__BackingField != null)
		{
			onRewardedVideoClosedEvent__BackingField(obj);
		}
	}

	public void EmitRewardedVideoLeavingApplicationEvent(string argsJson)
	{
		string[] array = DecodeArgs(argsJson, 1);
		string obj = array[0];
		Action<string> onRewardedVideoLeavingApplicationEvent__BackingField = OnRewardedVideoLeavingApplicationEvent__BackingField;
		if (onRewardedVideoLeavingApplicationEvent__BackingField != null)
		{
			onRewardedVideoLeavingApplicationEvent__BackingField(obj);
		}
	}
}
