using UnityEngine;

internal class GPCCache
{
	private const string nativeKey = "gpcnatives";

	private const string fullscreenKey = "gpcfullscreens";

	public GPCDownloader.MyConfig LoadPreviousConfig()
	{
		string text = PlayerPrefs.GetString("gpcnatives");
		if (text == null || text.Length <= 0)
		{
			return default(GPCDownloader.MyConfig);
		}
		return JsonUtility.FromJson<GPCDownloader.MyConfig>(text);
	}

	public void WriteCurrentConfig(GPCDownloader.MyConfig config)
	{
		PlayerPrefs.SetString("gpcnatives", JsonUtility.ToJson(config));
		PlayerPrefs.Save();
	}
}
