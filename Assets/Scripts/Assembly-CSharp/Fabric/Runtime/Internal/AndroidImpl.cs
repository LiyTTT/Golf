using UnityEngine;

namespace Fabric.Runtime.Internal
{
	internal class AndroidImpl : Impl
	{
#if !UNITY_EDITOR && UNITY_ANDROID
		private static readonly AndroidJavaClass FabricInitializer = new AndroidJavaClass("io.fabric.unity.android.FabricInitializer");
#else
		private static readonly AndroidJavaClass FabricInitializer = null;
#endif

		public override string Initialize()
		{
#if UNITY_EDITOR || !UNITY_ANDROID
			return string.Empty;
#else
			return FabricInitializer.CallStatic<string>("JNI_InitializeFabric", new object[0]);
#endif
		}
	}
}
