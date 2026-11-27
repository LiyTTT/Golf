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

		[SerializeField]
		private Image m_portraitWorldPreview;

		[SerializeField]
		private Text m_portraitWorldName;

		private int m_selectedPlanet;

		private bool m_isChangingWorld;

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
			m_isChangingWorld = false;
			bool completed = ApplicationManager.datas.GetWorldCurrentGoal(worldId) >= ApplicationManager.config.game.characterUnlockDistance.Length;
			m_newPlanetLayout.SetActive(!completed);
			m_otherPlanetLayout.SetActive(completed);
			var destination = ApplicationManager.assets.planets[worldId];
			if (m_portraitWorldPreview != null)
			{
				m_portraitWorldPreview.sprite = destination.orbitButtonSprite != null ? destination.orbitButtonSprite : destination.shopPreview;
				m_portraitWorldName.text = LocalizationManager.GetTermTranslation(destination.name);
				base.onDecline -= RestoreWorldSelection;
				base.onDecline += RestoreWorldSelection;
			}
			else if (!completed)
			{
				m_newPlanetText.text = ScriptLocalization.want_to_go_tooltip + " " + LocalizationManager.GetTermTranslation(destination.name) + "?";
			}
			base.onConfirm -= LoadWorld;
			base.onConfirm += LoadWorld;
		}

		private void RestoreWorldSelection()
		{
			if (!m_isChangingWorld)
			{
				UIManager.GetPanel<ClubHousePanel>().OnWorldUpdate();
			}
		}

		private void LoadWorld()
		{
			if (m_isChangingWorld)
			{
				return;
			}
			m_isChangingWorld = true;
			UIManager.sceneManager.OnWorldChange(m_selectedPlanet);
			Close();
		}
	}
}
