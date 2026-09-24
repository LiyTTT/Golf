using Game.UI;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scene.MainScene.UI
{
	public class PlanetQuitPopup : AConfirmPopup
	{
		[SerializeField]
		private GameObject m_newPlanetLayout;

		[SerializeField]
		private GameObject m_otherPlanetLayout;

		[SerializeField]
		private PushButton m_acceptButton2;

		[SerializeField]
		private PushButton m_declineButton2;

		[SerializeField]
		private Text m_newPlanetText;

		private int m_selectedPlanet;

		private new MainSceneUIManager UIManager
		{
			get
			{
				return base.UIManager as MainSceneUIManager;
			}
		}

		protected override void Awake()
		{
			base.Awake();
			m_acceptButton2.onClick += OnAcceptButtonPressed;
			m_declineButton2.onClick += OnCloseButtonPressed;
			m_newPlanetLayout.SetActive(false);
			m_otherPlanetLayout.SetActive(false);
		}

		protected override void OnDisable()
		{
			m_newPlanetLayout.SetActive(false);
			m_otherPlanetLayout.SetActive(false);
			base.onConfirm -= LoadWorld;
			base.OnDisable();
		}

		protected override void OnDestroy()
		{
			m_acceptButton2.onClick -= OnAcceptButtonPressed;
			m_declineButton2.onClick -= OnCloseButtonPressed;
			base.OnDestroy();
		}

		public void Initialize(int worldId)
		{
			m_selectedPlanet = worldId;
			if (ApplicationManager.datas.GetWorldCurrentGoal(m_selectedPlanet) >= ApplicationManager.config.game.characterUnlockDistance.Length)
			{
				m_otherPlanetLayout.SetActive(true);
			}
			else
			{
				m_newPlanetLayout.SetActive(true);
				m_newPlanetText.text = ScriptLocalization.want_to_go_tooltip + LocalizationManager.GetTermTranslation(ApplicationManager.assets.planets[m_selectedPlanet].name) + " ?";
			}
			base.onConfirm += LoadWorld;
		}

		private void LoadWorld()
		{
			UIManager.sceneManager.OnWorldChange(m_selectedPlanet);
			Close();
		}
	}
}
