using System;
using PurchasingManagement;

namespace Game
{
	public static class PurchasingManager
	{
		private static PurchasingManagement.PurchasingManager.OnProductBoughtDelegate onProductBoughtCallback { get; set; }

		private static PurchasingManagement.PurchasingManager.OnPurchaseEventDelegate onPurchaseCallBack { get; set; }

		public static bool havePurchasingAgent
		{
			get
			{
				return PurchasingManagement.PurchasingManager.havePurchasingAgent;
			}
		}

		public static bool isInitialized
		{
			get
			{
				return PurchasingManagement.PurchasingManager.isInitialized;
			}
		}

		public static string getProductName(string productID)
		{
			return PurchasingManagement.PurchasingManager.getProductName(productID);
		}

		public static string getProductPriceString(string productID)
		{
			return PurchasingManagement.PurchasingManager.getProductPriceString(productID);
		}

		public static decimal getProductPrice(string productID)
		{
			return PurchasingManagement.PurchasingManager.getProductPrice(productID);
		}

		public static bool isSubscriptionActive(string productID)
		{
			return PurchasingManagement.PurchasingManager.isSubscriptionActive(productID);
		}

		public static void Initialize(PurchasingManagement.PurchasingManager.OnInitializationDoneDelegate onInitDone, PurchasingManagement.PurchasingManager.OnProductBoughtDelegate onProductBought)
		{
			onProductBoughtCallback = onProductBought;
			PurchasingManagement.PurchasingManager.Initialize(onInitDone, OnProductBought);
		}

		public static void PurchaseProduct(string productID, PurchasingManagement.PurchasingManager.OnPurchaseEventDelegate onPurchase)
		{
			onPurchaseCallBack = onPurchase;
			PurchasingManagement.PurchasingManager.PurchaseProduct(productID, OnPurchaseEvent);
		}

		public static void RestorePurchases(Action<bool> onComplete)
		{
			PurchasingManagement.PurchasingManager.RestorePurchases(onComplete);
		}

		private static void OnProductBought(string productID)
		{
			onProductBoughtCallback(productID);
		}

		private static void OnPurchaseEvent(PurchaseEvent IAPEvent)
		{
			switch (IAPEvent.type)
			{
			case PurchaseEvent.Status.Fail:
				AnalyticsManager.NewDesignEvent("IAP:PurchaseFailed:" + IAPEvent.productId);
				break;
			case PurchaseEvent.Status.Success:
				AnalyticsManager.NewDesignEvent("IAP:PurchaseDone:" + IAPEvent.productId);
				break;
			}
			onPurchaseCallBack(IAPEvent);
		}
	}
}
