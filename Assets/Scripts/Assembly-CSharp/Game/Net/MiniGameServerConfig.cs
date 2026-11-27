namespace Game.Net
{
	/// <summary>
	/// Mini-game account server settings for Douyin channel 4 and game KLT-1009.
	/// </summary>
	public static class MiniGameServerConfig
	{
		/// <summary>Server base URL. Override with the minigame_server_base PlayerPrefs key.</summary>
		// public const string DefaultBaseUrl = "http://127.0.0.1:6060/kltgame";
		public const string DefaultBaseUrl = "https://www.kltct.com/kltgame";

		public const string GameId = "KLT-1009";

		/// <summary>Douyin mini-game channel.</summary>
		public const int ChannelTt = 4;

		/// <summary>WeChat mini-game channel.</summary>
		public const int ChannelWx = 5;

		internal const string TikTokGameId = "KLT-1010";
		internal const int ChannelTikTok = 19;
		internal const string TikTokLoginUrl = DefaultBaseUrl + "/MiniGame/login";

		public const string PrefsBaseUrlKey = "minigame_server_base";

		public const string PrefsOpenIdKey = "minigame_openid";

		public static string BaseUrl
		{
			get
			{
				string fromPrefs = UnityEngine.PlayerPrefs.GetString(PrefsBaseUrlKey, string.Empty);
				if (!string.IsNullOrEmpty(fromPrefs))
				{
					return fromPrefs.TrimEnd('/');
				}
				return DefaultBaseUrl.TrimEnd('/');
			}
		}

		public static int CurrentChannel
		{
			get
			{
#if WEB_WEIXIN && !UNITY_EDITOR
				return ChannelWx;
#else
				// Editor uses the Douyin channel. WeChat builds use the branch above.
				return ChannelTt;
#endif
			}
		}

		public static string LoginUrl => BaseUrl + "/MiniGame/login";

		public static string SaveDateUrl => BaseUrl + "/Account/SaveDate";
	}
}
