using System;
using UnityEngine;

namespace Game.UI
{
	[DisallowMultipleComponent]
	[DefaultExecutionOrder(-45)]
	public abstract class AUIPanel : MonoBehaviour
	{
		[SerializeField]
		private PushButton m_backButton;

		protected AUIManager UIManager { get; private set; }

		protected virtual void Awake()
		{
			if (m_backButton != null)
			{
				m_backButton.onClick += OnBackButtonPressed;
			}
		}

		protected virtual void OnDestroy()
		{
			if (m_backButton != null)
			{
				m_backButton.onClick -= OnBackButtonPressed;
			}
		}

		protected virtual void OnDisable()
		{
		}

		public void SetUIManager(AUIManager manager)
		{
			UIManager = manager;
		}

		protected virtual void OnBackButtonPressed()
		{
			UIManager.Back();
		}

		public new virtual Type GetType()
		{
			return base.GetType();
		}

		public virtual bool OnBackAction()
		{
			return true;
		}
	}
}
