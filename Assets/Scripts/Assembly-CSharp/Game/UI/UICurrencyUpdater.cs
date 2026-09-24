using System;
using System.Collections;
using System.Diagnostics;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Game.UI
{
	[DisallowMultipleComponent]
	[RequireComponent(typeof(Text))]
	public class UICurrencyUpdater : MonoBehaviour
	{
		public static float animDuration = 1f;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static UnityAction onUpdateEvent__BackingField;

		[SerializeField]
		private bool m_animateOnEnable = true;

		private static int lastDisplayedValue { get; set; }

		private static int toDisplayValue { get; set; }

		private static int currentDisplayedValue { get; set; }

		private Text field { get; set; }

		private int currentDisplayed { get; set; }

		private YieldInstruction waitFrame { get; set; }

		private Coroutine currentCoroutine { get; set; }

		private static event UnityAction onUpdateEvent
		{
			add
			{
				UnityAction unityAction = onUpdateEvent__BackingField;
				UnityAction unityAction2;
				do
				{
					unityAction2 = unityAction;
					unityAction = Interlocked.CompareExchange(ref onUpdateEvent__BackingField, (UnityAction)Delegate.Combine(unityAction2, value), unityAction);
				}
				while ((object)unityAction != unityAction2);
			}
			remove
			{
				UnityAction unityAction = onUpdateEvent__BackingField;
				UnityAction unityAction2;
				do
				{
					unityAction2 = unityAction;
					unityAction = Interlocked.CompareExchange(ref onUpdateEvent__BackingField, (UnityAction)Delegate.Remove(unityAction2, value), unityAction);
				}
				while ((object)unityAction != unityAction2);
			}
		}

		public static void Update(int from, int to, bool animate = true)
		{
			lastDisplayedValue = from;
			toDisplayValue = to;
			if (!animate)
			{
				currentDisplayedValue = toDisplayValue;
			}
		}

		public static void TriggerUpdate(float duration)
		{
			animDuration = duration;
			if (onUpdateEvent__BackingField != null)
			{
				onUpdateEvent__BackingField();
			}
		}

		private void Awake()
		{
			field = GetComponent<Text>();
			onUpdateEvent += UpdateValue;
			waitFrame = new WaitForEndOfFrame();
		}

		private void OnDestroy()
		{
			onUpdateEvent -= UpdateValue;
		}

		private void OnEnable()
		{
			if (currentDisplayedValue != toDisplayValue && m_animateOnEnable)
			{
				UpdateValue();
			}
			else
			{
				SetAmount(toDisplayValue);
			}
		}

		private void SetAmount(int amount)
		{
			field.text = amount.ToString("n0", ApplicationManager.currentCulture.NumberFormat);
			currentDisplayed = amount;
			currentDisplayedValue = amount;
		}

		private void UpdateValue()
		{
			if (base.isActiveAndEnabled && currentDisplayedValue != toDisplayValue)
			{
				if (currentCoroutine == null)
				{
					currentDisplayed = lastDisplayedValue;
				}
				else
				{
					StopCoroutine(currentCoroutine);
				}
				int num = toDisplayValue - currentDisplayed;
				if (num != 0)
				{
					currentCoroutine = StartCoroutine(AnimateValue(num, animDuration));
				}
			}
		}

		private IEnumerator AnimateValue(int diffValue, float speed)
		{
			float currentFloatValue = currentDisplayed;
			if (base.isActiveAndEnabled)
			{
				if (diffValue < 0)
				{
					while (currentDisplayed > toDisplayValue)
					{
						yield return waitFrame;
						currentFloatValue += (float)diffValue / speed * Time.deltaTime;
						if (currentDisplayed != (int)currentFloatValue)
						{
							SetAmount((int)currentFloatValue);
						}
					}
				}
				else
				{
					while (currentDisplayed < toDisplayValue)
					{
						yield return waitFrame;
						currentFloatValue += (float)diffValue / speed * Time.deltaTime;
						if (currentDisplayed != (int)currentFloatValue)
						{
							SetAmount((int)currentFloatValue);
						}
					}
				}
				SetAmount(toDisplayValue);
			}
			currentCoroutine = null;
		}
	}
}
