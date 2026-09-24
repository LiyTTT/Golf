using Game.UI;
using UnityEngine;

namespace Game.Scene.MainScene.UI
{
	public class DebugPanel : AUIPanel
	{
		[SerializeField]
		private PushButton m_buttonPrefab;

		[SerializeField]
		private GameObject m_panelsParent;

		[SerializeField]
		private GameObject m_popupsParent;

		[SerializeField]
		private RectTransform m_panelList;

		[SerializeField]
		private RectTransform m_popupList;

		private new MainSceneUIManager UIManager
		{
			get
			{
				return base.UIManager as MainSceneUIManager;
			}
		}

		private void Start()
		{
			AUIPanel[] componentsInChildren = m_panelsParent.GetComponentsInChildren<AUIPanel>(true);
			foreach (AUIPanel panel in componentsInChildren)
			{
				if (panel != this)
				{
					PushButton pushButton = Object.Instantiate(m_buttonPrefab, m_panelList.transform);
					pushButton.text = panel.gameObject.name;
					pushButton.onClick += () =>
					{
						UIManager.OpenPanel(panel);
					};
				}
			}
			AUIPopup[] componentsInChildren2 = m_popupsParent.GetComponentsInChildren<AUIPopup>(true);
			foreach (AUIPopup popup in componentsInChildren2)
			{
				if (popup != this)
				{
					PushButton pushButton2 = Object.Instantiate(m_buttonPrefab, m_popupList.transform);
					pushButton2.text = popup.gameObject.name;
					pushButton2.onClick += () =>
					{
						UIManager.OpenPopup(popup);
					};
				}
			}
		}

		private void Update()
		{
		}
	}
}
