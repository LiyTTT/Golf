namespace VungleSDKProxy
{
	public sealed class AdConfig
	{
		private bool incentivized;

		private DisplayOrientations orientation = DisplayOrientations.AutoRotate;

		private bool soundEnabled = true;

		private string incentivizedDialogTitle;

		private string incentivizedDialogBody;

		private string incentivizedDialogCloseButton;

		private string incentivizedDialogContinueButton;

		private string userId;

		private string placement;

		private string[] _extra = new string[8];

		private bool backButtonImmediatelyEnabled;

		public void SetIncentivized(bool value)
		{
			incentivized = value;
		}

		public bool GetIncentivized()
		{
			return incentivized;
		}

		public void SetOrientation(DisplayOrientations value)
		{
			orientation = value;
		}

		public DisplayOrientations GetOrientation()
		{
			return orientation;
		}

		public void SetSoundEnabled(bool value)
		{
			soundEnabled = value;
		}

		public bool GetSoundEnabled()
		{
			return soundEnabled;
		}

		public void SetIncentivizedDialogTitle(string value)
		{
			incentivizedDialogTitle = value;
		}

		public string GetIncentivizedDialogTitle()
		{
			return incentivizedDialogTitle;
		}

		public void SetIncentivizedDialogBody(string value)
		{
			incentivizedDialogBody = value;
		}

		public string GetIncentivizedDialogBody()
		{
			return incentivizedDialogBody;
		}

		public void SetIncentivizedDialogCloseButton(string value)
		{
			incentivizedDialogCloseButton = value;
		}

		public string GetIncentivizedDialogCloseButton()
		{
			return incentivizedDialogCloseButton;
		}

		public void SetIncentivizedDialogContinueButton(string value)
		{
			incentivizedDialogContinueButton = value;
		}

		public string GetIncentivizedDialogContinueButton()
		{
			return incentivizedDialogContinueButton;
		}

		public void SetUserId(string value)
		{
			userId = value;
		}

		public string GetUserId()
		{
			return userId;
		}

		public void SetPlacement(string value)
		{
			placement = value;
		}

		public string GetPlacement()
		{
			return placement;
		}

		public string[] GetExtra()
		{
			return _extra;
		}

		public void SetBackButtonImmediatelyEnabled(bool value)
		{
			backButtonImmediatelyEnabled = value;
		}

		public bool GetBackButtonImmediatelyEnabled()
		{
			return backButtonImmediatelyEnabled;
		}
	}
}
