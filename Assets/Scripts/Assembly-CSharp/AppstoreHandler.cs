using UnityEngine;

public class AppstoreHandler : MonoBehaviour
{
	private static AndroidJavaObject jo;

	private void Awake()
	{
		if (!Application.isEditor)
		{
			jo = new AndroidJavaObject("com.purplelilgirl.nativeappstore.NativeAppstore");
		}
		else
		{
			GPCLogs.Log("AppstoreHandler:: Cannot open Appstore in Editor", GPCLogs.LogLevel.SOME_EVENTS);
		}
	}

	public void openAppInStore(string appID)
	{
		if (!Application.isEditor)
		{
			jo.Call("OpenInAppStore", "market://details?id=" + appID);
		}
		else
		{
			GPCLogs.Log("AppstoreHandler:: Cannot open Appstore in Editor", GPCLogs.LogLevel.SOME_EVENTS);
		}
	}

	public void appstoreClosed()
	{
		GPCLogs.Log("AppstoreHandler:: Appstore closed", GPCLogs.LogLevel.SOME_EVENTS);
	}
}
