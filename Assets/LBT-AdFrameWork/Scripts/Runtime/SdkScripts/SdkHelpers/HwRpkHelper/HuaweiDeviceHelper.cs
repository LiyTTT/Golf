using System;

using System.Runtime.InteropServices;

using UnityEngine;

public class HuaweiDeviceHelper : MonoBehaviour {
	// 定义回调委托
	// public delegate void DeviceIdSuccessCallback(string oaid);
	// public delegate void DeviceIdFailCallback(string error);
	// private static DeviceIdSuccessCallback onSuccess;
	// private static DeviceIdFailCallback onFail;
	// 导入JSLib中的函数

	// [DllImport("__Internal")]
	// private static extern void Huawei_GetDeviceId(Action<IntPtr> successCallback, Action<IntPtr> failCallback);
#if UNITY_WEBGL && !UNITY_EDITOR && WEB_HUAWEI
	[DllImport("__Internal")]
	private static extern void GetOAID();
#else
	private static void GetOAID() {
		string testOaid = "test_oaid_" + Guid.NewGuid().ToString("N").Substring(0, 16);
		GameBehaviorMgr.Instance.ReceiveOaid(testOaid);
	}
#endif

	// 提供给外部调用的方法
	// public static void GetDeviceId(DeviceIdSuccessCallback success, DeviceIdFailCallback fail) {
	// 	// if (Application.platform != RuntimePlatform.WebGLPlayer) {
	// 	// 	Debug.LogWarning("非WebGL平台，无法调用华为接口");
	// 	// 	// 非WebGL环境，模拟一个回调
	// 	// 	success?.Invoke("non_webgl_oaid");
	// 	// 	return;
	// 	// }
	// 	// onSuccess = success;
	// 	// onFail = fail;
	// 	// 调用JS方法
	// 	// Huawei_GetDeviceId(OnSuccess, OnFail);
	// 	GetOAID();
	// }

	public static void GetQGOaid() {
		GetOAID();
	}
	// 成功回调（由JS调用）
	// [AOT.MonoPInvokeCallback(typeof(Action<IntPtr>))]
	// private static void OnSuccess(IntPtr oaidPtr) {
	// 	string oaid = Marshal.PtrToStringAuto(oaidPtr);
	// 	onSuccess?.Invoke(oaid);
	// 	// 释放内存
	// 	Marshal.FreeHGlobal(oaidPtr);
	// }

	// // 失败回调（由JS调用）
	// [AOT.MonoPInvokeCallback(typeof(Action<IntPtr>))]
	// private static void OnFail(IntPtr errorPtr) {
	// 	string error = Marshal.PtrToStringAuto(errorPtr);
	// 	onFail?.Invoke(error);
	// 	// 释放内存
	// 	Marshal.FreeHGlobal(errorPtr);
	// }

}