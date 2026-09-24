using System;
using System.Runtime.InteropServices;

public static class HonorDeviceHelper {
#if UNITY_WEBGL && !UNITY_EDITOR && WEB_HONOR
	[DllImport("__Internal")]
	private static extern void GetDeviceId();
#else
	private static void GetDeviceId() {
		string testOaid = "test_oaid_" + Guid.NewGuid().ToString("N").Substring(0, 16);
		GameBehaviorMgr.Instance.ReceiveOaid(testOaid);
	}
#endif

	public static void GetQGOaid() {
		GetDeviceId();
	}
}