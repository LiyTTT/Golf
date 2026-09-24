using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class ExampleAppScript : MonoBehaviour
{
	public GPCManager crosspromo;

	private ExampleAdsDelegate myDelegate;

	private List<GPCPlacement> myNativePlacements;

	private List<GPCPlacement> myFullscreenPlacements;

	private List<GPCPlacement> mySquareVideoPlacements;

	public Image nativeIcon;

	public Text nativeTitle;

	public Text nativeDescription;

	public Image leftNativeIcon;

	public Text leftNativeTitle;

	public Image centerNativeIcon;

	public Text centerNativeTitle;

	public Image rightNativeIcon;

	public Text rightNativeTitle;

	public Image readyIndicator;

	public Button squareGroup;

	public Text squareTitle;

	public Text squareAppName;

	public Text squareButton;

	public VideoPlayer squareVideo;

	public GameObject squareExclamation;

	private void Awake()
	{
		myNativePlacements = new List<GPCPlacement>();
		myFullscreenPlacements = new List<GPCPlacement>();
		mySquareVideoPlacements = new List<GPCPlacement>();
		GPCLogs.SetLevel(GPCLogs.LogLevel.ALL_EVENTS);
		ExampleAdsDelegate userDelegate = new ExampleAdsDelegate(this);
		crosspromo.Init(userDelegate);
	}

	public void CreatePlacements()
	{
		string[] array = new string[2] { "homescreen", "endgame" };
		string[] array2 = new string[4] { "appstart", "gamestart", "newgame", "gameend" };
		string[] array3 = new string[1] { "homescreen_square" };
		foreach (string text in array)
		{
			GPCPlacement gPCPlacement = crosspromo.CreateNativePlacement(text);
			if (gPCPlacement != null)
			{
				myNativePlacements.Add(gPCPlacement);
			}
		}
		foreach (string text2 in array2)
		{
			GPCPlacement gPCPlacement2 = crosspromo.CreateFullscreenPlacement(text2);
			if (gPCPlacement2 != null)
			{
				myFullscreenPlacements.Add(gPCPlacement2);
			}
		}
		foreach (string text3 in array3)
		{
			GPCPlacement gPCPlacement3 = crosspromo.CreateSquareVideoPlacement(text3);
			if (gPCPlacement3 != null)
			{
				mySquareVideoPlacements.Add(gPCPlacement3);
			}
		}
		readyIndicator.color = new Color(0f, 1f, 0f);
	}

	public void onFullscreenClick(string placementName)
	{
		for (int i = 0; i < myFullscreenPlacements.Count; i++)
		{
			if (myFullscreenPlacements[i].GetName().Equals(placementName))
			{
				crosspromo.ShowInterstitial(myFullscreenPlacements[i]);
				break;
			}
		}
	}

	public void onNativeClick(string placementName)
	{
		for (int i = 0; i < myNativePlacements.Count; i++)
		{
			if (myNativePlacements[i].GetName().Equals(placementName))
			{
				ShowNativeBanner(myNativePlacements[i]);
				break;
			}
		}
	}

	private void ShowNativeBanner(GPCPlacement nativePlacement)
	{
		crosspromo.GetNativeInfos(nativePlacement, 1, (GPCPlacement askedPlacement, List<GPCPlacement.AppInfos> appInfos) =>
		{
			nativeIcon.GetComponent<Button>().onClick.RemoveAllListeners();
			nativeIcon.GetComponent<Button>().onClick.AddListener(() =>
			{
				crosspromo.HandleNativeClick(appInfos[0]);
			});
			nativeIcon.sprite = appInfos[0].icon;
			nativeTitle.text = appInfos[0].title;
			nativeDescription.text = appInfos[0].description;
		});
	}

	public void onMultipleNativeClick(string placementName)
	{
		int nativeCount = 3;
		for (int i = 0; i < myNativePlacements.Count; i++)
		{
			if (myNativePlacements[i].GetName().Equals(placementName))
			{
				ShowNativeBanners(myNativePlacements[i], nativeCount);
				break;
			}
		}
	}

	private void ShowNativeBanners(GPCPlacement nativePlacement, int nativeCount)
	{
		crosspromo.GetNativeInfos(nativePlacement, nativeCount, (GPCPlacement askedPlacement, List<GPCPlacement.AppInfos> appInfos) =>
		{
			leftNativeIcon.sprite = appInfos[0].icon;
			leftNativeTitle.text = appInfos[0].title;
			leftNativeIcon.GetComponent<Button>().onClick.RemoveAllListeners();
			leftNativeIcon.GetComponent<Button>().onClick.AddListener(() =>
			{
				crosspromo.HandleNativeClick(appInfos[0]);
			});
			if (appInfos.Count >= 1)
			{
				centerNativeIcon.sprite = appInfos[1].icon;
				centerNativeTitle.text = appInfos[1].title;
				centerNativeIcon.GetComponent<Button>().onClick.RemoveAllListeners();
				centerNativeIcon.GetComponent<Button>().onClick.AddListener(() =>
				{
					crosspromo.HandleNativeClick(appInfos[1]);
				});
			}
			if (appInfos.Count >= 2)
			{
				rightNativeIcon.sprite = appInfos[2].icon;
				rightNativeTitle.text = appInfos[2].title;
				rightNativeIcon.GetComponent<Button>().onClick.RemoveAllListeners();
				rightNativeIcon.GetComponent<Button>().onClick.AddListener(() =>
				{
					crosspromo.HandleNativeClick(appInfos[2]);
				});
			}
		});
	}

	public void OnSquareVideoClick(string placementName)
	{
		for (int i = 0; i < mySquareVideoPlacements.Count; i++)
		{
			if (mySquareVideoPlacements[i].GetName().Equals(placementName))
			{
				ShowSquareVideo(mySquareVideoPlacements[i]);
				break;
			}
		}
	}

	private void ShowSquareVideo(GPCPlacement squarePlacement)
	{
		GPCPlacement.SquareInfos squareInfos = crosspromo.GetSquareVideoInfos(squarePlacement);
		if (squareInfos != null)
		{
			squareTitle.text = squareInfos.title;
			squareAppName.text = squareInfos.app_name;
			squareButton.text = squareInfos.button;
			squareExclamation.SetActive(squareInfos.exclamation);
			squareGroup.onClick.RemoveAllListeners();
			squareGroup.onClick.AddListener(() =>
			{
				crosspromo.HandleVideoClick(squareInfos);
			});
			StartCoroutine(PlayVideo(squareInfos));
		}
	}

	private IEnumerator PlayVideo(GPCPlacement.SquareInfos squareInfos)
	{
		RawImage image = squareVideo.GetComponent<RawImage>();
		AudioSource audioSource = squareVideo.GetComponent<AudioSource>();
		squareVideo.EnableAudioTrack(0, true);
		squareVideo.SetTargetAudioSource(0, audioSource);
		squareVideo.url = squareInfos.video_url;
		squareVideo.Prepare();
		while (squareVideo != null && !squareVideo.isPrepared)
		{
			yield return null;
		}
		if (!(squareVideo == null))
		{
			image.texture = squareVideo.texture;
			image.color = Color.white;
			squareVideo.Play();
			audioSource.Play();
		}
	}
}
