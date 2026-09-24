using System;
using System.Collections.Generic;
using UnityEngine;

namespace PurchasingManagement
{
	/// <summary>
	/// Local stub used after UnityEngine.Purchasing was removed from the project.
	/// Simulates successful init and purchase for editor / offline play.
	/// </summary>
	public class UnityPurchasingAgent
	{
		private static bool s_initialized;

		private static PurchasingManager.OnInitializationDoneDelegate onInitializedCallback { get; set; }

		private static PurchasingManager.OnProductBoughtDelegate onProductBoughtCallback { get; set; }

		private static readonly HashSet<string> s_ownedProducts = new HashSet<string>();

		private static readonly Dictionary<string, string> s_defaultPrices = new Dictionary<string, string>
		{
			{ "com.gpp.gosmalliap", "$1.99" },
			{ "com.gpp.gomediumiap", "$4.99" },
			{ "com.gpp.gobigiap", "$9.99" },
			{ "com.gpp.gogiganticiap", "$49.99" },
			{ "com.gpp.golforbit.weeklypremiumsubscription2", "$7.99" },
			{ "com.gpp.golforbit.monthlypremiumsubscription2", "$19.99" },
			{ "com.gpp.golforbit.yearlypremiumsubscription2", "$99.99" }
		};

		public static bool isInitialized
		{
			get { return s_initialized; }
		}

		public static string getProductName(string productID)
		{
			if (PlayerPrefs.HasKey(productID + "_name"))
			{
				return PlayerPrefs.GetString(productID + "_name");
			}
			return productID;
		}

		public static string getProductPriceString(string productID)
		{
			if (PlayerPrefs.HasKey(productID + "_price"))
			{
				return PlayerPrefs.GetString(productID + "_price");
			}
			string price;
			if (s_defaultPrices.TryGetValue(productID, out price))
			{
				return price;
			}
			return "$0.99";
		}

		public static decimal getProductPrice(string productID)
		{
			string priceString = getProductPriceString(productID);
			if (string.IsNullOrEmpty(priceString))
			{
				return 0m;
			}
			string cleaned = priceString.Replace("$", string.Empty).Trim();
			decimal value;
			return decimal.TryParse(cleaned, out value) ? value : 0m;
		}

		public static bool isSubscriptionActive(string productID)
		{
			return s_ownedProducts.Contains(productID) || PlayerPrefs.GetInt("iap_owned_" + productID, 0) == 1;
		}

		public static void Initialize(PurchasingManager.OnInitializationDoneDelegate onInitialized, PurchasingManager.OnProductBoughtDelegate onProductBought)
		{
			onInitializedCallback = onInitialized;
			onProductBoughtCallback = onProductBought;
			s_initialized = true;
			Debug.Log("UnityPurchasingAgent stub initialized (Unity IAP package not present)");
			if (onInitializedCallback != null)
			{
				onInitializedCallback(true);
			}
		}

		public static void PurchaseProduct(string productID, PurchasingManager.OnPurchaseEventDelegate onPurchase)
		{
			if (!isInitialized)
			{
				Debug.LogError("UnityPurchasingAgent stub - BuyProductID FAIL. Not initialized.");
				if (onPurchase != null)
				{
					onPurchase(new PurchaseEvent(PurchaseEvent.Status.Fail, productID));
				}
				return;
			}
			Debug.Log("UnityPurchasingAgent stub - Purchase success: " + productID);
			s_ownedProducts.Add(productID);
			PlayerPrefs.SetInt("iap_owned_" + productID, 1);
			PlayerPrefs.Save();
			if (onProductBoughtCallback != null)
			{
				onProductBoughtCallback(productID);
			}
			if (onPurchase != null)
			{
				onPurchase(new PurchaseEvent(PurchaseEvent.Status.Success, productID));
			}
		}

		public static void RestorePurchases(Action<bool> onComplete)
		{
			Debug.LogWarning("UnityPurchasingAgent stub - RestorePurchases is a no-op without Unity IAP");
			if (onComplete != null)
			{
				onComplete(false);
			}
		}
	}
}
