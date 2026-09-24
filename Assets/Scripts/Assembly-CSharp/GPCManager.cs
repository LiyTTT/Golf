using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GPCManager : MonoBehaviour
{
	public interface GPCDelegate
	{
		void SdkReady();

		void PlacementReady(GPCPlacement placement);

		void WillShowAd(GPCPlacement placement);

		void DidShowAd(GPCPlacement placement);

		void DidClickOnAd(GPCPlacement placement);

		void DidCloseAd(GPCPlacement placement);
	}

	private enum SDK_STATE
	{
		NONE = 0,
		LOADING = 1,
		READY_CACHE = 2,
		READY = 3
	}

	public delegate void HandleNativesInfos(GPCPlacement askedPlacement, List<GPCPlacement.AppInfos> appInfos);

	public int androidAppID;

	public int appleAppID;

	private GPCDownloader downloader;

	private GPCImageDownloader imageDownloader;

	private GPCTracker tracker;

	private GPCDisplayer displayer;

	private GPCCache cache;

	private GPCDelegate gpcdelegate;

	private AppstoreHandler appstoreHandler;

	private List<GPCPlacement> nativePlacements;

	private List<GPCPlacement> fullscreenPlacements;

	private List<GPCPlacement> squarePlacements;

	private SDK_STATE state;

	private bool readySent;

	private HandleNativesInfos pendingNativeCallback;

	private GPCPlacement pendingNativePlacement;

	private int pendingNativeAskedCount;

	private int pendingNativeCount;

	public void Init(GPCDelegate userDelegate)
	{
		if (state != SDK_STATE.NONE)
		{
			GPCLogs.LogError("You already called GPCManager.Init!");
			return;
		}
		state = SDK_STATE.LOADING;
		nativePlacements = new List<GPCPlacement>();
		fullscreenPlacements = new List<GPCPlacement>();
		squarePlacements = new List<GPCPlacement>();
		cache = new GPCCache();
		gpcdelegate = userDelegate;
		downloader = base.gameObject.AddComponent<GPCDownloader>();
		imageDownloader = base.gameObject.AddComponent<GPCImageDownloader>();
		tracker = base.gameObject.AddComponent<GPCTracker>();
		appstoreHandler = base.gameObject.AddComponent<AppstoreHandler>();
		displayer = base.gameObject.AddComponent<GPCDisplayer>();
		bool flag = (readySent = LoadPlacementsFromCache());
		GPCLogs.Log("Using " + ((!GPCTools.IsAndroid()) ? "iOs" : "Android") + " ID for this session", GPCLogs.LogLevel.FEW_EVENTS);
		downloader.SetAppID((!GPCTools.IsAndroid()) ? appleAppID : androidAppID);
		if (flag && gpcdelegate != null)
		{
			gpcdelegate.SdkReady();
		}
	}

	internal bool LoadPlacementsFromCache()
	{
		GPCLogs.Log("Checking cache...", GPCLogs.LogLevel.ALL_EVENTS);
		GPCDownloader.MyConfig config = cache.LoadPreviousConfig();
		if (config.natives != null && config.interstitials != null && (config.natives.Length > 0 || config.interstitials.Length > 0))
		{
			GPCLogs.Log("Found previous JSON, loading it", GPCLogs.LogLevel.ALL_EVENTS);
			bool flag = true;
			List<GPCPlacement> list = downloader.ParseConfig(config, true);
			for (int i = 0; i < list.Count; i++)
			{
				flag &= list[i].LoadFromCache();
			}
			SetLoadedPlacements(list, false);
			if (state < SDK_STATE.READY && flag)
			{
				state = SDK_STATE.READY_CACHE;
			}
			return flag;
		}
		GPCLogs.Log("No cache found", GPCLogs.LogLevel.ALL_EVENTS);
		return false;
	}

	internal void WriteConfigToCache(GPCDownloader.MyConfig loadedConfig)
	{
		cache.WriteCurrentConfig(loadedConfig);
		GPCLogs.Log("Loaded JSON put in cache", GPCLogs.LogLevel.ALL_EVENTS);
	}

	internal void SetLoadedPlacements(List<GPCPlacement> loadedPlacements, bool fromServer)
	{
		if (fromServer && state == SDK_STATE.READY_CACHE)
		{
			return;
		}
		List<GPCPlacement> list = new List<GPCPlacement>();
		List<GPCPlacement> list2 = new List<GPCPlacement>();
		List<GPCPlacement> list3 = new List<GPCPlacement>();
		for (int i = 0; i < loadedPlacements.Count; i++)
		{
			GPCPlacement gPCPlacement = loadedPlacements[i];
			if (gPCPlacement.GetPlacementType() == GPCPlacement.GPCPlacementType.NATIVE)
			{
				list.Add(gPCPlacement);
			}
			else if (gPCPlacement.GetPlacementType() == GPCPlacement.GPCPlacementType.SQUARE)
			{
				list3.Add(gPCPlacement);
			}
			else
			{
				list2.Add(gPCPlacement);
			}
		}
		nativePlacements = list;
		fullscreenPlacements = list2;
		squarePlacements = list3;
	}

	internal void AddTrackingURLs(string impressionURL, string clickURL)
	{
		tracker.SetURLs(impressionURL, clickURL);
	}

	internal void HandleLoadingFailed()
	{
		if (state == SDK_STATE.LOADING)
		{
			state = SDK_STATE.READY;
		}
		if (!readySent && gpcdelegate != null)
		{
			readySent = true;
			gpcdelegate.SdkReady();
		}
	}

	internal void HandleLoadingEnd()
	{
		state = SDK_STATE.READY;
		if (!readySent && gpcdelegate != null)
		{
			readySent = true;
			gpcdelegate.SdkReady();
		}
	}

	internal void HandleClickedAd(GPCPlacement placement)
	{
		if (gpcdelegate != null)
		{
			gpcdelegate.DidClickOnAd(placement);
		}
		if (GoToStore(placement))
		{
			tracker.TrackClick(placement);
		}
	}

	public void HandleNativeClick(GPCPlacement.AppInfos appInfos)
	{
		GPCPlacement placement = GPCTools.FindPlacementsByInfos(nativePlacements, appInfos);
		if (gpcdelegate != null)
		{
			gpcdelegate.DidClickOnAd(placement);
		}
		if (GoToStore(placement))
		{
			tracker.TrackClick(placement);
		}
	}

	public void HandleVideoClick(GPCPlacement.SquareInfos appInfos)
	{
		GPCPlacement placement = GPCTools.FindPlacementsByInfos(squarePlacements, appInfos);
		if (gpcdelegate != null)
		{
			gpcdelegate.DidClickOnAd(placement);
		}
		if (GoToStore(placement))
		{
			tracker.TrackClick(placement);
		}
	}

	internal void HandleClosedAd(GPCPlacement placement)
	{
		if (gpcdelegate != null)
		{
			gpcdelegate.DidCloseAd(placement);
		}
	}

	public GPCPlacement CreateFullscreenPlacement(string name)
	{
		if (state == SDK_STATE.NONE)
		{
			GPCLogs.LogError("You have to call GPCManager.init before anything else");
			return null;
		}
		if (state == SDK_STATE.LOADING)
		{
			GPCLogs.LogError("Please wait for delegate.SdkReady() before creating placements");
			return null;
		}
		GPCPlacement gPCPlacement = null;
		bool flag = false;
		for (int i = 0; i < fullscreenPlacements.Count; i++)
		{
			GPCPlacement gPCPlacement2 = fullscreenPlacements[i];
			if (gPCPlacement2.GetName().Equals(name))
			{
				if (!flag && gpcdelegate != null)
				{
					flag = true;
					gPCPlacement2.SetResourceReadyCallback(gpcdelegate.PlacementReady);
				}
				imageDownloader.LoadResources(gPCPlacement2);
				if (gPCPlacement == null)
				{
					gPCPlacement = gPCPlacement2;
				}
			}
		}
		if (gPCPlacement == null)
		{
			GPCLogs.LogWarning("Fullscreen placement " + name + " doesn't exist (cross-promo unavailable)");
		}
		return gPCPlacement;
	}

	public GPCPlacement CreateNativePlacement(string name)
	{
		if (state == SDK_STATE.NONE)
		{
			GPCLogs.LogError("You have to call GPCManager.init before anything else");
			return null;
		}
		if (state == SDK_STATE.LOADING)
		{
			GPCLogs.LogError("Please wait for delegate.SdkReady() before creating placements");
			return null;
		}
		GPCPlacement gPCPlacement = null;
		for (int i = 0; i < nativePlacements.Count; i++)
		{
			GPCPlacement gPCPlacement2 = nativePlacements[i];
			if (gPCPlacement2.GetName().Equals(name))
			{
				imageDownloader.LoadResources(gPCPlacement2);
				if (gPCPlacement == null)
				{
					gPCPlacement = gPCPlacement2;
				}
			}
		}
		if (gPCPlacement == null)
		{
			GPCLogs.LogWarning("Native placement " + name + " doesn't exist (cross-promo unavailable)");
		}
		return gPCPlacement;
	}

	public GPCPlacement CreateSquareVideoPlacement(string name)
	{
		if (state == SDK_STATE.NONE)
		{
			GPCLogs.LogError("You have to call GPCManager.init before anything else");
			return null;
		}
		if (state == SDK_STATE.LOADING)
		{
			GPCLogs.LogError("Please wait for delegate.SdkReady() before creating placements");
			return null;
		}
		GPCPlacement gPCPlacement = null;
		for (int i = 0; i < squarePlacements.Count; i++)
		{
			GPCPlacement gPCPlacement2 = squarePlacements[i];
			if (gPCPlacement2.GetName().Equals(name))
			{
				gPCPlacement2.SetResourceReadyCallback(gpcdelegate.PlacementReady);
				imageDownloader.LoadResources(gPCPlacement2);
				if (gPCPlacement == null)
				{
					gPCPlacement = gPCPlacement2;
				}
			}
		}
		if (gPCPlacement == null)
		{
			GPCLogs.LogWarning("Square placement " + name + " doesn't exist (cross-promo unavailable)");
		}
		return gPCPlacement;
	}

	public bool ShowInterstitial(GPCPlacement placement)
	{
		if (placement == null)
		{
			GPCLogs.LogWarning("Invalid placement (cross-promo unavailable)");
			return false;
		}
		if (state == SDK_STATE.NONE)
		{
			GPCLogs.LogError("You have to call GPCManager.init before anything else");
			return false;
		}
		if (state == SDK_STATE.LOADING)
		{
			GPCLogs.LogError("Please wait for delegate.SdkReady() before showing interstitial");
			return false;
		}
		if (Application.internetReachability == NetworkReachability.NotReachable)
		{
			GPCLogs.LogError("Without Internet, an interstitial click would lead nowhere : cancel show");
			return false;
		}
		bool flag = false;
		bool flag2 = false;
		List<GPCPlacement> list = new List<GPCPlacement>();
		for (int i = 0; i < fullscreenPlacements.Count; i++)
		{
			GPCPlacement gPCPlacement = fullscreenPlacements[i];
			if (gPCPlacement.GetName().Equals(placement.GetName()))
			{
				if (gPCPlacement.AlreadySeen())
				{
					flag = true;
				}
				else if (gPCPlacement.IsReady())
				{
					list.Add(gPCPlacement);
				}
				else
				{
					flag2 = true;
				}
			}
		}
		if (list.Count <= 0)
		{
			if (!flag)
			{
				if (flag2)
				{
					GPCLogs.LogError("Cannot show placement " + placement.GetName() + " : no visual is ready");
					return false;
				}
				GPCLogs.LogError("Cannot show : unknown placement '" + placement.GetName() + "'");
				return false;
			}
			GPCLogs.Log("Refreshing all 'seen' flags for " + placement.GetName() + " placements", GPCLogs.LogLevel.SOME_EVENTS);
			for (int j = 0; j < fullscreenPlacements.Count; j++)
			{
				GPCPlacement gPCPlacement2 = fullscreenPlacements[j];
				if (gPCPlacement2.GetName().Equals(placement.GetName()))
				{
					gPCPlacement2.SetSeen(false);
					if (gPCPlacement2.IsReady())
					{
						list.Add(gPCPlacement2);
					}
				}
			}
		}
		GPCPlacement placementToShow = ChoosePlacement(list);
		if (gpcdelegate != null)
		{
			gpcdelegate.WillShowAd(placementToShow);
		}
		UnityAction didShowCallback = () =>
		{
			gpcdelegate.DidShowAd(placementToShow);
			tracker.TrackImpression(placementToShow);
		};
		return displayer.ShowPlacement(placementToShow, didShowCallback);
	}

	private GPCPlacement ChoosePlacement(List<GPCPlacement> possiblePlacements)
	{
		if (possiblePlacements == null || possiblePlacements.Count <= 0)
		{
			return null;
		}
		int index = Random.Range(0, possiblePlacements.Count);
		return possiblePlacements[index];
	}

	public void GetNativeInfos(GPCPlacement placement, int appCount, HandleNativesInfos callback)
	{
		if (placement == null)
		{
			GPCLogs.LogError("Invalid native placement");
			return;
		}
		if (state == SDK_STATE.NONE)
		{
			GPCLogs.LogError("You have to call GPCManager.init before anything else");
			return;
		}
		if (state == SDK_STATE.LOADING)
		{
			GPCLogs.LogError("Please wait for delegate.SdkReady() before using natives");
			return;
		}
		List<GPCPlacement> list = new List<GPCPlacement>();
		List<GPCPlacement> list2 = new List<GPCPlacement>();
		for (int i = 0; i < nativePlacements.Count; i++)
		{
			GPCPlacement gPCPlacement = nativePlacements[i];
			if (gPCPlacement.GetName().Equals(placement.GetName()))
			{
				if (gPCPlacement.IsReady())
				{
					list.Add(gPCPlacement);
				}
				else
				{
					list2.Add(gPCPlacement);
				}
			}
		}
		if (list.Count >= appCount)
		{
			List<GPCPlacement> list3 = ChooseNativePlacements(list, appCount);
			foreach (GPCPlacement item in list3)
			{
				tracker.TrackImpression(item);
				item.SetSeen(true);
			}
			callback(placement, GetInfoList(list3));
			return;
		}
		pendingNativeAskedCount = appCount;
		pendingNativeCount = list.Count;
		pendingNativeCallback = callback;
		pendingNativePlacement = placement;
		foreach (GPCPlacement item2 in list2)
		{
			item2.SetResourceReadyCallback(HandleNativeReady);
		}
	}

	private List<GPCPlacement> ChooseNativePlacements(List<GPCPlacement> possiblePlacements, int appCount)
	{
		List<GPCPlacement> list = new List<GPCPlacement>();
		List<GPCPlacement> list2 = new List<GPCPlacement>();
		List<GPCPlacement> list3 = new List<GPCPlacement>();
		for (int i = 0; i < possiblePlacements.Count; i++)
		{
			if (possiblePlacements[i].AlreadySeen())
			{
				list3.Add(possiblePlacements[i]);
			}
			else
			{
				list2.Add(possiblePlacements[i]);
			}
		}
		int num = Mathf.Min(list2.Count, appCount);
		for (int j = 0; j < num; j++)
		{
			int index = Random.Range(0, list2.Count);
			list.Add(list2[index]);
			list2.RemoveRange(index, 1);
		}
		if (list.Count < appCount)
		{
			for (int k = 0; k < list.Count; k++)
			{
				list[k].SetSeen(false);
			}
			int num2 = Mathf.Min(list3.Count, appCount - list.Count);
			for (int l = 0; l < num2; l++)
			{
				int index2 = Random.Range(0, list3.Count);
				list.Add(list3[index2]);
				list3.RemoveRange(index2, 1);
			}
		}
		return list;
	}

	private void HandleNativeReady(GPCPlacement nativePlacement)
	{
		pendingNativeCount++;
		if (pendingNativeCount != pendingNativeAskedCount || pendingNativeCallback == null)
		{
			return;
		}
		GPCLogs.Log("At least enough natives should be ready", GPCLogs.LogLevel.FEW_EVENTS);
		List<GPCPlacement> list = new List<GPCPlacement>();
		for (int i = 0; i < nativePlacements.Count; i++)
		{
			GPCPlacement gPCPlacement = nativePlacements[i];
			if (gPCPlacement.GetName().Equals(pendingNativePlacement.GetName()) && gPCPlacement.IsReady())
			{
				list.Add(gPCPlacement);
			}
		}
		List<GPCPlacement> list2 = ChooseNativePlacements(list, pendingNativeAskedCount);
		foreach (GPCPlacement item in list2)
		{
			tracker.TrackImpression(item);
			item.SetSeen(true);
		}
		pendingNativeCallback(pendingNativePlacement, GetInfoList(list));
		pendingNativeCallback = null;
		pendingNativePlacement = null;
	}

	public GPCPlacement.SquareInfos GetSquareVideoInfos(GPCPlacement placement)
	{
		if (placement == null)
		{
			GPCLogs.LogError("Invalid native placement");
			return null;
		}
		if (state == SDK_STATE.NONE)
		{
			GPCLogs.LogError("You have to call GPCManager.init before anything else");
			return null;
		}
		if (state == SDK_STATE.LOADING)
		{
			GPCLogs.LogError("Please wait for delegate.SdkReady() before using natives");
			return null;
		}
		bool flag = false;
		bool flag2 = false;
		List<GPCPlacement> list = new List<GPCPlacement>();
		for (int i = 0; i < squarePlacements.Count; i++)
		{
			GPCPlacement gPCPlacement = squarePlacements[i];
			if (gPCPlacement.GetName().Equals(placement.GetName()))
			{
				if (gPCPlacement.AlreadySeen())
				{
					flag = true;
				}
				else if (gPCPlacement.IsReady())
				{
					list.Add(gPCPlacement);
				}
				else
				{
					flag2 = true;
				}
			}
		}
		if (list.Count <= 0)
		{
			if (!flag)
			{
				if (flag2)
				{
					GPCLogs.LogError("Cannot show placement " + placement.GetName() + " : no visual is ready");
					return null;
				}
				GPCLogs.LogError("Cannot show : unknown placement '" + placement.GetName() + "'");
				return null;
			}
			GPCLogs.Log("Refreshing all 'seen' flags for " + placement.GetName() + " placements", GPCLogs.LogLevel.SOME_EVENTS);
			for (int j = 0; j < squarePlacements.Count; j++)
			{
				GPCPlacement gPCPlacement2 = squarePlacements[j];
				if (gPCPlacement2.GetName().Equals(placement.GetName()))
				{
					gPCPlacement2.SetSeen(false);
					if (gPCPlacement2.IsReady())
					{
						list.Add(gPCPlacement2);
					}
				}
			}
		}
		GPCPlacement gPCPlacement3 = ChoosePlacement(list);
		if (gpcdelegate != null)
		{
			gpcdelegate.WillShowAd(gPCPlacement3);
		}
		tracker.TrackImpression(gPCPlacement3);
		gPCPlacement3.SetSeen(true);
		return gPCPlacement3.GetSquareInfos();
	}

	private List<GPCPlacement.AppInfos> GetInfoList(List<GPCPlacement> placementList)
	{
		List<GPCPlacement.AppInfos> list = new List<GPCPlacement.AppInfos>();
		foreach (GPCPlacement placement in placementList)
		{
			list.Add(placement.GetAppInfos(true));
		}
		return list;
	}

	public bool IsReady()
	{
		return state >= SDK_STATE.READY_CACHE;
	}

	internal bool GoToStore(GPCPlacement placement)
	{
		if (placement == null || placement.GetAppInfos(false) == null)
		{
			GPCLogs.LogError("Could not open store");
			return false;
		}
		GPCLogs.Log("Go To Store : " + placement.GetAppInfos(false).title + " ; ID " + placement.GetAppInfos(false).storeId, GPCLogs.LogLevel.ALL_EVENTS);
		appstoreHandler.openAppInStore(placement.GetAppInfos(false).storeId);
		return true;
	}
}
