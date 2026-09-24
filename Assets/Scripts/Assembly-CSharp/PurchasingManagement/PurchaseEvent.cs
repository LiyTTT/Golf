namespace PurchasingManagement
{
	public struct PurchaseEvent
	{
		public enum Status
		{
			Success = 0,
			Fail = 1
		}

		public Status type { get; private set; }

		public string productId { get; private set; }

		public PurchaseEvent(Status type, string productId)
		{
			this.type = type;
			this.productId = productId;
		}
	}
}
