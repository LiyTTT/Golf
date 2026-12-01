using System;
using AdsManagement;
using DG.Tweening;
using Game.Scene.MainScene;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
	[RequireComponent(typeof(PushButton))]
	public class UIShopButton : MonoBehaviour
	{
		public enum CurrencyType
		{
			Coins = 0,
			Diamonds = 1
		}

		public enum UpgradeType
		{
			Strength = 0,
			Speed = 1,
			Bounce = 2,
			GoldenBall = 3
		}

		[SerializeField]
		private UpgradeType m_upgradeType;

		[SerializeField]
		private CurrencyType m_currencyType;

		[SerializeField]
		private PushButton m_button;

		[SerializeField]
		private RectTransform m_shopButtonContainer;

		[SerializeField]
		private Text m_costText;

		[SerializeField]
		private string m_beforeProgressionText;

		[SerializeField]
		private string m_afterProgressionText;

		[SerializeField]
		private Text m_progression;

		[SerializeField]
		private Text m_Level;

		[SerializeField]
		private bool m_enableNotifications;

		[SerializeField]
		private Image m_notificationImage;

		[SerializeField]
		private Text m_notificationText;

		[SerializeField]
		private Image m_notificationShineImage;

		private Sequence m_notificationShineSequence;

		public Action onPurchase;

		private bool m_watchingRewarded;
		private int m_rewardRequestId;

		[SerializeField]
		private int m_cost;

		public int cost
		{
			get
			{
				return m_cost;
			}
			set
			{
				m_costText.text = value.ToString("n0", ApplicationManager.currentCulture);
				m_cost = value;
			}
		}

		public int level { get; private set; }

		private void Start()
		{
			RefreshUpgradeState();
			m_button.onClick += OnClick;
			// Refresh again after PushButton.OnEnable and after data is ready.
			StartCoroutine(RefreshUpgradeStateNextFrame());
		}

		private void OnDestroy()
		{
			m_button.onClick -= OnClick;
		}

		private System.Collections.IEnumerator RefreshUpgradeStateNextFrame()
		{
			yield return null;
			RefreshUpgradeState();
		}

		/// <summary>Refresh button interaction and overlay based on the price and coin balance.</summary>
		public void RefreshUpgradeState()
		{
			if (m_upgradeType != UpgradeType.GoldenBall)
			{
				if (ApplicationManager.datas != null && ApplicationManager.config != null)
				{
					level = ApplicationManager.datas.GetUpgradeLevel(m_upgradeType);
					RefreshUpgradeDisplay();
				}
			}
			else if (m_costText != null)
			{
				cost = m_cost;
			}
			SetState();
		}

		private void RefreshUpgradeDisplay()
		{
			cost = ApplicationManager.config.game.GetUpgradePrice(level);
			if (IsAttributeUpgrade() && EconomyRules.IsFirstUpgradeFree)
			{
				// New players get their first stat upgrade for free.
				cost = 0;
				m_costText.text = "FREE";
			}
			if (m_Level != null)
			{
				m_Level.text = "Lv " + (level + 1);
			}
			if (m_progression != null)
			{
				m_progression.text = GetProgressionText();
			}
		}

		private void OnClick()
		{
			if (m_upgradeType == UpgradeType.GoldenBall)
			{
				TryPurchaseBonus();
				return;
			}
			if (GetCurrencyAmount() < cost)
			{
				TryRewardedUpgrade();
				return;
			}
			if (OnUpgradePurchase())
			{
				onPurchase?.Invoke();
			}
		}

		public bool TryPurchaseBonus()
		{
			if (m_upgradeType != UpgradeType.GoldenBall || !OnBonusPurchase())
			{
				return false;
			}
			onPurchase?.Invoke();
			return true;
		}

		private void OnEnable()
		{
			RefreshUpgradeState();
		}

		private void OnDisable()
		{
			m_rewardRequestId++;
			m_watchingRewarded = false;
			m_shopButtonContainer.localScale = Vector3.one;
		}

		private bool OnUpgradePurchase()
		{
			if (cost <= ApplicationManager.datas.coins)
			{
				bool firstFree = cost == 0 && EconomyRules.IsFirstUpgradeFree;
				level++;
				ApplicationManager.datas.SetUpgradeLevel(m_upgradeType, level);
				ApplicationManager.datas.coins -= cost;
				TikTokAnalytics.Upgrade(m_upgradeType, level, firstFree ? "free" : "coin");
				if (firstFree)
				{
					EconomyRules.MarkFirstUpgradeUsed();
					RefreshAllUpgradeButtons();
				}
				RefreshUpgradeDisplay();
				return true;
			}
			return false;
		}

		private bool OnBonusPurchase()
		{
			if (cost <= ApplicationManager.datas.diamonds)
			{
				ApplicationManager.datas.diamonds -= cost;
				SetState();
				return true;
			}
			return false;
		}

		public void SetState()
		{
			if (IsAttributeUpgrade()) TikTokAnalytics.EntryVisible(this, gameObject.activeInHierarchy && cost > GetCurrencyAmount() &&
				EconomyRules.CanFreeUpgrade(m_upgradeType), "R1", "upgrade_" + GetUpgradeAttributeName());
			if (GetCurrencyAmount() >= cost)
			{
				EnableButton();
			}
			else
			{
				DisableButton();
			}
		}

		private void DisableButton()
		{
			if (IsAttributeUpgrade())
			{
				// Keep the upgrade tappable for rewarded ads when coins are low.
				bool canUpgradeWithAd = EconomyRules.CanFreeUpgrade(m_upgradeType);
				bool canGetCoins = EconomyRules.CanClaimRewardedCoins;
				m_button.isInteractable = !TikTokRuntimeConfig.IsActive || canUpgradeWithAd || canGetCoins;
				m_button.SetDisableOverlay(!TikTokRuntimeConfig.IsActive || canUpgradeWithAd || canGetCoins);
			}
			else
			{
				m_button.isInteractable = false;
			}
			if (m_enableNotifications)
			{
				StopNotificationAnimation();
			}
		}

		private void EnableButton()
		{
			m_button.isInteractable = true;
			if (IsAttributeUpgrade())
			{
				m_button.SetDisableOverlay(false);
			}
			if (m_enableNotifications)
			{
				m_notificationImage.gameObject.SetActive(true);
				if (m_notificationShineSequence == null)
				{
					m_notificationShineSequence = DOTween.Sequence();
					m_notificationShineSequence.SetDelay(0.5f);
					m_notificationShineSequence.AppendInterval(0.8f);
					m_notificationShineSequence.Append(m_notificationShineImage.DOFade(0.8f, 0.4f).SetEase(Ease.InQuad));
					m_notificationShineSequence.Append(m_notificationShineImage.DOFade(0f, 0.4f).SetEase(Ease.OutQuad));
					m_notificationShineSequence.AppendInterval(0.8f);
					m_notificationShineSequence.SetLoops(-1);
				}
				else
				{
					m_notificationShineSequence.Restart();
				}
				SetNotificationValue();
			}
		}

		private void SetNotificationValue()
		{
			int num = 0;
			for (int i = ApplicationManager.config.game.GetUpgradePrice(level); i <= GetCurrencyAmount(); i += ApplicationManager.config.game.GetUpgradePrice(level + num))
			{
				num++;
			}
			m_notificationText.text = num.ToString();
		}

		private void StopNotificationAnimation()
		{
			if (m_notificationImage != null)
			{
				m_notificationImage.gameObject.SetActive(false);
			}
			if (m_notificationShineSequence != null)
			{
				m_notificationShineSequence.Complete();
				m_notificationShineSequence.Kill();
				m_notificationShineSequence = null;
			}
			if (m_notificationShineImage != null)
			{
				m_notificationShineImage.color = new Color(1f, 1f, 1f, 0f);
			}
		}

		private int GetCurrencyAmount()
		{
			if (ApplicationManager.datas == null)
			{
				return 0;
			}
			switch (m_currencyType)
			{
				case CurrencyType.Coins:
					return ApplicationManager.datas.coins;
				case CurrencyType.Diamonds:
					return ApplicationManager.datas.diamonds;
				default:
					return ApplicationManager.datas.coins;
			}
		}

		private string GetProgressionText()
		{
			int num = 5 * level;
			switch (m_upgradeType)
			{
				case UpgradeType.Strength:
					return string.Format(ScriptLocalization.strength_upgrade_tooltip, num);
				case UpgradeType.Speed:
					return string.Format(ScriptLocalization.speed_upgrade_tooltip, num);
				case UpgradeType.Bounce:
					return string.Format(ScriptLocalization.bounce_upgrade_tooltip, num);
				default:
					return string.Format(ScriptLocalization.bounce_upgrade_tooltip, num);
			}
		}

		private static void RefreshAllUpgradeButtons()
		{
			UIShopButton[] buttons = FindObjectsOfType<UIShopButton>();
			for (int i = 0; i < buttons.Length; i++)
			{
				buttons[i].RefreshUpgradeState();
			}
		}

		private bool IsAttributeUpgrade()
		{
			return m_upgradeType == UpgradeType.Strength
				|| m_upgradeType == UpgradeType.Speed
				|| m_upgradeType == UpgradeType.Bounce;
		}

		private string GetUpgradeAttributeName()
		{
			switch (m_upgradeType)
			{
				case UpgradeType.Strength:
					return "Power";
				case UpgradeType.Speed:
					return "Speed";
				case UpgradeType.Bounce:
					return "Bounce";
				default:
					return "Stat";
			}
		}

		private void TryRewardedUpgrade()
		{
			if (EconomyRules.CanFreeUpgrade(m_upgradeType)) TikTokAnalytics.EntryClick("R1", "upgrade_" + GetUpgradeAttributeName());
			if (m_watchingRewarded || !IsAttributeUpgrade())
			{
				return;
			}
			if (!ApplicationManager.canWatchRewardedVideo)
			{
				Toast.ShowToast("Ad unavailable. Try again.", ToastLength.LENGTH_SHORT);
				return;
			}
			MainSceneManager sceneManager = ApplicationManager.currentSceneManager as MainSceneManager;
			if (sceneManager == null)
			{
				return;
			}
			if (!EconomyRules.CanFreeUpgrade(m_upgradeType))
			{
				// Daily free upgrades used up: offer rewarded coins instead.
				sceneManager.ClaimCoinsByRewarded();
				return;
			}
			m_watchingRewarded = true;
			int requestId = ++m_rewardRequestId;
			sceneManager.ShowRewarded(adEvent => {
				if (requestId == m_rewardRequestId && m_watchingRewarded) OnRewardedUpgradeEnd(adEvent);
			}, false, placement: "R1");
		}

		private void OnRewardedUpgradeEnd(RewardedVideoEvent adEvent)
		{
			switch (adEvent)
			{
				case RewardedVideoEvent.Opened:
					break;
				case RewardedVideoEvent.Closed:
				case RewardedVideoEvent.Failed:
					m_watchingRewarded = false;
					break;
				case RewardedVideoEvent.Rewarded:
					m_watchingRewarded = false;
					m_rewardRequestId++;
					EconomyRules.RecordFreeUpgrade(m_upgradeType);
					ApplyFreeUpgrade();
					Toast.ShowToast("Upgrade: " + GetUpgradeAttributeName(), ToastLength.LENGTH_SHORT);
					break;
			}
		}

		private void ApplyFreeUpgrade()
		{
			level++;
			ApplicationManager.datas.SetUpgradeLevel(m_upgradeType, level);
			TikTokAnalytics.Upgrade(m_upgradeType, level, "ad");
			TikTokAnalytics.Reward(TikTokAnalytics.CurrentRewardRequest, "upgrade_level", 1);
			RefreshUpgradeDisplay();
			ApplicationManager.SaveGameDatas();
			SetState();
			if (onPurchase != null)
			{
				onPurchase();
			}
			MainSceneManager sceneManager = ApplicationManager.currentSceneManager as MainSceneManager;
			if (sceneManager != null)
			{
				sceneManager.UpdateCurrencies();
			}
		}
	}
}
