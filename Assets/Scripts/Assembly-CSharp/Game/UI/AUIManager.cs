using System;
using System.Collections;
using System.Collections.Generic;
using Game.Scene;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.UI
{
	[DisallowMultipleComponent]
	[RequireComponent(typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster))]
	[RequireComponent(typeof(EventSystem), typeof(StandaloneInputModule))]
	public abstract class AUIManager : MonoBehaviour
	{
		private class Stack<T> : IEnumerable
		{
			private List<T> list { get; set; }

			public T this[int index]
			{
				get
				{
					return list[index];
				}
			}

			public int Count
			{
				get
				{
					return list.Count;
				}
			}

			public Stack()
			{
				list = new List<T>();
			}

			public Stack(Stack rhs)
			{
				foreach (T rh in rhs)
				{
					list.Add(rh);
				}
			}

			public IEnumerator GetEnumerator()
			{
				return list.GetEnumerator();
			}

			public void Push(T item)
			{
				list.Add(item);
			}

			public T Pop()
			{
				if (list.Count == 0)
				{
					return default(T);
				}
				int index = list.Count - 1;
				T result = list[index];
				list.RemoveAt(index);
				return result;
			}

			public T Peek()
			{
				if (list.Count == 0)
				{
					return default(T);
				}
				return list[list.Count - 1];
			}

			public void Remove(T item)
			{
				list.Remove(item);
			}

			public void Clear()
			{
				list.Clear();
			}
		}

		[SerializeField]
		private List<AUIPanel> m_panels;

		[SerializeField]
		private List<AUIPopup> m_popups;

		public ASceneManager sceneManager { get; private set; }

		private Dictionary<Type, AUIPanel> panels { get; set; }

		private Stack<Type> previousPanels { get; set; }

		public AUIPanel currentPanel { get; private set; }

		public AUIPanel rootPanel { get; private set; }

		private Dictionary<Type, AUIPopup> popups { get; set; }

		protected AUIPopup activePopup { get; private set; }

		public Canvas canvas { get; private set; }

		protected virtual void Awake()
		{
			SetupPanels();
			SetupPopups();
			canvas = GetComponent<Canvas>();
		}

		protected virtual void Start()
		{
		}

		protected virtual void Update()
		{
			if (Input.GetKeyDown(KeyCode.Escape))
			{
				Back();
			}
		}

		protected virtual void OnDestroy()
		{
			AUIPopup.onPopupOpened -= SetActivePopup;
		}

		private void SetupPanels()
		{
			panels = new Dictionary<Type, AUIPanel>();
			previousPanels = new Stack<Type>();
			foreach (AUIPanel panel in m_panels)
			{
				if (panel != null)
				{
					panels.Add(panel.GetType(), panel);
					panel.SetUIManager(this);
					panel.gameObject.SetActive(false);
				}
			}
		}

		private void SetupPopups()
		{
			popups = new Dictionary<Type, AUIPopup>();
			foreach (AUIPopup popup in m_popups)
			{
				if (popup != null)
				{
					popups.Add(popup.GetType(), popup);
					popup.SetUIManager(this);
					popup.gameObject.SetActive(false);
				}
			}
			AUIPopup.onPopupOpened += SetActivePopup;
		}

		public void SetSceneManager(ASceneManager sceneManager)
		{
			this.sceneManager = sceneManager;
		}

		public virtual void Back()
		{
			if (activePopup != null)
			{
				CloseActivePopup();
			}
			else if (currentPanel.OnBackAction())
			{
				if (previousPanels.Count == 0)
				{
					OnLeaveRootPanel();
				}
				else
				{
					OnBackPreviousPanel();
				}
			}
		}

		protected virtual void OnLeaveRootPanel()
		{
			sceneManager.OnQuit();
		}

		protected virtual void OnBackPreviousPanel()
		{
			if (currentPanel.OnBackAction())
			{
				ReOpenPreviousPanel();
			}
		}

		public void SetCurrentPanelAsRoot()
		{
			previousPanels.Clear();
			rootPanel = currentPanel;
		}

		public T OpenPanel<T>(bool pushHistory = true, bool additive = false) where T : AUIPanel
		{
			Type typeFromHandle = typeof(T);
			return OpenPanel(typeFromHandle, pushHistory, additive) as T;
		}

		public AUIPanel OpenPanel(AUIPanel panel, bool pushHistory = true, bool additive = false)
		{
			Type type = panel.GetType();
			return OpenPanel(type, pushHistory, additive);
		}

		public T OpenPanelAllTime<T>() where T : AUIPanel
		{
			Type typeFromHandle = typeof(T);
			return OpenPanelAllTime(typeFromHandle) as T;
		}

		private AUIPanel OpenPanel(Type type, bool pushHistory, bool additive)
		{
			if (!panels.ContainsKey(type))
			{
				throw new Exception(GetType().Name + " - Do not have panel [" + type.Name + "].");
			}
			if (currentPanel != null)
			{
				if (!additive && pushHistory)
				{
					currentPanel.gameObject.SetActive(false);
				}
				if (pushHistory)
				{
					previousPanels.Push(currentPanel.GetType());
				}
			}
			else
			{
				rootPanel = panels[type];
			}
			panels[type].gameObject.SetActive(true);
			currentPanel = panels[type];
			return panels[type];
		}

		private AUIPanel OpenPanelAllTime(Type type)
		{
			if (!panels.ContainsKey(type))
			{
				throw new Exception(GetType().Name + " - Do not have panel [" + type.Name + "].");
			}
			panels[type].gameObject.SetActive(true);
			return panels[type];
		}

		public void ClosePanel<T>()
		{
			Type typeFromHandle = typeof(T);
			ClosePanel(typeFromHandle);
		}

		private void ClosePanel(Type type)
		{
			if (!panels.ContainsKey(type))
			{
				throw new Exception(GetType().Name + " - Do not have panel [" + type.Name + "].");
			}
			AUIPanel aUIPanel = panels[type];
			if (previousPanels.Count == 0 && currentPanel != null && aUIPanel == currentPanel)
			{
				Debug.LogWarning(GetType().Name + " - You attempting to close manually the root panel");
				return;
			}
			if (aUIPanel.gameObject.activeSelf)
			{
				aUIPanel.gameObject.SetActive(false);
			}
			previousPanels.Remove(type);
		}

		private void ReOpenPreviousPanel()
		{
			ClosePanel(currentPanel.GetType());
			AUIPanel aUIPanel = panels[previousPanels.Pop()];
			if (!aUIPanel.gameObject.activeSelf)
			{
				aUIPanel.gameObject.SetActive(true);
			}
			currentPanel = aUIPanel;
		}

		public T GetPanel<T>() where T : AUIPanel
		{
			Type typeFromHandle = typeof(T);
			if (!panels.ContainsKey(typeFromHandle))
			{
				throw new Exception(GetType().Name + " - Do not have panel [" + typeFromHandle.Name + "].");
			}
			return panels[typeFromHandle] as T;
		}

		public T OpenPopup<T>() where T : AUIPopup
		{
			Type typeFromHandle = typeof(T);
			return OpenPopup(typeFromHandle) as T;
		}

		public AUIPopup OpenPopup(AUIPopup popup)
		{
			Type type = popup.GetType();
			return OpenPopup(type);
		}

		private AUIPopup OpenPopup(Type type)
		{
			if (!popups.ContainsKey(type))
			{
				throw new Exception(GetType().Name + " - Do not have popup [" + type.Name + "].");
			}
			AUIPopup aUIPopup = popups[type];
			if (!aUIPopup.gameObject.activeSelf)
			{
				aUIPopup.gameObject.SetActive(true);
			}
			return aUIPopup;
		}

		public void ClosePopup<T>() where T : AUIPopup
		{
			Type typeFromHandle = typeof(T);
			ClosePopup(typeFromHandle);
		}

		private void ClosePopup(Type type)
		{
			if (!popups.ContainsKey(type))
			{
				throw new Exception(GetType().Name + " - Do not have popup [" + type.Name + "].");
			}
			AUIPopup aUIPopup = popups[type];
			if (aUIPopup.gameObject.activeSelf)
			{
				aUIPopup.Close();
			}
			if (activePopup != null && aUIPopup == activePopup)
			{
				activePopup = null;
			}
		}

		public T GetPopup<T>() where T : AUIPopup
		{
			Type typeFromHandle = typeof(T);
			if (!popups.ContainsKey(typeFromHandle))
			{
				throw new Exception(GetType().Name + " - Do not have popup [" + typeFromHandle.Name + "].");
			}
			return popups[typeFromHandle] as T;
		}

		public void CloseActivePopup(bool forceClose = false)
		{
			if (!(activePopup == null) && (forceClose || activePopup.IsClosable()))
			{
				activePopup.Close();
				activePopup = null;
			}
		}

		private void SetActivePopup(AUIPopup popup)
		{
			if (!(activePopup == popup))
			{
				if (activePopup != null)
				{
					activePopup.Close();
				}
				activePopup = popup;
				activePopup.onPopupClosed += OnPopupClosed;
			}
		}

		private void OnPopupClosed(AUIPopup popup)
		{
			if (activePopup != null && activePopup == popup)
			{
				activePopup = null;
			}
			popup.gameObject.SetActive(false);
			if (!currentPanel.gameObject.activeSelf)
			{
				currentPanel.gameObject.SetActive(true);
			}
			popup.onPopupClosed -= OnPopupClosed;
		}
	}
}
