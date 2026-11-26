using System.Collections;
using DG.Tweening;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
	[SerializeField]
	private bool usePortraitFraming;

	private Camera m_camera;

	[SerializeField]
	private Ball m_ball;

	[SerializeField]
	private float m_ballStartHeight;

	[SerializeField]
	private Transform m_cameraPivot;

	private bool canZoom = true;

	[Header("Zoom")]
	[SerializeField]
	[Range(0.01f, 1f)]
	private float m_zoomSpeed = 0.9f;

	private float m_baseZoomSpeed;

	[SerializeField]
	private float m_minOrthographicSize = 5f;

	[SerializeField]
	private float m_maxOrthographicSize = 15f;

	[SerializeField]
	private float m_minHeightForDezoom = 5f;

	[SerializeField]
	private float m_ortographicSizePerHeight;

	private bool canMove = true;

	private bool m_followBall = true;

	private bool m_useTeeFraming = true;

	[Header("Position")]
	[SerializeField]
	[Range(0.01f, 1f)]
	private float m_translationSpeed;

	private float m_baseTranslationSpeed;

	[SerializeField]
	[Range(0.01f, 1f)]
	private float m_rotationSpeed;

	[SerializeField]
	private float m_cameraHeightStart = 500f;

	[SerializeField]
	private float m_cameraHeightGame = 498f;

	private float m_shotZoomDelta;

	private Tween m_shotZoomTween;

	private bool m_swingPullbackActive;

	private float m_flightStartHeight;
	private float m_previousFlightHeight;
	private float m_descentZoomLead;

	private float m_targetPerfectYDelta;

	private float m_cameraHeight;

	private Vector3 m_targetPosition;

	private const float TallPortraitAspect = 768f / 1663f;
	private const float CompactPortraitAspect = 9f / 16f;
	private const float TallPortraitTeeScreenShift = 0.09f;
	private const float CompactPortraitTeeScreenShift = 0.058f;
	private const float FairwayRestViewportY = 0.38f;
	private const float FairwayHighViewportY = 2f / 3f;
	private const float FairwayRiseForHighFraming = 34f;
	private const float SwingSubjectScale = 0.86f;
	private const float SwingPullbackDuration = 1f;
	private const float SwingFlightBlendDuration = 0.25f;
	private const float DescentLookAheadSeconds = 0.12f;
	private const float DescentLeadSmoothingSeconds = 0.08f;
	private const float MaximumDescentLeadFraction = 0.25f;
	private const float LandscapePuttAspect = 16f / 9f;
	private const float GreenFramingPadding = 1.1f;
	private const float GreenFocusWidthFraction = 0.80f;
	private const float GreenFocusHeightFraction = 0.42f;
	private const float GreenFocusViewportY = 0.52f;
	private const float MinimumGreenFocusHalfHeight = 1.7f;
	private float greenWidth;
	private Vector2 m_greenCenter;
	private Bounds m_greenFocus;
	private bool m_hasGreenFocus;
	private float m_greenViewAspect;

	private bool IsPortraitFraming => usePortraitFraming && m_camera.aspect < 1f;

	public float targetOrthographicSize { get; private set; }

	public float GreenPuttOrthographicSize => IsPortraitFraming && greenWidth > 0f
		? GetGreenOrthographicSize(greenWidth, LandscapePuttAspect)
		: targetOrthographicSize;

	public float targetAngle { get; private set; }

	public float currentAngle { get; private set; }

	private void Awake()
	{
		m_camera = Camera.main;
		m_baseTranslationSpeed = m_translationSpeed;
		m_baseZoomSpeed = m_zoomSpeed;
	}

	private void Start()
	{
		ComputeCameraZoom();
		m_camera.orthographicSize = targetOrthographicSize;
		m_cameraHeight = m_cameraHeightStart;
		m_ballStartHeight = m_ball.height;
		if (IsPortraitFraming)
		{
			ComputeCameraPosition();
			m_camera.transform.localPosition = m_targetPosition;
		}
	}

	public void StartGame()
	{
		m_cameraHeight = m_cameraHeightGame;
		m_followBall = true;
		m_useTeeFraming = false;
		m_flightStartHeight = m_ball.height;
		m_previousFlightHeight = m_flightStartHeight;
		m_descentZoomLead = 0f;
		if (m_swingPullbackActive)
		{
			m_swingPullbackActive = false;
			AnimateShotZoom(0f, SwingFlightBlendDuration, Ease.OutQuad);
		}
	}

	private void OnDisable()
	{
		ClearShotZoom();
	}

	private void FixedUpdate()
	{
		if (canZoom)
		{
			if (m_followBall)
			{
				ComputeCameraZoom();
			}
			else if (usePortraitFraming && greenWidth > 0f && !Mathf.Approximately(m_greenViewAspect, m_camera.aspect))
			{
				UpdateGreenFraming();
			}
		}

		if (canMove)
		{
			if (m_followBall)
			{
				ComputeCameraPosition();
			}
			currentAngle = Mathf.Lerp(currentAngle, targetAngle, m_rotationSpeed);
			m_cameraPivot.rotation = Quaternion.Euler(0f, 0f, currentAngle);
			m_camera.transform.localPosition = Vector3.Lerp(m_camera.transform.localPosition, m_targetPosition, m_translationSpeed);
		}
		if (canZoom)
		{
			m_camera.orthographicSize = Mathf.Lerp(m_camera.orthographicSize, targetOrthographicSize, m_zoomSpeed);
		}
	}

	public void SetTargetAngle(float angle)
	{
		if (m_followBall)
		{
			targetAngle = angle;
		}
	}

	private void ComputeCameraZoom()
	{
		float height = m_ball.height;
		float size = GetBaseOrthographicSize(height);
		if (IsPortraitFraming && !m_useTeeFraming && m_ball.IsFairwayFlight)
		{
			float heightVelocity = (height - m_previousFlightHeight) / Time.fixedDeltaTime;
			float predictedHeight = height + Mathf.Min(heightVelocity, 0f) * DescentLookAheadSeconds;
			float maximumLead = (size - GetPortraitMinimumSize()) * MaximumDescentLeadFraction;
			float lead = Mathf.Min(size - GetBaseOrthographicSize(predictedHeight), maximumLead);
			float blend = 1f - Mathf.Exp(-Time.fixedDeltaTime / DescentLeadSmoothingSeconds);
			m_descentZoomLead = Mathf.Min(Mathf.Lerp(m_descentZoomLead, lead, blend), maximumLead);
			size -= m_descentZoomLead;
		}
		else
		{
			m_descentZoomLead = 0f;
		}
		m_previousFlightHeight = height;
		targetOrthographicSize = size + m_shotZoomDelta;
	}

	private float GetPortraitMinimumSize()
	{
		return m_minOrthographicSize / m_camera.aspect;
	}

	private float GetBaseOrthographicSize(float height)
	{
		float heightAboveZoomThreshold = Mathf.Max((height - m_ballStartHeight) * 1.1f - m_minHeightForDezoom, 0f);
		float size = Mathf.Clamp(m_minOrthographicSize + heightAboveZoomThreshold * m_ortographicSizePerHeight, m_minOrthographicSize, m_maxOrthographicSize);
		if (IsPortraitFraming)
		{
			// Give the golfer and the start of the flight enough horizontal room.
			size = Mathf.Max(size, GetPortraitMinimumSize());
		}
		return size;
	}

	public void BeginTeeSwingPullback()
	{
		if (!IsPortraitFraming)
		{
			return;
		}

		m_swingPullbackActive = true;
		float openingSize = GetBaseOrthographicSize(m_ball.height);
		AnimateShotZoom(openingSize / SwingSubjectScale - openingSize, SwingPullbackDuration, Ease.OutCubic);
	}

	public void SetPerfectZoomDelta(float delta, float duration)
	{
		m_swingPullbackActive = false;
		if (!IsPortraitFraming)
		{
			m_shotZoomDelta = 0f;
		}
		AnimateShotZoom(delta, duration, Ease.OutQuad);
	}

	private void AnimateShotZoom(float delta, float duration, Ease ease)
	{
		m_shotZoomTween?.Kill();
		m_shotZoomTween = DOTween.To(SetZoomDelta, m_shotZoomDelta, delta, duration).SetEase(ease);
	}

	private void SetZoomDelta(float value)
	{
		m_shotZoomDelta = value;
	}

	private void ClearShotZoom()
	{
		m_shotZoomTween?.Kill();
		m_shotZoomTween = null;
		m_shotZoomDelta = 0f;
		m_swingPullbackActive = false;
		m_descentZoomLead = 0f;
	}

	private void ComputeCameraPosition()
	{
		if (IsPortraitFraming)
		{
			Vector3 ballInView = WorldToTargetView(m_ball.transform.position);
			float halfHeight = targetOrthographicSize;
			float halfWidth = halfHeight * m_camera.aspect;
			float perfectOffset = Mathf.Clamp(m_targetPerfectYDelta, -halfHeight * 0.18f, halfHeight * 0.18f);
			float ballViewportY = FairwayRestViewportY;
			float teeOffset = 0f;
			if (m_useTeeFraming)
			{
				// Keep the ball clear of the swing prompt on shorter portrait screens.
				float compactness = Mathf.InverseLerp(TallPortraitAspect, CompactPortraitAspect, m_camera.aspect);
				float framingOffset = 2f * halfHeight * Mathf.Lerp(TallPortraitTeeScreenShift, CompactPortraitTeeScreenShift, compactness);
				// Let the perfect-shot offset take over without pushing the tee farther down.
				teeOffset = Mathf.Max(0f, framingOffset - Mathf.Max(0f, perfectOffset));
			}
			else if (m_ball.IsFairwayFlight)
			{
				float rise = m_ball.height - m_flightStartHeight;
				float progress = Mathf.Clamp01(rise / FairwayRiseForHighFraming);
				ballViewportY = Mathf.SmoothStep(FairwayRestViewportY, FairwayHighViewportY, progress);
			}
			float framingOffsetY = (0.5f - ballViewportY) * 2f * halfHeight;
			m_targetPosition = new Vector3(ballInView.x + halfWidth * 0.16f,
				ballInView.y + framingOffsetY + teeOffset + perfectOffset, m_camera.transform.localPosition.z);
			return;
		}
		float num = m_cameraHeight + Mathf.Max(m_ball.height, m_ballStartHeight) / 2f;
		m_targetPosition = new Vector3(num - m_cameraHeight - 1.7f, num + m_targetPerfectYDelta, m_camera.transform.localPosition.z);
	}

	public void SetPerfectYDelta(float delta, float duration)
	{
		float targetPerfectYDelta = m_targetPerfectYDelta;
		DOTween.To(SetYDelta, targetPerfectYDelta, delta, duration).SetEase(Ease.OutQuad);
	}

	private void SetYDelta(float value)
	{
		m_targetPerfectYDelta = value;
	}

	public void ResetGame()
	{
		m_followBall = false;
		m_zoomSpeed = m_baseZoomSpeed;
		m_translationSpeed = m_baseTranslationSpeed;
		m_cameraHeight = m_cameraHeightStart;
		greenWidth = 0f;
		m_hasGreenFocus = false;
		m_ball.SetGreenPresentation(false);
		targetOrthographicSize = IsPortraitFraming ? GetPortraitMinimumSize() : m_minOrthographicSize;
		targetAngle = 0f;
		ClearShotZoom();
		m_targetPerfectYDelta = 0f;
	}

	public void SetStartView()
	{
		StartCoroutine(WaitFollowBall());
	}

	private IEnumerator WaitFollowBall()
	{
		yield return new WaitForSeconds(0.2f);
		m_useTeeFraming = true;
		m_followBall = true;
	}

	public void SetGreenView(Vector2 position, float angle, float width, Transform golfer, Transform hole)
	{
		ClearShotZoom();
		m_followBall = false;
		targetAngle = angle;
		greenWidth = width;
		m_greenCenter = position;
		m_hasGreenFocus = usePortraitFraming && golfer != null && hole != null;
		if (m_hasGreenFocus)
		{
			m_greenFocus = new Bounds(WorldToTargetView(m_ball.transform.position), Vector3.zero);
			IncludeGreenSubject(golfer);
			IncludeGreenSubject(hole);
		}
		UpdateGreenFraming();
	}

	private void IncludeGreenSubject(Transform subject)
	{
		m_greenFocus.Encapsulate(WorldToTargetView(subject.position));
		foreach (SpriteRenderer spriteRenderer in subject.GetComponentsInChildren<SpriteRenderer>())
		{
			if (!spriteRenderer.enabled || spriteRenderer.sprite == null)
			{
				continue;
			}
			Bounds bounds = spriteRenderer.bounds;
			Vector3 min = bounds.min;
			Vector3 max = bounds.max;
			m_greenFocus.Encapsulate(WorldToTargetView(min));
			m_greenFocus.Encapsulate(WorldToTargetView(max));
			m_greenFocus.Encapsulate(WorldToTargetView(new Vector3(min.x, max.y, min.z)));
			m_greenFocus.Encapsulate(WorldToTargetView(new Vector3(max.x, min.y, max.z)));
		}
	}

	private void UpdateGreenFraming()
	{
		m_greenViewAspect = m_camera.aspect;
		m_zoomSpeed = m_baseZoomSpeed * 0.3f;
		bool closeUp = IsPortraitFraming && m_hasGreenFocus;
		m_translationSpeed = m_baseTranslationSpeed * (closeUp ? 0.30f : 0.10f);
		m_ball.SetGreenPresentation(closeUp);
		float cameraZ = m_camera.transform.localPosition.z;
		if (closeUp)
		{
			Vector3 extents = m_greenFocus.extents;
			float fitWidth = extents.x / (m_greenViewAspect * GreenFocusWidthFraction);
			float fitHeight = extents.y / GreenFocusHeightFraction;
			targetOrthographicSize = Mathf.Max(MinimumGreenFocusHalfHeight, Mathf.Max(fitWidth, fitHeight));
			Vector3 center = m_greenFocus.center;
			float verticalOffset = (GreenFocusViewportY - 0.5f) * 2f * targetOrthographicSize;
			m_targetPosition = new Vector3(center.x, center.y - verticalOffset, cameraZ);
			return;
		}

		targetOrthographicSize = GetGreenOrthographicSize(greenWidth, m_greenViewAspect);
		if (IsPortraitFraming)
		{
			Vector3 greenInView = WorldToTargetView(m_greenCenter);
			m_targetPosition = new Vector3(greenInView.x, greenInView.y + greenWidth * 0.05f, cameraZ);
		}
		else
		{
			m_targetPosition = new Vector3(0f, m_cameraHeight + 2f, cameraZ);
		}
	}

	private Vector3 WorldToTargetView(Vector3 position)
	{
		return Quaternion.Inverse(Quaternion.Euler(0f, 0f, targetAngle)) * (position - m_cameraPivot.position);
	}

	private static float GetGreenOrthographicSize(float width, float aspect)
	{
		return width * 0.5f * GreenFramingPadding / aspect;
	}

	public void StopFollowingBall()
	{
		canMove = false;
		canZoom = false;
		m_useTeeFraming = false;
		ClearShotZoom();
	}

	public void StartFollowingBall()
	{
		canMove = true;
		canZoom = true;
	}
}
