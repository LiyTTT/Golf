using System;
using Game;
using Game.UI;
using UnityEngine;
using UnityEngine.UI;

public class ShopCardHC : MonoBehaviour
{
	[SerializeField]
	private PushButton m_buyButton;

	[SerializeField]
	private GameAssets.ShopItemAsset.Id m_productID;

	[SerializeField]
	private Text m_productNameText;

	[SerializeField]
	private Text m_priceText;

	[SerializeField]
	private Text m_softCurrencyAmountText;

	[SerializeField]
	private PushButton m_fakeButton;

	public static Action<GameAssets.ShopItemAsset.Id> onBuyProduct;

	private void Awake()
	{
		GameAssets.ShopItemAsset shopItemAsset = ApplicationManager.assets.shopItems[(int)m_productID];
		m_buyButton.onClick += OnBuyButtonPressed;
		if (!object.ReferenceEquals(m_productNameText, null))
		{
			m_productNameText.text = shopItemAsset.name;
		}
		if (!object.ReferenceEquals(m_priceText, null))
		{
			m_priceText.text = "Watch Ad";
		}
		if (!object.ReferenceEquals(m_softCurrencyAmountText, null))
		{
			m_softCurrencyAmountText.text = "3000";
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

	private void UpdateStatus()
	{
	}
}
