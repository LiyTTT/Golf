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

	private static ScreenOrientation lastOrientation = ScreenOrientation.AutoRotation;

	private static Vector2 lastResolution = Vector2.zero;

	private static Rect lastSafeArea;

	private static Vector2 wantedReferenceResolution = new Vector2(4800f, 3600f);

	private static Camera wantedCanvasCamera;

	[SerializeField]
	private bool useSceneReferenceResolution;

	private Canvas canvas;

	private CanvasScaler scaler;

	private RectTransform rectTransform;

	private RectTransform safeAreaTransform;

	public static bool isLandscape { get; private set; }

	private void Awake()
	{
		canvas = GetComponent<Canvas>();
		scaler = GetComponent<CanvasScaler>();
		rectTransform = GetComponent<RectTransform>();
		UpdateReferenceResolution();
		UpdateCanvasCamera();
		safeAreaTransform = transform.Find("SafeArea") as RectTransform;
	}

	private void OnEnable()
	{
		if (helpers.Count == 0)
		{
			lastOrientation = Screen.orientation;
			lastResolution = new Vector2(Screen.width, Screen.height);
			lastSafeArea = Screen.safeArea;
			isLandscape = Screen.width > Screen.height;
		}
		helpers.Add(this);
		ApplySafeArea();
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

		ScreenOrientation orientation = Screen.orientation;
		Vector2 resolution = new Vector2(Screen.width, Screen.height);
		Rect safeArea = Screen.safeArea;
		bool resolutionChanged = resolution != lastResolution;
		bool orientationChanged = orientation != lastOrientation;
		if (safeArea != lastSafeArea || resolutionChanged || orientationChanged)
		{
			lastSafeArea = safeArea;
			lastResolution = resolution;
			lastOrientation = orientation;
			isLandscape = resolution.x > resolution.y;
			for (int i = 0; i < helpers.Count; i++)
			{
				helpers[i].ApplySafeArea();
			}
		}
		if (orientationChanged)
		{
			onOrientationChange.Invoke();
		}
		if (resolutionChanged)
		{
			onResolutionChange.Invoke();
		}
	}

	private void ApplySafeArea()
	{
		Rect viewport = canvas.pixelRect;
		if (safeAreaTransform == null || viewport.width <= 0f || viewport.height <= 0f)
		{
			return;
		}
		Rect safeArea = Screen.safeArea;
		safeAreaTransform.anchorMin = new Vector2(
			Mathf.Clamp01((safeArea.xMin - viewport.xMin) / viewport.width),
			Mathf.Clamp01((safeArea.yMin - viewport.yMin) / viewport.height));
		safeAreaTransform.anchorMax = new Vector2(
			Mathf.Clamp01((safeArea.xMax - viewport.xMin) / viewport.width),
			Mathf.Clamp01((safeArea.yMax - viewport.yMin) / viewport.height));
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
		if (!useSceneReferenceResolution && scaler != null && scaler.referenceResolution != wantedReferenceResolution)
		{
			scaler.referenceResolution = wantedReferenceResolution;
		}
	}

	private void OnDisable()
	{
		helpers.Remove(this);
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
