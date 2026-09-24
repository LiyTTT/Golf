using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.Video;

internal class GPCDisplayer : MonoBehaviour
{
	private class TextureLoadingData
	{
		public RawImage destination;

		public GPCPlacement placement;

		public UnityAction didShowCallback;

		public byte[] texture;
	}

	private GameObject fullscreenPanelPrefab;

	private GameObject fullscreenVideoPrefab;

	private GameObject GPCCanvas;

	private GameObject currentPanel;

	private GPCPlacement currentPlacement;

	private const float CanvasResolutionW = 768f;

	private const float CanvasResolutionH = 1024f;

	private float canvasScalerRatio = 1f;

	private Vector2 screenSize;

	private float RealCanvasWidth;

	private float RealCanvasHeight;

	private Dictionary<string, Texture2D> buffer;

	public void OnEnable()
	{
		buffer = new Dictionary<string, Texture2D>();
		PrepareCanvas();
		RectTransform component = GPCCanvas.GetComponent<RectTransform>();
		float num = 768f / screenSize.x;
		float num2 = 1024f / screenSize.y;
		canvasScalerRatio = Mathf.Sqrt(num * num2);
		GPCLogs.Log("CanvasScaler ratio is " + canvasScalerRatio, GPCLogs.LogLevel.ALL_EVENTS);
		CheckWidthHeight(false);
		fullscreenPanelPrefab = Resources.Load("Prefabs/PanelFullscreen") as GameObject;
		fullscreenVideoPrefab = Resources.Load("Prefabs/PanelFullscreenVideo") as GameObject;
		GPCLogs.Log("GPCdisplayer is ready " + (fullscreenPanelPrefab != null), GPCLogs.LogLevel.ALL_EVENTS);
	}

	internal void PutInCache(string filename, Texture2D toCache)
	{
		if (!(toCache == null) && !buffer.ContainsKey(filename))
		{
			buffer.Add(filename, toCache);
		}
	}

	private void CheckWidthHeight(bool shouldRefreshCanvasResolution)
	{
		if (GPCTools.IsLandscape())
		{
			RealCanvasWidth = canvasScalerRatio * screenSize.y;
			RealCanvasHeight = canvasScalerRatio * screenSize.x;
		}
		else
		{
			RealCanvasWidth = canvasScalerRatio * screenSize.x;
			RealCanvasHeight = canvasScalerRatio * screenSize.y;
		}
		GPCLogs.Log("Real canvas size (landscape " + GPCTools.IsLandscape() + ") is " + RealCanvasWidth + "x" + RealCanvasHeight, GPCLogs.LogLevel.ALL_EVENTS);
		if (shouldRefreshCanvasResolution)
		{
			if (GPCTools.IsLandscape())
			{
				GPCCanvas.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1024f, 768f);
			}
			else
			{
				GPCCanvas.GetComponent<CanvasScaler>().referenceResolution = new Vector2(768f, 1024f);
			}
		}
	}

	private void PrepareCanvas()
	{
		GPCCanvas = new GameObject();
		GPCCanvas.name = "GPCCanvas";
		GPCCanvas.layer = 5;
		Object.DontDestroyOnLoad(GPCCanvas);
		GPCCanvas.AddComponent<RectTransform>();
		RectTransform component = GPCCanvas.GetComponent<RectTransform>();
		component.position = new Vector3(0f, 0f, 0f);
		GPCCanvas.AddComponent<Canvas>();
		Canvas component2 = GPCCanvas.GetComponent<Canvas>();
		component2.renderMode = RenderMode.ScreenSpaceCamera;
		component2.sortingOrder = 1;
		if (!GPCTools.IsLandscape())
		{
			screenSize = new Vector2(component.rect.width, component.rect.height);
		}
		else
		{
			screenSize = new Vector2(component.rect.height, component.rect.width);
		}
		GPCCanvas.AddComponent<CanvasScaler>();
		CanvasScaler component3 = GPCCanvas.GetComponent<CanvasScaler>();
		component3.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		component3.referenceResolution = new Vector2(768f, 1024f);
		component3.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
		component3.matchWidthOrHeight = 0.5f;
		GPCCanvas.AddComponent<GraphicRaycaster>();
		GPCOrientation gPCOrientation = GPCCanvas.AddComponent<GPCOrientation>();
		gPCOrientation.Init(HandleRotation);
	}

	private void HandleRotation()
	{
		CheckWidthHeight(true);
		if (currentPanel != null && currentPlacement != null)
		{
			if (currentPlacement.GetVideoPath() != null)
			{
				RectTransform component = currentPanel.transform.GetChild(0).GetComponent<RectTransform>();
				VideoPlayer componentInChildren = currentPanel.GetComponentInChildren<VideoPlayer>();
				Vector2 vector = new Vector2(componentInChildren.texture.width, componentInChildren.texture.height);
				float a = RealCanvasWidth / vector.x;
				float b = RealCanvasHeight / vector.y;
				float num = Mathf.Min(a, b);
				component.anchorMin = new Vector2(0.5f, 0.5f);
				component.anchorMax = new Vector2(0.5f, 0.5f);
				component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, vector.x * num);
				component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, vector.y * num);
			}
			else
			{
				Object.Destroy(currentPanel);
				ShowPlacement(currentPlacement, null);
			}
		}
	}

	public bool ShowPlacement(GPCPlacement placement, UnityAction didShowCallback)
	{
		if (placement == null)
		{
			return false;
		}
		switch (placement.GetPlacementType())
		{
		case GPCPlacement.GPCPlacementType.EMBED:
			return ShowEmbedPlacement(placement, didShowCallback);
		case GPCPlacement.GPCPlacementType.APP_PAGE:
			return ShowAppPagePlacement(placement, didShowCallback);
		default:
			return ShowFullscreenPlacement(placement, didShowCallback);
		}
	}

	private bool ShowFullscreenPlacement(GPCPlacement placement, UnityAction didShowCallback)
	{
		if (placement.GetVideoPath() == null)
		{
			return ShowFullscreenInterstitial(placement, didShowCallback);
		}
		return ShowFullscreenVideo(placement, didShowCallback);
	}

	private bool ShowFullscreenInterstitial(GPCPlacement placement, UnityAction didShowCallback)
	{
		GPCLogs.Log("Show fullscreen interstitial " + placement.GetName() + ", ID " + placement.GetID(), GPCLogs.LogLevel.FEW_EVENTS);
		DisplayFullscreenInterstitial(placement, didShowCallback);
		return true;
	}

	private void DisplayFullscreenInterstitial(GPCPlacement placement, UnityAction didShowCallback)
	{
		GameObject gameObject = Object.Instantiate(fullscreenPanelPrefab);
		RawImage component = gameObject.transform.GetChild(0).GetComponent<RawImage>();
		bool flag = GPCTools.IsLandscape();
		gameObject.transform.SetParent(GPCCanvas.transform, false);
		gameObject.GetComponent<RectTransform>().localPosition = new Vector3(0f, 0f, 0f);
		GPCPanelClicks component2 = gameObject.GetComponent<GPCPanelClicks>();
		component2.SetOnAdClickListener(GetAdClickDelegate(placement));
		component2.SetOnVoidClickListener(GetVoidClickDelegate(placement));
		currentPanel = gameObject;
		currentPlacement = placement;
		TextureLoadingData textureLoadingData = new TextureLoadingData();
		textureLoadingData.destination = component;
		textureLoadingData.placement = placement;
		textureLoadingData.didShowCallback = didShowCallback;
		string filename = ((!flag || !textureLoadingData.placement.HasLandscapeImage()) ? textureLoadingData.placement.GetPortrait() : textureLoadingData.placement.GetLandscape());
		TextureLoadingEnded(textureLoadingData, filename);
	}

	private void TextureLoadingEnded(TextureLoadingData data, string filename)
	{
		if (!(data.destination == null))
		{
			if (data.destination.texture == null)
			{
				data.destination.texture = new Texture2D(1, 1);
			}
			data.destination.texture = buffer[filename];
			data.destination.color = Color.white;
			float a = RealCanvasWidth / (float)data.destination.texture.width;
			float b = RealCanvasHeight / (float)data.destination.texture.height;
			float num = Mathf.Min(a, b);
			RectTransform component = data.destination.GetComponent<RectTransform>();
			component.anchorMin = new Vector2(0.5f, 0.5f);
			component.anchorMax = new Vector2(0.5f, 0.5f);
			component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, (float)data.destination.texture.width * num);
			component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, (float)data.destination.texture.height * num);
			data.placement.SetSeen(true);
			if (data.didShowCallback != null)
			{
				data.didShowCallback();
			}
		}
	}

	private bool ShowFullscreenVideo(GPCPlacement placement, UnityAction didShowCallback)
	{
		GPCLogs.Log("Show fullscreen video " + placement.GetName() + ", ID " + placement.GetID(), GPCLogs.LogLevel.FEW_EVENTS);
		StartCoroutine(PlayFullscreenVideo(placement, didShowCallback));
		return true;
	}

	private IEnumerator PlayFullscreenVideo(GPCPlacement placement, UnityAction didShowCallback)
	{
		if (fullscreenVideoPrefab == null)
		{
			fullscreenVideoPrefab = Resources.Load("Prefabs/PanelFullscreenVideo") as GameObject;
		}
		GameObject panel = Object.Instantiate(fullscreenVideoPrefab);
		panel.transform.SetParent(GPCCanvas.transform, false);
		RectTransform pictureRect = panel.transform.GetChild(0).GetComponent<RectTransform>();
		RawImage image = pictureRect.gameObject.GetComponent<RawImage>();
		VideoPlayer videoPlayer = pictureRect.gameObject.GetComponent<VideoPlayer>();
		AudioSource audioSource = base.gameObject.AddComponent<AudioSource>();
		videoPlayer.EnableAudioTrack(0, true);
		videoPlayer.SetTargetAudioSource(0, audioSource);
		videoPlayer.url = placement.GetVideoPath();
		videoPlayer.Prepare();
		while (videoPlayer != null && !videoPlayer.isPrepared)
		{
			yield return null;
		}
		if (!(videoPlayer == null))
		{
			Vector2 videoSize = new Vector2(videoPlayer.texture.width, videoPlayer.texture.height);
			float xRatio = RealCanvasWidth / videoSize.x;
			float yRatio = RealCanvasHeight / videoSize.y;
			float ratio = Mathf.Min(xRatio, yRatio);
			pictureRect.anchorMin = new Vector2(0.5f, 0.5f);
			pictureRect.anchorMax = new Vector2(0.5f, 0.5f);
			pictureRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, videoSize.x * ratio);
			pictureRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, videoSize.y * ratio);
			panel.GetComponent<RectTransform>().localPosition = new Vector3(0f, 0f, 0f);
			GPCPanelClicks panelClicks = panel.GetComponent<GPCPanelClicks>();
			panelClicks.SetOnAdClickListener(GetAdClickDelegate(placement));
			panelClicks.SetOnVoidClickListener(GetVoidClickDelegate(placement));
			image.texture = videoPlayer.texture;
			image.color = Color.white;
			currentPanel = panel;
			currentPlacement = placement;
			videoPlayer.Play();
			audioSource.Play();
			StartCoroutine(WaitForVideoEnd(videoPlayer, panel));
			placement.SetSeen(true);
			if (didShowCallback != null)
			{
				didShowCallback();
			}
		}
	}

	private bool ShowAppPagePlacement(GPCPlacement placement, UnityAction didShowCallback)
	{
		GPCLogs.Log("Show app_page " + placement.GetName(), GPCLogs.LogLevel.FEW_EVENTS);
		if (GPCTools.IsLandscape())
		{
		}
		placement.SetSeen(true);
		return true;
	}

	private bool ShowEmbedPlacement(GPCPlacement placement, UnityAction didShowCallback)
	{
		GPCLogs.Log("Show embed " + placement.GetName(), GPCLogs.LogLevel.FEW_EVENTS);
		if (GPCTools.IsLandscape())
		{
		}
		placement.SetSeen(true);
		return true;
	}

	private GPCPanelClicks.AdClickBehaviour GetAdClickDelegate(GPCPlacement placement)
	{
		return () =>
		{
			GPCLogs.Log("Click on Ad", GPCLogs.LogLevel.SOME_EVENTS);
			GPCManager component = base.gameObject.GetComponent<GPCManager>();
			component.HandleClickedAd(placement);
			component.GoToStore(placement);
		};
	}

	private GPCPanelClicks.VoidClickBehaviour GetVoidClickDelegate(GPCPlacement placement)
	{
		return () =>
		{
			GPCLogs.Log("Click on Close/Overlay", GPCLogs.LogLevel.SOME_EVENTS);
			GPCManager component = base.gameObject.GetComponent<GPCManager>();
			component.HandleClosedAd(placement);
		};
	}

	private IEnumerator WaitForVideoEnd(VideoPlayer currentVideo, GameObject panel)
	{
		while (currentVideo != null && (currentVideo.frameCount == 0 || !currentVideo.frameCount.Equals((ulong)currentVideo.frame)))
		{
			yield return null;
		}
		currentPanel = null;
		currentPlacement = null;
		GPCLogs.Log("Video ended", GPCLogs.LogLevel.ALL_EVENTS);
		Object.Destroy(panel);
	}
}
