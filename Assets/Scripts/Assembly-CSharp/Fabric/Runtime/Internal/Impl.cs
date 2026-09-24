using Fabric.Internal.Runtime;

namespace Fabric.Runtime.Internal
{
	internal class Impl
	{
		protected const string Name = "Fabric";

		public static Impl Make()
		{
#if UNITY_EDITOR || !UNITY_ANDROID
			return new Impl();
#else
			return new AndroidImpl();
#endif
		}

		public virtual string Initialize()
		{
			Utils.Log("Fabric", "Method Initialize () is unimplemented on this platform");
			return string.Empty;
		}
	}
}
