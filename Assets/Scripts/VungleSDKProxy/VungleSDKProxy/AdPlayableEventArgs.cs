namespace VungleSDKProxy
{
	public sealed class AdPlayableEventArgs
	{
		public bool AdPlayable { get; private set; }

		public AdPlayableEventArgs(bool adPlayable)
		{
			AdPlayable = adPlayable;
		}
	}
}
