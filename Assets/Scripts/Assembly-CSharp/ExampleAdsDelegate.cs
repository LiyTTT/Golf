using UnityEngine;

public class ExampleAdsDelegate : GPCManager.GPCDelegate
{
	private ExampleAppScript appRef;

	public ExampleAdsDelegate(ExampleAppScript app)
	{
		appRef = app;
	}

	public void SdkReady()
	{
		appRef.CreatePlacements();
	}

	public void PlacementReady(GPCPlacement readyPlacement)
	{
		Debug.Log("Placement " + readyPlacement.GetName() + " is ready");
	}

	public void WillShowAd(GPCPlacement placement)
	{
		Debug.Log("Ad " + placement.GetName() + " will be displayed");
	}

	public void DidShowAd(GPCPlacement placement)
	{
		Debug.Log("Ad " + placement.GetName() + " is displayed");
	}

	public void DidClickOnAd(GPCPlacement placement)
	{
		Debug.Log("User clicked on ad " + placement.GetName());
	}

	public void DidCloseAd(GPCPlacement placement)
	{
		Debug.Log("User cancelled ad " + placement.GetName());
	}
}
