using System;
using System.Collections;
using AdsManagement;
using DG.Tweening;
using Game.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scene.MainScene.UI
{
	public class JackpotPanel : AUIPanel
	{
		[SerializeField]
		private PushButton m_jackpotButton;

		[SerializeField]
		private PushButton m_collectButton;

		[SerializeField]
		private RectTransform m_panelContainer;

		[SerializeField]
		private RectTransform m_sunBurst;

		[SerializeField]
		private float m_jackpotAnimDuration;

		[SerializeField]
		private ParticleSystem m_jackpotParticles;

		[SerializeField]
		private MultiplierText m_multiplierPrefab;

		[SerializeField]
		private Color m_blueMultiplierBackgroundColor;

		[SerializeField]
		private Color m_greenMultiplierBackgroundColor;

		[Header("Before Jackpot Animation")]
		[SerializeField]
		private RectTransform m_jackpotStick;

		[SerializeField]
		private RectTransform m_jackpotBall;

		[Header("During Jackpot Animation")]
		[SerializeField]
		private RectTransform m_jackpotContainer;

		[SerializeField]
		private RectTransform m_multiplierTextContainer;

		[SerializeField]
		private RectTransform m_portraitReelWindow;

		[SerializeField]
		private PushButton m_portraitCloseButton;

		[SerializeField]
		private Text m_portraitGainLabel;

		[SerializeField]
		private ParticleSystem m_duringJackpotParticles;

		[Header("After Jackpot Animation")]
		[SerializeField]
		private Text m_finalJackpotMultiplier;

		[SerializeField]
		private Text m_gainText;

		[SerializeField]
		private ParticleSystem m_jackpotExplosion;

		[SerializeField]
		private Image m_endJackpotImage;

		private Color m_endJackpotImageBaseColor;

		[SerializeField]
		private Animator[] m_leftLightsAnim;

		[SerializeField]
		private Animator[] m_rightLightsAnim;

		private int m_lastEarnedCoins;

		private bool m_hasPlayedJackpot;

		private bool m_hasCollected;
		private string m_tdJackpotRequest;

		private int m_jackpotMultiplier = 10;

		private bool m_rewardedVideoRewarded;

		private bool m_waitingForReward;

		private bool m_showingJackpotResult;

		private RectTransform m_winningRow;

		private int jackpotMultiplier
		{
			get
			{
				return m_jackpotMultiplier;
			}
			set
			{
				m_finalJackpotMultiplier.text = "x" + value;
				m_jackpotMultiplier = value;
			}
		}

		private new MainSceneUIManager UIManager
		{
			get
			{
				return base.UIManager as MainSceneUIManager;
			}
		}

		private void Start()
		{
			m_endJackpotImageBaseColor = m_endJackpotImage.color;
			m_endJackpotImage.gameObject.SetActive(false);
			m_collectButton.transform.localScale = Vector3.zero;
			m_jackpotButton.onClick += WatchRewardedVideo;
			m_collectButton.onClick += OnCollectClick;
		}

		private void OnEnable()
		{
			m_jackpotParticles.Play();
			m_jackpotButton.transform.localScale = Vector3.one;
			m_jackpotButton.gameObject.SetActive(true);
			TikTokAnalytics.EntryVisible(m_jackpotButton, m_jackpotButton.gameObject.activeInHierarchy, "jackpot", "jackpot");
			if (m_multiplierPrefab != null)
			{
				StartCoroutine(GenerateMultiplierTexts());
			}
			m_hasPlayedJackpot = false;
			m_hasCollected = false;
			m_tdJackpotRequest = null;
			m_waitingForReward = false;
			m_showingJackpotResult = false;
			if (m_portraitReelWindow != null)
			{
				m_jackpotButton.isInteractable = false;
				m_portraitCloseButton.isInteractable = true;
				m_portraitGainLabel.text = "Coins Earned";
			}
			for (int i = 0; i < m_leftLightsAnim.Length; i++)
			{
				m_leftLightsAnim[i].SetInteger("LightIndex", i);
				m_rightLightsAnim[i].SetInteger("LightIndex", i);
				m_leftLightsAnim[i].SetFloat("Speed", 1f);
				m_rightLightsAnim[i].SetFloat("Speed", 1f);
				m_leftLightsAnim[i].SetBool("Stop", false);
				m_rightLightsAnim[i].SetBool("Stop", false);
			}
			m_panelContainer.localScale = Vector3.zero;
			m_panelContainer.DOScale(Vector3.one, 0.4f).SetEase(Ease.OutBack);
			m_sunBurst.localScale = Vector3.zero;
			m_sunBurst.DOScale(Vector3.one, 0.4f).SetEase(Ease.OutBack);
			m_sunBurst.DORotate(new Vector3(0f, 0f, 1500f), 100f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear).SetLoops(-1);
			m_multiplierTextContainer.anchoredPosition = new Vector3(m_multiplierTextContainer.anchoredPosition.x, 0f);
			m_multiplierTextContainer.gameObject.SetActive(true);
			if (m_multiplierPrefab == null)
			{
				m_finalJackpotMultiplier.gameObject.SetActive(false);
				jackpotMultiplier = GetJackpotGain();
			}
		}

		protected override void OnDestroy()
		{
			m_jackpotButton.onClick -= WatchRewardedVideo;
			m_collectButton.onClick -= OnCollectClick;
			base.OnDestroy();
		}

		private IEnumerator GenerateMultiplierTexts()
		{
			yield return new WaitForEndOfFrame();
			IEnumerator enumerator = m_multiplierTextContainer.transform.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					Transform transform = (Transform)enumerator.Current;
					transform.gameObject.SetActive(false);
					UnityEngine.Object.Destroy(transform.gameObject);
				}
			}
			finally
			{
				IDisposable disposable2;
				IDisposable disposable = (disposable2 = enumerator as IDisposable);
				if (disposable2 != null)
				{
					disposable.Dispose();
				}
			}
			float anchorHeight = (m_panelContainer.anchorMax.y - m_panelContainer.anchorMin.y) * GetComponent<RectTransform>().rect.height;
			float sizeDeltaNormalized = m_portraitReelWindow == null ? m_panelContainer.rect.height / anchorHeight : 1f;
			for (int i = 0; i < 50; i++)
			{
				MultiplierText multiplierText = UnityEngine.Object.Instantiate(m_multiplierPrefab, m_multiplierTextContainer);
				multiplierText.color = ((i % 2 != 0) ? m_greenMultiplierBackgroundColor : m_blueMultiplierBackgroundColor);
				int randValue = UnityEngine.Random.Range(0, 100);
				int num = ApplicationManager.config.game.GetJackpotMultiplier(randValue);
				if (i == 1)
				{
					num = jackpotMultiplier;
				}
				if (i == 48)
				{
					jackpotMultiplier = m_portraitReelWindow != null && ApplicationManager.datas.isFirstJackpot ? 30 : GetJackpotGain();
					num = jackpotMultiplier;
					m_winningRow = (RectTransform)multiplierText.transform;
				}
				multiplierText.text = "x" + num;
				multiplierText.preferredHeight = m_portraitReelWindow != null
					? m_portraitReelWindow.rect.height / 3f
					: multiplierText.preferredHeight * sizeDeltaNormalized;
			}
			if (m_portraitReelWindow != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(m_multiplierTextContainer);
				m_jackpotButton.isInteractable = ApplicationManager.canWatchRewardedVideo;
			}
		}

		private void LaunchJackpot()
		{
			m_jackpotParticles.Stop();
			m_duringJackpotParticles.Play();
			m_jackpotButton.transform.DOScale(Vector3.zero, 0.5f).SetEase(Ease.InQuad);
			for (int i = 0; i < m_leftLightsAnim.Length; i++)
			{
				m_leftLightsAnim[i].SetFloat("Speed", 2f);
				m_rightLightsAnim[i].SetFloat("Speed", 2f);
			}
			if (m_jackpotStick != null)
			{
				Sequence sequence = DOTween.Sequence();
				sequence.Insert(0f, m_jackpotStick.DOScaleY(-1f, 0.5f).SetEase(Ease.InOutCubic));
				sequence.Insert(0f, m_jackpotBall.DOAnchorPosY((0f - m_jackpotBall.anchoredPosition.y) * 12f, 0.5f).SetEase(Ease.InOutCubic));
				sequence.SetLoops(2, LoopType.Yoyo);
			}
			m_jackpotContainer.DOShakeRotation(0.3f, new Vector3(0f, 0f, 13f)).SetEase(Ease.InSine).SetDelay(0.8f)
				.SetLoops(10)
				.OnStepComplete(() =>
				{
					if (ApplicationManager.datas.isVibrationActive)
					{
						HapticFeedback.DoHaptic(HapticFeedback.HapticForce.Light);
					}
				});
			float scrollTarget = m_multiplierTextContainer.rect.height - 915f;
			if (m_portraitReelWindow != null)
			{
				Vector3 winnerCenter = m_winningRow.TransformPoint(m_winningRow.rect.center);
				float winnerY = m_portraitReelWindow.InverseTransformPoint(winnerCenter).y;
				scrollTarget = m_multiplierTextContainer.anchoredPosition.y + m_portraitReelWindow.rect.center.y - winnerY;
				if (ApplicationManager.datas.isFirstJackpot)
				{
					GetJackpotGain();
				}
			}
			m_multiplierTextContainer.DOAnchorPosY(scrollTarget, m_jackpotAnimDuration).SetEase(Ease.InBack, 0.5f).SetDelay(0.5f);
			m_sunBurst.DOKill();
			m_sunBurst.DORotate(new Vector3(0f, 0f, 600f), m_jackpotAnimDuration * 2f, RotateMode.LocalAxisAdd);
			StartCoroutine(WaitforJackpotEnd());
			ApplicationManager.datas.jackpotProgression = 0;
			m_hasPlayedJackpot = true;
		}

		private IEnumerator WaitforJackpotEnd()
		{
			yield return new WaitForSeconds(m_jackpotAnimDuration + 0.5f);
			JackpotEnd();
			yield return false;
		}

		private void JackpotEnd()
		{
			m_showingJackpotResult = true;
			if (m_portraitReelWindow != null)
			{
				m_portraitCloseButton.isInteractable = true;
				m_portraitGainLabel.text = "Jackpot Coins";
			}
			m_endJackpotImage.gameObject.SetActive(true);
			m_endJackpotImage.DOFade(0f, 0.5f).SetEase(Ease.OutCubic);
			m_jackpotExplosion.Play();
			m_jackpotParticles.Play();
			m_duringJackpotParticles.Stop();
			for (int i = 0; i < m_leftLightsAnim.Length; i++)
			{
				m_leftLightsAnim[i].SetFloat("Speed", 1f);
				m_rightLightsAnim[i].SetFloat("Speed", 1f);
			}
			m_jackpotContainer.DOKill();
			m_jackpotContainer.rotation = Quaternion.identity;
			if (m_multiplierPrefab == null)
			{
				m_finalJackpotMultiplier.gameObject.SetActive(true);
				m_finalJackpotMultiplier.rectTransform.DOPunchScale(Vector3.one * 0.5f, 1f, 5).SetLoops(-1);
				m_multiplierTextContainer.DOKill();
				m_multiplierTextContainer.gameObject.SetActive(false);
			}
			m_sunBurst.DOKill();
			m_sunBurst.localScale = Vector3.one;
			m_sunBurst.DORotate(new Vector3(0f, 0f, 1500f), 100f, RotateMode.WorldAxisAdd).SetEase(Ease.Linear).SetLoops(-1);
			m_gainText.text = (m_lastEarnedCoins * jackpotMultiplier).ToString("n0", ApplicationManager.currentCulture);
			m_gainText.transform.DOPunchScale(Vector3.one * (m_portraitReelWindow != null ? 0.18f : 1f), 1f, 3);
			m_collectButton.gameObject.SetActive(true);
			m_collectButton.transform.DOScale(Vector3.one, 1f).SetEase(Ease.InQuad);
			m_collectButton.transform.DOPunchRotation(new Vector3(0f, 0f, 5f), 2f, 3, 0.5f).SetDelay(1f).SetLoops(-1);
			UISounds.PlayCongratulationSound();
		}

		private void OnCollectClick()
		{
			if (m_portraitReelWindow != null)
			{
				m_portraitCloseButton.isInteractable = false;
			}
			m_collectButton.DOComplete();
			m_collectButton.DOKill();
			m_collectButton.gameObject.SetActive(false);
			m_panelContainer.DOScale(Vector3.zero, 0.2f).SetEase(Ease.InSine).OnComplete(OnBackButtonPressed);
			m_sunBurst.DOScale(Vector3.zero, 0.2f).SetEase(Ease.InSine);
		}

		private int GetJackpotGain()
		{
			if (ApplicationManager.datas.isFirstJackpot)
			{
				ApplicationManager.datas.isFirstJackpot = false;
				AnalyticsManager.NewDesignEvent("first_jackpot", true, true, true, true);
				return 30;
			}
			int randValue = UnityEngine.Random.Range(0, 100);
			return ApplicationManager.config.game.GetJackpotMultiplier(randValue);
		}

		private void WatchRewardedVideo()
		{
			if (m_waitingForReward || m_hasPlayedJackpot || !ApplicationManager.canWatchRewardedVideo)
			{
				return;
			}
			m_waitingForReward = true;
			if (m_portraitReelWindow != null)
			{
				m_portraitCloseButton.isInteractable = false;
			}
			m_rewardedVideoRewarded = false;
			m_jackpotButton.gameObject.SetActive(false);
			TikTokAnalytics.EntryClick("jackpot", "jackpot");
			UIManager.sceneManager.ShowRewarded(OnJackpotRewardedEnd, placement: "jackpot");
		}

		private void OnJackpotRewardedEnd(RewardedVideoEvent adEvent)
		{
			if (!isActiveAndEnabled || !m_waitingForReward || m_rewardedVideoRewarded)
			{
				return;
			}
			switch (adEvent)
			{
			case RewardedVideoEvent.Closed:
			case RewardedVideoEvent.Failed:
				m_waitingForReward = false;
				m_jackpotButton.gameObject.SetActive(true);
				m_jackpotButton.isInteractable = ApplicationManager.canWatchRewardedVideo;
				if (m_portraitReelWindow != null)
				{
					m_portraitCloseButton.isInteractable = true;
				}
				UIManager.ClosePopup<ProcessingPopup>();
				break;
			case RewardedVideoEvent.Rewarded:
				m_waitingForReward = false;
				m_rewardedVideoRewarded = true;
				UIManager.sceneManager.rewardedShown = true;
				AnalyticsManager.NewDesignEvent("rewarded_shown", false, true);
				AnalyticsManager.NewDesignEvent("rewarded_jackpot", false, true);
				AnalyticsManager.NewDesignEvent("rewarded_shown", "source", "rewarded_jackpot");
				UIManager.ClosePopup<ProcessingPopup>();
				m_tdJackpotRequest = TikTokAnalytics.CurrentRewardRequest;
				LaunchJackpot();
				break;
			}
		}

		public void SetLastEarnedCoin(int value)
		{
			m_lastEarnedCoins = value;
			m_gainText.text = value.ToString("n0", ApplicationManager.currentCulture);
		}

		public override bool OnBackAction()
		{
			if (m_portraitReelWindow != null && (m_waitingForReward || (m_hasPlayedJackpot && !m_showingJackpotResult)))
			{
				return false;
			}
			OnClose();
			return base.OnBackAction();
		}

		protected override void OnBackButtonPressed()
		{
			OnClose();
			base.OnBackButtonPressed();
		}

		private void OnClose()
		{
			if (!m_hasCollected)
			{
				m_hasCollected = true;
				m_multiplierTextContainer.DOKill();
				m_multiplierTextContainer.gameObject.SetActive(false);
				m_endJackpotImage.color = m_endJackpotImageBaseColor;
				m_endJackpotImage.gameObject.SetActive(false);
				if (m_portraitReelWindow != null)
				{
					m_gainText.transform.DOKill();
					m_gainText.transform.localScale = Vector3.one;
					m_collectButton.transform.DOKill();
					m_jackpotParticles.Stop();
					m_jackpotExplosion.Stop();
				}
				m_finalJackpotMultiplier.rectTransform.DOKill();
				m_finalJackpotMultiplier.rectTransform.localScale = Vector3.one;
				m_jackpotButton.transform.DOComplete();
				m_jackpotButton.transform.DOKill();
				m_jackpotButton.transform.localScale = Vector3.one;
				for (int i = 0; i < m_leftLightsAnim.Length; i++)
				{
					m_leftLightsAnim[i].SetBool("Stop", true);
					m_rightLightsAnim[i].SetBool("Stop", true);
				}
				m_collectButton.gameObject.SetActive(false);
				m_collectButton.transform.localScale = Vector3.zero;
				m_collectButton.transform.localRotation = Quaternion.identity;
				m_sunBurst.DOKill();
				m_sunBurst.localRotation = Quaternion.identity;
				m_sunBurst.localScale = Vector3.zero;
				for (int j = 0; j < m_leftLightsAnim.Length; j++)
				{
					m_leftLightsAnim[j].SetBool("Stop", true);
					m_rightLightsAnim[j].SetBool("Stop", true);
				}
				m_panelContainer.localScale = Vector3.zero;
				UIManager.GetPanel<EndGamePanel>().OnCloseJackpotPopup(jackpotMultiplier, m_hasPlayedJackpot, m_tdJackpotRequest);
			}
		}
	}
}
