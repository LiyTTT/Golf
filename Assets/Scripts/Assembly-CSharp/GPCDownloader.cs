using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

internal class GPCDownloader : MonoBehaviour
{
	[Serializable]
	public struct ConfigBody
	{
		public bool success;

		public MyConfig results;
	}

	[Serializable]
	public struct MyConfig
	{
		public string link_click;

		public string link_redirect;

		public string link_impression;

		public Square[] square_videos;

		public Native[] natives;

		public Interstitial[] interstitials;
	}

	[Serializable]
	public struct Interstitial
	{
		public string title;

		public string link;

		public string impression_link;

		public string icon;

		public string storeId;

		public string developer;

		public string version;

		public float rating;

		public int ratingCount;

		public string description;

		public InterstitialPlacement[] placements;
	}

	[Serializable]
	public struct InterstitialPlacement
	{
		public int id;

		public string type;

		public string layout;

		public InterstitialMedia media;
	}

	[Serializable]
	public struct InterstitialMedia
	{
		public string url_portrait;

		public string url_landscape;

		public string url_video;
	}

	[Serializable]
	public struct Native
	{
		public string title;

		public string link;

		public string impression_link;

		public string icon;

		public string storeId;

		public string developer;

		public string version;

		public float rating;

		public int ratingCount;

		public string description;

		public NativePlacement[] placements;
	}

	[Serializable]
	public struct NativePlacement
	{
		public string type;

		public int id;
	}

	[Serializable]
	public struct Square
	{
		public string title;

		public string link;

		public string impression_link;

		public string icon;

		public string call_to_action;

		public string video_title;

		public string video_app_name;

		public int urgent;

		public string storeId;

		public string developer;

		public string version;

		public float rating;

		public int ratingCount;

		public string description;

		public InterstitialPlacement[] placements;
	}

	private static readonly string URL_BASE = "https://crosspromo.greenpandagames.com/api/v2";

	private static readonly string URL_PREPROD = "https://mangoobox-crosspromo.mangoo-games.com/api/v2";

	private static readonly string URL_CONFIG = URL_BASE + "/campaigns/placements";

	private int appID;

	internal void SetAppID(int appID)
	{
		this.appID = appID;
		if (appID <= 0)
		{
			GPCLogs.LogError("You didn't specify any appID for this platform (or used 0), gpckit won't initialize");
		}
		else
		{
			StartCoroutine("LoadConfig");
		}
	}

	internal int GetAppID()
	{
		return appID;
	}

	private IEnumerator LoadConfig()
	{
		string url = URL_CONFIG;
		WWWForm form = GetCommonWWWBody();
		using (UnityWebRequest www = UnityWebRequest.Post(url, form))
		{
			www.chunkedTransfer = false;
			yield return www.SendWebRequest();
			if (www.isNetworkError || www.isHttpError)
			{
				GPCLogs.LogWarning("GPC cross-promo config unavailable (" + www.error + "). Continuing without cross-promo ads.");
				base.gameObject.GetComponent<GPCManager>().HandleLoadingFailed();
				yield break;
			}
			string text = www.downloadHandler.text;
			ConfigBody configBody = JsonUtility.FromJson<ConfigBody>(text);
			GPCLogs.Log(text, GPCLogs.LogLevel.ALL_EVENTS);
			if (configBody.success)
			{
				ParseDownloadedConfig(configBody.results);
				yield break;
			}
			GPCLogs.LogError("Could not load kit's config");
			base.gameObject.GetComponent<GPCManager>().HandleLoadingFailed();
		}
	}

	internal WWWForm GetCommonWWWBody()
	{
		GPCLogs.Log("Preparing WWW request with infos : udid=" + GPCTools.GetUDID() + ", appId=" + appID + ", device=" + ((!GPCTools.IsTablet()) ? "phone" : "tablet") + ", lang=" + GPCTools.GetLanguage() + ", country=" + GPCTools.GetCountry(), GPCLogs.LogLevel.ALL_EVENTS);
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("udid", GPCTools.GetUDID());
		wWWForm.AddField("appId", string.Empty + appID);
		wWWForm.AddField("device", (!GPCTools.IsTablet()) ? "phone" : "tablet");
		wWWForm.AddField("lang", GPCTools.GetLanguage());
		wWWForm.AddField("country", GPCTools.GetCountry());
		return wWWForm;
	}

	internal Dictionary<string, string> GetCommonBody()
	{
		GPCLogs.Log("Preparing common request with infos : udid=" + GPCTools.GetUDID() + ", appId=" + appID + ", device=" + ((!GPCTools.IsTablet()) ? "phone" : "tablet") + ", lang=" + GPCTools.GetLanguage() + ", country=" + GPCTools.GetCountry(), GPCLogs.LogLevel.ALL_EVENTS);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("udid", GPCTools.GetUDID());
		dictionary.Add("appId", string.Empty + appID);
		dictionary.Add("device", (!GPCTools.IsTablet()) ? "phone" : "tablet");
		dictionary.Add("lang", GPCTools.GetLanguage());
		dictionary.Add("country", GPCTools.GetCountry());
		return dictionary;
	}

	private void ParseDownloadedConfig(MyConfig config)
	{
		List<GPCPlacement> loadedPlacements = ParseConfig(config, false);
		GPCManager component = base.gameObject.GetComponent<GPCManager>();
		component.WriteConfigToCache(config);
		component.SetLoadedPlacements(loadedPlacements, true);
		component.HandleLoadingEnd();
	}

	internal List<GPCPlacement> ParseConfig(MyConfig config, bool fromCache)
	{
		GPCManager component = base.gameObject.GetComponent<GPCManager>();
		component.AddTrackingURLs(config.link_impression, config.link_click);
		List<GPCPlacement> list = new List<GPCPlacement>();
		int num = 0;
		for (int i = 0; i < config.interstitials.Length; i++)
		{
			Interstitial appData = config.interstitials[i];
			for (int j = 0; j < appData.placements.Length; j++)
			{
				InterstitialPlacement interstitialPlacement = appData.placements[j];
				bool flag = interstitialPlacement.media.url_video != null && !interstitialPlacement.media.url_video.Equals(string.Empty);
				GPCPlacement.GPCPlacementType typeFromString = GPCPlacement.GetTypeFromString(interstitialPlacement.layout);
				if (typeFromString == GPCPlacement.GPCPlacementType.FULLSCREEN)
				{
					GPCPlacement gPCPlacement = new GPCPlacement(interstitialPlacement.id, typeFromString, interstitialPlacement.type);
					gPCPlacement.setAppData(appData);
					if (flag)
					{
						gPCPlacement.SetMedia(interstitialPlacement.media.url_video);
					}
					else
					{
						gPCPlacement.SetMedia(interstitialPlacement.media.url_portrait, interstitialPlacement.media.url_landscape);
					}
					list.Add(gPCPlacement);
					num++;
				}
			}
		}
		if (fromCache)
		{
			GPCLogs.Log("Loaded " + num + " interstitial placements from cache", GPCLogs.LogLevel.ALL_EVENTS);
		}
		else
		{
			GPCLogs.Log("Found " + num + " interstitial placements", GPCLogs.LogLevel.SOME_EVENTS);
		}
		num = 0;
		for (int k = 0; k < config.natives.Length; k++)
		{
			Native appData2 = config.natives[k];
			for (int l = 0; l < appData2.placements.Length; l++)
			{
				NativePlacement nativePlacement = appData2.placements[l];
				GPCPlacement gPCPlacement2 = new GPCPlacement(nativePlacement.id, GPCPlacement.GPCPlacementType.NATIVE, nativePlacement.type);
				gPCPlacement2.setAppData(appData2);
				list.Add(gPCPlacement2);
				num++;
			}
		}
		if (fromCache)
		{
			GPCLogs.Log("Loaded " + num + " native placements from cache", GPCLogs.LogLevel.SOME_EVENTS);
		}
		else
		{
			GPCLogs.Log("Found " + num + " native placements", GPCLogs.LogLevel.FEW_EVENTS);
		}
		num = 0;
		for (int m = 0; m < config.square_videos.Length; m++)
		{
			Square appData3 = config.square_videos[m];
			for (int n = 0; n < appData3.placements.Length; n++)
			{
				InterstitialPlacement interstitialPlacement2 = appData3.placements[n];
				GPCPlacement gPCPlacement3 = new GPCPlacement(interstitialPlacement2.id, GPCPlacement.GPCPlacementType.SQUARE, interstitialPlacement2.type);
				gPCPlacement3.setAppData(appData3);
				gPCPlacement3.SetMedia(interstitialPlacement2.media.url_video);
				list.Add(gPCPlacement3);
				num++;
			}
		}
		if (fromCache)
		{
			GPCLogs.Log("Loaded " + num + " square placements from cache", GPCLogs.LogLevel.ALL_EVENTS);
		}
		else
		{
			GPCLogs.Log("Found " + num + " square placements", GPCLogs.LogLevel.SOME_EVENTS);
		}
		return list;
	}
}
