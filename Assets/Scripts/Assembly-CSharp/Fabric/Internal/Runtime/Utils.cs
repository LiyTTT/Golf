using UnityEngine;

namespace Fabric.Internal.Runtime
{
	public static class Utils
	{
		public static void Log(string kit, string message)
		{
#if UNITY_EDITOR || !UNITY_ANDROID
			Debug.Log("[" + kit + "] " + message);
#else
			try
			{
				AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.util.Log");
				androidJavaClass.CallStatic<int>("d", new object[2] { kit, message });
			}
			catch
			{
				Debug.Log("[" + kit + "] " + message);
			}
#endif
		}
	}
}
