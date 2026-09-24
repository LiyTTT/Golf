using System;
using System.Collections;
using Game;
using PaperPlaneTools;
using UnityEngine;

/// <summary>
/// Originally fetched A/B test + ads remote config from greenpandagames.com.
/// Remote endpoint is dead; kept as a no-op so InitScene can continue immediately.
/// </summary>
public class GreenPandaRemoteData : MonoBehaviour
{
	public RateBoxPrefabScript ratebox;

	public string url = "http://greenpandagames.com/ad/ios/gpp/golf_orbit.json";

	public Action onDataLoaded;

	public void RetrieveData()
	{
		StartCoroutine(FinishImmediately());
	}

	private IEnumerator FinishImmediately()
	{
		yield return null;
		if (onDataLoaded != null)
		{
			onDataLoaded();
		}
	}
}
