using System;
using System.Diagnostics;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;

namespace Game.UI
{
	[DisallowMultipleComponent]
	public abstract class AUIPopup : MonoBehaviour
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static UnityAction<AUIPopup> onPopupOpened__BackingField;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private UnityAction<AUIPopup> onPopupClosed__BackingField;

		protected AUIManager UIManager { get; private set; }

		public static event UnityAction<AUIPopup> onPopupOpened
		{
			add
			{
				UnityAction<AUIPopup> unityAction = onPopupOpened__BackingField;
				UnityAction<AUIPopup> unityAction2;
				do
				{
					unityAction2 = unityAction;
					unityAction = Interlocked.CompareExchange(ref onPopupOpened__BackingField, (UnityAction<AUIPopup>)Delegate.Combine(unityAction2, value), unityAction);
				}
				while ((object)unityAction != unityAction2);
			}
			remove
			{
				UnityAction<AUIPopup> unityAction = onPopupOpened__BackingField;
				UnityAction<AUIPopup> unityAction2;
				do
				{
					unityAction2 = unityAction;
					unityAction = Interlocked.CompareExchange(ref onPopupOpened__BackingField, (UnityAction<AUIPopup>)Delegate.Remove(unityAction2, value), unityAction);
				}
				while ((object)unityAction != unityAction2);
			}
		}

		public event UnityAction<AUIPopup> onPopupClosed
		{
			add
			{
				UnityAction<AUIPopup> unityAction = onPopupClosed__BackingField;
				UnityAction<AUIPopup> unityAction2;
				do
				{
					unityAction2 = unityAction;
					unityAction = Interlocked.CompareExchange(ref onPopupClosed__BackingField, (UnityAction<AUIPopup>)Delegate.Combine(unityAction2, value), unityAction);
				}
				while ((object)unityAction != unityAction2);
			}
			remove
			{
				UnityAction<AUIPopup> unityAction = onPopupClosed__BackingField;
				UnityAction<AUIPopup> unityAction2;
				do
				{
					unityAction2 = unityAction;
					unityAction = Interlocked.CompareExchange(ref onPopupClosed__BackingField, (UnityAction<AUIPopup>)Delegate.Remove(unityAction2, value), unityAction);
				}
				while ((object)unityAction != unityAction2);
			}
		}

		protected virtual void OnEnable()
		{
			if (onPopupOpened__BackingField != null)
			{
				onPopupOpened__BackingField(this);
			}
		}

		protected virtual void OnDisable()
		{
			if (onPopupClosed__BackingField != null)
			{
				onPopupClosed__BackingField(this);
			}
		}

		public void SetUIManager(AUIManager manager)
		{
			UIManager = manager;
		}

		public virtual bool IsClosable()
		{
			return false;
		}

		public virtual void Close()
		{
			OnClose();
			base.gameObject.SetActive(false);
		}

		protected virtual void OnClose()
		{
		}
	}
}
