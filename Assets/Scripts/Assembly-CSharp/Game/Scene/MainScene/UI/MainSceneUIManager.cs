using Game.UI;

namespace Game.Scene.MainScene.UI
{
	public sealed class MainSceneUIManager : AUIManager
	{
#if UNITY_WEBGL && WEB_TIKTOK
		internal bool IsLobbyVisible => currentPanel is FakeMainPanel &&
			currentPanel.isActiveAndEnabled && activePopup == null;

		public override void Back()
		{
			if (!sceneManager.IsTikTokInterstitialBlockingInput)
			{
				base.Back();
			}
		}

		protected override void OnBackPreviousPanel()
		{
			bool returningFromClub = currentPanel is ClubHousePanel;
			base.OnBackPreviousPanel();
			if (returningFromClub && IsLobbyVisible)
			{
				sceneManager.OnTikTokClubReturn();
			}
		}
#endif

		public new MainSceneManager sceneManager
		{
			get
			{
				return base.sceneManager as MainSceneManager;
			}
		}

		protected override void Awake()
		{
			base.Awake();
		}

		protected override void Start()
		{
			base.Start();
		}

		protected override void OnLeaveRootPanel()
		{
			OpenPopup<LeaveGamePopup>();
		}
	}
}
