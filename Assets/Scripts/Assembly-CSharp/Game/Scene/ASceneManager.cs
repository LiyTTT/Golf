using System;
using System.Diagnostics;
using System.Threading;
using Game.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace Game.Scene
{
	[DisallowMultipleComponent]
	public abstract class ASceneManager : MonoBehaviour
	{
		public enum Scene
		{
			MainScene = 0,
			MainSceneOldUI = 1
		}

		[SerializeField]
		private AUIManager m_UIManager;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static UnityAction onSceneReady__BackingField;

		protected virtual AUIManager UI
		{
			get
			{
				return m_UIManager;
			}
		}

		public static event UnityAction onSceneReady
		{
			add
			{
				UnityAction unityAction = onSceneReady__BackingField;
				UnityAction unityAction2;
				do
				{
					unityAction2 = unityAction;
					unityAction = Interlocked.CompareExchange(ref onSceneReady__BackingField, (UnityAction)Delegate.Combine(unityAction2, value), unityAction);
				}
				while ((object)unityAction != unityAction2);
			}
			remove
			{
				UnityAction unityAction = onSceneReady__BackingField;
				UnityAction unityAction2;
				do
				{
					unityAction2 = unityAction;
					unityAction = Interlocked.CompareExchange(ref onSceneReady__BackingField, (UnityAction)Delegate.Remove(unityAction2, value), unityAction);
				}
				while ((object)unityAction != unityAction2);
			}
		}

		protected virtual void Awake()
		{
			if (!ApplicationManager.isInitialized)
			{
				if (gameObject.scene.name != "InitScene")
				{
					SceneManager.LoadScene("InitScene");
				}
				return;
			}
			ApplicationManager.SetCurrentSceneManager(this);
			if (m_UIManager != null)
			{
				m_UIManager.SetSceneManager(this);
			}
		}

		protected virtual void Start()
		{
		}

		protected void SetSceneReady()
		{
			onSceneReady__BackingField();
		}

		public virtual void OnQuit()
		{
		}
	}
}
