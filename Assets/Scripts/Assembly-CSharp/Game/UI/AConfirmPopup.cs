using System;
using System.Diagnostics;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;

namespace Game.UI
{
	public abstract class AConfirmPopup : AClosablePopup
	{
		[SerializeField]
		private PushButton m_acceptButton;

		[SerializeField]
		private PushButton m_declineButton;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private UnityAction onConfirm__BackingField;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private UnityAction onDecline__BackingField;

		protected PushButton declineButton
		{
			get
			{
				return m_declineButton;
			}
		}

		protected PushButton confirmButton
		{
			get
			{
				return m_acceptButton;
			}
		}

		public event UnityAction onConfirm
		{
			add
			{
				UnityAction unityAction = onConfirm__BackingField;
				UnityAction unityAction2;
				do
				{
					unityAction2 = unityAction;
					unityAction = Interlocked.CompareExchange(ref onConfirm__BackingField, (UnityAction)Delegate.Combine(unityAction2, value), unityAction);
				}
				while ((object)unityAction != unityAction2);
			}
			remove
			{
				UnityAction unityAction = onConfirm__BackingField;
				UnityAction unityAction2;
				do
				{
					unityAction2 = unityAction;
					unityAction = Interlocked.CompareExchange(ref onConfirm__BackingField, (UnityAction)Delegate.Remove(unityAction2, value), unityAction);
				}
				while ((object)unityAction != unityAction2);
			}
		}

		public event UnityAction onDecline
		{
			add
			{
				UnityAction unityAction = onDecline__BackingField;
				UnityAction unityAction2;
				do
				{
					unityAction2 = unityAction;
					unityAction = Interlocked.CompareExchange(ref onDecline__BackingField, (UnityAction)Delegate.Combine(unityAction2, value), unityAction);
				}
				while ((object)unityAction != unityAction2);
			}
			remove
			{
				UnityAction unityAction = onDecline__BackingField;
				UnityAction unityAction2;
				do
				{
					unityAction2 = unityAction;
					unityAction = Interlocked.CompareExchange(ref onDecline__BackingField, (UnityAction)Delegate.Remove(unityAction2, value), unityAction);
				}
				while ((object)unityAction != unityAction2);
			}
		}

		protected override void Awake()
		{
			base.Awake();
			m_acceptButton.onClick += OnAcceptButtonPressed;
			m_declineButton.onClick += OnDeclineButtonPressed;
		}

		protected override void OnDestroy()
		{
			m_acceptButton.onClick -= OnAcceptButtonPressed;
			m_declineButton.onClick -= OnDeclineButtonPressed;
			base.OnDestroy();
		}

		protected override void OnDisable()
		{
			onConfirm__BackingField = null;
			onDecline__BackingField = null;
			base.OnDisable();
		}

		protected virtual void OnAcceptButtonPressed()
		{
			if (onConfirm__BackingField != null)
			{
				onConfirm__BackingField();
			}
		}

		protected virtual void OnDeclineButtonPressed()
		{
			if (onDecline__BackingField != null)
			{
				onDecline__BackingField();
			}
			onDecline__BackingField = null;
		}

		protected sealed override void OnClose()
		{
			OnDeclineButtonPressed();
			base.OnClose();
		}
	}
}
