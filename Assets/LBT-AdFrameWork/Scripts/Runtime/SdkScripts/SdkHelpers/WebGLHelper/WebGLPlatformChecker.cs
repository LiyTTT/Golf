using System.Runtime.InteropServices;
using UnityEngine;
namespace LBT.AdFrame {
	public class WebGLPlatformChecker : MonoBehaviour {
		// 调用JS库，获取平台字符串
#if UNITY_WEBGL && !UNITY_EDITOR
		[DllImport("__Internal")]
		private static extern string GetPlatformString();
#else
		private static string GetPlatformString() {
			return "editor";
		}
#endif
		// 你可以到处使用这些结果
		public static string Platform;
		public static bool IsBrowser;
		public static void OnInit() {
#if UNITY_WEBGL
			// 只有WebGL非编辑器才调用JS
			Platform = GetPlatformString();
			IsBrowser = Platform == "browser";
#endif
			Debug.Log("当前平台：" + Platform);
			if (IsBrowser) Debug.Log("➡ 浏览器 WebGL");
		}
	}
}