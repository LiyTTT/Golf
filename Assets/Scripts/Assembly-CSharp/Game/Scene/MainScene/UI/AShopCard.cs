using System;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scene.MainScene.UI
{
	public abstract class AShopCard : MonoBehaviour
	{
		public enum State
		{
			Locked = 0,
			Unlocked = 1,
			Selected = 2,
			LockedSelected = 3
		}

		[SerializeField]
		protected Button m_selectButton;

		[SerializeField]
		protected Image m_skinImage;

		[SerializeField]
		private GameObject m_selectTickMark;

		[SerializeField]
		private GameObject m_lock;

		[SerializeField]
		private Image m_selectOutline;

		[SerializeField]
		private Image m_background;

		[SerializeField]
		private Image m_stateBackground;

		[SerializeField]
		private Image m_premiumIcon;

		[SerializeField]
		protected Image m_goldImage;

		[SerializeField]
		private Color m_backgroundLockColor;

		[SerializeField]
		private Color m_backgroundUnlockColor;

		[SerializeField]
		private Color m_backgroundTickColor;

		[SerializeField]
		private Color m_backgroundBoldColor;

		[SerializeField]
		private Material m_lockedMaterial;

		protected bool m_isPremium;

		protected int m_id;

		public Action<int, bool> onSelect;

		private void Awake()
		{
			m_selectButton.onClick.AddListener(OnSelectButtonPressed);
		}

		private void OnDestroy()
		{
			m_selectButton.onClick.RemoveListener(OnSelectButtonPressed);
		}

		public abstract void Configure(int skinId, bool isPremium = false);

		internal void UseDefaultLockedMaterial()
		{
			m_lockedMaterial = null;
		}

		public void SetState(State state)
		{
			m_lock.SetActive(false);
			m_selectTickMark.SetActive(false);
			m_skinImage.material = null;
			switch (state)
			{
			case State.Locked:
				m_selectOutline.enabled = false;
				m_background.color = m_backgroundLockColor;
				if (m_lockedMaterial != null)
				{
					m_skinImage.material = m_lockedMaterial;
				}
				if (m_isPremium)
				{
					if (m_premiumIcon != null)
					{
						m_premiumIcon.gameObject.SetActive(true);
					}
					m_stateBackground.gameObject.SetActive(false);
				}
				else
				{
					m_lock.SetActive(true);
					m_stateBackground.color = m_backgroundBoldColor;
				}
				break;
			case State.Unlocked:
				m_selectOutline.enabled = false;
				m_background.color = m_backgroundUnlockColor;
				if (m_isPremium)
				{
					if (m_premiumIcon != null)
					{
						m_premiumIcon.gameObject.SetActive(false);
					}
					m_stateBackground.gameObject.SetActive(false);
				}
				else
				{
					m_stateBackground.color = m_backgroundTickColor;
				}
				break;
			case State.LockedSelected:
				m_selectOutline.enabled = true;
				m_lock.SetActive(true);
				m_background.color = m_backgroundLockColor;
				m_stateBackground.color = m_backgroundTickColor;
				if (m_lockedMaterial != null)
				{
					m_skinImage.material = m_lockedMaterial;
				}
				if (m_isPremium)
				{
					if (m_premiumIcon != null)
					{
						m_premiumIcon.gameObject.SetActive(true);
					}
					m_stateBackground.gameObject.SetActive(true);
				}
				break;
			case State.Selected:
				m_selectOutline.enabled = true;
				m_background.color = m_backgroundUnlockColor;
				if (m_isPremium)
				{
					if (m_premiumIcon != null)
					{
						m_premiumIcon.gameObject.SetActive(false);
					}
					m_stateBackground.gameObject.SetActive(false);
				}
				else
				{
					m_selectTickMark.SetActive(true);
					m_stateBackground.color = m_backgroundTickColor;
				}
				break;
			}
		}

		private void OnSelectButtonPressed()
		{
			if (onSelect != null)
			{
				onSelect(m_id, m_isPremium);
			}
		}
	}
}
