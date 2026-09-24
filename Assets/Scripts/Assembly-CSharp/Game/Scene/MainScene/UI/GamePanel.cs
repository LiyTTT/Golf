using System.Collections;
using System.Text.RegularExpressions;
using AdsManagement;
using DG.Tweening;
using Game.UI;
using I2.Loc;
using MobileJoyPad;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scene.MainScene.UI
{
	public sealed class GamePanel : AUIPanel
	{
		[SerializeField]
		private ShotArea m_shotArea;

		[Header("Hole Feedbacks")]
		[SerializeField]
		private WordAnimator m_wordAnimator;

		[SerializeField]
		private string m_birdieText;

		[SerializeField]
		private Color m_birdieColor = Color.white;

		[SerializeField]
		private Image m_birdieImage;

		private Vector3 m_birdieImageBaseScale;

		[SerializeField]
		private string m_eagleText;

		[SerializeField]
		private Color m_eagleColor = Color.white;

		[SerializeField]
		private Image m_eagleImage;

		private Vector3 m_eagleImageBaseScale;

		[SerializeField]
		private string m_albatrosText;

		[SerializeField]
		private Color m_albatrosColor = Color.white;

		[SerializeField]
		private Image m_albatrosImage;

		private Vector3 m_albatrosImageBaseScale;

		[SerializeField]
		private Image m_sunBurstImage;

		private Vector3 m_sunBurstImageBaseScale;

		[SerializeField]
		private GameManager.HoleScores testAnim;

		private Sequence holeSequence;

		[SerializeField]
		private ParticleSystem m_fireworksParticles;

		[Header("One More Chance")]
		[SerializeField]
		private PushButton m_oneMoreChanceButton;

		[SerializeField]
		private PushButton m_giveUpButton;

		[SerializeField]
		private float m_giveUpTime = 3f;

		[Header("Tuto")]
		[SerializeField]
		private RectTransform m_greenTutoContainer;

		[SerializeField]
		private Image m_greenTutoThumb;

		private TutoThumbMovement m_tutoThumbMovement;

		private Coroutine m_tutoThumbCoroutine;

		private bool m_rewardedVideoRewarded;

		private new MainSceneUIManager UIManager
		{
			get
			{
				return base.UIManager as MainSceneUIManager;
			}
		}

		protected override void Awake()
		{
			base.Awake();
			m_birdieImageBaseScale = m_birdieImage.rectTransform.localScale;
			m_eagleImageBaseScale = m_eagleImage.rectTransform.localScale;
			m_albatrosImageBaseScale = m_albatrosImage.rectTransform.localScale;
			m_sunBurstImageBaseScale = m_sunBurstImage.rectTransform.localScale;
			holeSequence = DOTween.Sequence();
			m_giveUpButton.gameObject.SetActive(false);
			m_oneMoreChanceButton.gameObject.SetActive(false);
			m_tutoThumbMovement = m_greenTutoThumb.gameObject.GetComponent<TutoThumbMovement>();
		}

		private void OnEnable()
		{
			Color white = Color.white;
			white.a = 0f;
			m_birdieImage.color = white;
			m_birdieImage.rectTransform.localScale = m_birdieImageBaseScale;
			m_eagleImage.rectTransform.localScale = m_eagleImageBaseScale;
			m_eagleImage.color = white;
			m_albatrosImage.rectTransform.localScale = m_albatrosImageBaseScale;
			m_albatrosImage.color = white;
			m_sunBurstImage.rectTransform.localScale = m_sunBurstImageBaseScale;
			m_sunBurstImage.transform.rotation = Quaternion.identity;
			m_greenTutoThumb.color = new Color(1f, 1f, 1f, 0f);
			m_greenTutoThumb.gameObject.SetActive(false);
			m_giveUpButton.onClick += StopGame;
			m_giveUpButton.gameObject.SetActive(false);
		}

		protected override void OnDisable()
		{
			m_giveUpButton.gameObject.SetActive(false);
			m_oneMoreChanceButton.gameObject.SetActive(false);
			m_oneMoreChanceButton.onClick -= WatchVideo;
			m_shotArea.onPress.RemoveListener(FadeTuto);
			base.OnDisable();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
		}

		public void OnFirstGreenLanding()
		{
			m_shotArea.onPress.AddListener(FadeTuto);
			m_greenTutoContainer.localScale = UIManager.sceneManager.GetGolferDirection();
			m_tutoThumbCoroutine = StartCoroutine(TutoGreenShot());
		}

		private IEnumerator TutoGreenShot()
		{
			yield return new WaitForSeconds(1f);
			m_greenTutoThumb.gameObject.SetActive(true);
			m_greenTutoThumb.DOFade(1f, 0.5f);
			yield return new WaitForEndOfFrame();
			Vector2 baseThumbPosition = m_greenTutoThumb.rectTransform.localPosition;
			while (!InputManager.IsMoving)
			{
				Vector2 axis = (baseThumbPosition - (Vector2)m_greenTutoThumb.rectTransform.localPosition) * UIManager.transform.localScale.x * 0.1f;
				axis.Scale(m_greenTutoContainer.localScale);
				UIManager.sceneManager.TutoGreenShot(axis, m_tutoThumbMovement.isThumbDown);
				yield return null;
			}
			m_greenTutoThumb.DOFade(0f, 0.1f);
			yield return false;
		}

		private void FadeTuto()
		{
			if (m_tutoThumbCoroutine != null)
			{
				StopCoroutine(m_tutoThumbCoroutine);
			}
			m_greenTutoThumb.DOKill();
			m_greenTutoThumb.DOComplete();
			m_greenTutoThumb.DOFade(0f, 0.1f);
			m_shotArea.onPress.RemoveListener(FadeTuto);
		}

		public void OnOtherGreenLanding()
		{
			m_giveUpButton.gameObject.SetActive(true);
			m_oneMoreChanceButton.gameObject.SetActive(true);
			m_giveUpButton.Hide(0f);
			m_oneMoreChanceButton.Hide(0f);
			if (ApplicationManager.canWatchRewardedVideo)
			{
				m_oneMoreChanceButton.Show(0.5f);
				StartCoroutine(ShowButton(m_giveUpButton, m_giveUpTime, 0.5f));
				m_oneMoreChanceButton.isInteractable = true;
				m_oneMoreChanceButton.onClick += WatchVideo;
			}
			else
			{
				m_giveUpButton.Show(0.5f);
				m_oneMoreChanceButton.isInteractable = false;
				m_oneMoreChanceButton.Hide(0f);
			}
		}

		public void WatchVideo()
		{
			StopAllCoroutines();
			m_oneMoreChanceButton.onClick -= WatchVideo;
			m_rewardedVideoRewarded = false;
			UIManager.sceneManager.ShowRewarded(OnRewardedVideoEnd);
		}

		public void OnOneMoreChance()
		{
			m_oneMoreChanceButton.Hide(0.2f);
			m_giveUpButton.Hide(0.2f);
			UIManager.sceneManager.OneMoreChance();
		}

		private void StopGame()
		{
			UIManager.sceneManager.StopGame();
			m_giveUpButton.onClick -= StopGame;
		}

		private void OnRewardedVideoEnd(RewardedVideoEvent adEvent)
		{
			switch (adEvent)
			{
			case RewardedVideoEvent.Closed:
				if (!m_rewardedVideoRewarded)
				{
					UIManager.CloseActivePopup(true);
					OnOtherGreenLanding();
				}
				break;
			case RewardedVideoEvent.Failed:
				UIManager.CloseActivePopup(true);
				OnOtherGreenLanding();
				break;
			case RewardedVideoEvent.Rewarded:
				m_rewardedVideoRewarded = true;
				UIManager.sceneManager.rewardedShown = true;
				AnalyticsManager.NewDesignEvent("rewarded_shown", false, true);
				AnalyticsManager.NewDesignEvent("rewarded_putt_retry", false, true);
				AnalyticsManager.NewDesignEvent("rewarded_shown", "source", "rewarded_putt_retry");
				OnOneMoreChance();
				UIManager.CloseActivePopup(true);
				break;
			}
		}

		private IEnumerator ShowButton(PushButton button, float waitTime, float fadeTime)
		{
			yield return new WaitForSeconds(waitTime);
			button.Show(fadeTime);
			yield return false;
		}

		private IEnumerator HideButton(PushButton button, float waitTime, float fadeTime)
		{
			yield return new WaitForSeconds(waitTime);
			button.Hide(fadeTime);
			yield return false;
		}

		private IEnumerator WaitHoleTest()
		{
			yield return new WaitForSeconds(0.2f);
			OnHoleLanding(testAnim);
			yield return false;
		}

		public void OnHoleLanding(GameManager.HoleScores score)
		{
			Image image = m_birdieImage;
			switch (score)
			{
			case GameManager.HoleScores.Birdie:
				m_wordAnimator.AnimateWordsSequence(Regex.Split(ScriptLocalization.birdie, string.Empty), m_birdieColor, 0.05f, 1f, out holeSequence);
				break;
			case GameManager.HoleScores.Eagle:
				m_wordAnimator.AnimateWordsSequence(Regex.Split(ScriptLocalization.eagle, string.Empty), m_eagleColor, 0.05f, 1f, out holeSequence);
				image = m_eagleImage;
				holeSequence.Insert(0.8f, m_sunBurstImage.rectTransform.DOScale(Vector3.one * 3f, 0.5f).SetEase(Ease.OutCirc));
				break;
			case GameManager.HoleScores.Albatros:
				m_wordAnimator.AnimateWordsSequence(Regex.Split(ScriptLocalization.albatros, string.Empty), m_albatrosColor, 0.05f, 1f, out holeSequence);
				image = m_albatrosImage;
				holeSequence.Insert(0.8f, m_sunBurstImage.rectTransform.DOScale(Vector3.one * 3f, 0.8f).SetEase(Ease.OutBack));
				holeSequence.Insert(0.8f, m_sunBurstImage.rectTransform.DORotate(Vector3.forward * 30f, 6f));
				StartCoroutine(PlayFireworks(0.3f));
				break;
			}
			UISounds.PlayBirdSound(score);
			holeSequence.Insert(0.8f, image.DOFade(1f, 0.3f).SetEase(Ease.InCirc));
			holeSequence.Insert(0.8f, image.rectTransform.DOScale(Vector3.one * 1.5f, 0.5f).SetEase(Ease.InCirc));
			holeSequence.Insert(1.25f, image.rectTransform.DOPunchRotation(Vector3.forward * 20f, 0.5f));
		}

		private IEnumerator PlayFireworks(float delay)
		{
			yield return new WaitForSeconds(delay);
			m_fireworksParticles.Play();
			yield return false;
		}
	}
}
