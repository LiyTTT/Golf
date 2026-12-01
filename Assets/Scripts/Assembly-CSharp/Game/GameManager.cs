using System;
using System.Collections;
using DG.Tweening;
using Game.Helpers;
using Game.Scene.MainScene;
using Game.Scene.MainScene.UI;
using Game.UI;
using MobileJoyPad;
using UnityEngine;

namespace Game
{
	public class GameManager : MonoBehaviour
	{
		public enum HoleScores
		{
			None = 0,
			Birdie = 1,
			Eagle = 2,
			Albatros = 3
		}

		public enum GameState
		{
			None = 0,
			Fairway = 1,
			Green = 2,
			InHole = 3
		}

		[SerializeField]
		private FeedbackManager feedback;

		[SerializeField]
		private Ball m_ball;

		[SerializeField]
		private Transform m_ballPivot;

		[SerializeField]
		private Golfer m_golfer;

		[SerializeField]
		private Transform m_golferPlanetPivot;

		[SerializeField]
		private Transform m_golferBallPivot;

		[SerializeField]
		private Transform m_golferParent;

		[SerializeField]
		private PlanetManager m_planet;

		[SerializeField]
		private float m_shotPower = 75f;

		[SerializeField]
		private float m_perfectShotBoost = 1.2f;

		[SerializeField]
		private float m_greenShotPower;

		[SerializeField]
		private CameraManager m_camera;

		[SerializeField]
		private PhysicsMaterial2D m_bounceMaterial;

		[SerializeField]
		private PhysicsMaterial2D m_greenMaterial;

		[SerializeField]
		private ShotArea m_shotArea;

		[SerializeField]
		private MainPanel m_mainPanel;

		[SerializeField]
		private MainSceneManager m_mainSceneManager;

		private Vector2 m_greenShotAxis;

		private const float ShotAngleDivider = 0.9f;

		private bool m_isPerfectShot;

		[Header("Prediction")]
		[SerializeField]
		private int m_framesPerDot;

		[SerializeField]
		private SpriteRenderer[] m_predictionDots;

		[SerializeField]
		private Transform m_predictionWorldPivot;

		[SerializeField]
		private Transform m_predictionLocalPivot;

		public Action<int> onDistanceChange;

		public Action onGameOver;

		public Action onFirstGreenLanding;

		public Action onOtherGreenLanding;

		public Action onStartGame;

		public Action<HoleScores> onHoleLanding;

		public Action<WorldElement.WorldElementType> onWorldLanding;

		public Action onOrbit;

		public Action onOrbitShot;

		private float m_planetPerimeter = 3000f;

		private bool m_playing;

		private GameState m_gameState;

		private HoleScores m_holeScore;

		private Vector3 m_golferBasePosition;

		private Vector3 m_greenLandingPosition;

		private bool m_isPlayingOrbitalShot;

		private Sequence orbitSequenceLoop;

		[SerializeField]
		private PushButton m_unlockAllButton;

		[SerializeField]
		private PushButton m_startAlbatrosButton;

		[SerializeField]
		private PushButton m_startOrbitShotButton;

		private bool m_forceOrbitShot;

		private DaytimeMaterial m_dayTimeController;

		[SerializeField]
		private AudioSource m_musicSource;

		[SerializeField]
		private AudioSource m_driveSource;

		[SerializeField]
		private AudioSource m_perfectDriveSource;

		[SerializeField]
		private AudioSource m_puttSource;

		[SerializeField]
		private AudioSource m_wooshSource;

		[SerializeField]
		private AudioSource m_orbitShotSource;

		[SerializeField]
		private AudioSource m_orbitShotFlameSource;

		private bool m_firstGoldenBall;

		private bool fireTrailActive;

		private float m_lastAngle;

		private float m_totalRotation;

		private float m_shotAngle;

		private float m_timeAtGameStart;

		private int m_distance;

		private bool m_forcePerfect;

		private float m_speedMultiplier = 1f;

		private float m_powerMultiplier = 1f;

		private float m_earningMultiplier = 1f;

		private int m_bounceMultiplier = 1;

		public int lastEarnedCoins { get; private set; }

		public int lastEarnedDiamonds { get; private set; }

		internal bool IsTeeInputReady { get; private set; }

		private bool m_canOrbitShot
		{
			get
			{
				return m_forceOrbitShot || (m_isPerfectShot && !m_mainSceneManager.IsLastPlanet() && m_mainSceneManager.IsLastPlanetGoal() && ApplicationManager.datas.GetWorldMultiplier(ApplicationManager.datas.selectedWorldId) == 1);
			}
		}

		private void Start()
		{
			Golfer.onShoot = (Action)Delegate.Combine(Golfer.onShoot, new Action(Shoot));
			Golfer.onStartWoosh = (Action)Delegate.Combine(Golfer.onStartWoosh, new Action(Woosh));
			if (m_planet == null)
			{
				UpdateWorld();
			}
			m_planetPerimeter = m_planet.endRadius * 2f * (float)Math.PI;
			m_ball.SetGravityCenter(m_planet.transform.position);
			Ball ball = m_ball;
			ball.onStop = (Action)Delegate.Combine(ball.onStop, new Action(StopGame));
			Ball ball2 = m_ball;
			ball2.onGreen = (Action<GreenMesh>)Delegate.Combine(ball2.onGreen, new Action<GreenMesh>(GreenLanding));
			Ball ball3 = m_ball;
			ball3.onStopInHole = (Action<float>)Delegate.Combine(ball3.onStopInHole, new Action<float>(StopInHole));
			Ball ball4 = m_ball;
			ball4.onLand = (Action<WorldElement.WorldElementType>)Delegate.Combine(ball4.onLand, new Action<WorldElement.WorldElementType>(OnWorldlLanding));
			m_ball.Setup(m_planet.endRadius);
			UpdateGolfer();
			UpdateBall();
			StartCoroutine(ActivateInputAfterDelay(0.5f));
			m_isPerfectShot = false;
			m_golferBasePosition = m_golferParent.transform.localPosition;
			m_startAlbatrosButton.onClick += ForcePerfectGame;
			m_startOrbitShotButton.onClick += ForceOrbitShot;
			m_unlockAllButton.onClick += UnlockAllCharacter;
			m_predictionDots = m_predictionLocalPivot.GetComponentsInChildren<SpriteRenderer>();
		}

		private void UnlockAllCharacter()
		{
			for (int i = 0; i < ApplicationManager.assets.golfers.Length; i++)
			{
				ApplicationManager.datas.UnlockCharacter(i);
			}
		}

		private void OnDestroy()
		{
			Ball ball = m_ball;
			ball.onStop = (Action)Delegate.Remove(ball.onStop, new Action(StopGame));
			Ball ball2 = m_ball;
			ball2.onStopInHole = (Action<float>)Delegate.Remove(ball2.onStopInHole, new Action<float>(StopInHole));
			Golfer.onShoot = (Action)Delegate.Remove(Golfer.onShoot, new Action(Shoot));
			Golfer.onStartWoosh = (Action)Delegate.Remove(Golfer.onStartWoosh, new Action(Woosh));
			Golfer golfer = m_golfer;
			golfer.onPreparePerfectClub = (Action)Delegate.Remove(golfer.onPreparePerfectClub, new Action(PreparePerfectShotClub));
			Golfer golfer2 = m_golfer;
			golfer2.onPreparePerfectBall = (Action)Delegate.Remove(golfer2.onPreparePerfectBall, new Action(PreparePerfectShotBall));
			m_startAlbatrosButton.onClick -= ForcePerfectGame;
			m_startOrbitShotButton.onClick -= ForceOrbitShot;
			m_unlockAllButton.onClick -= UnlockAllCharacter;
		}

		private void Update()
		{
			if (m_playing && m_gameState == GameState.Fairway)
			{
				UpdateDistance();
				if (m_isPerfectShot)
				{
					if (m_ball.rigidbody.velocity.sqrMagnitude < ApplicationManager.config.game.ballSqrSpeedToDestroyObstacles)
					{
						if (fireTrailActive)
						{
							feedback.StopPerfectShotFire();
							fireTrailActive = false;
						}
					}
					else if (!fireTrailActive)
					{
						feedback.StartPerfectShotFire();
						fireTrailActive = true;
					}
				}
			}
			Quaternion trailRotation = Quaternion.Euler(0f, 0f, m_lastAngle);
			m_ball.SetTrailRotation(trailRotation);
			if (!m_playing && (m_forcePerfect || m_forceOrbitShot))
			{
				float shotAngle = m_mainPanel.GetShotAngle();
				if (shotAngle > 28f && shotAngle < 32f)
				{
					PrepareShot();
				}
				m_camera.SetTargetAngle(0f - m_totalRotation);
			}
			ControlTimeScale();
		}

		private void LateUpdate()
		{
			if (!object.ReferenceEquals(m_planet, null))
			{
				m_planet.UpdateParalax(m_camera.currentAngle);
			}
		}

		private void FixedUpdate()
		{
			if (m_gameState == GameState.Fairway)
			{
				Vector2 to = m_ball.rigidbody.position - (Vector2)m_planet.transform.position;
				float num = Vector2.SignedAngle(Vector2.up, to);
				float num2 = Mathf.DeltaAngle(num, m_lastAngle);
				m_lastAngle = num;
				m_totalRotation += num2;
				m_ball.rigidbody.velocity = GeometryHelper.Rotate(m_ball.rigidbody.velocity, 0f - num2);
				if (!m_isPlayingOrbitalShot)
				{
					feedback.SetBallTrailsValues(m_ball.rigidbody.velocity.magnitude);
					m_camera.SetTargetAngle(0f - m_totalRotation);
				}
			}
		}

		public void PrepareShot()
		{
			if (m_playing)
			{
				return;
			}
			IsTeeInputReady = false;
			float bounciness = ApplicationManager.config.game.GetBounciness(ApplicationManager.datas.bounceLevel * m_bounceMultiplier);
			m_greenMaterial.bounciness = bounciness / 2f;
			m_bounceMaterial.bounciness = bounciness;
			StartCoroutine(m_planet.EnableColliders(m_bounceMaterial, m_greenMaterial));
			m_playing = true;
			m_mainPanel.StopArrow();
			float num = (m_shotAngle = m_mainPanel.GetShotAngle());
			m_camera.BeginTeeSwingPullback();
			if (num > ApplicationManager.config.game.minPerfectAngle && num < ApplicationManager.config.game.maxPerfectAngle)
			{
				m_isPerfectShot = true;
				if (m_canOrbitShot)
				{
					Golfer golfer = m_golfer;
					golfer.onPreparePerfectClub = (Action)Delegate.Combine(golfer.onPreparePerfectClub, new Action(PrepareOrbitShotClub));
				}
				else
				{
					Golfer golfer2 = m_golfer;
					golfer2.onPreparePerfectClub = (Action)Delegate.Combine(golfer2.onPreparePerfectClub, new Action(PreparePerfectShotClub));
					Golfer golfer3 = m_golfer;
					golfer3.onPreparePerfectBall = (Action)Delegate.Combine(golfer3.onPreparePerfectBall, new Action(PreparePerfectShotBall));
				}
				m_golfer.PlayPerfectShootAnimation();
				feedback.OnPerfectShotUIFeedback();
				UISounds.PlayJaugePerfectSound();
			}
			else
			{
				m_golfer.PlayShootAnimation();
				UISounds.PlayJaugeNonPerfectSound();
			}
			feedback.OnShotGaugeStop(m_shotAngle);
			m_shotArea.onPress.RemoveListener(PrepareShot);
		}

		public void PreparePerfectShotClub()
		{
			feedback.OnPreparePerfectShotClub();
			m_camera.SetPerfectZoomDelta(-0.8f, 1f);
			m_camera.SetPerfectYDelta(-0.55f, 1f);
		}

		public void PrepareOrbitShotClub()
		{
			feedback.PlayOrbitShotClubEffects();
			m_orbitShotFlameSource.Play();
			m_orbitShotSource.PlayDelayed(2.2f);
		}

		public void PreparePerfectShotBall()
		{
			feedback.OnPreparePerfectShotBall();
			m_camera.SetPerfectZoomDelta(0f, 0.2f);
			m_camera.SetPerfectYDelta(10f, 0.5f);
		}

		private void Shoot()
		{
			if (m_gameState == GameState.None)
			{
				ApplicationManager.GolferTrial.BeginRound();
				if (m_forcePerfect)
				{
					StartPerfectGame();
				}
				else if (m_canOrbitShot)
				{
					m_isPlayingOrbitalShot = true;
					m_perfectDriveSource.Play();
					PlayOrbitAnimation();
					Golfer golfer = m_golfer;
					golfer.onPreparePerfectClub = (Action)Delegate.Remove(golfer.onPreparePerfectClub, new Action(PrepareOrbitShotClub));
				}
				else
				{
					StartGame(m_shotAngle);
				}
				ApplicationManager.datas.lifetimeShots++;
				TikTokAnalytics.BeginRound();
			}
			else if (m_gameState == GameState.Green)
			{
				GreenShot();
			}
			m_camera.SetPerfectYDelta(0f, 1f);
		}

		private void Woosh()
		{
			m_wooshSource.Play();
		}

		public void ForcePerfectGame()
		{
			m_forcePerfect = true;
		}

		public void ForceOrbitShot()
		{
			m_forceOrbitShot = true;
		}

		public void StartPerfectGame()
		{
			m_forcePerfect = false;
			feedback.OnShotParticles(1f);
			float num = (float)Math.PI / 6f;
			num *= 0.9f;
			Vector2 velocity = new Vector2(Mathf.Cos(num) * m_shotPower, Mathf.Sin(num) * m_shotPower);
			velocity *= m_perfectShotBoost;
			m_ball.rigidbody.velocity = velocity;
			m_ball.Play(true);
			CommonStart();
		}

		private void StartGame(float shotAngle)
		{
			float num = 0f;
			num = ((!(shotAngle < 30f)) ? ((60f - shotAngle) / 30f * 0.5f + 0.5f) : (shotAngle / 30f * 0.5f + 0.5f));
			feedback.OnShotParticles(num);
			shotAngle *= (float)Math.PI / 180f;
			float num2 = ApplicationManager.config.game.GetPower(ApplicationManager.datas.strengthLevel) * m_powerMultiplier + ApplicationManager.config.game.GetBonusPower(ApplicationManager.datas.speedLevel) * m_speedMultiplier;
			shotAngle *= 0.9f;
			Vector2 velocity = new Vector2(Mathf.Cos(shotAngle) * num2, Mathf.Sin(shotAngle) * num2) * num;
			velocity *= UnityEngine.Random.Range(0.95f, 1.05f);
			if (m_isPerfectShot)
			{
				m_perfectDriveSource.Play();
				if (ApplicationManager.datas.isVibrationActive)
				{
					HapticFeedback.DoHaptic(HapticFeedback.HapticForce.Heavy);
				}
				velocity *= m_perfectShotBoost;
				Golfer golfer = m_golfer;
				golfer.onPreparePerfectClub = (Action)Delegate.Remove(golfer.onPreparePerfectClub, new Action(PreparePerfectShotClub));
				Golfer golfer2 = m_golfer;
				golfer2.onPreparePerfectBall = (Action)Delegate.Remove(golfer2.onPreparePerfectBall, new Action(PreparePerfectShotBall));
			}
			else
			{
				m_driveSource.Play();
				if (ApplicationManager.datas.isVibrationActive)
				{
					HapticFeedback.DoHaptic(HapticFeedback.HapticForce.Medium);
				}
			}
			m_ball.rigidbody.velocity = velocity;
			m_ball.Play(m_isPerfectShot);
			CommonStart();
		}

		private void CommonStart()
		{
			m_gameState = GameState.Fairway;
			m_camera.StartGame();
			if (onStartGame != null)
			{
				onStartGame();
			}
			AnalyticsManager.NewDesignEvent("game_start", true, true, true);
			m_timeAtGameStart = Time.time;
			if (!ApplicationManager.datas.alreadyUsedAGoldenBall && ApplicationManager.datas.selectedBallId == 1)
			{
				ApplicationManager.datas.alreadyUsedAGoldenBall = true;
				m_firstGoldenBall = true;
			}
		}

		private void GreenLanding(GreenMesh green)
		{
			if (m_gameState == GameState.Fairway)
			{
				m_gameState = GameState.Green;
				m_greenLandingPosition = m_ball.transform.position;
				m_golferPlanetPivot.localEulerAngles = new Vector3(0f, 0f, m_lastAngle);
				m_golferBallPivot.localPosition = new Vector3(0f, Vector2.Distance(m_ball.rigidbody.position, m_planet.transform.position), 0f);
				if (green != null && green.HoleTransform != null)
				{
					float holeAngle = green.GetHoleAngle(m_planet.transform.position);
					if (m_lastAngle < holeAngle)
					{
						m_golferBallPivot.localScale = new Vector3(-1f, 1f, 1f);
					}
				}
				m_golferParent.localPosition = m_golferBasePosition + new Vector3(0.93f, 0.06f);
				if (green != null)
				{
					Vector2 limits = green.GetLimits(out float angle, out float width);
					angle -= (float)(int)(m_totalRotation / 360f) * 360f;
					m_camera.SetGreenView(limits, angle, width, m_golfer.transform, green.HoleTransform);
				}
				m_predictionWorldPivot.gameObject.SetActive(true);
				m_predictionWorldPivot.position = m_ball.transform.position;
				m_predictionWorldPivot.rotation = Quaternion.Euler(0f, 0f, m_camera.targetAngle);
				if (m_shotArea != null)
				{
					m_shotArea.ResetTouchState(false);
				}
				m_shotArea.onRelease.AddListener(PlayPuttAnimation);
				m_shotArea.onValueChangeScreen.AddListener(PrepareGreenShotTouch);
				PrepareGreenShot(Vector2.zero, false);
				m_golfer.FadeIn();
				if (onFirstGreenLanding != null)
				{
					onFirstGreenLanding();
				}
			}
			else if (m_gameState == GameState.Green && onOtherGreenLanding != null)
			{
				onOtherGreenLanding();
			}
		}

		private void PrepareGreenShotTouch(Vector2 axis)
		{
			PrepareGreenShot(InputManager.AxisScreen);
		}

		public void PrepareGreenShot(Vector2 axis, bool isThumbDown = true)
		{
			if (ApplicationManager.config.game.puttType == 0)
			{
				float num = 0.3f;
				float magnitude = axis.magnitude;
				if (magnitude > num)
				{
					axis = Vector2.ClampMagnitude(axis, num);
				}
				Vector2 zero = Vector2.zero;
				Vector2 vector = (m_greenShotAxis = axis * (m_greenShotPower * m_camera.GreenPuttOrthographicSize / 5f));
				int num2 = 0;
				Color white = Color.white;
				white.a = 0f;
				for (int i = 0; i < m_framesPerDot * m_predictionDots.Length; i++)
				{
					vector += Physics2D.gravity * Time.fixedDeltaTime;
					zero += vector * Time.fixedDeltaTime;
					if (i % m_framesPerDot == Mathf.Min(m_framesPerDot - 1, 2))
					{
						if (isThumbDown)
						{
							white.a = (float)(m_predictionDots.Length - num2) / (float)m_predictionDots.Length;
						}
						m_predictionDots[num2].color = white;
						m_predictionDots[num2].transform.localPosition = zero;
						num2++;
					}
				}
				return;
			}
			float num3 = 0.3f;
			float magnitude2 = axis.magnitude;
			if (magnitude2 > num3)
			{
				axis = Vector2.ClampMagnitude(axis, num3);
			}
			m_greenShotAxis = axis * m_greenShotPower;
			m_predictionLocalPivot.localRotation = Quaternion.Euler(0f, 0f, Vector2.Angle(Vector2.right, axis));
			int num4 = (int)(magnitude2 / num3 * (float)m_predictionDots.Length);
			Color white2 = Color.white;
			if (isThumbDown)
			{
				for (int j = 0; j < m_predictionDots.Length; j++)
				{
					if (j <= num4)
					{
						white2.a = 1f;
					}
					else
					{
						white2.a = 0.4f;
					}
					m_predictionDots[j].color = white2;
				}
			}
			else
			{
				white2.a = 0f;
				for (int k = 0; k < m_predictionDots.Length; k++)
				{
					m_predictionDots[k].color = white2;
				}
			}
		}

		private void PlayPuttAnimation()
		{
			if (m_gameState == GameState.Green)
			{
				m_shotArea.onRelease.RemoveListener(PlayPuttAnimation);
				m_shotArea.onValueChangeScreen.RemoveListener(PrepareGreenShotTouch);
				m_golfer.PlayPuttAnimation();
			}
		}

		public float GetGolferScaleSign()
		{
			return Mathf.Sign(m_golferBallPivot.localScale.x);
		}

		public void GreenShot()
		{
			if (m_gameState == GameState.Green)
			{
				m_predictionWorldPivot.gameObject.SetActive(false);
				m_ball.useGravity = true;
				m_ball.rigidbody.angularDrag = 1f;
				m_ball.rigidbody.drag = 0f;
				m_ball.rigidbody.velocity = GeometryHelper.Rotate(m_greenShotAxis, m_camera.targetAngle);
				if (ApplicationManager.datas.isVibrationActive)
				{
					HapticFeedback.DoHaptic(HapticFeedback.HapticForce.Medium);
				}
				m_puttSource.Play();
			}
		}

		public void StopInHole(float time)
		{
			switch (m_gameState)
			{
			case GameState.Green:
				m_holeScore = HoleScores.Birdie;
				break;
			case GameState.Fairway:
				if (m_ball.isOnGreen && time > 0.2f)
				{
					m_holeScore = HoleScores.Eagle;
				}
				else
				{
					m_holeScore = HoleScores.Albatros;
				}
				break;
			}
			if (ApplicationManager.datas.isVibrationActive)
			{
				HapticFeedback.DoHaptic(HapticFeedback.HapticForce.Medium);
			}
			if (onHoleLanding != null)
			{
				onHoleLanding(m_holeScore);
			}
			StopGame();
		}

		private IEnumerator CheckBallInScreen()
		{
			Rect pixelCameraRect = Camera.main.pixelRect;
			Rect worldCameraRect = Rect.zero;
			worldCameraRect.min = Camera.main.ScreenToWorldPoint(pixelCameraRect.min);
			worldCameraRect.max = Camera.main.ScreenToWorldPoint(pixelCameraRect.max);
			while (worldCameraRect.Contains(m_ball.transform.position))
			{
				yield return new WaitForSeconds(0.2f);
			}
			m_ball.StopInGreen();
			yield return false;
		}

		public void OneMoreChance()
		{
			PrepareGreenShot(Vector2.zero, false);
			m_ball.transform.position = m_greenLandingPosition;
			m_predictionWorldPivot.gameObject.SetActive(true);
			StartCoroutine(WaitForInput());
		}

		private IEnumerator WaitForInput()
		{
			yield return new WaitForSeconds(0.2f);
			if (m_shotArea != null)
			{
				m_shotArea.ResetTouchState(false);
			}
			m_shotArea.onRelease.AddListener(PlayPuttAnimation);
			m_shotArea.onValueChangeScreen.AddListener(PrepareGreenShotTouch);
			yield return false;
		}

		private void PlayOrbitAnimation()
		{
			if (onStartGame != null)
			{
				onStartGame();
			}
			if (onOrbitShot != null)
			{
				onOrbitShot();
			}
			m_ball.rigidbody.isKinematic = true;
			m_ball.isPlayingOrbitShot = true;
			float num = 6f;
			Ease ease = Ease.InSine;
			Ease ease2 = Ease.InSine;
			Camera main = Camera.main;
			m_camera.StopFollowingBall();
			feedback.PlayOrbitShot();
			Sequence s = DOTween.Sequence();
			Sequence sequence = DOTween.Sequence();
			sequence.Insert(0f, m_ballPivot.DORotate(Vector3.forward * -300f, num, RotateMode.WorldAxisAdd).SetEase(ease));
			sequence.Insert(0f, m_camera.transform.parent.transform.DORotate(Vector3.forward * -300f, num, RotateMode.WorldAxisAdd).SetEase(ease));
			sequence.onComplete = (TweenCallback)Delegate.Combine(sequence.onComplete, new TweenCallback(PlayInfiniteOrbit));
			m_musicSource.DOFade(0f, num);
			s.Insert(0f, m_ball.transform.DOLocalMoveY(m_ball.transform.position.y + 800f, num)).SetEase(ease2);
			s.Insert(0f, main.DOOrthoSize(900f, num * 1.5f)).SetEase(ease2);
			feedback.PlayOrbitShotBallParticles();
			StartCoroutine(WaitToShowPlanetSprite());
		}

		private IEnumerator WaitToShowPlanetSprite()
		{
			yield return new WaitForSeconds(2f);
			float delay = feedback.ShowPlanetSprite();
			yield return new WaitForSeconds(delay + 0.18f);
			m_planet.gameObject.SetActive(false);
		}

		private void PlayInfiniteOrbit()
		{
			float num = 5f;
			m_ballPivot.DORotate(Vector3.forward * -360f, 3.6f, RotateMode.WorldAxisAdd).SetEase(Ease.Linear).SetLoops(-1, LoopType.Incremental);
			m_camera.transform.parent.transform.DORotate(Vector3.forward * -18f, num, RotateMode.WorldAxisAdd).SetEase(Ease.OutSine);
			m_camera.transform.DOLocalMoveY(0f, 1.5f).SetEase(Ease.InOutQuad);
			m_camera.transform.DOLocalMoveX(0f, 1.5f).SetEase(Ease.InOutQuad);
			StartCoroutine(WaitToOpenOrbitPanel(num));
		}

		private IEnumerator WaitToOpenOrbitPanel(float time)
		{
			yield return new WaitForSeconds(time);
			if (onOrbit != null)
			{
				onOrbit();
			}
		}

		public void StopOrbit()
		{
			feedback.StopOrbitShot();
			m_ballPivot.transform.rotation = Quaternion.identity;
			m_ballPivot.DOKill();
			m_camera.transform.parent.transform.DOKill();
			m_camera.StartFollowingBall();
			m_ball.rigidbody.isKinematic = false;
			m_isPlayingOrbitalShot = false;
			m_forceOrbitShot = false;
			m_playing = false;
		}

		public void StopGame()
		{
			m_playing = false;
			float time = 0.7f;
			switch (m_gameState)
			{
			case GameState.Fairway:
				if (m_holeScore == HoleScores.Albatros)
				{
					time = 3f;
					AddCurrencies(ApplicationManager.config.game.holescoreMultipliers[2]);
				}
				else if (m_holeScore == HoleScores.Eagle)
				{
					AddCurrencies(ApplicationManager.config.game.holescoreMultipliers[1]);
					time = 2f;
				}
				else
				{
					UpdateDistance();
					AddCurrencies(1);
				}
				break;
			case GameState.Green:
				if (m_holeScore == HoleScores.None)
				{
					AnalyticsManager.NewDesignEvent("putt", "state", "putt_miss");
					time = 0f;
					AddCurrencies(1);
				}
				else if (m_holeScore == HoleScores.Birdie)
				{
					AnalyticsManager.NewDesignEvent("putt", "state", "putt_success");
					time = 2f;
					AddCurrencies(ApplicationManager.config.game.holescoreMultipliers[0]);
				}
				break;
			}
			TikTokAnalytics.EndRound(GetScore(), lastEarnedCoins, ApplicationManager.datas.GetWorldBestScore(ApplicationManager.datas.selectedWorldId));
			if (GetScore() > ApplicationManager.datas.GetWorldBestScore(ApplicationManager.datas.selectedWorldId))
			{
				ApplicationManager.datas.SetWorldBestScore(ApplicationManager.datas.selectedWorldId, GetScore());
			}
			if (ApplicationManager.ActiveGolferIsPremium)
			{
				AnalyticsManager.NewDesignEvent("character", "favorite", ApplicationManager.assets.premiumGolfers[ApplicationManager.ActiveGolferId].name);
			}
			else
			{
				AnalyticsManager.NewDesignEvent("character", "favorite", ApplicationManager.assets.golfers[ApplicationManager.ActiveGolferId].name);
			}
			AnalyticsManager.NewDesignEvent("end_distance", GetScore());
			StartCoroutine(WaitForStop(time));
		}

		public IEnumerator WaitForStop(float time)
		{
			yield return new WaitForSeconds(time);
			if (onGameOver != null)
			{
				onGameOver();
				m_camera.ResetGame();
			}
		}

		public bool ResetGame()
		{
			float value = Time.time - m_timeAtGameStart;
			AnalyticsManager.NewDesignEvent("game_end", value);
			AnalyticsManager.NewDesignEvent("game_end2", true, true, true, true);
			m_totalRotation = 0f;
			m_lastAngle = 0f;
			feedback.ResetFeedbacks();
			m_ball.ResetBall();
			m_ball.rigidbody.position = new Vector2(0f, -3.523596f);
			if (!ApplicationManager.datas.IsBallUnlocked(ApplicationManager.datas.selectedBallId) && ApplicationManager.datas.GetBallCount(ApplicationManager.datas.selectedBallId) > 0)
			{
				if (ApplicationManager.datas.RemoveBall(ApplicationManager.datas.selectedBallId) == 0)
				{
					if (ApplicationManager.datas.vip)
					{
						ApplicationManager.datas.selectedBallId = 1;
					}
					else
					{
						ApplicationManager.datas.selectedBallId = 0;
					}
					UpdateBall();
				}
				ApplicationManager.datas.SaveDatas();
			}
			// Restore the selected golfer at the end of the trial round.
			if (ApplicationManager.EndCharacterFreeTry())
			{
				UpdateGolfer();
			}
			m_gameState = GameState.None;
			IsTeeInputReady = false;
			m_holeScore = HoleScores.None;
			m_isPerfectShot = false;
			m_golferParent.localPosition = m_golferBasePosition;
			lastEarnedCoins = 0;
			lastEarnedDiamonds = 0;
			m_golferPlanetPivot.localEulerAngles = new Vector3(0f, 0f, 0f);
			m_golferBallPivot.localPosition = new Vector3(0f, Vector2.Distance(m_ball.rigidbody.position, m_planet.transform.position), 0f);
			m_golferBallPivot.localScale = Vector3.one;
			m_camera.SetStartView();
			if (!m_planet.gameObject.activeSelf)
			{
				m_planet.gameObject.SetActive(true);
			}
			StartCoroutine(ActivateInputAfterDelay(0.5f));
			WorldElement.ReactivateALL();
			if (m_firstGoldenBall)
			{
				m_firstGoldenBall = false;
				return true;
			}
			return false;
		}

		private void AddCurrencies(int coinMultiplier)
		{
			lastEarnedCoins = Mathf.Max((int)((float)(GetScore() * coinMultiplier) * m_earningMultiplier * ApplicationManager.config.game.baseCoinMultiplier * ApplicationManager.config.game.moneyMultiplier * (float)ApplicationManager.datas.GetWorldMultiplier(ApplicationManager.datas.selectedWorldId)), 0);
			EconomyRules.RecordShotCoins(lastEarnedCoins);
			EconomyRules.MarkActive();
		}

		private IEnumerator ActivateInputAfterDelay(float time)
		{
			yield return new WaitForSeconds(time);
			if (m_shotArea != null)
			{
				m_shotArea.ResetTouchState(false);
			}
			m_shotArea.onPress.AddListener(PrepareShot);
			IsTeeInputReady = true;
		}

		private void UpdateDistance()
		{
			m_distance = (int)(m_totalRotation / 360f * m_planetPerimeter);
			if (onDistanceChange != null)
			{
				onDistanceChange(m_distance);
			}
		}

		public int GetScore()
		{
			return m_distance;
		}

		public void OnWorldlLanding(WorldElement.WorldElementType elementType)
		{
			if (onWorldLanding != null)
			{
				onWorldLanding(elementType);
			}
		}

		public void UpdateGolfer()
		{
			if (m_golfer != null)
			{
				UnityEngine.Object.Destroy(m_golfer.gameObject);
			}
			GameAssets.GolferData[] list = ApplicationManager.ActiveGolferIsPremium
				? ApplicationManager.assets.premiumGolfers
				: ApplicationManager.assets.golfers;
			if (list == null || list.Length == 0)
			{
				Debug.LogError("GameAssets has no golfers configured");
				return;
			}
			int characterId = ApplicationManager.ActiveGolferId;
			if (characterId < 0 || characterId >= list.Length)
			{
				if (ApplicationManager.GolferTrial.Active) { ApplicationManager.CancelPremiumCharacterTryFlag(); UpdateGolfer(); return; }
				characterId = 0;
				ApplicationManager.datas.selectedCharacterId = 0;
				ApplicationManager.datas.isSelectedCharacterPremium = false;
				list = ApplicationManager.assets.golfers;
			}
			if (list[characterId].prefab == null)
			{
				Debug.LogError("Golfer prefab missing at index " + characterId);
				return;
			}
			m_golfer = UnityEngine.Object.Instantiate(list[characterId].prefab, m_golferParent);
			feedback.UpdateGolfer(m_golfer);
		}

		public void UpdateBall()
		{
			m_speedMultiplier = 1f;
			m_powerMultiplier = 1f;
			m_earningMultiplier = 1f;
			m_bounceMultiplier = 1;
			int ballId = ApplicationManager.datas.selectedBallId;
			if (ApplicationManager.assets.balls == null || ApplicationManager.assets.balls.Length == 0)
			{
				ballId = 0;
			}
			else if (ballId < 0 || ballId >= ApplicationManager.assets.balls.Length)
			{
				ballId = 0;
				ApplicationManager.datas.selectedBallId = 0;
			}
			switch (ballId)
			{
			case 1:
				m_earningMultiplier = 3f;
				break;
			case 2:
				m_powerMultiplier = 2f;
				break;
			case 3:
				m_earningMultiplier = 3f;
				m_powerMultiplier = 3f;
				break;
			case 4:
				m_speedMultiplier = 2f;
				break;
			case 5:
				m_bounceMultiplier = 2;
				break;
			}
			m_ball.ChangeColor();
		}

		public void UpdateWorld()
		{
			WorldElement.ReactivateALL();
			m_dayTimeController = null;
			if (m_planet != null)
			{
				UnityEngine.Object.Destroy(m_planet.gameObject);
			}
			GameAssets.WorldData[] planets = ApplicationManager.assets.planets;
			if (planets == null || planets.Length == 0)
			{
				Debug.LogError("GameAssets has no planets configured");
				return;
			}
			int worldId = ApplicationManager.datas.selectedWorldId;
			if (worldId < 0 || worldId >= planets.Length)
			{
				worldId = 0;
				ApplicationManager.datas.selectedWorldId = 0;
			}
			GameAssets.WorldData worldData = planets[worldId];
			int planetIndex = ApplicationManager.config.game.planetDifficulty;
			if (worldData.prefabs == null || worldData.prefabs.Length == 0)
			{
				Debug.LogError("GameAssets planets[" + worldId + "] has no prefabs");
				return;
			}
			if (planetIndex < 0 || planetIndex >= worldData.prefabs.Length)
			{
				planetIndex = 0;
			}
			if (worldData.prefabs[planetIndex] == null)
			{
				Debug.LogError("Planet prefab missing at world " + worldId + " difficulty " + planetIndex);
				return;
			}
			m_planet = UnityEngine.Object.Instantiate(worldData.prefabs[planetIndex], base.transform, true);
			m_planet.PlaceDecorations();
			if (worldId == 0 && worldData.dayTimeController != null)
			{
				m_dayTimeController = UnityEngine.Object.Instantiate(worldData.dayTimeController, m_planet.transform);
				m_dayTimeController.ChangeDaytime(CurrentDayTime, m_planet);
			}
			if (worldData.backgroundMusic != null)
			{
				m_musicSource.clip = worldData.backgroundMusic;
				m_musicSource.Play();
				m_musicSource.DOFade(0.2f, 1f);
			}
			feedback.UpdateWorld(worldData);
		}

		public bool CanChangeDayTime => m_dayTimeController != null && m_planet != null;

		public DaytimeMaterial.DayTime CurrentDayTime
		{
			get
			{
				DaytimeMaterial.DayTime dayTime = ApplicationManager.datas.dayTime;
				return IsSelectableDayTime(dayTime) ? dayTime : DaytimeMaterial.DayTime.Day;
			}
		}

		public void ChangeDayTime(DaytimeMaterial.DayTime dayTime)
		{
			if (!CanChangeDayTime || !IsSelectableDayTime(dayTime))
			{
				return;
			}

			m_dayTimeController.ChangeDaytime(dayTime, m_planet);
			if (ApplicationManager.datas.dayTime != dayTime)
			{
				ApplicationManager.datas.dayTime = dayTime;
			}
		}

		private static bool IsSelectableDayTime(DaytimeMaterial.DayTime dayTime)
		{
			return dayTime == DaytimeMaterial.DayTime.Day
				|| dayTime == DaytimeMaterial.DayTime.Night
				|| dayTime == DaytimeMaterial.DayTime.SunSet;
		}

		private void ControlTimeScale()
		{
		}
	}
}
