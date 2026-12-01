using System;
using System.Collections;
using DG.Tweening;
using Game;
using Homebrew;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

public class FeedbackManager : MonoBehaviour
{
	[SerializeField]
	private ScreenShake m_cameraShake;

	[SerializeField]
	private RectTransform m_mainPanel;

	[Foldout("ShotFeedback", true)]
	[SerializeField]
	private ParticleSystem m_shotBallParticles;

	[SerializeField]
	private ParticleSystem.Burst m_shotBallBurst;

	[SerializeField]
	private int m_shotBallBurstCount;

	[Foldout("Perfect Shot UI Feedback", true)]
	[SerializeField]
	private ParticleSystem m_perfectShotUIParticles;

	[Foldout("Perfect Shot Feedback", true)]
	[SerializeField]
	private ParticleSystem m_preparePerfectShotParticlesClub;

	[SerializeField]
	private ParticleSystem m_preparePerfectShotParticlesClub2;

	[SerializeField]
	private ParticleSystem m_preparePerfectShotParticlesBall;

	[SerializeField]
	private ParticleSystem m_preparePerfectShotParticlesBall2;

	[SerializeField]
	private ParticleSystem m_perfectShotParticlesBall;

	[SerializeField]
	private ParticleSystem m_perfectShotParticlesBall2;

	[Foldout("Gauge Feedbacks", true)]
	[SerializeField]
	private RectTransform m_gaugeShotTextContainer;

	[SerializeField]
	private RectTransform m_sunBurstContainer;

	[SerializeField]
	private Vector3 m_sunBurstBaseScale;

	[SerializeField]
	private Text m_gaugeShotText;

	[SerializeField]
	private RectTransform m_gaugeArrowFeedbackContainer;

	[SerializeField]
	private Image m_gaugeArrowFeedbackImage;

	private Color m_gaugeArrowFeedbackImageBaseColor;

	[Foldout("Ball Trails", true)]
	[SerializeField]
	private TrailRenderer m_ballTrail;

	[SerializeField]
	private float m_ballTrailsEmissionMultiplier;

	private Gradient m_ballTrailBaseGradient;

	[Foldout("Ball Landing Particles", true)]
	[SerializeField]
	private ParticleSystem m_landGreenParticles;

	private ParticleSystem.MainModule m_landGreenParticlesMain;

	private ParticleSystem.Burst m_landGreenParticlesBurst;

	[SerializeField]
	private ParticleSystem m_landSandParticles;

	private ParticleSystem.MainModule m_landSandParticlesMain;

	private ParticleSystem.Burst m_landSandParticlesBurst;

	[SerializeField]
	private ParticleSystem m_landWaterParticles;

	private ParticleSystem.MainModule m_landWaterParticlesMain;

	private ParticleSystem.Burst m_landWaterParticlesBurst;

	[SerializeField]
	private ParticleSystem m_landFairwayParticles;

	private ParticleSystem.MainModule m_landFairwayParticlesMain;

	private ParticleSystem.Burst m_landFairwayParticlesBurst;

	[Foldout("GoldenBall", true)]
	[SerializeField]
	private ParticleSystem m_onGoldenPopParticles;

	[SerializeField]
	private ParticleSystem m_goldenBallParticles;

	[SerializeField]
	private Gradient m_goldenBallTrailColor;

	[Foldout("Shop", true)]
	[SerializeField]
	private RectTransform m_clubHouseContainer;

	private float m_clubHouseContainerScreenXDelta;

	private float m_clubHouseContainerBaseXPosition;

	[SerializeField]
	private ParticleSystem m_collectCoinsParticles;

	[SerializeField]
	private ParticleSystem.EmissionModule m_collectCoinsEmission;

	[SerializeField]
	private ParticleSystem m_collectCoinsExplosionParticles;

	private ParticleSystem.Burst m_collectCoinsExplosionParticlesBurst;

	[SerializeField]
	private ParticleSystem m_characterUnlockParticles;

	private Action onPerfectShot;

	public Action onEndMenuAnimationEnd;

	private float ballSpeed;

	[Foldout("Orbit Shot", true)]
	[SerializeField]
	private Golfer m_golfer;

	[SerializeField]
	private ParticleSystem m_orbitClubExplosionParticlesPrefab;

	[SerializeField]
	private ParticleSystem m_orbitClubParticlesPrefab;

	[SerializeField]
	private ParticleSystem m_groundSmashParticles;

	[SerializeField]
	private SpriteRenderer m_planetImage;

	[SerializeField]
	private Image m_whiteFlashImage;

	private ParticleSystem m_orbitClubExplosionParticles;

	private ParticleSystem m_orbitClubParticles;

	[SerializeField]
	private ParticleSystem m_birdSmashParticles;

	private void Awake()
	{
		m_shotBallBurst = m_shotBallParticles.emission.GetBurst(0);
		// Keep the single-line rating visible when the font's line height exceeds its rect.
		m_gaugeShotText.verticalOverflow = VerticalWrapMode.Overflow;
		m_gaugeShotTextContainer.localScale = Vector3.zero;
		m_perfectShotUIParticles.transform.position = m_gaugeShotTextContainer.position;
		m_perfectShotUIParticles.transform.position += Vector3.forward * 1f;
		m_sunBurstBaseScale = m_sunBurstContainer.transform.localScale;
		m_gaugeArrowFeedbackImageBaseColor = m_gaugeArrowFeedbackImage.color;
		m_clubHouseContainerBaseXPosition = m_clubHouseContainer.localPosition.x;
		m_ballTrailBaseGradient = m_ballTrail.colorGradient;
	}

	public void ResetFeedbacks()
	{
		m_gaugeShotTextContainer.localScale = Vector3.zero;
		m_gaugeArrowFeedbackImage.color = m_gaugeArrowFeedbackImageBaseColor;
		m_gaugeArrowFeedbackContainer.transform.localScale = Vector3.one;
		m_sunBurstContainer.DOKill();
		m_sunBurstContainer.transform.localScale = m_sunBurstBaseScale;
		m_sunBurstContainer.gameObject.SetActive(false);
		m_clubHouseContainer.DOLocalMoveX(m_clubHouseContainerBaseXPosition, 1f).SetEase(Ease.OutBack);
		StopPerfectShotFire();
		StopGoldenBallParticles();
		onPerfectShot = (Action)Delegate.Remove(onPerfectShot, new Action(OnPerfectShot));
	}

	private void Start()
	{
		m_landGreenParticlesMain = m_landGreenParticles.main;
		m_landGreenParticlesBurst = m_landGreenParticles.emission.GetBurst(0);
		m_landSandParticlesMain = m_landSandParticles.main;
		m_landSandParticlesBurst = m_landSandParticles.emission.GetBurst(0);
		m_landWaterParticlesMain = m_landWaterParticles.main;
		m_landWaterParticlesBurst = m_landWaterParticles.emission.GetBurst(0);
		m_landFairwayParticlesMain = m_landFairwayParticles.main;
		m_landFairwayParticlesBurst = m_landFairwayParticles.emission.GetBurst(0);
		m_clubHouseContainerScreenXDelta = m_mainPanel.rect.width;
		m_collectCoinsExplosionParticlesBurst = m_collectCoinsExplosionParticles.emission.GetBurst(0);
		m_collectCoinsEmission = m_collectCoinsParticles.emission;
		StartCoroutine(BallTrailSmoothing());
	}

	public void OnShotParticles(float power)
	{
		m_shotBallBurst.count = power * (float)m_shotBallBurstCount;
		m_shotBallParticles.emission.SetBurst(0, m_shotBallBurst);
		m_shotBallParticles.Play();
		if (onPerfectShot != null)
		{
			onPerfectShot();
		}
	}

	public void OnPerfectShotUIFeedback()
	{
		m_perfectShotUIParticles.Play();
	}

	public void OnPreparePerfectShotClub()
	{
		m_preparePerfectShotParticlesClub.Play();
		m_preparePerfectShotParticlesClub2.Play();
		onPerfectShot = (Action)Delegate.Combine(onPerfectShot, new Action(OnPerfectShot));
	}

	public void OnPreparePerfectShotBall()
	{
	}

	private void OnPerfectShot()
	{
		StartPerfectShotFire();
	}

	public void OnShotGaugeStop(float shotAngle)
	{
		float endValue = 1.2f;
		if (shotAngle > ApplicationManager.config.game.minPerfectAngle && shotAngle < ApplicationManager.config.game.maxPerfectAngle)
		{
			m_sunBurstContainer.gameObject.SetActive(true);
			m_gaugeShotTextContainer.DOScale(Vector3.one * 1.5f, 0.8f).SetEase(Ease.OutElastic);
			m_sunBurstContainer.DORotate(Vector3.forward * 180f, 5f);
			m_sunBurstContainer.DOPunchScale(Vector3.one, 1f, 0, 0.5f).SetLoops(-1);
			m_gaugeShotText.text = ScriptLocalization.perfect;
			endValue = 2.1f;
		}
		else if (shotAngle > 14f && shotAngle < 46f)
		{
			m_gaugeShotTextContainer.DOScale(Vector3.one, 0.6f).SetEase(Ease.OutBack);
			m_gaugeShotText.text = ScriptLocalization.great;
			endValue = 1.7f;
		}
		else
		{
			m_gaugeShotTextContainer.DOScale(Vector3.one, 0.2f).SetEase(Ease.OutCirc);
			m_gaugeShotText.text = ScriptLocalization.cool;
		}
		Sequence s = DOTween.Sequence();
		s.Insert(0f, m_gaugeArrowFeedbackContainer.DOScale(endValue, 2f)).SetEase(Ease.OutExpo);
		s.Insert(1.5f, m_gaugeArrowFeedbackImage.DOFade(0f, 0.5f)).SetEase(Ease.OutExpo);
		m_clubHouseContainer.DOLocalMoveX(m_clubHouseContainerScreenXDelta, 1f).SetEase(Ease.InBack);
	}

	public void SetBallTrailsValues(float speed)
	{
		ballSpeed = speed;
	}

	private IEnumerator BallTrailSmoothing()
	{
		while (true)
		{
			m_ballTrail.time = Mathf.Lerp(m_ballTrail.time, ballSpeed * m_ballTrailsEmissionMultiplier, 0.3f);
			yield return false;
		}
	}

	public void PlayLandGreenParticles(float angle, Vector3 landPosition, float speed)
	{
		if (m_landGreenParticles.isStopped && speed > 1f)
		{
			landPosition.z = m_landGreenParticles.transform.position.z;
			m_landGreenParticles.transform.position = landPosition;
			speed = Mathf.Clamp(speed, 3f, 10f);
			m_landGreenParticlesBurst.count = speed * 3f;
			m_landGreenParticles.emission.SetBurst(0, m_landGreenParticlesBurst);
			m_landGreenParticlesMain.startSpeedMultiplier = speed * 0.3f;
			m_landGreenParticles.Play();
		}
	}

	public void PlayLandSandParticles(float angle, Vector3 landPosition, float speed)
	{
		if (m_landSandParticles.isStopped && speed > 1f)
		{
			landPosition.z = m_landSandParticles.transform.position.z;
			m_landSandParticles.transform.position = landPosition;
			speed = Mathf.Clamp(speed, 3f, 10f);
			m_landSandParticlesBurst.count = speed * 3f;
			m_landSandParticles.emission.SetBurst(0, m_landSandParticlesBurst);
			m_landSandParticlesMain.startSpeedMultiplier = speed * 0.3f;
			m_landSandParticles.Play();
		}
	}

	public void PlayLandFairwayParticles(float angle, Vector3 landPosition, float speed)
	{
		if (m_landFairwayParticles.isStopped && speed > 1f)
		{
			landPosition.z = m_landFairwayParticles.transform.position.z;
			m_landFairwayParticles.transform.position = landPosition;
			speed = Mathf.Clamp(speed, 3f, 10f);
			m_landFairwayParticlesBurst.count = speed * 3f;
			m_landFairwayParticles.emission.SetBurst(0, m_landFairwayParticlesBurst);
			m_landFairwayParticlesMain.startSpeedMultiplier = speed * 0.3f;
			m_landFairwayParticles.Play();
		}
	}

	public void PlayLandWaterParticles(Vector3 landPosition, float speed)
	{
		if (m_landWaterParticles.isStopped)
		{
			landPosition.z = m_landWaterParticles.transform.position.z;
			m_landWaterParticles.transform.position = landPosition;
			m_landWaterParticlesBurst.count = speed * 3f;
			m_landWaterParticles.emission.SetBurst(0, m_landWaterParticlesBurst);
			m_landWaterParticlesMain.startSpeedMultiplier = speed * 0.3f;
			m_landWaterParticles.Play();
		}
	}

	public void StartPerfectShotFire()
	{
		m_perfectShotParticlesBall2.Play();
	}

	public void StopPerfectShotFire()
	{
		m_perfectShotParticlesBall2.Stop();
	}

	public void OnCollectCoinFeedback(float coinGain)
	{
		coinGain = Mathf.Pow(coinGain, 0.75f);
		m_collectCoinsExplosionParticlesBurst.count = coinGain;
		m_collectCoinsExplosionParticles.emission.SetBurst(0, m_collectCoinsExplosionParticlesBurst);
		m_collectCoinsExplosionParticles.Play();
		m_collectCoinsEmission.rateOverTime = coinGain;
		m_collectCoinsParticles.Play();
	}

	public void ClearCollectCoinFeedback()
	{
		m_collectCoinsParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
		m_collectCoinsExplosionParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
	}

	public float ShowPlanetSprite()
	{
		float num = 1f;
		float num2 = 0.5f;
		m_planetImage.sprite = ApplicationManager.assets.planets[ApplicationManager.datas.selectedWorldId].orbitImage;
		m_planetImage.DOFade(1f, num).SetEase(Ease.InSine);
		m_whiteFlashImage.gameObject.SetActive(true);
		m_whiteFlashImage.DOFade(1f, 0.2f).SetDelay(num + num2).OnComplete(() =>
		{
			m_whiteFlashImage.DOFade(0f, 0.3f).SetDelay(0.1f);
		});
		return num + num2;
	}

	public void PlayOrbitShotClubEffects()
	{
		m_orbitClubParticles.Play();
		m_preparePerfectShotParticlesClub.Play();
		Camera.main.DOShakePosition(0.7f, Vector2.one * 1.5f).SetEase(Ease.OutCirc).SetDelay(m_orbitClubParticles.main.startDelay.constant + 0.01f)
			.SetUpdate(true);
		m_orbitClubExplosionParticles.Play();
		DOTween.To(m_golfer.GetPerfectShotSpeed, m_golfer.SetPerfectShotSpeed, 0.1f, 0.5f).SetEase(Ease.InExpo).SetDelay(0.5f)
			.OnComplete(() =>
			{
				DOTween.To(m_golfer.GetPerfectShotSpeed, m_golfer.SetPerfectShotSpeed, 1f, 0.1f).SetDelay(0.6f);
			});
	}

	private float GetTimeScale()
	{
		return Time.timeScale;
	}

	private void SetTimeScale(float value)
	{
		Time.timeScale = value;
	}

	public void PlayOrbitShotBallParticles()
	{
		Camera.main.DOShakePosition(5f, Vector2.one * 1f, 15, 90f, false).SetEase(Ease.Linear);
		Camera.main.DOShakeRotation(0.5f, Vector3.forward * 0.4f, 15, 90f, false).SetEase(Ease.Linear).SetLoops(10, LoopType.Incremental);
		m_groundSmashParticles.Play();
	}

	public void PlayOrbitShot()
	{
		m_perfectShotParticlesBall2.Play();
		ballSpeed = 60000f;
	}

	public void StopOrbitShot()
	{
		m_perfectShotParticlesBall2.Stop();
		ballSpeed = 0f;
		m_planetImage.DOFade(0f, 0f);
	}

	public void PlayBirdSmashParticles()
	{
		m_birdSmashParticles.Play();
	}

	public void UpdateGolfer(Golfer newGolfer)
	{
		m_golfer = newGolfer;
		m_orbitClubParticles = UnityEngine.Object.Instantiate(m_orbitClubParticlesPrefab, m_golfer.club.transform);
		m_orbitClubParticles.transform.localPosition = new Vector3(-0.13f, -2.02f, 0f);
		m_orbitClubExplosionParticles = UnityEngine.Object.Instantiate(m_orbitClubExplosionParticlesPrefab, m_golfer.club.transform);
		m_orbitClubExplosionParticles.transform.localPosition = new Vector3(-0.13f, -2.02f, 0f);
	}

	public void UpdateWorld(GameAssets.WorldData worldData)
	{
		Gradient[] colors = worldData.landParticlesColor;
		Gradient fallback = worldData.birdsColor != null ? worldData.birdsColor : CreateFallbackGradient();
		ParticleSystem.MinMaxGradient startColor = m_landGreenParticlesMain.startColor;
		startColor.gradient = GetLandParticleGradient(colors, 0, fallback);
		m_landGreenParticlesMain.startColor = startColor;
		startColor = m_landSandParticlesMain.startColor;
		startColor.gradient = GetLandParticleGradient(colors, 1, fallback);
		m_landSandParticlesMain.startColor = startColor;
		startColor = m_landWaterParticlesMain.startColor;
		startColor.gradient = GetLandParticleGradient(colors, 2, fallback);
		m_landWaterParticlesMain.startColor = startColor;
		startColor = m_landFairwayParticlesMain.startColor;
		startColor.gradient = GetLandParticleGradient(colors, 3, fallback);
		m_landFairwayParticlesMain.startColor = startColor;
		ParticleSystem.MainModule main = m_birdSmashParticles.main;
		startColor = main.startColor;
		startColor = worldData.birdsColor;
		main.startColor = startColor;
	}

	private static Gradient GetLandParticleGradient(Gradient[] colors, int index, Gradient fallback)
	{
		if (colors != null && index >= 0 && index < colors.Length && colors[index] != null)
		{
			return colors[index];
		}
		return fallback;
	}

	private static Gradient CreateFallbackGradient()
	{
		Gradient gradient = new Gradient();
		gradient.SetKeys(
			new GradientColorKey[]
			{
				new GradientColorKey(Color.white, 0f),
				new GradientColorKey(Color.white, 1f)
			},
			new GradientAlphaKey[]
			{
				new GradientAlphaKey(1f, 0f),
				new GradientAlphaKey(1f, 1f)
			});
		return gradient;
	}

	public void OnSetGoldenBallFeedbacks()
	{
		m_onGoldenPopParticles.Play();
		m_goldenBallParticles.Play();
		m_ballTrail.colorGradient = m_goldenBallTrailColor;
	}

	public void StopGoldenBallParticles()
	{
		m_goldenBallParticles.Stop();
		m_ballTrail.colorGradient = m_ballTrailBaseGradient;
	}

	private IEnumerator FreezeFrames(int numberOfFrames)
	{
		float deltaTime = Time.deltaTime;
		Time.timeScale = 0f;
		yield return new WaitForSecondsRealtime(deltaTime * (float)numberOfFrames);
		Time.timeScale = 1f;
		yield return false;
	}
}
