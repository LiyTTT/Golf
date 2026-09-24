namespace VungleSDKProxy
{
	public sealed class AdFactory
	{
		private static VungleAd instance;

		public static VungleAd GetInstance(string appID, params string[] placements)
		{
			if (instance == null)
			{
				instance = new VungleAd();
			}
			return instance;
		}

		public static VungleAd GetInstance(string appID, VungleSDKConfig config, params string[] placements)
		{
			if (instance == null)
			{
				instance = new VungleAd();
			}
			return instance;
		}
	}
}
