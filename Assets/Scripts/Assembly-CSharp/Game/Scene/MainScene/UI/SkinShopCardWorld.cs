using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.Scene.MainScene.UI
{
	public class SkinShopCardWorld : AShopCard
	{
		public override void Configure(int skinId, bool isPremium = false)
		{
			m_id = skinId;
			var planets = ApplicationManager.assets != null ? ApplicationManager.assets.planets : null;
			Sprite icon = null;
			if (planets != null && m_id >= 0 && m_id < planets.Length)
			{
				icon = planets[m_id].shopButtonPreview != null
					? planets[m_id].shopButtonPreview
					: planets[m_id].shopPreview;
			}
			if (m_skinImage != null)
			{
				m_skinImage.sprite = icon;
				m_skinImage.preserveAspect = true;
				m_skinImage.enabled = icon != null;
			}
			State state = State.Locked;
			if (m_goldImage != null)
			{
				m_goldImage.gameObject.SetActive(false);
			}
			if (ApplicationManager.datas.selectedWorldId == m_id)
			{
				m_selectButton.Select();
				m_selectButton.OnSelect(new BaseEventData(ApplicationManager.currentSceneManager.GetComponent<EventSystem>()));
				if (m_goldImage != null)
				{
					m_goldImage.gameObject.SetActive(true);
				}
				state = State.Selected;
			}
			else if (ApplicationManager.datas.IsWorldUnlocked(m_id))
			{
				if (m_goldImage != null && ApplicationManager.config != null && ApplicationManager.config.game != null && !ApplicationManager.config.game.testOldUI)
				{
					m_goldImage.gameObject.SetActive(true);
				}
				state = State.Unlocked;
			}
			SetState(state);
		}
	}
}
