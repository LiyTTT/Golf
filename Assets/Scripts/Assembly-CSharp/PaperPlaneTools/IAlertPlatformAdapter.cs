using System;

namespace PaperPlaneTools
{
	public interface IAlertPlatformAdapter
	{
		void SetOnDismiss(Action action);

		void Show(Alert alert);

		void Dismiss();

		void InvokeNegativeButton();

		void InvokeNeutralButton();

		void HandleEvent(string name, string value);
	}
}
