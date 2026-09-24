using System.Collections;
using DG.Tweening;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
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

	private float m_targetPerfectZoomDelta;

	private float m_targetPerfectYDelta;

	private float m_cameraHeight;

	private Vector3 m_targetPosition;

	public float targetOrthographicSize { get; private set; }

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
	}

	public void StartGame()
	{
		m_cameraHeight = m_cameraHeightGame;
		m_followBall = true;
	}

	private void FixedUpdate()
	{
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
			if (m_followBall)
			{
				ComputeCameraZoom();
			}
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
		targetOrthographicSize = Mathf.Max((m_ball.height - m_ballStartHeight) * 1.1f - m_minHeightForDezoom, 0f) * m_ortographicSizePerHeight + m_minOrthographicSize;
		targetOrthographicSize = Mathf.Clamp(targetOrthographicSize, m_minOrthographicSize, m_maxOrthographicSize);
		targetOrthographicSize += m_targetPerfectZoomDelta;
	}

	public void SetPerfectZoomDelta(float delta, float duration)
	{
		DOTween.To(SetZoomDelta, 0f, delta, duration).SetEase(Ease.OutQuad);
	}

	private void SetZoomDelta(float value)
	{
		m_targetPerfectZoomDelta = value;
	}

	private void ComputeCameraPosition()
	{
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
		targetOrthographicSize = m_minOrthographicSize;
		targetAngle = 0f;
		m_targetPerfectZoomDelta = 0f;
		m_targetPerfectYDelta = 0f;
	}

	public void SetStartView()
	{
		StartCoroutine(WaitFollowBall());
	}

	private IEnumerator WaitFollowBall()
	{
		yield return new WaitForSeconds(0.2f);
		m_followBall = true;
	}

	public void SetGreenView(Vector2 position, float angle, float width)
	{
		m_zoomSpeed *= 0.3f;
		m_translationSpeed *= 0.1f;
		m_followBall = false;
		m_targetPosition = new Vector3(0f, m_cameraHeight + 2f, m_camera.transform.localPosition.z);
		targetAngle = angle;
		targetOrthographicSize = width / 2f * ((float)m_camera.scaledPixelHeight / (float)m_camera.scaledPixelWidth);
		targetOrthographicSize += targetOrthographicSize * 0.1f;
	}

	public void StopFollowingBall()
	{
		canMove = false;
		canZoom = false;
	}

	public void StartFollowingBall()
	{
		canMove = true;
		canZoom = true;
	}
}
