using System;
using System.Diagnostics;
using System.Threading;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Game.UI
{
	[DisallowMultipleComponent]
	public class PushButton : Button
	{
		[SerializeField]
		private Image m_disableImage;

		[SerializeField]
		private Text m_text;

		[SerializeField]
		private Image m_icon;

		public bool m_isShining;

		[SerializeField]
		private Image m_shineImage;

		[SerializeField]
		private float m_shineStartDelay = 0.5f;

		[SerializeField]
		private float m_shinePauseDuration = 2f;

		public bool m_isBouncing;

		[Tooltip("Duration between each bounce")]
		[SerializeField]
		private float m_bounceStartDelay = 0.5f;

		[SerializeField]
		private float m_bouncePauseDuration = 2f;

		private CanvasGroup m_canvasGroup;

		private Sequence m_shineSequence;

		private Sequence m_bounceSequence;

		/// <summary>Show the disabled overlay on a tappable button, such as when coins are low.</summary>
		private bool m_disableOverlayForced;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private UnityAction onClick__BackingField;

		private Action<bool> onInteractableChange;

		public bool isInteractable
		{
			get
			{
				return base.interactable;
			}
			set
			{
				if (value != base.interactable)
				{
					base.interactable = value;
					if (onInteractableChange != null)
					{
						onInteractableChange(value);
					}
				}
			}
		}

		public string text
		{
			get
			{
				return m_text.text;
			}
			set
			{
				m_text.text = value;
			}
		}

		public Color textColor
		{
			get
			{
				return m_text.color;
			}
			set
			{
				m_text.color = value;
			}
		}

		public Sprite icon
		{
			get
			{
				return m_icon.sprite;
			}
			set
			{
				m_icon.sprite = value;
			}
		}

		public Color iconColor
		{
			get
			{
				return m_icon.color;
			}
			set
			{
				m_icon.color = value;
			}
		}

		public new event UnityAction onClick
		{
			add
			{
				UnityAction unityAction = onClick__BackingField;
				UnityAction unityAction2;
				do
				{
					unityAction2 = unityAction;
					unityAction = Interlocked.CompareExchange(ref onClick__BackingField, (UnityAction)Delegate.Combine(unityAction2, value), unityAction);
				}
				while ((object)unityAction != unityAction2);
			}
			remove
			{
				UnityAction unityAction = onClick__BackingField;
				UnityAction unityAction2;
				do
				{
					unityAction2 = unityAction;
					unityAction = Interlocked.CompareExchange(ref onClick__BackingField, (UnityAction)Delegate.Remove(unityAction2, value), unityAction);
				}
				while ((object)unityAction != unityAction2);
			}
		}

		protected override void Awake()
		{
			base.Awake();
			base.onClick.AddListener(OnClick);
			onInteractableChange = (Action<bool>)Delegate.Combine(onInteractableChange, new Action<bool>(OnInteractableChange));
			if (GetComponent<CanvasGroup>() != null)
			{
				m_canvasGroup = GetComponent<CanvasGroup>();
			}
		}

		protected override void OnEnable()
		{
			OnInteractableChange(base.interactable);
			// Restore the overlay when a caller has requested it after OnInteractableChange hides it.
			if (m_disableOverlayForced)
			{
				ApplyDisableOverlayVisible(true);
			}
			base.OnEnable();
		}

		protected override void OnDestroy()
		{
			base.onClick.RemoveListener(OnClick);
			onInteractableChange = (Action<bool>)Delegate.Remove(onInteractableChange, new Action<bool>(OnInteractableChange));
			base.OnDestroy();
		}

		protected override void OnDisable()
		{
			if (base.interactable)
			{
				if (m_isShining)
				{
					StopShining();
				}
				if (m_isBouncing)
				{
					StopBouncing();
				}
			}
			base.OnDisable();
		}

		protected virtual void OnClick()
		{
			UISounds.PlayClickSound();
			if (onClick__BackingField != null)
			{
				onClick__BackingField();
			}
		}

		public void ResetOnClick()
		{
			onClick__BackingField = null;
		}

		public void InvokeOnClick()
		{
			if (onClick__BackingField != null)
			{
				onClick__BackingField();
			}
		}

		private void OnInteractableChange(bool value)
		{
			if (value)
			{
				if (m_isShining)
				{
					StartShining();
				}
				if (m_isBouncing)
				{
					StartBouncing();
				}
				if (m_disableImage != null && !m_disableOverlayForced)
				{
					m_disableImage.gameObject.SetActive(false);
				}
			}
			else
			{
				if (m_isShining)
				{
					StopShining();
				}
				if (m_isBouncing)
				{
					StopBouncing();
				}
				if (m_disableImage != null)
				{
					m_disableImage.gameObject.SetActive(true);
				}
			}
		}

		/// <summary>
		/// Toggle the disabled overlay while preserving interaction.
		/// </summary>
		public void SetDisableOverlay(bool show)
		{
			m_disableOverlayForced = show;
			ApplyDisableOverlayVisible(show);
		}

		private void ApplyDisableOverlayVisible(bool show)
		{
			if (m_disableImage == null)
			{
				return;
			}
			if (show)
			{
				Color color = m_disableImage.color;
				color.a = 0.5f;
				m_disableImage.color = color;
				m_disableImage.raycastTarget = false;
			}
			m_disableImage.gameObject.SetActive(show);
		}

		protected override void DoStateTransition(SelectionState state, bool instant)
		{
			base.DoStateTransition(state, instant);
		}

		public void Hide(float fadeTime)
		{
			isInteractable = false;
			if (base.image != null)
			{
				base.image.DOComplete();
				base.image.DOKill();
				base.image.DOFade(0f, fadeTime).SetEase(Ease.InSine);
			}
			if (m_text != null)
			{
				m_text.DOComplete();
				m_text.DOKill();
				m_text.DOFade(0f, fadeTime).SetEase(Ease.InSine);
			}
			if (m_icon != null)
			{
				m_icon.DOComplete();
				m_icon.DOKill();
				m_icon.DOFade(0f, fadeTime).SetEase(Ease.InSine);
			}
			if (m_disableImage != null)
			{
				m_disableImage.DOComplete();
				m_disableImage.DOKill(true);
				m_disableImage.DOFade(0f, fadeTime).SetEase(Ease.InSine).OnComplete(() =>
				{
					SetDisableImageRaycast(false);
				});
			}
			base.targetGraphic.raycastTarget = false;
		}

		public void Show(float fadeTime)
		{
			isInteractable = true;
			if (base.image != null)
			{
				base.image.DOComplete();
				base.image.DOKill();
				base.image.DOFade(1f, fadeTime).SetEase(Ease.InSine);
			}
			if (m_text != null)
			{
				m_text.DOComplete();
				m_text.DOKill();
				m_text.DOFade(1f, fadeTime).SetEase(Ease.InSine);
			}
			if (m_icon != null)
			{
				m_icon.DOComplete();
				m_icon.DOKill();
				m_icon.DOFade(1f, fadeTime).SetEase(Ease.InSine);
			}
			if (m_disableImage != null)
			{
				m_disableImage.DOComplete();
				m_disableImage.DOKill(true);
				m_disableImage.DOFade(1f, fadeTime).SetEase(Ease.InSine).OnComplete(() =>
				{
					SetDisableImageRaycast(true);
				});
			}
			base.targetGraphic.raycastTarget = true;
		}

		private void SetDisableImageRaycast(bool value)
		{
			m_disableImage.raycastTarget = value;
		}

		private void StartShining()
		{
			if (m_shineImage != null)
			{
				StopShining();
				float x = m_shineImage.rectTransform.rect.size.x;
				float x2 = m_shineImage.rectTransform.localPosition.x;
				if (m_shineSequence == null)
				{
					m_shineSequence = DOTween.Sequence();
					m_shineSequence.Append(m_shineImage.rectTransform.DOLocalMoveX(x2 + x + GetComponent<RectTransform>().rect.size.x, 2f).SetEase(Ease.InOutQuad));
					m_shineSequence.AppendInterval(m_shinePauseDuration);
					m_shineSequence.SetLoops(-1);
				}
				else
				{
					m_shineSequence.Restart();
				}
			}
		}

		private void StopShining()
		{
			m_shineSequence.Pause();
		}

		private void StartBouncing()
		{
			StopBouncing();
			if (m_bounceSequence == null)
			{
				m_bounceSequence = DOTween.Sequence();
				m_bounceSequence.SetDelay(m_bounceStartDelay);
				m_bounceSequence.Append(base.transform.DOPunchScale(Vector3.one * 0.1f, 0.4f, 10, 0.6f)).AppendInterval(m_bouncePauseDuration).SetLoops(-1);
			}
			else
			{
				m_bounceSequence.Restart();
			}
		}

		private void StopBouncing()
		{
			m_bounceSequence.Pause();
			base.transform.localScale = Vector3.one;
		}

		public void Fade(float fadeValue, float time)
		{
			if (m_canvasGroup != null)
			{
				m_canvasGroup.DOKill();
				m_canvasGroup.DOFade(fadeValue, time);
			}
		}
	}
}
