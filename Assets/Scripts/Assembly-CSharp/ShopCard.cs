using System;
using Game;
using Game.UI;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(PushButton))]
public class ShopCard : MonoBehaviour
{
	[SerializeField]
	private PushButton m_buyButton;

	[SerializeField]
	private GameAssets.IAPAsset.Id m_productID;

	[SerializeField]
	private Text m_productNameText;

	[SerializeField]
	private Text m_hardCurrencyAmountText;

	[SerializeField]
	private Text m_priceText;

	[SerializeField]
	private PushButton m_fakeButton;

	[SerializeField]
	private Sprite m_normalSprite;

	[SerializeField]
	private Sprite m_mostPopularSprite;

	[SerializeField]
	private GameObject m_featuredContainer;

	[SerializeField]
	private Text m_featuredText;

	public static Action<GameAssets.IAPAsset.Id> onBuyProduct;

	private void Awake()
	{
		GameAssets.IAPAsset iAPAsset = ApplicationManager.assets.inAppProducts[(int)m_productID];
		m_buyButton.onClick += OnBuyButtonPressed;
		if (!object.ReferenceEquals(m_productNameText, null))
		{
			string productName = PurchasingManager.getProductName(iAPAsset.productId);
			if (productName == null)
			{
				productName = iAPAsset.name;
			}
			m_productNameText.text = productName;
		}
		if (!object.ReferenceEquals(m_priceText, null))
		{
			m_priceText.text = "Watch Ad";
		}
		if (!object.ReferenceEquals(m_hardCurrencyAmountText, null))
		{
			m_hardCurrencyAmountText.text = "500";
		}
		if (iAPAsset.isMostpopular)
		{
			if (!object.ReferenceEquals(m_fakeButton, null))
			{
				m_fakeButton.image.sprite = m_mostPopularSprite;
				m_fakeButton.image.color = Color.white;
				m_fakeButton.m_isShining = true;
			}
			if (!object.ReferenceEquals(m_featuredContainer, null))
			{
				m_featuredContainer.SetActive(true);
			}
			if (!object.ReferenceEquals(m_featuredText, null))
			{
				m_featuredText.text = ScriptLocalization.most_popular;
			}
		}
		else if (iAPAsset.isBestOffer)
		{
			if (!object.ReferenceEquals(m_fakeButton, null))
			{
				m_fakeButton.image.sprite = m_normalSprite;
				m_fakeButton.m_isShining = false;
			}
			if (!object.ReferenceEquals(m_featuredContainer, null))
			{
				m_featuredContainer.SetActive(true);
			}
			if (!object.ReferenceEquals(m_featuredText, null))
			{
				m_featuredText.text = ScriptLocalization.best_offer;
			}
		}
		else
		{
			if (!object.ReferenceEquals(m_fakeButton, null))
			{
				m_fakeButton.image.sprite = m_normalSprite;
				m_fakeButton.m_isShining = false;
			}
			if (!object.ReferenceEquals(m_featuredContainer, null))
			{
				m_featuredContainer.SetActive(false);
			}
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
