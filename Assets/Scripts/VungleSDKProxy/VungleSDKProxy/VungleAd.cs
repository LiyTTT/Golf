namespace VungleSDKProxy
{
	public sealed class VungleAd
	{
		private OnEvent doEvent;

		public bool AdPlayable
		{
			get
			{
				if (doEvent != null)
				{
					doEvent("Diagnostic", "For Assets/Plugins/metro/VungleSDKProxy.winmd: Platform: WSAPlayer, SDK: Any SDK, Placeholder: Assets/Plugins/VungleSDKProxy.dll");
				}
				return false;
			}
			private set
			{
			}
		}

		public bool IsAdPlayable(string placement)
		{
			if (doEvent != null)
			{
				doEvent("Diagnostic", "For Assets/Plugins/metro/VungleSDKProxy.winmd: Platform: WSAPlayer, SDK: Any SDK, Placeholder: Assets/Plugins/VungleSDKProxy.dll");
			}
			return false;
		}

		public void LoadAd(string placement)
		{
			if (doEvent != null)
			{
				doEvent("Diagnostic", "For Assets/Plugins/metro/VungleSDKProxy.winmd: Platform: WSAPlayer, SDK: Any SDK, Placeholder: Assets/Plugins/VungleSDKProxy.dll");
			}
		}

		public void PlayAd(AdConfig config, string placement)
		{
			if (doEvent != null)
			{
				doEvent("Diagnostic", "For Assets/Plugins/metro/VungleSDKProxy.winmd: Platform: WSAPlayer, SDK: Any SDK, Placeholder: Assets/Plugins/VungleSDKProxy.dll");
			}
		}

		public void CloseFlexViewAd(string placmentId)
		{
			if (doEvent != null)
			{
				doEvent("Diagnostic", "For Assets/Plugins/metro/VungleSDKProxy.winmd: Platform: WSAPlayer, SDK: Any SDK, Placeholder: Assets/Plugins/VungleSDKProxy.dll");
			}
		}

		public void SetFlexViewCloseTimeInSec(string placementId, int seconds)
		{
			if (doEvent != null)
			{
				doEvent("Diagnostic", "For Assets/Plugins/metro/VungleSDKProxy.winmd: Platform: WSAPlayer, SDK: Any SDK, Placeholder: Assets/Plugins/VungleSDKProxy.dll");
			}
		}

		public void updateConsentStatus(Consent consent)
		{
			if (doEvent != null)
			{
				doEvent("Diagnostic", "For Assets/Plugins/metro/VungleSDKProxy.winmd: Platform: WSAPlayer, SDK: Any SDK, Placeholder: Assets/Plugins/VungleSDKProxy.dll");
			}
		}

		public Consent getConsentStatus()
		{
			if (doEvent != null)
			{
				doEvent("Diagnostic", "For Assets/Plugins/metro/VungleSDKProxy.winmd: Platform: WSAPlayer, SDK: Any SDK, Placeholder: Assets/Plugins/VungleSDKProxy.dll");
			}
			return Consent.Undefined;
		}

		public void addOnEvent(OnEvent arg)
		{
			doEvent = arg;
			if (doEvent != null)
			{
				doEvent("Diagnostic", "For Assets/Plugins/metro/VungleSDKProxy.winmd: Platform: WSAPlayer, SDK: Any SDK, Placeholder: Assets/Plugins/VungleSDKProxy.dll");
			}
		}
	}
}
