using System;

namespace PurchasingManagement
{
	public static class PurchasingManager
	{
		public delegate void OnInitializationDoneDelegate(bool isInitialized);

		public delegate void OnProductBoughtDelegate(string productId);

		public delegate void OnPurchaseEventDelegate(PurchaseEvent IAPEvent);

		public static bool havePurchasingAgent
		{
			get
			{
				return true;
			}
		}

		public static bool isInitialized
		{
			get
			{
				return UnityPurchasingAgent.isInitialized;
			}
		}

		public static string getProductName(string productID)
		{
			return UnityPurchasingAgent.getProductName(productID);
		}

		public static string getProductPriceString(string productID)
		{
			return UnityPurchasingAgent.getProductPriceString(productID);
		}

		public static decimal getProductPrice(string productID)
		{
			return UnityPurchasingAgent.getProductPrice(productID);
		}

		public static bool isSubscriptionActive(string productID)
		{
			return UnityPurchasingAgent.isSubscriptionActive(productID);
		}

		public static void Initialize(OnInitializationDoneDelegate onInitDone, OnProductBoughtDelegate onProductBought)
		{
			UnityPurchasingAgent.Initialize(onInitDone, onProductBought);
		}

		public static void PurchaseProduct(string productID, OnPurchaseEventDelegate onPurchase)
		{
			UnityPurchasingAgent.PurchaseProduct(productID, onPurchase);
		}

		public static void RestorePurchases(Action<bool> onComplete)
		{
			UnityPurchasingAgent.RestorePurchases(onComplete);
		}
	}
}
