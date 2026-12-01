using System;
using System.Collections;
using System.Collections.Generic;
using AdsManagement;
using DG.Tweening;
using Game.UI;
using I2.Loc;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Game.Scene.MainScene.UI
{
	public sealed class MainPanel : AUIPanel
	{
		private const string BonusStageKey = "golf_home_first_gold_bonus_claimed";
		private Text m_trialStatus;
		private int m_trialStatusRemaining = -1;
		private int m_trialStatusTotal = -1;

		public void RefreshTrialStatus(bool visible)
		{
			var trial = ApplicationManager.GolferTrial;
			visible = visible && trial.Active;
			if (!visible) { if (m_trialStatus != null && m_trialStatus.gameObject.activeSelf) m_trialStatus.gameObject.SetActive(false); return; }
			if (m_trialStatus == null) {
				var go = new GameObject("TrialStatus", typeof(RectTransform), typeof(Text), typeof(Outline));
				go.layer = gameObject.layer;
				go.transform.SetParent(transform, false);
				m_trialStatus = go.GetComponent<Text>();
				var root = (RectTransform)transform;
				var rect = (RectTransform)go.transform;
				rect.anchorMin = rect.anchorMax = new Vector2(0.06f, 0.60f);
				rect.pivot = new Vector2(0f, 0.5f);
				rect.sizeDelta = new Vector2(root.rect.width * 0.42f, root.rect.height * 0.028f);
				m_trialStatus.font = m_coinText.font;
				m_trialStatus.fontSize = 200;
				m_trialStatus.fontStyle = FontStyle.Bold;
				m_trialStatus.alignment = TextAnchor.MiddleLeft;
				m_trialStatus.raycastTarget = false;
				go.GetComponent<Outline>().effectColor = new Color(0.05f, 0.12f, 0.18f, 0.9f);
				float outline = Mathf.Max(2, m_trialStatus.fontSize * 0.025f);
				go.GetComponent<Outline>().effectDistance = new Vector2(outline, -outline);
			}
			if (m_trialStatusRemaining != trial.RemainingShots || m_trialStatusTotal != trial.TotalShots) {
				m_trialStatusRemaining = trial.RemainingShots; m_trialStatusTotal = trial.TotalShots;
				m_trialStatus.text = $"TRIAL {trial.RemainingShots}/{trial.TotalShots}";
			}
			if (!m_trialStatus.gameObject.activeSelf) m_trialStatus.gameObject.SetActive(true);
		}

		private enum BonusStage
		{
			Video = 0,
			Diamonds = 1,
			WaitingForStock = 2
		}

		[FormerlySerializedAs("m_shopButtons")]
		[SerializeField]
		private UIShopButton[] m_upgradeButtons;

		[SerializeField]
		private PushButton m_goldenBallAdButton;

		[SerializeField]
		private PushButton m_goldenBallShortcutButton;

		[SerializeField]
		private PushButton m_goldenBallVIPButton;

		[SerializeField]
		private UIShopButton m_goldenBallDiamondButton;

		[SerializeField]
		private PushButton m_shopButton;

		[SerializeField]
		private bool m_openCurrencyShop;

		[SerializeField]
		private PushButton m_clubHouseBoutton;

		[SerializeField]
		private GameObject m_blockRaycast;

		[SerializeField]
		private PushButton m_settingsButton;

		[SerializeField]
		private PushButton m_hideUIButton;

		[SerializeField]
		private GameObject m_hideUIContainer;

		[Header("Shot Gauge")]
		[SerializeField]
		private RectTransform m_shotArrow;

		[SerializeField]
		private float m_shotArrowSpeed = 1f;

		[SerializeField]
		private Transform m_portraitGaugeBall;

		[SerializeField]
		private Camera m_portraitGaugeCamera;

		[SerializeField]
		[Tooltip("Relative to a 768 px viewport. Positive X points right and positive Y points up.")]
		private Vector2 m_portraitGaugeOffsetPixels = new Vector2(24f, 20f);

		private RectTransform m_gaugeRect;

		private RectTransform m_gaugeParent;

		private Canvas m_gaugeCanvas;

		[Header("Currency")]
		[SerializeField]
		private Text m_coinText;

		[SerializeField]
		private Text m_diamondText;

		[Header("Score")]
		[SerializeField]
		private Text m_bestDistanceText;

		[SerializeField]
		private RectTransform m_bestDistanceFeedbackContainer;

		[SerializeField]
		private RectTransform m_bestDistanceFeedbackLayout;

		[SerializeField]
		private Text m_currentDistanceMiddleText;

		[SerializeField]
		private RectTransform m_currentDistanceFeedbackContainer;

		[SerializeField]
		private RectTransform m_currentDistanceBallLine;

		[SerializeField]
		private RectTransform m_currentDistanceLine;

		[SerializeField]
		private Text m_distanceTargetText;

		[SerializeField]
		private GameObject m_missionTextContainer;

		[SerializeField]
		private Text m_nextCharacterUnlockText;

		[SerializeField]
		private AnimationCurve m_bestScoreYpositionCurve;

		[Header("To Deactivate In Game")]
		[SerializeField]
		private GameObject m_gauge;

		[SerializeField]
		private GameObject m_leftLayout;

		[SerializeField]
		private GameObject m_rightLayout;

		[SerializeField]
		private GameObject m_currentDistance;

		[SerializeField]
		private PushButton m_freeGiftButton;

		[SerializeField]
		private RectTransform m_freeGiftImageContainer;

		[Header("Upgrades / Bonus")]
		[SerializeField]
		private RectTransform m_upgradeLayout;

		private float m_upgradeContainerScreenXDelta;

		private float m_upgradeContainerBaseXPosition;

		[SerializeField]
		private RectTransform m_bonusLayout;

		[SerializeField]
		private bool m_usePortraitLobbyLayout;

		[SerializeField]
		private Text m_portraitBonusOffer;

		[SerializeField]
		private Text m_portraitBonusAction;

		[SerializeField]
		private PushButton m_closeBonusButton;

		[SerializeField]
		private PushButton m_openBonusButton;

		private bool m_isBonusOpen;

		private BonusStage m_bonusStage;

		private bool m_waitingForDirectBonusAd;

		private bool m_bonusTeeReady;

		private RectTransform m_directBonusCard;

		private float m_directBonusHomeX;

		private Tween m_directBonusTween;

		[Header("Free Gift Diamonds")]
		[SerializeField]
		private List<Diamond> m_diamonds;

		[SerializeField]
		private GameObject m_startAnimation;

		[SerializeField]
		private PushButton m_debugMenuButton;

		public LanguageSource languageSource;

		private bool m_freeGiftActivated;

		private int m_bestDistance;

		private int coins
		{
			set
			{
				m_coinText.text = value.ToString("n0", ApplicationManager.currentCulture);
			}
		}

		private int diamonds
		{
			set
			{
				m_diamondText.text = value.ToString("n0", ApplicationManager.currentCulture);
			}
		}

		public int bestDistance
		{
			get
			{
				return m_bestDistance;
			}
			set
			{
				m_bestDistanceText.text = value.ToString("n0", ApplicationManager.currentCulture);
				m_bestDistance = value;
			}
		}

		private int m_targetDistance
		{
			set
			{
				if (ApplicationManager.datas.GetWorldCurrentGoal(ApplicationManager.datas.selectedWorldId) >= ApplicationManager.config.game.characterUnlockDistance.Length)
				{
					if (!UIManager.sceneManager.IsLastPlanet() && !ApplicationManager.datas.IsWorldUnlocked(ApplicationManager.datas.selectedWorldId + 1))
					{
						m_nextCharacterUnlockText.text = ScriptLocalization.mission_orbit;
						m_distanceTargetText.text = string.Empty;
					}
					else
					{
						m_nextCharacterUnlockText.text = ScriptLocalization.mission_planet_ended;
						m_distanceTargetText.text = string.Empty;
					}
				}
				else if (UIManager.sceneManager.IsLastPlanet() && ApplicationManager.datas.GetWorldCurrentGoal(ApplicationManager.datas.selectedWorldId) == UIManager.sceneManager.GetMaxCharacterUnlock())
				{
					m_nextCharacterUnlockText.text = ScriptLocalization.mission_planet_ended;
				}
				else
				{
					m_distanceTargetText.text = value.ToString("n0", ApplicationManager.currentCulture);
					if (ApplicationManager.datas.GetWorldCurrentGoal(ApplicationManager.datas.selectedWorldId) == UIManager.sceneManager.GetMaxCharacterUnlock())
					{
						m_nextCharacterUnlockText.text = string.Format(ScriptLocalization.mission_new_planet, value.ToString("n0", ApplicationManager.currentCulture));
					}
					else
					{
						m_nextCharacterUnlockText.text = string.Format(ScriptLocalization.mission_new_golfer, value.ToString("n0", ApplicationManager.currentCulture));
					}
				}
			}
		}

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
			if (m_portraitGaugeBall != null)
			{
				m_gaugeRect = (RectTransform)m_gauge.transform;
				m_gaugeParent = (RectTransform)m_gaugeRect.parent;
				m_gaugeCanvas = m_gaugeRect.GetComponentInParent<Canvas>();
			}
		}

		private void Start()
		{
			for (int i = 0; i < m_upgradeButtons.Length; i++)
			{
				UIShopButton obj = m_upgradeButtons[i];
				obj.onPurchase = (Action)Delegate.Combine(obj.onPurchase, new Action(CoinPurchase));
				// Refresh the upgrade overlays from the current coin balance on entry.
				obj.RefreshUpgradeState();
			}
			m_clubHouseBoutton.onClick += OpenClubHouse;
			m_freeGiftButton.onClick += OnClickFreeGiftButton;
			m_settingsButton.onClick += UIManager.sceneManager.OpenSettingsPanel;
			StartCoroutine(CheckFreeGift());
			m_goldenBallAdButton.onClick += WatchBonusGoldenBallAd;
			m_goldenBallShortcutButton.onClick += WatchGoldenBallAd;
			m_goldenBallShortcutButton.gameObject.SetActive(false);
			UIShopButton goldenBallDiamondButton = m_goldenBallDiamondButton;
			goldenBallDiamondButton.onPurchase = (Action)Delegate.Combine(goldenBallDiamondButton.onPurchase, new Action(GetGoldenBall));
			UIShopButton goldenBallDiamondButton2 = m_goldenBallDiamondButton;
			goldenBallDiamondButton2.onPurchase = (Action)Delegate.Combine(goldenBallDiamondButton2.onPurchase, new Action(DiamondPurchase));
			m_goldenBallVIPButton.onClick += OnGoldenBallVIPButtonPressed;
			m_goldenBallVIPButton.gameObject.SetActive(false);
			m_debugMenuButton.onClick += OpenDebugMenuPanel;
			if (!ApplicationManager.canWatchRewardedVideo)
			{
				m_goldenBallShortcutButton.isInteractable = false;
				m_goldenBallAdButton.isInteractable = false;
			}
			SetBestDistanceFeedbackanchor();
			m_targetDistance = (int)ApplicationManager.config.game.characterUnlockDistance[Mathf.Min(ApplicationManager.datas.GetWorldCurrentGoal(ApplicationManager.datas.selectedWorldId), ApplicationManager.config.game.characterUnlockDistance.Length - 1)];
			m_upgradeContainerBaseXPosition = m_leftLayout.transform.localPosition.x;
			m_upgradeContainerScreenXDelta = 0f - GetComponent<RectTransform>().rect.width;
			m_hideUIButton.onClick += HideUI;
			if (m_usePortraitLobbyLayout)
			{
				m_directBonusCard = (RectTransform)m_openBonusButton.transform;
				m_directBonusHomeX = m_directBonusCard.anchoredPosition.x;
				int savedStage = PlayerPrefs.GetInt(BonusStageKey, 0);
				m_bonusStage = savedStage == 2 ? BonusStage.WaitingForStock : savedStage == 1 ? BonusStage.Diamonds : BonusStage.Video;
				m_openBonusButton.onClick += ActivateDirectBonus;
				SettleDirectBonusCard();
				OnTeeOpened();
			}
			else
			{
				m_closeBonusButton.onClick += CloseBonusLayout;
				m_openBonusButton.onClick += OpenBonusLayout;
				m_bonusLayout.localPosition += Vector3.right * (m_upgradeContainerScreenXDelta / 2f);
			}
			m_shopButton.onClick += OnShopClick;
			m_shopButton.gameObject.SetActive(true);
			BindCurrencyAcquireClicks();
			RefreshRewardEntries();
			m_missionTextContainer.SetActive(true);
		}

		private void OnEnable()
		{
			if (m_gaugeCanvas != null)
			{
				Canvas.preWillRenderCanvases += AlignGaugeToBall;
			}
			if (m_directBonusCard != null)
			{
				SettleDirectBonusCard();
			}
			m_shotArrow.GetComponent<Animator>().SetFloat("ShotArrowSpeed", m_shotArrowSpeed);
			coins = ApplicationManager.datas.coins;
			diamonds = ApplicationManager.datas.diamonds;
			RefreshRewardEntries();
			if (m_upgradeButtons != null)
			{
				for (int i = 0; i < m_upgradeButtons.Length; i++)
				{
					if (m_upgradeButtons[i] != null)
					{
						m_upgradeButtons[i].RefreshUpgradeState();
					}
				}
			}
			bestDistance = ApplicationManager.datas.GetWorldBestScore(ApplicationManager.datas.selectedWorldId);
			if (ApplicationManager.datas.vip)
			{
				CheckVIPDailyGift();
			}
		}

		protected override void OnDisable()
		{
			Canvas.preWillRenderCanvases -= AlignGaugeToBall;
			m_directBonusTween?.Kill();
			m_directBonusTween = null;
			base.OnDisable();
		}

		private void AlignGaugeToBall()
		{
			if (!m_gauge.activeInHierarchy || m_portraitGaugeBall == null || m_portraitGaugeCamera == null)
			{
				return;
			}
			Vector3 screenPoint = m_portraitGaugeCamera.WorldToScreenPoint(m_portraitGaugeBall.position);
			float viewportScale = m_portraitGaugeCamera.pixelWidth / 768f;
			screenPoint += (Vector3)(m_portraitGaugeOffsetPixels * viewportScale);
			Camera uiCamera = m_gaugeCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : m_gaugeCanvas.worldCamera;
			if (screenPoint.z <= 0f ||
				!RectTransformUtility.ScreenPointToLocalPointInRectangle(m_gaugeParent, screenPoint, uiCamera, out Vector2 ballPosition))
			{
				return;
			}
			Vector2 arrowOrigin = m_gaugeParent.InverseTransformPoint(m_shotArrow.position);
			Vector2 offset = ballPosition - arrowOrigin;
			if (offset.sqrMagnitude > 0.01f)
			{
				m_gaugeRect.anchoredPosition += offset;
			}
		}

		public void StartIntroAnimation()
		{
			if (ApplicationManager.config.game.enableStartAnimation && m_startAnimation != null)
			{
				UnityEngine.Object.Instantiate(m_startAnimation, Camera.main.transform);
			}
		}

		private void OpenDebugMenuPanel()
		{
			UIManager.OpenPanel<DebugPanel>();
		}

		private void CheckVIPDailyGift()
		{
			if (ApplicationManager.newDay)
			{
				ApplicationManager.newDay = false;
				ApplicationManager.datas.lastVIPDailyGiftTime = ApplicationManager.utcTime;
				ApplicationManager.datas.diamonds += 100;
				ApplicationManager.datas.coins += 10000;
				ApplicationManager.datas.SaveDatas();
				UIManager.OpenPopup<DailyVipPopup>();
			}
		}

		private IEnumerator CheckFreeGift()
		{
			var oneSecoundWait = new WaitForSecondsRealtime(1f);
			while (true)
			{
				int timeRemaining = GiftWheelRules.RemainingSeconds;
				if (timeRemaining <= 0)
				{
					if (!m_freeGiftActivated) m_freeGiftImageContainer.DOPunchRotation(Vector3.forward * 20f, 1f, 8).SetLoops(-1);
					m_freeGiftActivated = true;
					m_freeGiftButton.text = ScriptLocalization.ready;
				}
				else
				{
					if (m_freeGiftActivated) { m_freeGiftImageContainer.DOKill(); m_freeGiftImageContainer.localRotation = Quaternion.identity; }
					m_freeGiftActivated = false;
					TimeSpan time = TimeSpan.FromSeconds(timeRemaining);
					m_freeGiftButton.text = string.Format("{0:D2}:{1:D2}", (int)time.TotalHours, time.Minutes);
				}
				yield return oneSecoundWait;
			}
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			for (int i = 0; i < m_upgradeButtons.Length; i++)
			{
				UIShopButton obj = m_upgradeButtons[i];
				obj.onPurchase = (Action)Delegate.Remove(obj.onPurchase, new Action(CoinPurchase));
			}
			m_clubHouseBoutton.onClick -= OpenClubHouse;
			m_freeGiftButton.onClick -= OnClickFreeGiftButton;
			m_settingsButton.onClick -= UIManager.sceneManager.OpenSettingsPanel;
			m_goldenBallAdButton.onClick -= WatchBonusGoldenBallAd;
			m_goldenBallShortcutButton.onClick -= WatchGoldenBallAd;
			UIShopButton goldenBallDiamondButton = m_goldenBallDiamondButton;
			goldenBallDiamondButton.onPurchase = (Action)Delegate.Remove(goldenBallDiamondButton.onPurchase, new Action(GetGoldenBall));
			UIShopButton goldenBallDiamondButton2 = m_goldenBallDiamondButton;
			goldenBallDiamondButton2.onPurchase = (Action)Delegate.Remove(goldenBallDiamondButton2.onPurchase, new Action(DiamondPurchase));
			m_goldenBallVIPButton.onClick -= OnGoldenBallVIPButtonPressed;
			m_closeBonusButton.onClick -= CloseBonusLayout;
			m_openBonusButton.onClick -= OpenBonusLayout;
			m_openBonusButton.onClick -= ActivateDirectBonus;
			m_hideUIButton.onClick -= HideUI;
			m_shopButton.onClick -= OnShopClick;
			m_debugMenuButton.onClick -= OpenDebugMenuPanel;
		}

		private void OpenBonusLayout()
		{
			MoveBonusLayout(true);
			m_openBonusButton.interactable = false;
			m_isBonusOpen = true;
		}

		private void CloseBonusLayout()
		{
			MoveBonusLayout(false);
			m_openBonusButton.interactable = true;
			m_isBonusOpen = false;
		}

		private void MoveBonusLayout(bool open)
		{
			m_bonusLayout.DOComplete();
			m_bonusLayout.DOKill();
			float offset = m_upgradeContainerScreenXDelta / 2f;
			m_bonusLayout.DOLocalMoveX(m_bonusLayout.localPosition.x + (open ? -offset : offset), 0.5f).SetEase(Ease.OutCubic);
		}

		private float DirectBonusOffLeftX => -m_directBonusCard.rect.xMax - 80f;

		private void RefreshDirectBonusOffer()
		{
			bool diamondOffer = m_bonusStage == BonusStage.Diamonds;
			m_portraitBonusOffer.text = diamondOffer ? "10 Golden Balls · 3x Coins" : "1 Golden Ball · 3x Coins";
			m_portraitBonusAction.text = diamondOffer ? $"{m_goldenBallDiamondButton.cost.ToString("N0", ApplicationManager.currentCulture)} Gems" : "Watch Ad";
		}

		private void RefreshDirectBonusButton()
		{
			TikTokAnalytics.EntryVisible(m_openBonusButton, m_bonusTeeReady && m_bonusStage == BonusStage.Video &&
				m_openBonusButton.gameObject.activeInHierarchy, "R2", "coin_boost");
			m_openBonusButton.isInteractable = m_bonusTeeReady && !m_waitingForDirectBonusAd &&
				m_directBonusTween == null && m_bonusStage != BonusStage.WaitingForStock;
		}

		private void SaveBonusStage(BonusStage stage)
		{
			m_bonusStage = stage;
			PlayerPrefs.SetInt(BonusStageKey, (int)stage);
			PlayerPrefs.Save();
		}

		private void SetDirectBonusX(float x)
		{
			m_directBonusCard.anchoredPosition = new Vector2(x, m_directBonusCard.anchoredPosition.y);
		}

		private void SettleDirectBonusCard()
		{
			m_directBonusTween?.Kill();
			m_directBonusTween = null;
			bool visible = m_bonusStage != BonusStage.WaitingForStock;
			SetDirectBonusX(visible ? m_directBonusHomeX : DirectBonusOffLeftX);
			if (visible)
			{
				RefreshDirectBonusOffer();
			}
			RefreshDirectBonusButton();
			m_directBonusCard.gameObject.SetActive(visible);
		}

		private void SlideDirectBonus(float targetX, float duration, Ease ease, TweenCallback completed = null)
		{
			m_directBonusTween = m_directBonusCard.DOAnchorPosX(targetX, duration).SetEase(ease).OnComplete(() =>
			{
				m_directBonusTween = null;
				completed?.Invoke();
				RefreshDirectBonusButton();
			});
			RefreshDirectBonusButton();
		}

		public void OnTeeOpened()
		{
			if (m_directBonusCard == null)
			{
				return;
			}
			m_bonusTeeReady = true;
			if (m_bonusStage == BonusStage.WaitingForStock && ApplicationManager.datas.GetBallCount(1) <= 0)
			{
				SaveBonusStage(BonusStage.Video);
				RefreshDirectBonusOffer();
				SetDirectBonusX(DirectBonusOffLeftX);
				m_directBonusCard.gameObject.SetActive(true);
				SlideDirectBonus(m_directBonusHomeX, 0.32f, Ease.OutCubic);
			}
			else
			{
				RefreshDirectBonusButton();
			}
		}

		private void ActivateDirectBonus()
		{
			if (!m_bonusTeeReady || m_waitingForDirectBonusAd || m_directBonusTween != null || m_bonusStage == BonusStage.WaitingForStock)
			{
				return;
			}
			if (m_bonusStage == BonusStage.Diamonds)
			{
				if (m_goldenBallDiamondButton.TryPurchaseBonus())
				{
					ApplicationManager.SaveGameDatas();
					SaveBonusStage(BonusStage.WaitingForStock);
					SlideDirectBonus(DirectBonusOffLeftX, 0.24f, Ease.InCubic, () => m_directBonusCard.gameObject.SetActive(false));
				}
				else
				{
					Toast.ShowToast($"You need {m_goldenBallDiamondButton.cost.ToString("N0", ApplicationManager.currentCulture)} gems.", ToastLength.LENGTH_SHORT);
				}
				return;
			}
			if (!ApplicationManager.canWatchRewardedVideo)
			{
				Toast.ShowToast("Ad unavailable. Try again.", ToastLength.LENGTH_SHORT);
				return;
			}
			m_waitingForDirectBonusAd = true;
			RefreshDirectBonusButton();
			WatchBonusGoldenBallAd();
		}

		private void OnClickFreeGiftButton()
		{
			UIManager.OpenPanel<GiftWheelPanel>();
		}

		public void ResetFreeGift()
		{
			if (GiftWheelRules.RemainingSeconds == 0)
			{
				m_freeGiftActivated = false;
				ApplicationManager.datas.lastFreeGiftTime = ApplicationManager.utcTime;
				ApplicationManager.SaveGameDatas();
				m_freeGiftImageContainer.DOKill();
				m_freeGiftImageContainer.localRotation = Quaternion.identity;
			}
		}

		private void DiamondExplosion(int amount)
		{
			int num = amount / 5;
			ApplicationManager.datas.diamonds += num;
			diamonds = ApplicationManager.datas.diamonds;
		}

		public float GetShotAngle()
		{
			return m_shotArrow.transform.localEulerAngles.z;
		}

		public void StopArrow()
		{
			m_shotArrow.GetComponent<Animator>().SetFloat("ShotArrowSpeed", 0f);
			if (m_directBonusCard != null)
			{
				m_bonusTeeReady = false;
				SettleDirectBonusCard();
			}
			m_leftLayout.transform.DOLocalMoveX(m_upgradeContainerScreenXDelta, 1f).SetEase(Ease.InBack);
			if (m_isBonusOpen)
			{
				CloseBonusLayout();
			}
			m_missionTextContainer.SetActive(false);
			m_clubHouseBoutton.isInteractable = false;
			if (m_openCurrencyShop)
			{
				m_shopButton.isInteractable = false;
			}
		}

		public void OnStartGame()
		{
			m_gauge.SetActive(false);
			m_leftLayout.SetActive(false);
			m_rightLayout.SetActive(false);
			m_currentDistance.SetActive(true);
			m_blockRaycast.SetActive(false);
		}

		public void UpdateCurrentDistance(Vector2 anchor, int distance)
		{
			if (!object.ReferenceEquals(m_currentDistanceFeedbackContainer, null))
			{
				RectTransform currentDistanceFeedbackContainer = m_currentDistanceFeedbackContainer;
				Vector2 vector = anchor;
				m_currentDistanceFeedbackContainer.anchorMax = vector;
				currentDistanceFeedbackContainer.anchorMin = vector;
			}
			if (!object.ReferenceEquals(m_currentDistanceBallLine, null) && !object.ReferenceEquals(m_currentDistanceLine, null))
			{
				RectTransform currentDistanceBallLine = m_currentDistanceBallLine;
				Vector3 localScale = new Vector2(anchor.y, anchor.x);
				m_currentDistanceLine.localScale = localScale;
				currentDistanceBallLine.localScale = localScale;
			}
			if (!object.ReferenceEquals(m_currentDistanceMiddleText, null))
			{
				m_currentDistanceMiddleText.text = distance.ToString("n0", ApplicationManager.currentCulture.NumberFormat) + " " + ScriptLocalization.distance_unit_abrevation;
			}
		}

		public void CoinPurchase()
		{
			coins = ApplicationManager.datas.coins;
			for (int i = 0; i < m_upgradeButtons.Length; i++)
			{
				m_upgradeButtons[i].RefreshUpgradeState();
			}
		}

		public void DiamondPurchase()
		{
			diamonds = ApplicationManager.datas.diamonds;
			m_goldenBallDiamondButton.SetState();
		}

		private void WatchGoldenBallAd()
		{
			TikTokAnalytics.EntryClick("R2", "golden_single");
			UIManager.sceneManager.ShowRewarded(OnGoldenBallAdEnd, placement: "R2");
		}

		private void OnGoldenBallAdEnd(RewardedVideoEvent adEvent)
		{
			switch (adEvent)
			{
			case RewardedVideoEvent.Opened:
				break;
			case RewardedVideoEvent.Closed:
			case RewardedVideoEvent.Failed:
				UIManager.CloseActivePopup(true);
				break;
			case RewardedVideoEvent.Rewarded:
				UIManager.CloseActivePopup(true);
				OnGoldenBallPurchase(1);
				AnalyticsManager.NewDesignEvent("rewarded_shown", false, true);
				AnalyticsManager.NewDesignEvent("rewarded_golden_ball_home", false, true);
				AnalyticsManager.NewDesignEvent("rewarded_shown", "source", "rewarded_golden_ball_home");
				break;
			}
		}

		private void WatchBonusGoldenBallAd()
		{
			TikTokAnalytics.EntryClick("R2", "coin_boost");
			UIManager.sceneManager.ShowRewarded(OnBonusGoldenBallAdEnd, placement: "R2");
		}

		private void OnGoldenBallVIPButtonPressed()
		{
			UIManager.sceneManager.ClaimGoldenBallByRewarded();
		}

		private void OnBonusGoldenBallAdEnd(RewardedVideoEvent adEvent)
		{
			if (m_usePortraitLobbyLayout && !m_waitingForDirectBonusAd)
			{
				return;
			}
			switch (adEvent)
			{
			case RewardedVideoEvent.Opened:
				break;
			case RewardedVideoEvent.Closed:
			case RewardedVideoEvent.Failed:
				UIManager.ClosePopup<ProcessingPopup>();
				if (m_usePortraitLobbyLayout)
				{
					m_waitingForDirectBonusAd = false;
					RefreshDirectBonusButton();
				}
				break;
			case RewardedVideoEvent.Rewarded:
				UIManager.ClosePopup<ProcessingPopup>();
				OnGoldenBallPurchase(1);
				if (m_usePortraitLobbyLayout)
				{
					ApplicationManager.SaveGameDatas();
					SaveBonusStage(BonusStage.Diamonds);
					m_waitingForDirectBonusAd = false;
					if (m_bonusTeeReady && m_directBonusCard.gameObject.activeInHierarchy)
					{
						SlideDirectBonus(DirectBonusOffLeftX, 0.22f, Ease.InCubic, () =>
						{
							RefreshDirectBonusOffer();
							SetDirectBonusX(m_directBonusHomeX + m_directBonusCard.rect.width + 80f);
							SlideDirectBonus(m_directBonusHomeX, 0.28f, Ease.OutCubic);
						});
					}
					else
					{
						SettleDirectBonusCard();
					}
				}
				AnalyticsManager.NewDesignEvent("rewarded_shown", false, true);
				AnalyticsManager.NewDesignEvent("rewarded_golden_ball_bonus", false, true);
				AnalyticsManager.NewDesignEvent("rewarded_shown", "source", "rewarded_golden_ball_bonus");
				break;
			}
		}

		private void OnGoldenBallPurchase(int amount)
		{
			ApplicationManager.datas.AddBalls(1, amount);
			ApplicationManager.datas.selectedBallId = 1;
			UIManager.sceneManager.UpdateBall();
		}

		private void GetGoldenBall()
		{
			AnalyticsManager.NewDesignEvent("ball_purchase", "type", "10_gold");
			OnGoldenBallPurchase(10);
		}

		private void OnShopClick()
		{
			if (m_openCurrencyShop)
			{
				UIManager.OpenPanel<ShopPanel>();
			}
			else
			{
				OnCoinAcquireClick();
			}
		}

		private void OnCoinAcquireClick()
		{
			UIManager.sceneManager.ClaimCoinsByRewarded();
		}

		private void OnDiamondAcquireClick()
		{
			UIManager.sceneManager.ClaimDiamondsByRewarded();
		}

		private void BindCurrencyAcquireClicks()
		{
			BindInvisibleClick(FindDeepChild(transform, "CoinContainer"), OnCoinAcquireClick);
			BindInvisibleClick(FindDeepChild(transform, "GemContainer"), OnDiamondAcquireClick);
		}

		public void RefreshRewardEntries()
		{
			if (!TikTokRuntimeConfig.IsActive) return;
			Transform coin = FindDeepChild(transform, "CoinContainer");
			Transform gem = FindDeepChild(transform, "GemContainer");
			SetCurrencyEntry(coin, EconomyRules.CanClaimRewardedCoins);
			SetCurrencyEntry(gem, EconomyRules.CanClaimRewardedDiamonds);
			TikTokAnalytics.EntryVisible(coin, coin != null && coin.gameObject.activeInHierarchy && EconomyRules.CanClaimRewardedCoins, "R6", "coin_plus");
			TikTokAnalytics.EntryVisible(gem, gem != null && gem.gameObject.activeInHierarchy && EconomyRules.CanClaimRewardedDiamonds, "R7", "gem_plus");
			m_shopButton.isInteractable = EconomyRules.CanClaimRewardedCoins || (m_openCurrencyShop && EconomyRules.CanClaimRewardedDiamonds);
		}

		private static void SetCurrencyEntry(Transform entry, bool enabled)
		{
			if (entry == null) return;
			Button button = entry.GetComponent<Button>();
			if (button != null) button.interactable = enabled;
		}

		private static Transform FindDeepChild(Transform root, string name)
		{
			if (root == null)
			{
				return null;
			}
			if (root.name == name)
			{
				return root;
			}
			for (int i = 0; i < root.childCount; i++)
			{
				Transform found = FindDeepChild(root.GetChild(i), name);
				if (found != null)
				{
					return found;
				}
			}
			return null;
		}

		private static void BindInvisibleClick(Transform target, UnityEngine.Events.UnityAction onClick)
		{
			if (target == null || onClick == null)
			{
				return;
			}
			UnityEngine.UI.Image image = target.GetComponent<UnityEngine.UI.Image>();
			if (image == null)
			{
				image = target.gameObject.AddComponent<UnityEngine.UI.Image>();
				image.color = new Color(0f, 0f, 0f, 0f);
			}
			image.raycastTarget = true;
			UnityEngine.UI.Button button = target.GetComponent<UnityEngine.UI.Button>();
			if (button == null)
			{
				button = target.gameObject.AddComponent<UnityEngine.UI.Button>();
			}
			button.transition = UnityEngine.UI.Selectable.Transition.None;
			button.onClick.RemoveListener(onClick);
			button.onClick.AddListener(onClick);
		}

		private void OpenClubHouse()
		{
			UIManager.OpenPanel<ClubHousePanel>();
		}

		public void HideUI()
		{
			m_hideUIContainer.SetActive(!m_hideUIContainer.activeInHierarchy);
		}

		public void ShowUI()
		{
			m_hideUIContainer.SetActive(true);
		}

		private void SetBestDistanceFeedbackanchor()
		{
			Vector2 distanceFromUnlock = UIManager.sceneManager.GetDistanceFromUnlock(bestDistance);
			RectTransform bestDistanceFeedbackContainer = m_bestDistanceFeedbackContainer;
			Vector2 vector = distanceFromUnlock;
			m_bestDistanceFeedbackContainer.anchorMax = vector;
			bestDistanceFeedbackContainer.anchorMin = vector;
			distanceFromUnlock.y = m_bestScoreYpositionCurve.Evaluate(distanceFromUnlock.x);
			distanceFromUnlock.x = m_bestDistanceFeedbackLayout.anchorMin.x;
			RectTransform bestDistanceFeedbackLayout = m_bestDistanceFeedbackLayout;
			Vector2 vector2 = distanceFromUnlock;
			m_bestDistanceFeedbackLayout.anchorMax = vector2;
			bestDistanceFeedbackLayout.anchorMin = vector2;
		}

		public void ResetGame()
		{
			m_gauge.SetActive(true);
			m_leftLayout.SetActive(true);
			m_rightLayout.SetActive(true);
			m_blockRaycast.SetActive(true);
			m_clubHouseBoutton.isInteractable = true;
			if (m_openCurrencyShop)
			{
				m_shopButton.isInteractable = true;
			}
			m_leftLayout.transform.DOLocalMoveX(m_upgradeContainerBaseXPosition, 1f).SetEase(Ease.OutBack);
			m_shotArrow.GetComponent<Animator>().SetFloat("ShotArrowSpeed", m_shotArrowSpeed);
			coins = ApplicationManager.datas.coins;
			diamonds = ApplicationManager.datas.diamonds;
			bestDistance = ApplicationManager.datas.GetWorldBestScore(ApplicationManager.datas.selectedWorldId);
			m_targetDistance = (int)ApplicationManager.config.game.characterUnlockDistance[Mathf.Min(ApplicationManager.datas.GetWorldCurrentGoal(ApplicationManager.datas.selectedWorldId), ApplicationManager.config.game.characterUnlockDistance.Length - 1)];
			SetBestDistanceFeedbackanchor();
			m_goldenBallDiamondButton.SetState();
			m_missionTextContainer.SetActive(true);
			if (ApplicationManager.canWatchRewardedVideo)
			{
				m_goldenBallAdButton.isInteractable = true;
				m_goldenBallShortcutButton.isInteractable = true;
			}
			else
			{
				m_goldenBallAdButton.isInteractable = false;
				m_goldenBallShortcutButton.isInteractable = false;
			}
			RefreshRewardEntries();
		}
	}
}
