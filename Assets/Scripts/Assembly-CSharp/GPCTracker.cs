using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

internal class GPCTracker : MonoBehaviour
{
	private string impressionURL;

	private string clickURL;

	private GPCDownloader downloader;

	private List<int> retryImpressionIDs;

	private void OnEnable()
	{
		retryImpressionIDs = new List<int>();
	}

	public void SetURLs(string impression, string click)
	{
		impressionURL = impression;
		clickURL = click;
		downloader = base.gameObject.GetComponent<GPCDownloader>();
	}

	public void TrackClick(GPCPlacement placement)
	{
		string url = clickURL;
		List<int> list = new List<int>();
		Dictionary<string, string> commonBody = downloader.GetCommonBody();
		WWWForm wWWForm = new WWWForm();
		foreach (KeyValuePair<string, string> item in commonBody)
		{
			wWWForm.AddField(item.Key, item.Value);
		}
		wWWForm.AddField("placementId", placement.GetID());
		list.Add(placement.GetID());
		GPCLogs.Log("Track click for placement " + placement.GetName(), GPCLogs.LogLevel.ALL_EVENTS);
		StartCoroutine(SendClickRequest(url, wWWForm));
		if (placement.GetTrackLink() != null && !placement.GetTrackLink().Equals("null") && !placement.GetTrackLink().Equals(string.Empty))
		{
			StartCoroutine(SendClickTrackRequest(placement.GetTrackLink()));
		}
	}

	private IEnumerator SendClickRequest(string url, WWWForm body)
	{
		using (UnityWebRequest www = UnityWebRequest.Post(url, body))
		{
			www.chunkedTransfer = false;
			yield return www.SendWebRequest();
			if (www.isNetworkError || www.isHttpError)
			{
				GPCLogs.LogError("Error " + www.responseCode + " : " + www.error);
			}
			else
			{
				string text = www.downloadHandler.text;
				if (text.Contains("\"success\":true"))
				{
					GPCLogs.Log("Click request worked", GPCLogs.LogLevel.ALL_EVENTS);
				}
				else
				{
					GPCLogs.LogError("Click request failed");
				}
			}
		}
	}

	private IEnumerator SendClickTrackRequest(string url)
	{
		url = url + "?remote_click_id=" + GPCTools.GetUDID();
		using (UnityWebRequest www = UnityWebRequest.Get(url))
		{
			www.chunkedTransfer = false;
			yield return www.SendWebRequest();
			if (www.isNetworkError || www.isHttpError)
			{
				GPCLogs.LogError("Error " + www.responseCode + " : " + www.error);
			}
			else
			{
				GPCLogs.Log("Click tracking worked", GPCLogs.LogLevel.ALL_EVENTS);
			}
		}
	}

	public void TrackImpression(GPCPlacement placement)
	{
		TrackImpressions(new List<GPCPlacement> { placement });
	}

	private void TrackImpressions(List<GPCPlacement> placements)
	{
		if (placements == null || placements.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < placements.Count; i++)
		{
			GPCPlacement gPCPlacement = placements[i];
			if (gPCPlacement.GetImpressionLink() != null && !gPCPlacement.GetImpressionLink().Equals("null") && !gPCPlacement.GetImpressionLink().Equals(string.Empty))
			{
				StartCoroutine(SendImpressionTrackRequest(gPCPlacement.GetImpressionLink()));
			}
		}
		string url = impressionURL;
		List<int> list = new List<int>();
		Dictionary<string, string> commonBody = downloader.GetCommonBody();
		WWWForm wWWForm = new WWWForm();
		foreach (KeyValuePair<string, string> item in commonBody)
		{
			wWWForm.AddField(item.Key, item.Value);
		}
		for (int j = 0; j < placements.Count; j++)
		{
			wWWForm.AddField("placementIds[" + j + "]", placements[j].GetID());
			list.Add(placements[j].GetID());
		}
		for (int k = 0; k < retryImpressionIDs.Count; k++)
		{
			wWWForm.AddField("placementIds[" + k + "]", retryImpressionIDs[k]);
			list.Add(retryImpressionIDs[k]);
		}
		GPCLogs.Log("Track impression of " + placements.Count + " placements", GPCLogs.LogLevel.ALL_EVENTS);
		StartCoroutine(SendImpressionRequest(url, wWWForm, list));
	}

	private IEnumerator SendImpressionRequest(string url, WWWForm body, List<int> placementIDs)
	{
		using (UnityWebRequest www = UnityWebRequest.Post(url, body))
		{
			www.chunkedTransfer = false;
			yield return www.SendWebRequest();
			if (www.isNetworkError || www.isHttpError)
			{
				GPCLogs.LogError(www.error);
				retryImpressionIDs = placementIDs;
				yield break;
			}
			string text = www.downloadHandler.text;
			if (text.Contains("\"success\":true"))
			{
				GPCLogs.Log("Impression tracking worked", GPCLogs.LogLevel.ALL_EVENTS);
				retryImpressionIDs.Clear();
			}
			else
			{
				GPCLogs.LogError("Impression tracking failed");
				retryImpressionIDs = placementIDs;
			}
		}
	}

	private IEnumerator SendImpressionTrackRequest(string url)
	{
		using (UnityWebRequest www = UnityWebRequest.Get(url))
		{
			www.chunkedTransfer = false;
			yield return www.SendWebRequest();
			if (www.isNetworkError || www.isHttpError)
			{
				GPCLogs.LogError("Error " + www.responseCode + " : " + www.error);
			}
			else
			{
				GPCLogs.Log("Click tracking worked", GPCLogs.LogLevel.ALL_EVENTS);
			}
		}
	}
}
