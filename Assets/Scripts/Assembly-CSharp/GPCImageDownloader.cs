using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

internal class GPCImageDownloader : MonoBehaviour
{
	private delegate void DownloadDelegate(string assetPath);

	private class LoadingInfos
	{
		public string url;

		public List<DownloadDelegate> callbacks;

		public bool video;

		public bool icon;

		public int attempts;

		public LoadingInfos(string u, bool v, bool i, DownloadDelegate l)
		{
			url = u;
			video = v;
			icon = i;
			attempts = 0;
			callbacks = new List<DownloadDelegate>();
			AddCallback(l);
		}

		public void AddCallback(DownloadDelegate l)
		{
			callbacks.Add(l);
		}
	}

	private List<LoadingInfos> currentLoadings = new List<LoadingInfos>();

	internal void LoadResources(GPCPlacement placement)
	{
		Load(new LoadingInfos(placement.GetIconURL(), false, true, placement.SetIcon));
		if (placement.HasVideo())
		{
			Load(new LoadingInfos(placement.GetVideoURL(), true, false, placement.SetVideo));
			return;
		}
		if (placement.HasPortraitImage())
		{
			Load(new LoadingInfos(placement.GetPortraitURL(), false, false, placement.SetPortrait));
		}
		if (placement.HasLandscapeImage())
		{
			Load(new LoadingInfos(placement.GetLandscapeURL(), false, false, placement.SetLandscape));
		}
	}

	private void Load(LoadingInfos infos)
	{
		foreach (LoadingInfos currentLoading in currentLoadings)
		{
			if (currentLoading.url.Equals(infos.url))
			{
				currentLoading.AddCallback(infos.callbacks[0]);
				return;
			}
		}
		currentLoadings.Add(infos);
		StartCoroutine(DownloadAsset(infos));
	}

	private void Reload(LoadingInfos infos)
	{
		StartCoroutine(DownloadAsset(infos));
	}

	private IEnumerator DownloadAsset(LoadingInfos assetInfos)
	{
		string filename = ((!assetInfos.icon && !assetInfos.video) ? Path.GetFileName(assetInfos.url) : GPCTools.FilenameFromURL(assetInfos.url));
		if (assetInfos.attempts == 0 && File.Exists(filename))
		{
			foreach (DownloadDelegate callback in assetInfos.callbacks)
			{
				callback(filename);
			}
			assetInfos.callbacks.Clear();
			currentLoadings.Remove(assetInfos);
			GPCLogs.Log("Resource already in cache, no download", GPCLogs.LogLevel.ALL_EVENTS);
			yield break;
		}
		UnityWebRequest www = ((!assetInfos.video) ? UnityWebRequestTexture.GetTexture(assetInfos.url) : UnityWebRequest.Get(assetInfos.url));
		www.disposeDownloadHandlerOnDispose = false;
		www.chunkedTransfer = true;
		yield return www.SendWebRequest();
		try
		{
			if (www.error == null || www.error.Equals(string.Empty))
			{
				if (assetInfos.icon || assetInfos.video)
				{
					File.WriteAllBytes(filename, www.downloadHandler.data);
				}
				else
				{
					base.gameObject.GetComponent<GPCDisplayer>().PutInCache(filename, ((DownloadHandlerTexture)www.downloadHandler).texture);
				}
				foreach (DownloadDelegate callback2 in assetInfos.callbacks)
				{
					callback2(filename);
				}
				currentLoadings.Remove(assetInfos);
			}
			else
			{
				assetInfos.attempts++;
				yield return new WaitForSeconds(2 * assetInfos.attempts);
				Reload(assetInfos);
			}
		}
		finally
		{
			www.Dispose();
		}
	}
}
