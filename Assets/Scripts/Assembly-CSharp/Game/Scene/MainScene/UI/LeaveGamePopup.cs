using Game.UI;

namespace Game.Scene.MainScene.UI
{
	public sealed class LeaveGamePopup : AConfirmPopup
	{
		private new MainSceneUIManager UIManager
		{
			get
			{
				return base.UIManager as MainSceneUIManager;
			}
		}

		protected override void OnAcceptButtonPressed()
		{
			ApplicationManager.Quit();
		}
	}
}
