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
		private PushButton m_closeBonusButton;

		[SerializeField]
		private PushButton m_openBonusButton;

		private bool m_isBonusOpen;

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
		}

		private void Start()
		{
			for (int i = 0; i < m_upgradeButtons.Length; i++)
			{
				UIShopButton obj = m_upgradeButtons[i];
				obj.onPurchase = (Action)Delegate.Combine(obj.onPurchase, new Action(CoinPurchase));
				// 进主界面时按当前金币刷新力量/速度/弹跳遮罩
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
			m_closeBonusButton.onClick += CloseBonusLayout;
			m_openBonusButton.onClick += OpenBonusLayout;
			m_hideUIButton.onClick += HideUI;
			m_bonusLayout.localPosition = new Vector3(m_bonusLayout.localPosition.x + m_upgradeContainerScreenXDelta / 2f, m_bonusLayout.localPosition.y, m_bonusLayout.localPosition.z);
			m_shopButton.onClick += OnCoinAcquireClick;
			m_shopButton.gameObject.SetActive(true);
			BindCurrencyAcquireClicks();
			m_missionTextContainer.SetActive(true);
		}

		private void OnEnable()
		{
			m_shotArrow.GetComponent<Animator>().SetFloat("ShotArrowSpeed", m_shotArrowSpeed);
			coins = ApplicationManager.datas.coins;
			diamonds = ApplicationManager.datas.diamonds;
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
			WaitForSeconds oneSecoundWait = new WaitForSeconds(1f);
			while (!m_freeGiftActivated)
			{
				int timeRemaining = (int)(14400 - (ApplicationManager.utcTime - ApplicationManager.datas.lastFreeGiftTime));
				if (timeRemaining <= 0)
				{
					m_freeGiftActivated = true;
					m_freeGiftButton.text = ScriptLocalization.ready;
					m_freeGiftImageContainer.DOPunchRotation(Vector3.forward * 20f, 1f, 8).SetLoops(-1);
				}
				else
				{
					TimeSpan time = TimeSpan.FromSeconds(timeRemaining);
					m_freeGiftButton.text = string.Format("{0:D2}:{1:D2}", time.Hours, time.Minutes);
					yield return oneSecoundWait;
				}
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
			m_hideUIButton.onClick -= HideUI;
			m_shopButton.onClick -= OnCoinAcquireClick;
			m_debugMenuButton.onClick -= OpenDebugMenuPanel;
		}

		private void OpenBonusLayout()
		{
			m_bonusLayout.DOComplete();
			m_bonusLayout.DOKill();
			m_bonusLayout.DOLocalMoveX(m_bonusLayout.localPosition.x - m_upgradeContainerScreenXDelta / 2f, 0.5f).SetEase(Ease.OutCubic);
			m_openBonusButton.interactable = false;
			m_isBonusOpen = true;
		}

		private void CloseBonusLayout()
		{
			m_bonusLayout.DOComplete();
			m_bonusLayout.DOKill();
			m_bonusLayout.DOLocalMoveX(m_bonusLayout.localPosition.x + m_upgradeContainerScreenXDelta / 2f, 0.5f).SetEase(Ease.OutCubic);
			m_openBonusButton.interactable = true;
			m_isBonusOpen = false;
		}

		private void OnClickFreeGiftButton()
		{
			UIManager.OpenPanel<GiftWheelPanel>();
		}

		public void ResetFreeGift()
		{
			if (m_freeGiftActivated)
			{
				m_freeGiftActivated = false;
				ApplicationManager.datas.lastFreeGiftTime = ApplicationManager.utcTime;
				ApplicationManager.SaveGameDatas();
				StartCoroutine(CheckFreeGift());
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
			m_leftLayout.transform.DOLocalMoveX(m_upgradeContainerScreenXDelta, 1f).SetEase(Ease.InBack);
			if (m_isBonusOpen)
			{
				CloseBonusLayout();
			}
			m_missionTextContainer.SetActive(false);
			m_clubHouseBoutton.isInteractable = false;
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
				m_upgradeButtons[i].SetState();
			}
		}

		public void DiamondPurchase()
		{
			diamonds = ApplicationManager.datas.diamonds;
			m_goldenBallDiamondButton.SetState();
		}

		private void WatchGoldenBallAd()
		{
			UIManager.sceneManager.ShowRewarded(OnGoldenBallAdEnd);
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
			UIManager.sceneManager.ShowRewarded(OnBonusGoldenBallAdEnd);
		}

		private void OnGoldenBallVIPButtonPressed()
		{
			UIManager.sceneManager.ClaimGoldenBallByRewarded();
		}

		private void OnBonusGoldenBallAdEnd(RewardedVideoEvent adEvent)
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
		}
	}
}
