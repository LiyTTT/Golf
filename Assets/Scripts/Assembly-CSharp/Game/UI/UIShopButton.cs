using System;
using DG.Tweening;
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
		private bool m_enableNotifications;

		[SerializeField]
		private Image m_notificationImage;

		[SerializeField]
		private Text m_notificationText;

		[SerializeField]
		private Image m_notificationShineImage;

		private Sequence m_notificationShineSequence;

		public Action onPurchase;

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
			SetState();
			m_button.onClick += OnClick;
		}

		private void OnDestroy()
		{
			m_button.onClick -= OnClick;
		}

		private void OnClick()
		{
			bool flag = false;
			flag = ((m_upgradeType != UpgradeType.GoldenBall) ? OnUpgradePurchase() : OnBonusPurchase());
			if (flag && onPurchase != null)
			{
				onPurchase();
			}
		}

		private void OnEnable()
		{
			if (m_upgradeType != UpgradeType.GoldenBall)
			{
				level = ApplicationManager.datas.GetUpgradeLevel(m_upgradeType);
				cost = ApplicationManager.config.game.GetUpgradePrice(level);
				m_progression.text = GetProgressionText();
			}
			else
			{
				cost = m_cost;
			}
			SetState();
		}

		private void OnDisable()
		{
			m_shopButtonContainer.localScale = Vector3.one;
		}

		private bool OnUpgradePurchase()
		{
			if (cost <= ApplicationManager.datas.coins)
			{
				level++;
				ApplicationManager.datas.SetUpgradeLevel(m_upgradeType, level);
				ApplicationManager.datas.coins -= cost;
				cost = ApplicationManager.config.game.GetUpgradePrice(level);
				m_progression.text = GetProgressionText();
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
			m_button.isInteractable = false;
			m_button.Fade(0.5f, 0f);
			if (m_enableNotifications)
			{
				StopNotificationAnimation();
			}
		}

		private void EnableButton()
		{
			m_button.isInteractable = true;
			m_button.Fade(1f, 0f);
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
			m_notificationImage.gameObject.SetActive(false);
			m_notificationShineSequence.Complete();
			m_notificationShineSequence.Kill();
			m_notificationShineImage.color = new Color(1f, 1f, 1f, 0f);
		}

		private int GetCurrencyAmount()
		{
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
	}
}
