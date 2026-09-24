using System;
using System.Diagnostics;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;

namespace Game.UI
{
	public abstract class AClosablePopup : AUIPopup
	{
		[SerializeField]
		protected PushButton m_closeButton;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private UnityAction onClosed__BackingField;

		protected PushButton closeButton
		{
			get
			{
				return m_closeButton;
			}
		}

		public event UnityAction onClosed
		{
			add
			{
				UnityAction unityAction = onClosed__BackingField;
				UnityAction unityAction2;
				do
				{
					unityAction2 = unityAction;
					unityAction = Interlocked.CompareExchange(ref onClosed__BackingField, (UnityAction)Delegate.Combine(unityAction2, value), unityAction);
				}
				while ((object)unityAction != unityAction2);
			}
			remove
			{
				UnityAction unityAction = onClosed__BackingField;
				UnityAction unityAction2;
				do
				{
					unityAction2 = unityAction;
					unityAction = Interlocked.CompareExchange(ref onClosed__BackingField, (UnityAction)Delegate.Remove(unityAction2, value), unityAction);
				}
				while ((object)unityAction != unityAction2);
			}
		}

		protected virtual void Awake()
		{
			if (m_closeButton != null)
			{
				m_closeButton.onClick += OnCloseButtonPressed;
			}
		}

		protected virtual void OnDestroy()
		{
			if (m_closeButton != null)
			{
				m_closeButton.onClick -= OnCloseButtonPressed;
			}
		}

		public override bool IsClosable()
		{
			return true;
		}

		protected virtual void OnCloseButtonPressed()
		{
			Close();
		}

		protected override void OnClose()
		{
			if (onClosed__BackingField != null)
			{
				onClosed__BackingField();
			}
			onClosed__BackingField = null;
		}
	}
}
