using System.Runtime.InteropServices;
using UnityEngine;

namespace LBT.AdFrame {
	public class WebGLPlatformChecker : MonoBehaviour {
#if UNITY_WEBGL && !UNITY_EDITOR
		[DllImport("__Internal")]
		private static extern string GetPlatformString();
#else
		private static string GetPlatformString() {
			return "editor";
		}
#endif

		public static string Platform;
		public static bool IsBrowser;
		static bool s_inited;

		/// <summary>
		/// 可重复调用；LiveText 等可在 AdMgr 之前主动确保已检测平台。
		/// </summary>
		public static void OnInit() {
			if (s_inited) {
				return;
			}
			s_inited = true;
#if UNITY_WEBGL
			Platform = GetPlatformString();
			IsBrowser = Platform == "browser";
#else
			Platform = GetPlatformString();
			IsBrowser = false;
#endif
			Debug.Log("当前平台：" + Platform);
			if (IsBrowser) {
				Debug.Log("➡ 浏览器 WebGL");
			}
		}
	}
}
