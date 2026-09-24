namespace UnityEngine.Store
{
	public class StoreService
	{
#if !UNITY_EDITOR && UNITY_ANDROID
		private static AndroidJavaClass serviceClass = new AndroidJavaClass("com.unity.channel.sdk.ChannelService");
#else
		private static AndroidJavaClass serviceClass;
#endif

		public static void Initialize(AppInfo appInfo, ILoginListener listener)
		{
#if UNITY_EDITOR || !UNITY_ANDROID
			UnityEngine.Debug.Log("StoreService.Initialize skipped in Editor");
			return;
#else
			if (GameObject.Find(MainThreadDispatcher.OBJECT_NAME) == null)
			{
				GameObject gameObject = new GameObject(MainThreadDispatcher.OBJECT_NAME);
				Object.DontDestroyOnLoad(gameObject);
				gameObject.hideFlags = HideFlags.HideInHierarchy | HideFlags.HideInInspector;
				gameObject.AddComponent<MainThreadDispatcher>();
			}
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			LoginForwardCallback loginForwardCallback = new LoginForwardCallback(listener);
			AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("com.unity.channel.sdk.AppInfo");
			androidJavaObject2.Set("appId", appInfo.appId);
			androidJavaObject2.Set("appKey", appInfo.appKey);
			androidJavaObject2.Set("clientId", appInfo.clientId);
			androidJavaObject2.Set("clientSecret", appInfo.clientKey);
			androidJavaObject2.Set("debug", appInfo.debug);
			serviceClass.CallStatic("init", androidJavaObject, androidJavaObject2, loginForwardCallback);
#endif
		}

		public static void Login(ILoginListener listener)
		{
#if UNITY_EDITOR || !UNITY_ANDROID
			UnityEngine.Debug.Log("StoreService.Login skipped in Editor");
#else
			LoginForwardCallback loginForwardCallback = new LoginForwardCallback(listener);
			serviceClass.CallStatic("login", loginForwardCallback);
#endif
		}
	}
}
