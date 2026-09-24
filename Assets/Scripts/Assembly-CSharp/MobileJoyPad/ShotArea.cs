using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MobileJoyPad
{
	[DisallowMultipleComponent]
	[RequireComponent(typeof(CanvasRenderer))]
	public class ShotArea : Graphic, IPointerDownHandler, IDragHandler, IPointerUpHandler, IEventSystemHandler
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

		public void OnPointerDown(PointerEventData ped)
		{
			_touches++;
			if (_touches <= 1)
			{
				_startPos = ped.position;
				_startPosScreen = new Vector2(ped.position.x / (float)Screen.width, ped.position.y / (float)Screen.height);
				onPress.Invoke();
			}
		}

		public void OnDrag(PointerEventData ped)
		{
			_lastPos = ped.position;
			_lastPosScreen = new Vector2(ped.position.x / (float)Screen.width, ped.position.y / (float)Screen.height);
			axis = _startPos - _lastPos;
			axisScreen = _startPosScreen - _lastPosScreen;
			onValueChange.Invoke(axis);
			onValueChangeScreen.Invoke(axisScreen);
		}

		public void OnPointerUp(PointerEventData ped)
		{
			_touches--;
			if (_touches < 0)
			{
				_touches = 0;
			}
			if (_touches <= 0)
			{
				_lastPos = ped.position;
				_lastPosScreen = new Vector2(ped.position.x / (float)Screen.width, ped.position.y / (float)Screen.height);
				axis = Vector2.zero;
				axisScreen = Vector2.zero;
				onRelease.Invoke();
			}
		}

		private void OnApplicationPause(bool pause)
		{
			if (!pause)
			{
				_touches = 0;
			}
		}
	}
}
