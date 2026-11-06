namespace Game.Net
{
	/// <summary>
	/// 小游戏账号服配置（抖音 channel=4，游戏 KLT-1009）。
	/// </summary>
	public static class MiniGameServerConfig
	{
		/// <summary>服务根路径，可按环境修改；也可用 PlayerPrefs 键 minigame_server_base 覆盖。</summary>
		// public const string DefaultBaseUrl = "http://127.0.0.1:6060/kltgame";
		public const string DefaultBaseUrl = "https://www.kltct.com/kltgame";

		public const string GameId = "KLT-1009";

		/// <summary>抖音小游戏渠道。</summary>
		public const int ChannelTt = 4;

		/// <summary>微信小游戏渠道。</summary>
		public const int ChannelWx = 5;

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
				// Editor 默认按抖音渠道联调；真机微信包用上方分支
				return ChannelTt;
#endif
			}
		}

		public static string LoginUrl => BaseUrl + "/MiniGame/login";

		public static string SaveDateUrl => BaseUrl + "/Account/SaveDate";
	}
}
