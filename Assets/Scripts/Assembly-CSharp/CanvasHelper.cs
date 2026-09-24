using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas))]
public class CanvasHelper : MonoBehaviour
{
	public static UnityEvent onOrientationChange = new UnityEvent();

	public static UnityEvent onResolutionChange = new UnityEvent();

	private static List<CanvasHelper> helpers = new List<CanvasHelper>();

	private static bool screenChangeVarsInitialized = false;

	private static ScreenOrientation lastOrientation = ScreenOrientation.AutoRotation;

	private static Vector2 lastResolution = Vector2.zero;

	private static Vector2 lastSafeArea = Vector2.zero;

	private static Vector2 wantedReferenceResolution = new Vector2(4800f, 3600f);

	private static Camera wantedCanvasCamera;

	private Canvas canvas;

	private CanvasScaler scaler;

	private RectTransform rectTransform;

	private RectTransform safeAreaTransform;

	public static bool isLandscape { get; private set; }

	private void Awake()
	{
		if (!helpers.Contains(this))
		{
			helpers.Add(this);
		}
		canvas = GetComponent<Canvas>();
		scaler = GetComponent<CanvasScaler>();
		rectTransform = GetComponent<RectTransform>();
		UpdateReferenceResolution();
		UpdateCanvasCamera();
		safeAreaTransform = base.transform.Find("SafeArea") as RectTransform;
		if (!screenChangeVarsInitialized)
		{
			lastOrientation = Screen.orientation;
			lastResolution.x = Screen.width;
			lastResolution.y = Screen.height;
			lastSafeArea = Screen.safeArea.size;
			screenChangeVarsInitialized = true;
		}
	}

	private void Start()
	{
		ApplySafeArea();
	}

	private void Update()
	{
		if (helpers[0] != this)
		{
			return;
		}
		if (Application.isMobilePlatform)
		{
			if (Screen.orientation != lastOrientation)
			{
				OrientationChanged();
			}
			if (Screen.safeArea.size != lastSafeArea)
			{
				SafeAreaChanged();
			}
		}
		else if ((float)Screen.width != lastResolution.x || (float)Screen.height != lastResolution.y)
		{
			ResolutionChanged();
		}
	}

	private void ApplySafeArea()
	{
		if (!(safeAreaTransform == null))
		{
			Rect safeArea = Screen.safeArea;
			Vector2 position = safeArea.position;
			Vector2 anchorMax = safeArea.position + safeArea.size;
			position.x /= canvas.pixelRect.width;
			position.y /= canvas.pixelRect.height;
			anchorMax.x /= canvas.pixelRect.width;
			anchorMax.y /= canvas.pixelRect.height;
			safeAreaTransform.anchorMin = position;
			safeAreaTransform.anchorMax = anchorMax;
		}
	}

	private void UpdateCanvasCamera()
	{
		if (canvas.worldCamera == null && wantedCanvasCamera != null)
		{
			canvas.worldCamera = wantedCanvasCamera;
		}
	}

	private void UpdateReferenceResolution()
	{
		if (scaler.referenceResolution != wantedReferenceResolution)
		{
			scaler.referenceResolution = wantedReferenceResolution;
		}
	}

	private void OnDestroy()
	{
		if (helpers != null && helpers.Contains(this))
		{
			helpers.Remove(this);
		}
	}

	private static void OrientationChanged()
	{
		lastOrientation = Screen.orientation;
		lastResolution.x = Screen.width;
		lastResolution.y = Screen.height;
		isLandscape = lastOrientation == ScreenOrientation.LandscapeLeft || lastOrientation == ScreenOrientation.LandscapeRight || lastOrientation == ScreenOrientation.LandscapeLeft;
		onOrientationChange.Invoke();
	}

	private static void ResolutionChanged()
	{
		if (lastResolution.x != (float)Screen.width || lastResolution.y != (float)Screen.height)
		{
			lastResolution.x = Screen.width;
			lastResolution.y = Screen.height;
			isLandscape = Screen.width > Screen.height;
			onResolutionChange.Invoke();
		}
	}

	private static void SafeAreaChanged()
	{
		if (!(lastSafeArea == Screen.safeArea.size))
		{
			lastSafeArea = Screen.safeArea.size;
			for (int i = 0; i < helpers.Count; i++)
			{
				helpers[i].ApplySafeArea();
			}
		}
	}

	public static void SetAllCanvasCamera(Camera cam)
	{
		if (!(wantedCanvasCamera == cam))
		{
			wantedCanvasCamera = cam;
			for (int i = 0; i < helpers.Count; i++)
			{
				helpers[i].UpdateCanvasCamera();
			}
		}
	}

	public static void SetAllReferenceResolutions(Vector2 newReferenceResolution)
	{
		if (!(wantedReferenceResolution == newReferenceResolution))
		{
			wantedReferenceResolution = newReferenceResolution;
			for (int i = 0; i < helpers.Count; i++)
			{
				helpers[i].UpdateReferenceResolution();
			}
		}
	}

	public static Vector2 CanvasSize()
	{
		return helpers[0].rectTransform.sizeDelta;
	}

	public static Vector2 SafeAreaSize()
	{
		for (int i = 0; i < helpers.Count; i++)
		{
			if (helpers[i].safeAreaTransform != null)
			{
				return helpers[i].safeAreaTransform.sizeDelta;
			}
		}
		return CanvasSize();
	}

	public static Vector2 GetReferenceResolution()
	{
		return wantedReferenceResolution;
	}
}
