using System;
using Game;
using Game.UI;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(PushButton))]
public class SubscriptionCard : MonoBehaviour
{
	[SerializeField]
	private PushButton m_buyButton;

	[SerializeField]
	private GameAssets.IAPAsset.Id m_productID;

	[SerializeField]
	private Text m_priceText;

	public static Action<GameAssets.IAPAsset.Id> onBuyProduct;

	private void Awake()
	{
		m_buyButton.onClick += OnBuyButtonPressed;
		if (ApplicationManager.assets == null || ApplicationManager.assets.inAppProducts == null)
		{
			return;
		}
		int productIndex = (int)m_productID;
		if (productIndex < 0 || productIndex >= ApplicationManager.assets.inAppProducts.Count)
		{
			Debug.LogWarning("SubscriptionCard: missing IAP product index " + productIndex);
			return;
		}
		GameAssets.IAPAsset iAPAsset = ApplicationManager.assets.inAppProducts[productIndex];
		if (!object.ReferenceEquals(m_priceText, null) && iAPAsset != null)
		{
			string text = PurchasingManager.getProductPriceString(iAPAsset.productId);
			if (text == null)
			{
				text = ((!ApplicationManager.ShouldAskConsent()) ? iAPAsset.fakeUSPrice : iAPAsset.fakeEUPrice);
			}
			m_priceText.text = text;
		}
	}

	private void OnDestroy()
	{
		m_buyButton.onClick -= OnBuyButtonPressed;
	}

	public void OnBuyButtonPressed()
	{
		if (onBuyProduct != null)
		{
			onBuyProduct(m_productID);
		}
	}
}
