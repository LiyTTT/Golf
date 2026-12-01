using System;
using System.Collections;
using AdsManagement;
using DG.Tweening;
using Game.UI;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scene.MainScene.UI
{
	public partial class GiftWheelPanel : AUIPanel
	{
		[SerializeField]
		private PushButton m_closeButton;

		[SerializeField]
		private RectTransform m_container;

		[SerializeField]
		private PushButton m_spinButton;

		[SerializeField]
		private PushButton m_divideTimeButton;

		[SerializeField]
		private PushButton m_collectButton;

		[SerializeField]
		private PushButton m_collectX2Button;

		[SerializeField]
		private Text m_wheelReadyText;

		[SerializeField]
		private Text m_timeRemainingText;

		[SerializeField]
		private Text m_timeRemaining2Text;

		[SerializeField]
		private GameObject m_wheelHide;

		[SerializeField]
		private GameObject m_portraitWheelDisplay;

		[SerializeField]
		private RectTransform m_giftWheel;

		[SerializeField]
		private RectTransform m_sunBurst;

		[SerializeField]
		private RectTransform m_closeButtonContainer;

		[SerializeField]
		private Image m_background;

		[SerializeField]
		private Animator[] m_leftLightsAnim;

		[SerializeField]
		private Animator[] m_rightLightsAnim;

		[SerializeField]
		private GameObject m_wheelGiftParent;

		private GiftWheelCard[] m_wheelGifts;

		[SerializeField]
		private Sprite m_ballSprite;

		[SerializeField]
		private Sprite m_goldSprite;

		[SerializeField]
		private Sprite m_diamondSprite;

		[SerializeField]
		private AnimationCurve m_spinCurve;

		[SerializeField]
		private ParticleSystem m_giftParticles;

		[SerializeField]
		private GiftWheelCard m_endWheelGift;

		private bool m_isRewarded;

		private int m_giftIndex;

		private bool m_hasSpin;

		private Sequence m_openSequence;

		private Sequence m_endSpinWheelSequence;

		private Sequence m_endSpinGiftSequence;

		private Sequence m_collectCloseSequence;

		private bool m_freeGiftActivated;

		private new MainSceneUIManager UIManager
		{
			get
			{
				return base.UIManager as MainSceneUIManager;
			}
		}

		protected override void Awake()
		{
			float atPosition = 0.05f;
			m_openSequence = DOTween.Sequence();
			m_openSequence.Insert(0f, m_background.DOFade(0f, 0.5f).SetEase(Ease.OutQuint).From());
			m_openSequence.Insert(0f, m_sunBurst.DOScale(0f, 0.5f).SetEase(Ease.OutBack).From());
			if (m_portraitWheelDisplay == null)
			{
				m_openSequence.Insert(0f, m_closeButtonContainer.DOAnchorPosX(m_closeButtonContainer.localPosition.x + 500f, 0.5f).SetEase(Ease.OutBack).From());
			}
			m_openSequence.Insert(atPosition, m_spinButton.transform.DOScale(0f, 0.5f).SetEase(Ease.OutBack).From());
			m_openSequence.Insert(atPosition, m_divideTimeButton.transform.DOScale(0f, 0.5f).SetEase(Ease.OutBack).From());
			m_openSequence.Pause();
			m_openSequence.SetAutoKill(false);
			m_endSpinWheelSequence = DOTween.Sequence();
			m_endSpinWheelSequence.Append(m_spinButton.transform.DOScale(0f, 0.5f).SetEase(Ease.InBack));
			m_endSpinWheelSequence.Insert(atPosition, m_sunBurst.DOScale(0f, 0.5f).SetEase(Ease.InBack));
			m_endSpinWheelSequence.Pause();
			m_endSpinWheelSequence.SetAutoKill(false);
			m_endSpinGiftSequence = DOTween.Sequence();
			m_endSpinGiftSequence.Append(m_collectButton.transform.DOScale(1f, 0.5f).SetEase(Ease.OutBack));
			if (m_collectX2Button != null)
			{
				m_endSpinGiftSequence.Insert(0f, m_collectX2Button.transform.DOScale(1f, 0.5f).SetEase(Ease.OutBack));
			}
			m_endSpinGiftSequence.Insert(atPosition, m_endWheelGift.transform.DOScale(1f, 0.5f).SetEase(Ease.OutBack));
			m_endSpinGiftSequence.Insert(atPosition, m_sunBurst.DOScale(1f, 0.5f).SetEase(Ease.OutBack));
			m_endSpinGiftSequence.Pause();
			m_endSpinGiftSequence.SetAutoKill(false);
			m_spinButton.onClick += Spin;
			m_divideTimeButton.onClick += DivideTime;
			m_collectButton.onClick += Collect;
			if (m_collectX2Button != null)
			{
				m_collectX2Button.onClick += CollectX2;
			}
			base.Awake();
		}

		private void Start()
		{
			m_wheelGifts = m_wheelGiftParent.GetComponentsInChildren<GiftWheelCard>();
			float num = ((!(m_container != null)) ? (-1f) : m_container.sizeDelta.y);
			float num2 = 22.5f;
			for (int i = 0; i < m_wheelGifts.Length; i++)
			{
				InitGift(m_wheelGifts[i], i, num2);
				num2 += 45f;
				if (m_container != null)
				{
					m_wheelGifts[i].giftText.fontSize = ((!(num < 0f)) ? 200 : 150);
				}
			}
		}

		private void OnEnable()
		{
			ResetTikTokWheelState();
			int lightCount = 0;
			if (m_leftLightsAnim != null && m_rightLightsAnim != null)
			{
				lightCount = Mathf.Min(m_leftLightsAnim.Length, m_rightLightsAnim.Length);
			}
			for (int i = 0; i < lightCount; i++)
			{
				if (m_leftLightsAnim[i] == null || m_rightLightsAnim[i] == null)
				{
					continue;
				}
				m_leftLightsAnim[i].SetInteger("LightIndex", i);
				m_rightLightsAnim[i].SetInteger("LightIndex", i);
				m_leftLightsAnim[i].SetFloat("Speed", 0.5f);
				m_rightLightsAnim[i].SetFloat("Speed", 0.5f);
				m_leftLightsAnim[i].SetBool("Stop", false);
				m_rightLightsAnim[i].SetBool("Stop", false);
			}
			ShowWheelDisplay();
			m_spinButton.isInteractable = true;
			m_divideTimeButton.isInteractable = true;
			m_hasSpin = true;
			m_closeButton.isInteractable = true;
			m_openSequence.Restart();
			m_sunBurst.DORotate(new Vector3(0f, 0f, 360f), 20f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear).SetLoops(-1, LoopType.Incremental);
			StartCoroutine(CheckFreeGift());
		}

		protected override void OnDestroy()
		{
			m_spinButton.onClick -= Spin;
			m_collectButton.onClick -= Collect;
			m_divideTimeButton.onClick -= DivideTime;
			if (m_collectX2Button != null)
			{
				m_collectX2Button.onClick -= CollectX2;
			}
			base.OnDestroy();
		}

		protected override void OnDisable()
		{
			m_collectCloseSequence?.Kill();
			m_collectCloseSequence = null;
			CancelTikTokWheelOperations();
			m_sunBurst.DOKill();
			base.OnDisable();
		}

		private IEnumerator CheckFreeGift()
		{
			if (m_tikTokWheelMode) {
				var interval = new WaitForSecondsRealtime(1);
				while (true) { RefreshTikTokWheel(); yield return interval; }
			}
			m_divideTimeButton.gameObject.SetActive(true);
			if (m_wheelReadyText != null)
			{
				m_wheelReadyText.gameObject.SetActive(false);
			}
			m_timeRemainingText.gameObject.SetActive(true);
			m_timeRemaining2Text.gameObject.SetActive(true);
			m_spinButton.gameObject.SetActive(false);
			m_wheelHide.SetActive(true);
			WaitForSeconds oneSecoundWait = new WaitForSeconds(1f);
			while (!m_freeGiftActivated)
			{
				int timeRemaining = (int)(14400 - (ApplicationManager.utcTime - ApplicationManager.datas.lastFreeGiftTime));
				if (timeRemaining <= 0)
				{
					m_freeGiftActivated = true;
					continue;
				}
				TimeSpan time = TimeSpan.FromSeconds(timeRemaining);
				m_timeRemainingText.text = string.Format("{0:D2}:{1:D2}:{2:D2}", time.Hours, time.Minutes, time.Seconds);
				TimeSpan time2 = TimeSpan.FromSeconds(timeRemaining / 2);
				m_timeRemaining2Text.text = ScriptLocalization.divide_countdown_tooltip + string.Format("{0:D2}:{1:D2}:{2:D2}", time2.Hours, time2.Minutes, time2.Seconds) + ")";
				yield return oneSecoundWait;
			}
			m_divideTimeButton.gameObject.SetActive(false);
			m_timeRemainingText.gameObject.SetActive(false);
			m_timeRemaining2Text.gameObject.SetActive(false);
			m_spinButton.gameObject.SetActive(true);
			m_wheelHide.SetActive(false);
			if (m_portraitWheelDisplay != null && m_wheelReadyText != null)
			{
				m_wheelReadyText.gameObject.SetActive(true);
			}
		}

		private void ShowWheelDisplay()
		{
			if (m_portraitWheelDisplay == null)
			{
				return;
			}
			m_endSpinGiftSequence.Pause();
			m_portraitWheelDisplay.SetActive(true);
			m_endWheelGift.gameObject.SetActive(false);
			m_endWheelGift.transform.localScale = Vector3.zero;
			m_collectButton.transform.localScale = Vector3.zero;
			if (m_collectX2Button != null)
			{
				m_collectX2Button.transform.localScale = Vector3.zero;
			}
		}

		private void Spin()
		{
			if (m_tikTokWheelMode) { BeginTikTokSpin(false); return; }
			ShowWheelDisplay();
			if (m_wheelReadyText != null)
			{
				m_wheelReadyText.gameObject.SetActive(false);
			}
			float z = UnityEngine.Random.Range(1800f, 2160f);
			Tweener tweener = m_giftWheel.DORotate(new Vector3(0f, 0f, z), 3f, RotateMode.LocalAxisAdd).SetEase(m_spinCurve);
			tweener.onComplete = (TweenCallback)Delegate.Combine(tweener.onComplete, new TweenCallback(StopSpin));
			if (m_portraitWheelDisplay == null)
			{
				m_closeButtonContainer.DOAnchorPosX(m_closeButtonContainer.localPosition.x + 500f, 0.5f).SetEase(Ease.InBack);
			}
			m_spinButton.isInteractable = false;
			m_closeButton.isInteractable = false;
			for (int i = 0; i < m_leftLightsAnim.Length; i++)
			{
				m_leftLightsAnim[i].SetFloat("Speed", 2f);
				m_rightLightsAnim[i].SetFloat("Speed", 2f);
			}
			m_sunBurst.DOKill();
			m_sunBurst.DORotate(new Vector3(0f, 0f, 360f), 4f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear).SetLoops(-1, LoopType.Incremental);
		}

		private void DivideTime()
		{
			if (m_tikTokWheelMode) { RequestTikTokWheelAd(false); return; }
			if (!ApplicationManager.canWatchRewardedVideo)
			{
				return;
			}
			m_divideTimeButton.isInteractable = false;
			m_collectButton.isInteractable = false;
			if (m_collectX2Button != null)
			{
				m_collectX2Button.isInteractable = false;
			}
			WatchReduceCooldownRewarded();
		}

		private void StopSpin()
		{
			if (m_tikTokWheelMode) {
				if (!m_tikTokSpinning) return;
				m_tikTokSpinning = false;
				m_tikTokRevealing = true;
				m_tikTokShowingPrize = true;
				m_giftIndex = -1;
			}
			m_sunBurst.DOKill();
			m_sunBurst.DORotate(new Vector3(0f, 0f, 360f), 20f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear).SetLoops(-1, LoopType.Incremental);
			for (int i = 0; i < m_leftLightsAnim.Length; i++)
			{
				m_leftLightsAnim[i].SetFloat("Speed", 0.5f);
				m_rightLightsAnim[i].SetFloat("Speed", 0.5f);
			}
			for (int j = 0; j < m_wheelGifts.Length; j++)
			{
				if (m_wheelGifts[j].transform.eulerAngles.z >= 337.5f || m_wheelGifts[j].transform.eulerAngles.z <= 22.5f)
				{
					InitGift(m_endWheelGift, j, 0f);
					m_giftIndex = j;
				}
			}
			GetGift();
			m_closeButton.isInteractable = !m_tikTokWheelMode;
			StartCoroutine(StopSpinSequence());
		}

		private IEnumerator StopSpinSequence()
		{
			yield return new WaitForSeconds(0.5f);
			m_endSpinWheelSequence.Restart();
			yield return new WaitForSeconds(m_endSpinWheelSequence.Duration());
			if (m_portraitWheelDisplay != null)
			{
				m_portraitWheelDisplay.SetActive(false);
				m_endWheelGift.gameObject.SetActive(true);
			}
			m_collectButton.isInteractable = !m_tikTokWheelMode;
			if (m_collectX2Button != null)
			{
				m_collectX2Button.isInteractable = !m_tikTokWheelMode;
			}
			m_hasSpin = true;
			m_endSpinGiftSequence.Restart();
			yield return new WaitForSeconds(m_endSpinGiftSequence.Duration());
			m_giftParticles.Play();
			UISounds.PlayCongratulationSound();
			if (m_tikTokWheelMode) { m_tikTokRevealing = false; RefreshTikTokWheel(); }
		}

		private void GetGift()
		{
			if (m_tikTokWheelMode) {
				if (m_tikTokPrizeGranted) return;
				m_tikTokPrizeGranted = true;
			}
			var gifts = ApplicationManager.config != null && ApplicationManager.config.game != null
				? ApplicationManager.config.game.wheelGifts
				: null;
			if (gifts == null || m_giftIndex < 0 || m_giftIndex >= gifts.Length)
			{
				if (!m_tikTokWheelMode) UIManager.sceneManager.ResetFreeGift();
				return;
			}
			var tdBefore = TikTokAnalytics.RewardSnapshot.Capture();
			switch (gifts[m_giftIndex].type)
			{
			case GameConfig.GameSettings.WheelGiftType.Diamond:
				ApplicationManager.datas.diamonds += gifts[m_giftIndex].amount;
				UIManager.sceneManager.UpdateCurrencies();
				break;
			case GameConfig.GameSettings.WheelGiftType.Gold:
				ApplicationManager.datas.coins += gifts[m_giftIndex].amount;
				UIManager.sceneManager.UpdateCurrencies();
				break;
			case GameConfig.GameSettings.WheelGiftType.GoldenBall:
				ApplicationManager.datas.AddBalls(1, gifts[m_giftIndex].amount);
				ApplicationManager.datas.selectedBallId = 1;
				UIManager.sceneManager.UpdateBall();
				break;
			case GameConfig.GameSettings.WheelGiftType.RedBall:
				ApplicationManager.datas.AddBalls(2, gifts[m_giftIndex].amount);
				ApplicationManager.datas.selectedBallId = 2;
				UIManager.sceneManager.UpdateBall();
				break;
			case GameConfig.GameSettings.WheelGiftType.BlueBall:
				ApplicationManager.datas.AddBalls(4, gifts[m_giftIndex].amount);
				ApplicationManager.datas.selectedBallId = 4;
				UIManager.sceneManager.UpdateBall();
				break;
			case GameConfig.GameSettings.WheelGiftType.VioletBall:
				ApplicationManager.datas.AddBalls(3, gifts[m_giftIndex].amount);
				ApplicationManager.datas.selectedBallId = 3;
				UIManager.sceneManager.UpdateBall();
				break;
			case GameConfig.GameSettings.WheelGiftType.OrangeBall:
				ApplicationManager.datas.AddBalls(5, gifts[m_giftIndex].amount);
				ApplicationManager.datas.selectedBallId = 5;
				UIManager.sceneManager.UpdateBall();
				break;
			}
			if (!m_tikTokWheelMode || m_tikTokFreeSpin) UIManager.sceneManager.ResetFreeGift();
			if (m_tikTokWheelMode && !m_tikTokFreeSpin) tdBefore.Report(m_tdWheelRequest);
			if (m_tikTokWheelMode) ApplicationManager.SaveGameDatas();
		}

		private void Collect()
		{
			if (m_collectCloseSequence != null ||
				(m_tikTokWheelMode && (m_tikTokSpinning || m_tikTokAdPending || m_tikTokRevealing || !m_tikTokShowingPrize)))
			{
				return;
			}
			m_freeGiftActivated = false;
			m_closeButton.isInteractable = false;
			m_collectButton.isInteractable = false;
			if (m_collectX2Button != null)
			{
				m_collectX2Button.isInteractable = false;
			}
			Sequence sequence = DOTween.Sequence();
			sequence.Append(m_collectButton.transform.DOScale(0f, 0.5f).SetEase(Ease.InBack));
			if (m_collectX2Button != null)
			{
				sequence.Insert(0f, m_collectX2Button.transform.DOScale(0f, 0.5f).SetEase(Ease.InBack));
			}
			sequence.Insert(0.05f, m_background.DOFade(0f, 0.5f).SetEase(Ease.InQuint));
			sequence.Insert(0.05f, m_endWheelGift.transform.DOScale(0f, 0.5f).SetEase(Ease.InBack));
			sequence.Insert(0.05f, m_sunBurst.DOScale(0f, 0.5f).SetEase(Ease.InBack));
			m_collectCloseSequence = sequence;
			sequence.OnComplete(() =>
			{
				m_collectCloseSequence = null;
				m_closeButton.isInteractable = true;
				OnBackButtonPressed();
			});
		}

		private void CollectX2()
		{
			if (m_tikTokWheelMode) { RequestTikTokWheelAd(true); return; }
			if (!ApplicationManager.canWatchRewardedVideo)
			{
				return;
			}
			m_collectButton.isInteractable = false;
			if (m_collectX2Button != null)
			{
				m_collectX2Button.isInteractable = false;
			}
			if (m_portraitWheelDisplay != null)
			{
				WatchRewarded();
				return;
			}
			Sequence s = DOTween.Sequence();
			s.Append(m_collectButton.transform.DOScale(0f, 0.5f).SetEase(Ease.InBack));
			if (m_collectX2Button != null)
			{
				s.Insert(0f, m_collectX2Button.transform.DOScale(0f, 0.5f).SetEase(Ease.InBack));
			}
			s.Insert(0.05f, m_background.DOFade(0f, 0.5f).SetEase(Ease.InQuint));
			s.Insert(0.05f, m_endWheelGift.transform.DOScale(0f, 0.5f).SetEase(Ease.InBack));
			s.Insert(0.05f, m_sunBurst.DOScale(0f, 0.5f).SetEase(Ease.InBack));
			WatchRewarded();
		}

		private void WatchRewarded()
		{
			m_isRewarded = false;
			UIManager.sceneManager.ShowRewarded(OnRewardedEnd);
		}

		private void OnRewardedEnd(RewardedVideoEvent adEvent)
		{
			switch (adEvent)
			{
			case RewardedVideoEvent.Opened:
				break;
			case RewardedVideoEvent.Closed:
				if (!m_isRewarded)
				{
					m_collectButton.isInteractable = true;
					if (m_collectX2Button != null)
					{
						m_collectX2Button.isInteractable = true;
					}
					m_endSpinGiftSequence.Restart();
					UIManager.CloseActivePopup(true);
				}
				break;
			case RewardedVideoEvent.Rewarded:
				m_isRewarded = true;
				Spin();
				m_openSequence.Restart();
				AnalyticsManager.NewDesignEvent("rewarded_shown", false, true);
				AnalyticsManager.NewDesignEvent("rewarded_respin", false, true);
				AnalyticsManager.NewDesignEvent("rewarded_shown", "source", "rewarded_respin");
				UIManager.CloseActivePopup(true);
				break;
			case RewardedVideoEvent.Failed:
				m_collectButton.isInteractable = true;
				if (m_collectX2Button != null)
				{
					m_collectX2Button.isInteractable = true;
				}
				m_endSpinGiftSequence.Restart();
				UIManager.CloseActivePopup(true);
				break;
			}
		}

		private void WatchReduceCooldownRewarded()
		{
			m_isRewarded = false;
			UIManager.sceneManager.ShowRewarded(OnRewardedEnd2);
		}

		private void OnRewardedEnd2(RewardedVideoEvent adEvent)
		{
			switch (adEvent)
			{
			case RewardedVideoEvent.Opened:
				break;
			case RewardedVideoEvent.Closed:
				if (!m_isRewarded)
				{
					m_divideTimeButton.isInteractable = true;
					UIManager.CloseActivePopup(true);
				}
				break;
			case RewardedVideoEvent.Rewarded:
			{
				m_isRewarded = true;
				m_divideTimeButton.isInteractable = true;
				m_openSequence.Restart();
				uint num = 14400 - (ApplicationManager.utcTime - ApplicationManager.datas.lastFreeGiftTime);
				ApplicationManager.datas.lastFreeGiftTime -= num / 2;
				AnalyticsManager.NewDesignEvent("rewarded_shown", false, true);
				AnalyticsManager.NewDesignEvent("rewarded_half_wheel", false, true);
				AnalyticsManager.NewDesignEvent("rewarded_shown", "source", "rewarded_half_wheel");
				UIManager.CloseActivePopup(true);
				break;
			}
			case RewardedVideoEvent.Failed:
				m_divideTimeButton.isInteractable = true;
				UIManager.CloseActivePopup(true);
				break;
			}
		}

		public override bool OnBackAction()
		{
			if (m_closeButton.isInteractable)
			{
				OnClose();
			}
			return m_closeButton.isInteractable;
		}

		protected override void OnBackButtonPressed()
		{
			OnClose();
			base.OnBackButtonPressed();
		}

		private void OnClose()
		{
			if (m_hasSpin)
			{
				m_freeGiftActivated = false;
			}
			m_spinButton.isInteractable = false;
			m_endSpinWheelSequence.Restart();
			m_collectButton.transform.localScale = Vector3.zero;
			if (m_collectX2Button != null)
			{
				m_collectX2Button.transform.localScale = Vector3.zero;
			}
		}

		private void InitGift(GiftWheelCard giftCard, int index, float angle)
		{
			var gifts = ApplicationManager.config != null && ApplicationManager.config.game != null
				? ApplicationManager.config.game.wheelGifts
				: null;
			if (giftCard == null || gifts == null || index < 0 || index >= gifts.Length)
			{
				return;
			}
			var balls = ApplicationManager.assets != null ? ApplicationManager.assets.balls : null;
			switch (gifts[index].type)
			{
			case GameConfig.GameSettings.WheelGiftType.Diamond:
				giftCard.Init(m_diamondSprite, gifts[index].amount, angle, Color.white);
				break;
			case GameConfig.GameSettings.WheelGiftType.Gold:
				giftCard.Init(m_goldSprite, gifts[index].amount, angle, Color.white);
				break;
			case GameConfig.GameSettings.WheelGiftType.GoldenBall:
				if (balls != null && balls.Length > 1)
				{
					giftCard.Init(balls[1].ballSprite, gifts[index].amount, angle, balls[1].ballColor);
				}
				break;
			case GameConfig.GameSettings.WheelGiftType.RedBall:
				if (balls != null && balls.Length > 2)
				{
					giftCard.Init(balls[2].ballSprite, gifts[index].amount, angle, balls[2].ballColor);
				}
				break;
			case GameConfig.GameSettings.WheelGiftType.BlueBall:
				if (balls != null && balls.Length > 4)
				{
					giftCard.Init(balls[4].ballSprite, gifts[index].amount, angle, balls[4].ballColor);
				}
				break;
			case GameConfig.GameSettings.WheelGiftType.VioletBall:
				if (balls != null && balls.Length > 3)
				{
					giftCard.Init(balls[3].ballSprite, gifts[index].amount, angle, balls[3].ballColor);
				}
				break;
			case GameConfig.GameSettings.WheelGiftType.OrangeBall:
				if (balls != null && balls.Length > 5)
				{
					giftCard.Init(balls[5].ballSprite, gifts[index].amount, angle, balls[5].ballColor);
				}
				break;
			}
		}
	}
}
