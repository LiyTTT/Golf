using Game.UI;
using PaperPlaneTools;

namespace Game.Scene.MainScene.UI
{
	public class FakeMainPanel : AUIPanel
	{
		private new MainSceneUIManager UIManager
		{
			get
			{
				return base.UIManager as MainSceneUIManager;
			}
		}

		public override bool OnBackAction()
		{
			if (AlertManager.Instance.isOpen)
			{
				UIManager.GetPopup<RatingPopup>().OnBackAction();
				return false;
			}
			return base.OnBackAction();
		}
	}
}
