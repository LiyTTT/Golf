using System;
using System.Collections;
using AdsManagement;
using DG.Tweening;
using Game.UI;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace Game.Scene.MainScene.UI
{
	public class EndGamePanel : AUIPanel
	{
		private int RewardedCoinMultiplier = 3;
		private float StandardClaimDelay = 1.5f;
		private bool m_rewardEnabled = true;

		[SerializeField]
		private FeedbackManager feedback;

		[SerializeField]
		private RectTransform m_topSunBurst;

		[SerializeField]
		private ParticleSystem m_topParticles;

		[SerializeField]
		private PushButton m_collectCoinsButton;

		[SerializeField]
		private PushButton m_collectCoinsRewardButton;

		[SerializeField]
		private Text m_coinGainText;

		[SerializeField]
		private Text m_endGameTooltipText;

		[SerializeField]
		private Text m_holeMultiplierText;

		[SerializeField]
		private Text m_multiplierNumberText;

		private int m_holeScoreMultiplier;

		[SerializeField]
		private Image m_goldenBallMultiplierImage;

		[SerializeField]
		private ParticleSystem m_goldenBallParticles;

		[SerializeField]
		private ParticleSystem m_characterUnlockParticles;

		[SerializeField]
		private RectTransform m_panelContainer;

		[SerializeField]
		private bool m_usePortraitLayout;

		[SerializeField]
		private Image m_birdImage;
		[SerializeField]
		private Image m_nobirdImage;

		[SerializeField]
		private Sprite[] m_birdImages;

		[SerializeField]
		private TextResizer[] m_textToResize;

		[Header("Jackpot")]
		[SerializeField]
		private bool m_enableJackpot;

		[SerializeField]
		private GameObject m_jackpotProgressRoot;

		[SerializeField]
		private Image m_jackpotFillBar;

		[SerializeField]
		private RectTransform m_jackpotFillBarParticlesContainer;

		[SerializeField]
		private GameObject m_jackpotFillBarParticles;

		[SerializeField]
		private PushButton m_jackpotButton;

		[SerializeField]
		private ParticleSystem m_jackpotButtonParticles;

		[Header("Square video")]
		[SerializeField]
		private Button m_squareGroup;

		[SerializeField]
		private Text m_squareTitle;

		[SerializeField]
		private Text m_squareAppName;

		[SerializeField]
		private Text m_squareButton;

		[SerializeField]
		private VideoPlayer m_squareVideo;

		[SerializeField]
		private GameObject m_squareExclamation;

		[SerializeField]
		private Text m_distance;
		[SerializeField]
		private Text m_coins;
		[SerializeField]
		private Text m_3coins;

		[SerializeField]
		private Button m_takeAgain;

		private bool m_isJackpotReady;

		private bool m_hasCollectCoins;

		private float m_endPanelContainerBaseYPosition;

		private float m_endPanelContainerScreenYDelta;

		private int m_coinGain;
		private string m_tdRewardRequest;
		private int m_tdBaseCoins;

		private bool m_characterUnlocked;

		private bool m_rewardedVideoRewarded;

		private bool m_rewardInProgress;

		private Coroutine m_standardClaimReveal;

		private int m_rewardRequestId;

		private new MainSceneUIManager UIManager
		{
			get
			{
				return base.UIManager as MainSceneUIManager;
			}
		}

		protected override void Awake()
		{
			m_jackpotButton.gameObject.SetActive(false);
			if (m_jackpotProgressRoot != null)
			{
				m_jackpotProgressRoot.SetActive(m_enableJackpot);
			}
			UIManager.GetPopup<CharacterUnlockPopup>().onPopupClosed += OnOtherPopupClosed;
			UIManager.GetPopup<NewWorldPopup>().onPopupClosed += OnOtherPopupClosed;
			Graphic claimGraphic = m_collectCoinsButton.targetGraphic;
			if (claimGraphic != null)
			{
				// Keep the full button tappable even when the layout hides its background.
				if (!claimGraphic.enabled)
				{
					Color color = claimGraphic.color;
					color.a = 0f;
					claimGraphic.color = color;
					claimGraphic.enabled = true;
				}
				claimGraphic.raycastTarget = true;
			}
			m_collectCoinsButton.onClick += OnCollectCoins;
			m_collectCoinsRewardButton.onClick += OnCollectRewardedClick;
			if (m_takeAgain != null)
			{
				m_takeAgain.onClick.AddListener(OnTakeAgainClick);
			}
			if (m_enableJackpot)
			{
				m_jackpotButton.onClick += OnJackpotClick;
				int progress = ApplicationManager.datas.jackpotProgression;
				int goal = ApplicationManager.config.game.gamesForJackpot;
				m_isJackpotReady = progress >= goal;
				float fill = Mathf.Clamp01((float)progress / goal);
				m_jackpotFillBar.fillAmount = fill;
				m_jackpotFillBarParticlesContainer.localScale = new Vector3(fill, 1f, 1f);
			}
			base.Awake();
		}

		protected override void OnDestroy()
		{
			UIManager.GetPopup<CharacterUnlockPopup>().onPopupClosed -= OnOtherPopupClosed;
			UIManager.GetPopup<NewWorldPopup>().onPopupClosed -= OnOtherPopupClosed;
			m_collectCoinsButton.onClick -= OnCollectCoins;
			m_collectCoinsRewardButton.onClick -= OnCollectRewardedClick;
			m_jackpotButton.onClick -= OnJackpotClick;
			if (m_takeAgain != null)
			{
				m_takeAgain.onClick.RemoveListener(OnTakeAgainClick);
			}
			base.OnDestroy();
		}

		protected void Start()
		{
			if (!m_usePortraitLayout)
			{
				m_endPanelContainerBaseYPosition = m_panelContainer.localPosition.y;
				m_endPanelContainerScreenYDelta = -m_panelContainer.rect.height;
				m_panelContainer.localPosition += Vector3.up * m_endPanelContainerScreenYDelta;
			}
			StartCoroutine(TextInit());
		}

		private void OnEnable()
		{
			RewardedCoinMultiplier = TikTokRuntimeConfig.IsActive ? TikTokRuntimeConfig.Current.Int("rewarded.shot_coins_x3.multiplier") : 3;
			StandardClaimDelay = TikTokRuntimeConfig.IsActive ? TikTokRuntimeConfig.Current.Int("rewarded.shot_coins_x3.claim_delay_ms") / 1000f : 1.5f;
			m_rewardEnabled = TikTokRuntimeConfig.IsRewardEnabled("R3");
			if (TikTokRuntimeConfig.IsActive) m_collectCoinsRewardButton.text = "Claim " + RewardedCoinMultiplier + "x";
			m_hasCollectCoins = false;
			m_rewardInProgress = false;
			m_rewardedVideoRewarded = false;
			Tweener tweener;
			if (m_usePortraitLayout)
			{
				m_panelContainer.anchoredPosition = new Vector2(0f, -m_panelContainer.rect.height);
				tweener = m_panelContainer.DOAnchorPosY(0f, 0.5f).SetEase(Ease.OutCubic);
			}
			else
			{
				tweener = m_panelContainer.DOLocalMoveY(m_endPanelContainerBaseYPosition, 0.5f).SetEase(Ease.OutBack);
			}
			tweener.onComplete = (TweenCallback)Delegate.Combine(tweener.onComplete, new TweenCallback(PanelAnimationEnd));
			m_topSunBurst.DORotate(Vector3.forward * 6000f, 300f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear).SetLoops(-1);
			m_topParticles.Play();
			m_holeMultiplierText.gameObject.SetActive(false);
			m_multiplierNumberText.gameObject.SetActive(false);
			m_collectCoinsButton.gameObject.SetActive(!m_rewardEnabled || StandardClaimDelay <= 0);
			if (m_rewardEnabled && StandardClaimDelay > 0) m_standardClaimReveal = StartCoroutine(RevealStandardClaim());
			m_collectCoinsRewardButton.gameObject.SetActive(m_rewardEnabled);
			if (m_takeAgain != null)
			{
				m_takeAgain.gameObject.SetActive(false);
			}
			RefreshClaimButtons();
			if (m_enableJackpot)
			{
				m_jackpotButtonParticles.Stop();
				UpdateJackpotProgression();
			}
			UISounds.PlayEndGameSound();
			ShowSquareVideo();
		}

		protected override void OnDisable()
		{
			m_rewardRequestId++;
			CancelStandardClaimReveal();
			m_multiplierNumberText.transform.DOKill();
			if (m_usePortraitLayout)
			{
				m_panelContainer.DOKill();
				m_holeMultiplierText.transform.DOKill();
				m_holeMultiplierText.DOKill();
			}
			m_topSunBurst.DOKill();
			m_topSunBurst.rotation = Quaternion.identity;
			m_topParticles.Stop();
			m_squareGroup.onClick.RemoveAllListeners();
			base.OnDisable();
		}

		private IEnumerator TextInit()
		{
			yield return new WaitForEndOfFrame();
			for (int i = 0; i < m_textToResize.Length; i++)
			{
				m_textToResize[i].Resize();
			}
		}

		private void PanelAnimationEnd()
		{
			if (UIManager.sceneManager.characterUnlocked)
			{
				m_characterUnlockParticles.Play();
			}
			if (UIManager.sceneManager.newWorldUnlocked)
			{
				m_characterUnlockParticles.Play();
			}
		}

		public float Close()
		{
			float num = 0.5f;
			if (m_usePortraitLayout)
			{
				m_panelContainer.DOKill();
				m_panelContainer.DOAnchorPosY(-m_panelContainer.rect.height, num).SetEase(Ease.InCubic);
			}
			else
			{
				m_panelContainer.DOLocalMoveY(m_endPanelContainerScreenYDelta, num).SetEase(Ease.InBack);
			}
			return num;
		}

		public void SetScore(int score, int earnedCoins, int earnedDiamonds, GameManager.HoleScores holeScore, WorldElement.WorldElementType elementType)
		{
			m_holeScoreMultiplier = 1;
			if (holeScore != GameManager.HoleScores.None)
			{
				if (m_birdImage != null)
				{
					m_birdImage.enabled = true;
					m_nobirdImage.enabled = false;
				}
				switch (holeScore)
				{
					case GameManager.HoleScores.Birdie:
						m_endGameTooltipText.text = ScriptLocalization.scored_birdie;
						if (m_birdImage != null)
						{
							m_birdImage.sprite = m_birdImages[0];
						}
						m_holeScoreMultiplier = ApplicationManager.config.game.holescoreMultipliers[0];
						break;
					case GameManager.HoleScores.Eagle:
						m_endGameTooltipText.text = ScriptLocalization.scored_eagle;
						if (m_birdImage != null)
						{
							m_birdImage.sprite = m_birdImages[1];
						}
						m_holeScoreMultiplier = ApplicationManager.config.game.holescoreMultipliers[1];
						break;
					case GameManager.HoleScores.Albatros:
						m_endGameTooltipText.text = ScriptLocalization.scored_albatros;
						if (m_birdImage != null)
						{
							m_birdImage.sprite = m_birdImages[2];
						}
						m_holeScoreMultiplier = ApplicationManager.config.game.holescoreMultipliers[2];
						break;
				}
				AnimateHoleMutliplierText();
				if ((float)score >= ApplicationManager.config.game.characterUnlockDistance[Mathf.Min(ApplicationManager.datas.GetWorldCurrentGoal(ApplicationManager.datas.selectedWorldId), ApplicationManager.config.game.characterUnlockDistance.Length - 1)] && ApplicationManager.datas.GetWorldCurrentGoal(ApplicationManager.datas.selectedWorldId) <= ApplicationManager.config.game.characterUnlockDistance.Length - 1)
				{
					if (ApplicationManager.datas.GetWorldCurrentGoal(ApplicationManager.datas.selectedWorldId) < UIManager.sceneManager.GetMaxCharacterUnlock())
					{
						UIManager.sceneManager.lastUnlockedCharacter = ApplicationManager.datas.UnlockRandomCharacter();
						switch (ApplicationManager.datas.unlockedCharacterCount)
						{
							case 2:
								AnalyticsManager.NewDesignEvent("progression", "objective", "objective_1");
								AnalyticsManager.NewDesignEvent("1st_objective", false, true);
								break;
							case 3:
								AnalyticsManager.NewDesignEvent("progression", "objective", "objective_2");
								AnalyticsManager.NewDesignEvent("2nd_objective", false, true, false, true);
								break;
							case 4:
								AnalyticsManager.NewDesignEvent("progression", "objective", "objective_3");
								AnalyticsManager.NewDesignEvent("3rd_objective", false, true);
								break;
						}
						m_endGameTooltipText.text = ScriptLocalization.new_character;
						UIManager.sceneManager.characterUnlocked = true;
					}
					else if (!UIManager.sceneManager.IsLastPlanet())
					{
						m_endGameTooltipText.text = ScriptLocalization.new_planet;
						UIManager.sceneManager.newWorldUnlocked = true;
					}
					ApplicationManager.datas.IncrementWorldCurrentGoal(ApplicationManager.datas.selectedWorldId);
				}
			}
			else
			{
				if (m_birdImage != null)
				{
					m_birdImage.enabled = false;
					m_nobirdImage.enabled = true;
				}
				switch (elementType)
				{
					case WorldElement.WorldElementType.Fair:
						m_endGameTooltipText.text = ScriptLocalization.on_fairway;
						break;
					case WorldElement.WorldElementType.Bunker:
						m_endGameTooltipText.text = ScriptLocalization.on_bunker;
						break;
					case WorldElement.WorldElementType.Water:
						m_endGameTooltipText.text = LocalizationManager.GetTermTranslation(ApplicationManager.assets.planets[ApplicationManager.datas.selectedWorldId].waterName);
						break;
					case WorldElement.WorldElementType.Obstacle:
						m_endGameTooltipText.text = ScriptLocalization.on_obstacle;
						break;
					case WorldElement.WorldElementType.Green:
						m_endGameTooltipText.text = ScriptLocalization.on_green;
						break;
				}
			}
			if (ApplicationManager.datas.selectedBallId == 1 || ApplicationManager.datas.selectedBallId == 4)
			{
				m_goldenBallMultiplierImage.gameObject.SetActive(true);
				m_goldenBallParticles.Play();
			}
			else
			{
				m_goldenBallMultiplierImage.gameObject.SetActive(false);
				m_goldenBallParticles.Stop();
			}
			m_coinGain = earnedCoins;
			m_tdRewardRequest = null;
			m_tdBaseCoins = earnedCoins;
			if (m_distance != null)
			{
				m_distance.text = score.ToString("n0", ApplicationManager.currentCulture) + " " + ScriptLocalization.distance_unit_abrevation;
			}
			if (m_3coins != null)
			{
				m_3coins.text = TikTokRuntimeConfig.ClampCoins((double)m_coinGain * RewardedCoinMultiplier).ToString("n0", ApplicationManager.currentCulture);
			}
			m_coinGainText.text = (m_coinGain / m_holeScoreMultiplier).ToString("n0", ApplicationManager.currentCulture);
			if (m_coins != null)
			{
				m_coins.text = earnedCoins.ToString("n0", ApplicationManager.currentCulture);
			}
			if (m_takeAgain != null)
			{
				m_takeAgain.gameObject.SetActive(m_rewardEnabled && holeScore == GameManager.HoleScores.None
					&& elementType == WorldElement.WorldElementType.Fair);
			}
			UICurrencyUpdater.Update(m_coinGain / m_holeScoreMultiplier, m_coinGain / m_holeScoreMultiplier);
			UICurrencyUpdater.TriggerUpdate(0f);
		}

		private void AnimateHoleMutliplierText()
		{
			m_holeMultiplierText.text = "x" + m_holeScoreMultiplier;
			m_holeMultiplierText.gameObject.SetActive(true);
			m_holeMultiplierText.color = new Color(0f, 0f, 0f, 0f);
			m_holeMultiplierText.DOFade(1f, 0.2f).SetEase(Ease.InSine).SetDelay(0.4f);
			m_holeMultiplierText.rectTransform.localScale = Vector3.one * (m_usePortraitLayout ? 1.35f : 20f);
			m_holeMultiplierText.transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.InSine).SetDelay(0.5f)
				.OnComplete(HoleCoinMultiplier);
		}

		private void HoleCoinMultiplier()
		{
			if (ApplicationManager.datas.isVibrationActive)
			{
				HapticFeedback.DoHaptic(HapticFeedback.HapticForce.Light);
			}
			UICurrencyUpdater.Update(m_coinGain / m_holeScoreMultiplier, m_coinGain);
			UICurrencyUpdater.TriggerUpdate(1f);
		}

		private void OnCollectCoins()
		{
			if (!m_rewardInProgress && m_collectCoinsButton.gameObject.activeInHierarchy)
			{
				ClaimCoins();
			}
		}

		private void ClaimCoins(bool returnDirectly = false)
		{
			if (!m_hasCollectCoins)
			{
				m_hasCollectCoins = true;
				CancelStandardClaimReveal();
#if UNITY_WEBGL && WEB_TIKTOK
				if (!m_rewardInProgress)
				{
					UIManager.sceneManager.NoteTikTokSettlement(TikTokInterstitialPlacement.I1);
				}
#endif
				RefreshClaimButtons();
				if (m_enableJackpot)
				{
					m_jackpotButton.isInteractable = false;
					m_jackpotFillBar.DOComplete(true);
					m_jackpotFillBarParticlesContainer.DOComplete(true);
				}
				UISounds.PlayCoinGainSound();
				int beforeCoins = ApplicationManager.datas.coins;
				UIManager.sceneManager.AddCoins(m_coinGain);
				TikTokAnalytics.Reward(m_tdRewardRequest, "coins", Math.Max(0d, (double)ApplicationManager.datas.coins - beforeCoins - m_tdBaseCoins));
				feedback.OnCollectCoinFeedback(m_coinGain);
				if (ApplicationManager.datas.isVibrationActive)
				{
					HapticFeedback.DoHaptic(HapticFeedback.HapticForce.Medium);
				}
				StartCoroutine(OpenOtherPopup(returnDirectly));
			}
		}

		private IEnumerator OpenOtherPopup(bool returnDirectly)
		{
			if (!returnDirectly && UIManager.sceneManager.characterUnlocked)
			{
				m_topParticles.Stop();
				yield return new WaitForSeconds(0.5f);
				UIManager.OpenPopup<CharacterUnlockPopup>().AnimateSlide(UIManager.sceneManager.lastUnlockedCharacter);
			}
			else if (!returnDirectly && UIManager.sceneManager.newWorldUnlocked)
			{
				m_topParticles.Stop();
				yield return new WaitForSeconds(0.5f);
				if (m_usePortraitLayout)
				{
					m_topParticles.Clear();
					m_characterUnlockParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
					feedback.ClearCollectCoinFeedback();
				}
				UIManager.OpenPopup<NewWorldPopup>();
			}
			else
			{
				yield return new WaitForSeconds(1f);
				StartCoroutine(WaitForReset(1f, returnDirectly));
			}
		}

		private void OnOtherPopupClosed(AUIPopup popup)
		{
#if UNITY_WEBGL && WEB_TIKTOK
			if (isActiveAndEnabled && m_hasCollectCoins)
			{
				UIManager.sceneManager.NoteTikTokSettlement(TikTokInterstitialPlacement.I2);
			}
#endif
			UIManager.sceneManager.ResetGame();
		}

		private IEnumerator WaitForReset(float time, bool returnDirectly)
		{
			yield return new WaitForSeconds(time);
			UIManager.sceneManager.ResetGame(returnDirectly);
		}

		private void RefreshClaimButtons()
		{
			bool canClaim = !m_hasCollectCoins && !m_rewardInProgress;
			bool canClaimWithAd = canClaim && m_rewardEnabled && ApplicationManager.canWatchRewardedVideo;
			m_collectCoinsButton.isInteractable = canClaim;
			m_collectCoinsRewardButton.isInteractable = canClaimWithAd;
			TikTokAnalytics.EntryVisible(m_collectCoinsRewardButton, m_collectCoinsRewardButton.gameObject.activeInHierarchy && m_rewardEnabled && !m_hasCollectCoins, "R3", "shot_coins_x3");
			if (m_takeAgain != null)
			{
				m_takeAgain.interactable = canClaimWithAd;
			}
		}

		private IEnumerator RevealStandardClaim()
		{
			yield return new WaitForSecondsRealtime(StandardClaimDelay);
			m_standardClaimReveal = null;
			m_collectCoinsButton.gameObject.SetActive(true);
		}

		private void CancelStandardClaimReveal()
		{
			if (m_standardClaimReveal != null)
			{
				StopCoroutine(m_standardClaimReveal);
				m_standardClaimReveal = null;
			}
		}

		private void ShowSquareVideo()
		{
			GPCPlacement.SquareInfos squareInfos = ApplicationManager.ShowSquareVideo();
			if (squareInfos == null)
			{
				m_squareGroup.gameObject.SetActive(false);
				return;
			}
			m_squareGroup.gameObject.SetActive(true);
			m_squareTitle.text = squareInfos.title;
			m_squareAppName.text = squareInfos.app_name;
			m_squareButton.text = squareInfos.button;
			m_squareExclamation.SetActive(squareInfos.exclamation);
			m_squareGroup.onClick.AddListener(() =>
			{
				ApplicationManager.gpcManager.HandleVideoClick(squareInfos);
			});
			StartCoroutine(PlayVideo(squareInfos));
		}

		private IEnumerator PlayVideo(GPCPlacement.SquareInfos squareInfos)
		{
			RawImage image = m_squareVideo.GetComponent<RawImage>();
			AudioSource audioSource = m_squareVideo.GetComponent<AudioSource>();
			m_squareVideo.EnableAudioTrack(0, true);
			m_squareVideo.SetTargetAudioSource(0, audioSource);
			m_squareVideo.url = squareInfos.video_url;
			m_squareVideo.Prepare();
			while (m_squareVideo != null && !m_squareVideo.isPrepared)
			{
				yield return null;
			}
			if (!(m_squareVideo == null))
			{
				image.texture = m_squareVideo.texture;
				image.color = Color.white;
				m_squareVideo.Play();
				audioSource.Play();
			}
		}

		private void OnCollectRewardedClick()
		{
			BeginRewardedClaim(RewardedCoinMultiplier);
		}

		private void OnTakeAgainClick()
		{
			if (m_takeAgain.gameObject.activeInHierarchy)
			{
				BeginRewardedClaim(1);
			}
		}

		private void BeginRewardedClaim(int multiplier)
		{
			TikTokAnalytics.EntryClick("R3", "shot_coins_x3");
			if (m_hasCollectCoins || m_rewardInProgress || !m_rewardEnabled || !ApplicationManager.canWatchRewardedVideo)
			{
				return;
			}
			m_rewardInProgress = true;
			RefreshClaimButtons();
			if (m_enableJackpot)
			{
				m_jackpotButton.isInteractable = false;
			}
			m_rewardedVideoRewarded = false;
			int requestId = ++m_rewardRequestId;
			UIManager.sceneManager.ShowRewarded(adEvent => OnCollectVideoEnd(requestId, multiplier, adEvent), placement: "R3");
		}

		private IEnumerator WaitToCollectCoins(float waitTime)
		{
			yield return new WaitForSeconds(waitTime);
			ClaimCoins();
		}

		private void OnCollectVideoEnd(int requestId, int multiplier, RewardedVideoEvent adEvent)
		{
			if (!isActiveAndEnabled || requestId != m_rewardRequestId || !m_rewardInProgress || m_rewardedVideoRewarded)
			{
				return;
			}
			switch (adEvent)
			{
				case RewardedVideoEvent.Closed:
				case RewardedVideoEvent.Failed:
					m_rewardInProgress = false;
					RefreshClaimButtons();
					UIManager.ClosePopup<ProcessingPopup>();
					break;
				case RewardedVideoEvent.Rewarded:
					m_tdRewardRequest = TikTokAnalytics.CurrentRewardRequest;
					m_rewardedVideoRewarded = true;
					UIManager.sceneManager.rewardedShown = true;
					AnalyticsManager.NewDesignEvent("rewarded_shown", false, true);
					UIManager.ClosePopup<ProcessingPopup>();
					if (multiplier == RewardedCoinMultiplier)
					{
						AnalyticsManager.NewDesignEvent("rewarded_triple", false, true);
						AnalyticsManager.NewDesignEvent("rewarded_shown", "source", "rewarded_triple");
						AnimateRewardMutliplierText("x" + RewardedCoinMultiplier, RewardedCoinMultiplier);
					}
					else
					{
						ClaimCoins(returnDirectly: true);
					}
					break;
			}
		}

		private void AnimateRewardMutliplierText(string text, int multiplier)
		{
			m_multiplierNumberText.text = text;
			m_multiplierNumberText.gameObject.SetActive(true);
			m_multiplierNumberText.rectTransform.localScale = Vector3.one * (m_usePortraitLayout ? 1.35f : 20f);
			m_multiplierNumberText.transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.InSine).OnComplete(() =>
			{
				CollectCoinMultiplier(multiplier);
			});
		}

		private void CollectCoinMultiplier(int multiplier)
		{
			if (ApplicationManager.datas.isVibrationActive)
			{
				HapticFeedback.DoHaptic(HapticFeedback.HapticForce.Light);
			}
			int total = TikTokRuntimeConfig.ClampCoins((double)m_coinGain * multiplier);
			UICurrencyUpdater.Update(m_coinGain, total);
			UICurrencyUpdater.TriggerUpdate(1f);
			StartCoroutine(WaitToCollectCoins(1f));
			m_coinGain = total;
		}

		private void UpdateJackpotProgression()
		{
			float num = ApplicationManager.config.game.gamesForJackpot;
			if (m_isJackpotReady)
			{
				m_collectCoinsRewardButton.gameObject.SetActive(false);
				UnlockJackpotButton();
			}
			if ((float)ApplicationManager.datas.jackpotProgression < num)
			{
				ApplicationManager.datas.jackpotProgression++;
				if ((float)ApplicationManager.datas.jackpotProgression == num)
				{
					m_isJackpotReady = true;
					m_collectCoinsRewardButton.gameObject.SetActive(false);
				}
				StartCoroutine(PlayJackpotFillBarParticles());
				float endValue = (float)ApplicationManager.datas.jackpotProgression / num;
				m_jackpotFillBarParticlesContainer.DOScaleX(endValue, 1f).SetEase(Ease.InOutSine).SetDelay(0.2f);
				m_jackpotFillBar.DOFillAmount(endValue, 1f).SetEase(Ease.InOutSine).SetDelay(0.2f)
					.OnComplete(UnlockJackpotButton);
			}
		}

		private void UnlockJackpotButton()
		{
			if (m_isJackpotReady)
			{
				m_jackpotButton.gameObject.SetActive(true);
				m_jackpotButton.transform.localScale = Vector3.zero;
				m_jackpotButton.transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.InQuart);
				if (ApplicationManager.canWatchRewardedVideo)
				{
					m_jackpotButton.isInteractable = true;
					m_jackpotButtonParticles.Play();
				}
				else
				{
					m_jackpotButton.isInteractable = false;
				}
			}
		}

		private void OnJackpotClick()
		{
			m_jackpotButton.isInteractable = false;
			m_jackpotButtonParticles.Stop();
			m_topParticles.Stop();
			UIManager.sceneManager.OpenJackpotPanel(m_coinGain);
		}

		public void OnCloseJackpotPopup(int jackpotMultiplier, bool hasPlayedJackpot, string rewardRequest = null)
		{
			if (!m_enableJackpot)
			{
				return;
			}
			if (!hasPlayedJackpot)
			{
				m_jackpotButton.isInteractable = true;
				m_jackpotButtonParticles.Play();
			}
			else
			{
				m_rewardInProgress = true;
				m_jackpotButton.transform.localScale = Vector3.zero;
				m_tdRewardRequest = rewardRequest;
				m_tdBaseCoins = m_coinGain;
				m_jackpotButton.gameObject.SetActive(false);
				AnimateRewardMutliplierText(string.Format("x{0} !", jackpotMultiplier), jackpotMultiplier);
				m_jackpotFillBar.fillAmount = 0f;
				m_jackpotFillBarParticlesContainer.localScale = new Vector3(0f, 1f, 1f);
				m_jackpotButton.gameObject.SetActive(false);
				m_collectCoinsRewardButton.gameObject.SetActive(m_rewardEnabled);
				RefreshClaimButtons();
				m_isJackpotReady = false;
			}
			m_topParticles.Play();
		}

		private IEnumerator PlayJackpotFillBarParticles()
		{
			yield return new WaitForEndOfFrame();
			GameObject parts = UnityEngine.Object.Instantiate(m_jackpotFillBarParticles, m_jackpotFillBarParticlesContainer);
			parts.transform.localPosition = Vector3.right * m_jackpotFillBarParticlesContainer.rect.width;
		}

		public override bool OnBackAction()
		{
			if (!m_hasCollectCoins && !m_rewardInProgress)
			{
				OnCollectCoins();
			}
			return false;
		}
	}
}
