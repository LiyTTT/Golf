using System;

namespace VungleSDKProxy
{
	public sealed class VungleSDKConfig
	{
		private Uri apiEndpoint;

		private string pluginName;

		private string pluginVersion;

		public void SetApiEndpoint(Uri value)
		{
			apiEndpoint = value;
		}

		public Uri GetApiEndpoint()
		{
			return apiEndpoint;
		}

		public void SetPluginName(string value)
		{
			pluginName = value;
		}

		public string GetPluginName()
		{
			return pluginName;
		}

		public void SetPluginVersion(string value)
		{
			pluginVersion = value;
		}

		public string GetPluginVersion()
		{
			return pluginVersion;
		}
	}
}
