using System;
using System.Collections;
using Game.UI;
using I2.Loc;
using PurchasingManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scene.MainScene.UI
{
	public class SubscriptionPanel : AUIPanel
	{
		[SerializeField]
		private PushButton m_restorePurchaseButton;

		[SerializeField]
		private PushButton m_restorePurchaseButton2;

		private GameAssets.IAPAsset pendingIAPProduct;

		[SerializeField]
		private TextResizer[] m_textToResize;

		[Header("Design 1")]
		[SerializeField]
		private GameObject m_panel1;

		[Header("Design 2")]
		[SerializeField]
		private GameObject m_panel2;

		[SerializeField]
		private GameObject m_subPanel1;

		[SerializeField]
		private GameObject m_subPanel2;

		[SerializeField]
		private GameObject m_type1;

		[SerializeField]
		private GameObject m_type2;

		[SerializeField]
		private GameObject m_type3;

		[Header("Common")]
		[SerializeField]
		private GameObject m_allContent;

		[SerializeField]
		private Text m_title;

		[SerializeField]
		private GameObject m_startAnimation;

		private bool m_isWelcomePopup;

		private new MainSceneUIManager UIManager
		{
			get
			{
				return base.UIManager as MainSceneUIManager;
			}
		}

		private void Start()
		{
			m_restorePurchaseButton.onClick += OnRestorePurchaseClick;
			m_restorePurchaseButton2.onClick += OnRestorePurchaseClick;
			SubscriptionCard.onBuyProduct = (Action<GameAssets.IAPAsset.Id>)Delegate.Combine(SubscriptionCard.onBuyProduct, new Action<GameAssets.IAPAsset.Id>(OnBuyIAP));
			StartCoroutine(TextInit());
		}

		protected override void OnDisable()
		{
			if (m_isWelcomePopup && ApplicationManager.config.game.enableStartAnimation && m_startAnimation != null)
			{
				UnityEngine.Object.Instantiate(m_startAnimation, Camera.main.transform);
			}
		}

		protected override void OnDestroy()
		{
			m_restorePurchaseButton.onClick -= OnRestorePurchaseClick;
			m_restorePurchaseButton2.onClick -= OnRestorePurchaseClick;
			SubscriptionCard.onBuyProduct = (Action<GameAssets.IAPAsset.Id>)Delegate.Remove(SubscriptionCard.onBuyProduct, new Action<GameAssets.IAPAsset.Id>(OnBuyIAP));
			base.OnDestroy();
		}

		private IEnumerator TextInit()
		{
			yield return new WaitForEndOfFrame();
			for (int i = 0; i < m_textToResize.Length; i++)
			{
				m_textToResize[i].Resize();
			}
		}

		public void Setup(int mode, int subMode, int type)
		{
			m_isWelcomePopup = false;
			switch (mode)
			{
			case 0:
				m_panel1.SetActive(true);
				if (m_allContent != null)
				{
					m_allContent.SetActive(true);
				}
				m_panel2.SetActive(false);
				break;
			case 1:
				m_panel1.SetActive(false);
				m_panel2.SetActive(true);
				switch (subMode)
				{
				case 0:
					if (m_subPanel1 != null)
					{
						m_subPanel1.SetActive(true);
					}
					m_subPanel2.SetActive(false);
					if (m_allContent != null)
					{
						m_allContent.SetActive(true);
					}
					switch (type)
					{
					case 0:
						m_title.text = ScriptLocalization.welcome_title;
						m_isWelcomePopup = true;
						break;
					case 1:
						m_title.text = ScriptLocalization.vip_advantages_title;
						break;
					}
					break;
				case 1:
					if (m_subPanel1 != null)
					{
						m_subPanel1.SetActive(false);
					}
					m_subPanel2.SetActive(true);
					if (m_allContent != null)
					{
						m_allContent.SetActive(false);
					}
					m_type1.SetActive(false);
					m_type2.SetActive(false);
					m_type3.SetActive(false);
					switch (type)
					{
					case 0:
						m_type1.SetActive(true);
						m_title.text = ScriptLocalization.unlimited_golden_ball_title;
						break;
					case 1:
						m_type2.SetActive(true);
						m_title.text = ScriptLocalization.vip_character_title;
						break;
					case 2:
						m_type3.SetActive(true);
						m_title.text = ScriptLocalization.remove_ads_title;
						break;
					}
					break;
				}
				break;
			}
		}

		private void OnRestorePurchaseClick()
		{
			UIManager.OpenPopup<ProcessingPopup>().message = ScriptLocalization.restoring_purchases_loading;
			PurchasingManager.RestorePurchases(OnPurchaseRestored);
		}

		private void OnBuyIAP(GameAssets.IAPAsset.Id IAPProductId)
		{
			if (ApplicationManager.assets.inAppProducts == null || (int)IAPProductId >= ApplicationManager.assets.inAppProducts.Count)
			{
				Debug.LogWarning("SubscriptionPanel: IAP product missing " + IAPProductId);
				return;
			}
			pendingIAPProduct = ApplicationManager.assets.inAppProducts[(int)IAPProductId];
			BuyIAP();
		}

		private void BuyIAP()
		{
			UIManager.OpenPopup<ProcessingPopup>().message = ScriptLocalization.shop_loading;
			PurchasingManager.PurchaseProduct(pendingIAPProduct.productId, OnIAPPurchaseComplete);
			AnalyticsManager.NewDesignEvent("Shop:IAP:StartPurchase:" + pendingIAPProduct.productId);
		}

		private void OnIAPPurchaseComplete(PurchaseEvent IAPEvent)
		{
			UIManager.CloseActivePopup(true);
			if (IAPEvent.type == PurchaseEvent.Status.Fail)
			{
				AnalyticsManager.NewDesignEvent("Shop:IAP:PurchaseFailed:" + pendingIAPProduct.productId);
				return;
			}
			AnalyticsManager.NewDesignEvent("Shop:IAP:PurchaseSuccess:" + pendingIAPProduct.productId);
			UIManager.sceneManager.UpdateBall();
			UIManager.Back();
		}

		private void OnPurchaseCompletePopupClosed()
		{
		}

		private void OnPurchaseRestored(bool complete)
		{
			InformationPopup informationPopup = UIManager.OpenPopup<InformationPopup>();
			informationPopup.message = ScriptLocalization.purchase_restored;
			informationPopup.onClosed += OnRestorePurchasePopupClosed;
		}

		private void OnRestorePurchasePopupClosed()
		{
			if (ApplicationManager.datas.vip)
			{
				UIManager.sceneManager.UpdateBall();
				UIManager.Back();
			}
		}
	}
}
