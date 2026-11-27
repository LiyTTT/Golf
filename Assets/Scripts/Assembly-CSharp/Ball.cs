using System;
using DG.Tweening;
using Game;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Ball : MonoBehaviour
{
	private const float MinimumGreenBallPixels = 16f;
	private const float MinimumFlightBallPixels = 14f;
	private const float PortraitReferenceWidth = 768f;
	private const float PortraitFlightHeightScaleMultiplier = 0.25f;
	private const float TrailHeadToBallDiameter = 0.9f;
	private const float MinimumDistantTrailPixels = 2f;
	private const float DistantTrailBodyPosition = 0.12f;

	public enum State
	{
		NONE = 0,
		ON_GREEN = 1,
		ON_FAIR = 2,
		ON_WATER = 3
	}

	[SerializeField]
	private TrailRenderer m_trailRenderer;

	private AnimationCurve m_trailWidthCurve;
	private AnimationCurve m_distantTrailWidthCurve;
	private float m_trailHeadCurveWidth;
	private float m_trailBodyCurveWidth;
	private bool m_usesDistantTrailWidth;

	[SerializeField]
	private SpriteRenderer m_renderer;

	private bool m_playing;

	private bool m_isInWater;

	private bool m_isOnGreen;

	private bool m_wasOnGreen;

	private bool m_isPerfect;

	private Vector2 m_gravityCenter;

	private Vector2 m_up;

	private float m_planetRadius;

	[SerializeField]
	private FeedbackManager feedback;

	public Rigidbody2D rigidbody;

	public Collider2D collider;

	public bool isPlayingOrbitShot;

	[SerializeField]
	private float m_sizePerHeight;

	[SerializeField]
	private float m_minHeightForSizeUpdate;

	[SerializeField]
	[Tooltip("Restore portrait ball scaling and minimum on-screen size in flight.")]
	private bool m_compensatePortraitFlightBallSize;

	private float m_touchGreenTime;

	private GreenMesh m_green;

	private ContactPoint2D[] landContact = new ContactPoint2D[10];

	public Action onStop;

	public Action<GreenMesh> onGreen;

	public Action<float> onStopInHole;

	public Action<WorldElement.WorldElementType> onLand;

	private float m_baseAngularDrag;

	[SerializeField]
	private float m_stopOnGreenVelocity = 10f;

	private Vector3 m_baseScale;

	private bool m_greenPresentation;

	private Camera m_mainCamera;

	private Tween m_timeScaleTween;

	private Tween m_fixedTimeScaleTween;

	[SerializeField]
	private AudioSource m_hitGrassSound;

	[SerializeField]
	private AudioSource m_hitWaterSound;

	[SerializeField]
	private AudioSource m_hitBirdSound;

	[SerializeField]
	private AudioSource m_hitObstacleSound;

	[SerializeField]
	private AudioSource m_enterHoleSound;

	[SerializeField]
	private AudioSource m_explodeObstacleSound;

	private float m_stopedTimer;

	public bool useGravity { get; set; }

	public float height
	{
		get
		{
			return (rigidbody.position - m_gravityCenter).magnitude - m_planetRadius;
		}
	}

	public bool isInWater
	{
		get
		{
			return m_isInWater;
		}
	}

	public bool isOnGreen
	{
		get
		{
			return m_isOnGreen;
		}
	}

	internal bool IsFairwayFlight => m_playing && !m_wasOnGreen && !m_isInWater && !isPlayingOrbitShot;

	private void Awake()
	{
		rigidbody = GetComponent<Rigidbody2D>();
		m_baseAngularDrag = rigidbody.angularDrag;
	}

	private void Start()
	{
		m_mainCamera = Camera.main;
		m_trailWidthCurve = m_trailRenderer.widthCurve;
		m_trailHeadCurveWidth = m_trailWidthCurve.Evaluate(0f);
		m_trailBodyCurveWidth = m_trailWidthCurve.Evaluate(DistantTrailBodyPosition);
		ResetBall();
		m_baseScale = m_renderer.transform.localScale;
	}

	public void Setup(float planetRadius)
	{
		m_planetRadius = planetRadius;
	}

	public void ResetBall()
	{
		SetGreenPresentation(false);
		isPlayingOrbitShot = false;
		m_playing = false;
		m_wasOnGreen = false;
		m_isInWater = false;
		m_isOnGreen = false;
		m_isPerfect = false;
		useGravity = true;
		rigidbody.drag = 0f;
		rigidbody.gameObject.layer = 0;
		rigidbody.velocity = Vector2.zero;
		rigidbody.rotation = 0f;
		rigidbody.angularVelocity = 0f;
		rigidbody.angularDrag = m_baseAngularDrag;
	}

	public void Play(bool isPerfect)
	{
		m_playing = true;
		m_isPerfect = isPerfect;
	}

	private void FixedUpdate()
	{
		m_up = (rigidbody.position - m_gravityCenter).normalized;
		if (useGravity)
		{
			if (!isInWater)
			{
				int contacts = rigidbody.GetContacts(landContact);
				if (m_playing && contacts > 0 && Vector2.Angle(landContact[0].normal, m_up) < 5f)
				{
					if (!m_isOnGreen)
					{
						rigidbody.angularDrag += 0.1f;
						rigidbody.drag += 0.1f;
					}
					else
					{
						rigidbody.angularDrag += 0.05f;
						rigidbody.drag += 0.05f;
					}
				}
				else
				{
					rigidbody.angularDrag = 1f;
					rigidbody.drag = 0f;
				}
			}
			if (m_playing && rigidbody.velocity.magnitude < 0.04f && rigidbody.IsTouchingLayers())
			{
				m_stopedTimer += Time.fixedDeltaTime;
				if (m_stopedTimer > 0.4f)
				{
					rigidbody.velocity = Vector2.zero;
					rigidbody.angularVelocity = 0f;
					if (m_isOnGreen || m_wasOnGreen)
					{
						StopInGreen();
					}
					else
					{
						Stop();
					}
				}
				else
				{
					rigidbody.AddForce(m_up * Physics2D.gravity.y * rigidbody.mass * Mathf.Max(1f, height / 10f));
				}
			}
			else
			{
				if (m_stopedTimer > 0f)
				{
					m_stopedTimer -= Time.fixedDeltaTime;
				}
				rigidbody.AddForce(m_up * Physics2D.gravity.y * rigidbody.mass * Mathf.Max(1f, height / 10f));
			}
		}
		float heightScale = Mathf.Max(height - m_minHeightForSizeUpdate, 0f) * m_sizePerHeight;
		float trailWidth = 0.15f + 0.15f * heightScale;
		bool portraitFlight = !m_greenPresentation && IsFairwayFlight
			&& m_mainCamera != null && m_mainCamera.orthographic && m_mainCamera.aspect < 1f;
		if (!m_greenPresentation)
		{
			Vector3 ballScale = m_baseScale;
			if (portraitFlight)
			{
				if (m_compensatePortraitFlightBallSize)
				{
					ballScale += Vector3.one * (heightScale * PortraitFlightHeightScaleMultiplier);
				}
				Vector2 worldBallSize = GetWorldBallSize(ballScale);
				if (m_compensatePortraitFlightBallSize)
				{
					float visibilityScale = GetMinimumScreenSizeScale(worldBallSize, MinimumFlightBallPixels);
					ballScale *= visibilityScale;
					worldBallSize *= visibilityScale;
				}
				float visibleDiameter = Mathf.Min(worldBallSize.x, worldBallSize.y);
				if (visibleDiameter > Mathf.Epsilon && m_trailHeadCurveWidth > Mathf.Epsilon)
				{
					trailWidth = Mathf.Min(trailWidth, visibleDiameter * TrailHeadToBallDiameter / m_trailHeadCurveWidth);
				}
			}
			else
			{
				ballScale += Vector3.one * heightScale;
			}
			m_renderer.transform.localScale = ballScale;
		}
		UpdateTrailWidth(trailWidth, portraitFlight);
	}

	private void UpdateTrailWidth(float regularWidth, bool portraitFlight)
	{
		float width = regularWidth;
		if (portraitFlight && m_mainCamera.pixelHeight > 0 && m_trailBodyCurveWidth > Mathf.Epsilon)
		{
			float minimumPixels = MinimumDistantTrailPixels * m_mainCamera.pixelWidth / PortraitReferenceWidth;
			float minimumWorldWidth = minimumPixels * (2f * m_mainCamera.orthographicSize) / m_mainCamera.pixelHeight;
			width = Mathf.Max(regularWidth, minimumWorldWidth / m_trailBodyCurveWidth);
		}

		if (width > regularWidth)
		{
			SetDistantTrailHead(m_trailHeadCurveWidth * regularWidth / width);
		}
		else if (m_usesDistantTrailWidth)
		{
			m_trailRenderer.widthCurve = m_trailWidthCurve;
			m_usesDistantTrailWidth = false;
		}
		m_trailRenderer.widthMultiplier = width;
	}

	private void SetDistantTrailHead(float headWidth)
	{
		// Widen the trail behind the ball without widening the point that touches it.
		if (m_distantTrailWidthCurve == null)
		{
			m_distantTrailWidthCurve = new AnimationCurve(m_trailWidthCurve.keys);
			const float step = 0.001f;
			float bodySlope = (m_trailWidthCurve.Evaluate(DistantTrailBodyPosition + step)
				- m_trailWidthCurve.Evaluate(DistantTrailBodyPosition - step)) / (2f * step);
			m_distantTrailWidthCurve.AddKey(new Keyframe(DistantTrailBodyPosition, m_trailBodyCurveWidth, bodySlope, bodySlope));
		}
		Keyframe head = m_distantTrailWidthCurve[0];
		if (!m_usesDistantTrailWidth || !Mathf.Approximately(head.value, headWidth))
		{
			head.value = headWidth;
			m_distantTrailWidthCurve.MoveKey(0, head);
			m_trailRenderer.widthCurve = m_distantTrailWidthCurve;
			m_usesDistantTrailWidth = true;
		}
	}

	internal void SetGreenPresentation(bool enabled)
	{
		if (m_greenPresentation && !enabled)
		{
			m_renderer.transform.localScale = m_baseScale;
		}
		m_greenPresentation = enabled;
	}

	private void LateUpdate()
	{
		if (m_greenPresentation)
		{
			float scale = GetMinimumScreenSizeScale(GetWorldBallSize(m_baseScale), MinimumGreenBallPixels);
			m_renderer.transform.localScale = m_baseScale * scale;
		}
	}

	private Vector2 GetWorldBallSize(Vector3 ballScale)
	{
		if (m_renderer.sprite == null)
		{
			return Vector2.zero;
		}
		Transform rendererTransform = m_renderer.transform;
		Vector3 parentScale = rendererTransform.parent != null ? rendererTransform.parent.lossyScale : Vector3.one;
		Vector3 spriteSize = m_renderer.sprite.bounds.size;
		return new Vector2(
			Mathf.Abs(spriteSize.x * parentScale.x * ballScale.x),
			Mathf.Abs(spriteSize.y * parentScale.y * ballScale.y));
	}

	private float GetMinimumScreenSizeScale(Vector2 worldBallSize, float referencePixels)
	{
		float worldDiameter = Mathf.Max(worldBallSize.x, worldBallSize.y);
		if (worldDiameter <= Mathf.Epsilon || m_mainCamera == null || m_mainCamera.pixelHeight <= 0)
		{
			return 1f;
		}
		float minimumPixels = referencePixels * m_mainCamera.pixelWidth / PortraitReferenceWidth;
		float currentPixels = worldDiameter * m_mainCamera.pixelHeight / (2f * m_mainCamera.orthographicSize);
		return Mathf.Max(1f, minimumPixels / currentPixels);
	}

	public void SetGravityCenter(Vector2 gravityCenter)
	{
		m_gravityCenter = gravityCenter;
	}

	public void SetTrailRotation(Quaternion rotation)
	{
		m_trailRenderer.transform.position = new Vector3(rigidbody.position.x, rigidbody.position.y, -0.1f);
		m_trailRenderer.transform.rotation = rotation;
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
		if (!m_playing)
		{
			return;
		}
		WorldElement component = collision.collider.GetComponent<WorldElement>();
		if (!(component != null))
		{
			return;
		}
		float angle = 0f;
		if (collision.GetContacts(landContact) > 0)
		{
			angle = Vector2.SignedAngle(Vector2.Reflect(rigidbody.velocity, landContact[0].normal), Vector2.up);
		}
		if (rigidbody.velocity.sqrMagnitude > 13f && ApplicationManager.datas.isVibrationActive)
		{
			HapticFeedback.DoHaptic(HapticFeedback.HapticForce.Light);
		}
		switch (component.worldElementType)
		{
		case WorldElement.WorldElementType.Bunker:
			m_hitGrassSound.Play();
			if (!m_isPerfect || !(collision.relativeVelocity.sqrMagnitude > ApplicationManager.config.game.ballSqrSpeedToDestroyObstacles))
			{
				m_isOnGreen = false;
				if (collision.GetContacts(landContact) > 0)
				{
					rigidbody.position = landContact[0].point + landContact[0].normal * 0.1f;
				}
				feedback.PlayLandSandParticles(angle, rigidbody.position, rigidbody.velocity.magnitude);
				if (m_wasOnGreen)
				{
					StopInGreen();
				}
				else
				{
					Stop();
				}
			}
			break;
		case WorldElement.WorldElementType.Fair:
			m_isOnGreen = false;
			if (m_isInWater)
			{
				rigidbody.velocity = -collision.relativeVelocity;
				break;
			}
			if (collision.GetContacts(landContact) > 0)
			{
				feedback.PlayLandFairwayParticles(angle, landContact[0].point, rigidbody.velocity.magnitude);
			}
			if (collision.relativeVelocity.sqrMagnitude > 1f)
			{
				m_hitGrassSound.Play();
			}
			break;
		case WorldElement.WorldElementType.Water:
			m_isOnGreen = false;
			rigidbody.velocity = -collision.relativeVelocity;
			if (collision.GetContacts(landContact) > 0)
			{
				rigidbody.position = landContact[0].point + landContact[0].normal * 0.1f;
			}
			feedback.PlayLandWaterParticles(rigidbody.position, rigidbody.velocity.magnitude);
			m_hitWaterSound.Play();
			if (m_wasOnGreen)
			{
				StopInGreen();
			}
			else
			{
				StopInWater();
			}
			break;
		case WorldElement.WorldElementType.Obstacle:
			m_isOnGreen = false;
			if (m_isPerfect && !component.isDestroyed && collision.relativeVelocity.sqrMagnitude > ApplicationManager.config.game.ballSqrSpeedToDestroyObstacles)
			{
				rigidbody.velocity = -collision.relativeVelocity * 0.8f;
				if (collision.GetContacts(landContact) > 0)
				{
					rigidbody.position = landContact[0].point + landContact[0].normal * 0.1f;
				}
				component.Deactivate(rigidbody.velocity);
				m_timeScaleTween.Kill();
				m_fixedTimeScaleTween.Kill();
				DOTween.To(GetTimeScale, SetTimeScale, 0.01f, 0.01f).SetEase(Ease.InSine).OnComplete(() =>
				{
					m_timeScaleTween = DOTween.To(GetTimeScale, SetTimeScale, 1f, 0.05f).SetEase(Ease.InSine);
				});
				DOTween.To(GetFixedTimeScale, SetFixedTimeScale, 0.001f, 0.01f).SetEase(Ease.InSine).OnComplete(() =>
				{
					m_fixedTimeScaleTween = DOTween.To(GetFixedTimeScale, SetFixedTimeScale, 0.02f, 0.05f).SetEase(Ease.InSine);
				});
				m_mainCamera.DOShakePosition(0.4f, 2f).SetUpdate(true);
				m_explodeObstacleSound.Play();
			}
			else if (collision.relativeVelocity.sqrMagnitude > 1f)
			{
				m_hitObstacleSound.Play();
			}
			break;
		case WorldElement.WorldElementType.Green:
		{
			if (collision.relativeVelocity.sqrMagnitude > 1f)
			{
				m_hitGrassSound.Play();
			}
			if (!m_isOnGreen)
			{
				if (rigidbody.velocity.sqrMagnitude < m_stopOnGreenVelocity * m_stopOnGreenVelocity)
				{
					rigidbody.velocity *= 0.1f;
				}
				feedback.PlayLandGreenParticles(angle, base.transform.position, rigidbody.velocity.magnitude);
				m_isOnGreen = true;
			}
			GreenMesh component2 = collision.gameObject.GetComponent<GreenMesh>();
			if (component2 != m_green)
			{
				m_green = component2;
				m_touchGreenTime = Time.time;
			}
			break;
		}
		}
		if (onLand != null)
		{
			onLand(component.worldElementType);
		}
	}

	private float GetTimeScale()
	{
		return Time.timeScale;
	}

	private void SetTimeScale(float value)
	{
		Time.timeScale = value;
	}

	private float GetFixedTimeScale()
	{
		return Time.fixedDeltaTime;
	}

	private void SetFixedTimeScale(float value)
	{
		Time.fixedDeltaTime = value;
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		WorldElement component = collision.GetComponent<WorldElement>();
		if (!(component != null))
		{
			return;
		}
		switch (component.worldElementType)
		{
		case WorldElement.WorldElementType.Hole:
			m_enterHoleSound.Play();
			StopInHole();
			break;
		case WorldElement.WorldElementType.Bird:
			component.Deactivate(rigidbody.velocity);
			feedback.PlayBirdSmashParticles();
			if (!isPlayingOrbitShot)
			{
				m_hitBirdSound.Play();
			}
			break;
		}
	}

	private void Stop()
	{
		rigidbody.velocity = Vector2.zero;
		rigidbody.angularVelocity = 0f;
		m_playing = false;
		if (onStop != null)
		{
			onStop();
		}
	}

	public void StopInGreen()
	{
		m_isOnGreen = true;
		useGravity = false;
		m_wasOnGreen = true;
		rigidbody.velocity = Vector2.zero;
		rigidbody.angularVelocity = 0f;
		if (onGreen != null)
		{
			onGreen(m_green);
		}
	}

	private void StopInWater()
	{
		m_isInWater = true;
		rigidbody.gameObject.layer = 8;
		rigidbody.angularVelocity = 0f;
		rigidbody.drag = 10f;
		m_playing = false;
		if (onStop != null)
		{
			onStop();
		}
	}

	private void StopInHole()
	{
		rigidbody.velocity = Vector2.zero;
		rigidbody.angularVelocity = 0f;
		m_playing = false;
		if (onStopInHole != null)
		{
			onStopInHole(Time.time - m_touchGreenTime);
		}
	}

	public void ChangeColor()
	{
		int ballId = ApplicationManager.datas.selectedBallId;
		if (ApplicationManager.assets.balls == null || ApplicationManager.assets.balls.Length == 0)
		{
			return;
		}
		if (ballId < 0 || ballId >= ApplicationManager.assets.balls.Length)
		{
			ballId = 0;
		}
		m_renderer.color = ApplicationManager.assets.balls[ballId].ballColor;
		if (ballId == 1)
		{
			feedback.OnSetGoldenBallFeedbacks();
		}
		else
		{
			feedback.StopGoldenBallParticles();
		}
	}
}
