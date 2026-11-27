using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MobileJoyPad
{
	[DisallowMultipleComponent]
	[RequireComponent(typeof(CanvasRenderer))]
	public class ShotArea : Graphic, IPointerDownHandler, IDragHandler, IPointerUpHandler, ICancelHandler, IEventSystemHandler
	{
		[Serializable]
		public class MoveEvent : UnityEvent<Vector2>
		{
		}

		public UnityEvent onPress = new UnityEvent();

		public UnityEvent onRelease = new UnityEvent();

		public MoveEvent onValueChange = new MoveEvent();

		public MoveEvent onValueChangeScreen = new MoveEvent();

		private int _touches;

		private int _activePointerId = -1;

		private Vector2 _startPos;

		private Vector2 _lastPos;

		private Vector2 _startPosScreen;

		private Vector2 _lastPosScreen;

		public Vector2 axis { get; private set; }

		public Vector2 axisScreen { get; private set; }

		public bool Moved
		{
			get
			{
				return axis != Vector2.zero;
			}
		}

		public Vector2 StartPos
		{
			get
			{
				return _startPos;
			}
		}

		public Vector2 LastPos
		{
			get
			{
				return _lastPos;
			}
		}

		public Vector2 StartPosScreen
		{
			get
			{
				return _startPosScreen;
			}
		}

		public Vector2 LastPosScreen
		{
			get
			{
				return _lastPosScreen;
			}
		}

		/// <summary>
		/// Reset touch state in case the host drops PointerUp after a swing.
		/// </summary>
		public void ResetTouchState(bool invokeRelease = false)
		{
			_touches = 0;
			_activePointerId = -1;
			axis = Vector2.zero;
			axisScreen = Vector2.zero;
			if (invokeRelease)
			{
				onRelease.Invoke();
			}
		}

		public void OnPointerDown(PointerEventData ped)
		{
			// Clear stale touches before a new press if PointerUp was missed or multitouch interfered.
			if (_touches > 0 || _activePointerId != -1)
			{
				ResetTouchState(false);
			}
			_touches = 1;
			_activePointerId = ped.pointerId;
			_startPos = ped.position;
			_startPosScreen = new Vector2(ped.position.x / (float)Screen.width, ped.position.y / (float)Screen.height);
			onPress.Invoke();
		}

		public void OnDrag(PointerEventData ped)
		{
			if (_activePointerId != -1 && ped.pointerId != _activePointerId)
			{
				return;
			}
			_lastPos = ped.position;
			_lastPosScreen = new Vector2(ped.position.x / (float)Screen.width, ped.position.y / (float)Screen.height);
			axis = _startPos - _lastPos;
			axisScreen = _startPosScreen - _lastPosScreen;
			onValueChange.Invoke(axis);
			onValueChangeScreen.Invoke(axisScreen);
		}

		public void OnPointerUp(PointerEventData ped)
		{
			if (_activePointerId != -1 && ped.pointerId != _activePointerId)
			{
				return;
			}
			if (_touches <= 0)
			{
				return;
			}
			_lastPos = ped.position;
			_lastPosScreen = new Vector2(ped.position.x / (float)Screen.width, ped.position.y / (float)Screen.height);
			ResetTouchState(true);
		}

		public void OnCancel(BaseEventData eventData)
		{
			ResetTouchState(false);
		}

		private void OnDisable()
		{
			ResetTouchState(false);
		}

		private void OnApplicationPause(bool pause)
		{
			if (!pause)
			{
				ResetTouchState(false);
			}
		}

		private void OnApplicationFocus(bool hasFocus)
		{
			if (!hasFocus)
			{
				ResetTouchState(false);
			}
		}
	}
}
