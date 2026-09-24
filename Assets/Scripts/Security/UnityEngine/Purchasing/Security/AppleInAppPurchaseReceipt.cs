using System;

namespace UnityEngine.Purchasing.Security
{
	public class AppleInAppPurchaseReceipt
	{
		public string productID { get; set; }

		public string transactionID { get; set; }

		public DateTime purchaseDate { get; set; }

		public DateTime subscriptionExpirationDate { get; set; }

		public DateTime cancellationDate { get; set; }

		public int quantity { get; set; }
	}
}
