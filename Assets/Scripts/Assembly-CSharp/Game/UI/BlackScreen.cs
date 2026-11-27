using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
	public class BlackScreen : MonoBehaviour
	{
		private Image m_image;

		private Action onShowComplete;

		private static BlackScreen singleton { get; set; }

#if UNITY_WEBGL && WEB_TIKTOK
		internal static bool IsVisible => singleton != null && singleton.m_image != null &&
			singleton.m_image.gameObject.activeInHierarchy;
#endif

		private void Awake()
		{
			if (singleton != null)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
			else
			{
				singleton = this;
			}
		}

		private void Start()
		{
			m_image = GetComponentInChildren<Image>(true);
			m_image.color = new Color(0f, 0f, 0f, 0f);
			m_image.gameObject.SetActive(false);
		}

		public static void Show(float fadeTime)
		{
			singleton.m_image.gameObject.SetActive(true);
			singleton.m_image.DOFade(1f, fadeTime);
		}

		private void OnShowComplete()
		{
			if (onShowComplete != null)
			{
				onShowComplete();
			}
			singleton.onShowComplete = null;
		}

		public static void Hide(float fadeTime)
		{
			Tweener tweener = singleton.m_image.DOFade(0f, fadeTime);
			tweener.onComplete = (TweenCallback)Delegate.Combine(tweener.onComplete, new TweenCallback(singleton.OnHideComplete));
		}

		private void OnHideComplete()
		{
			m_image.gameObject.SetActive(false);
		}
	}
}
