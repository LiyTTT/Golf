using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
	public class LoadingScreen : MonoBehaviour
	{
		private static readonly string[] LoadingTextFrames = { "Loading.", "Loading..", "Loading..." };

		[SerializeField]
		private GameObject m_loader;

		[SerializeField]
		private Text m_loadingText;

		[SerializeField]
		private Sprite m_splashScreen;

		[SerializeField]
		private Image m_viewPortFront;

		[SerializeField]
		private Image m_viewPortBack;

		[SerializeField]
		private float m_swapDelay;

		[SerializeField]
		private float m_fadeSpeed;

		private float m_splashScreenApparitionTime;

		private bool m_splashScreenActivated;

		private bool m_loadingRequested;

		private Coroutine m_loadingTextAnimation;

		private static LoadingScreen singleton { get; set; }

#if UNITY_WEBGL && WEB_TIKTOK
		internal static bool IsVisible => singleton != null && singleton.gameObject.activeInHierarchy;
#endif

		private int screensCount { get; set; }

		private int currenFront { get; set; }

		private int currenBack { get; set; }

		private YieldInstruction waitEndFrame { get; set; }

		private YieldInstruction waitDelay { get; set; }

		private void Awake()
		{
			if (singleton != null)
			{
				Object.Destroy(base.gameObject);
				return;
			}
			singleton = this;
			waitEndFrame = new WaitForEndOfFrame();
			waitDelay = new WaitForSeconds(m_swapDelay);
			Object.DontDestroyOnLoad(base.gameObject);
			Hide();
		}

		public static void ShowSplashScreen()
		{
			singleton.m_viewPortFront.sprite = singleton.m_splashScreen;
			singleton.m_viewPortFront.color = Color.white;
			singleton.m_splashScreenApparitionTime = Time.time;
			singleton.m_viewPortBack.gameObject.SetActive(true);
			singleton.m_splashScreenActivated = true;
			singleton.gameObject.SetActive(true);
		}

		public static void HideSplashScreen()
		{
			singleton.StartCoroutine(singleton.WaitHideSplashScreen());
		}

		private IEnumerator WaitHideSplashScreen()
		{
			while (m_splashScreenApparitionTime + (float)ApplicationManager.config.application.splashScreenDuration > Time.time)
			{
				yield return null;
			}
			if (m_viewPortFront.gameObject.activeSelf)
			{
				m_viewPortFront.DOFade(0f, 0.2f).SetEase(Ease.OutQuad).OnComplete(OnFadeComplete);
			}
			else
			{
				OnFadeComplete();
			}
		}

		private void OnFadeComplete()
		{
			m_viewPortFront.gameObject.SetActive(false);
			m_loader.SetActive(true);
			m_splashScreenActivated = false;
			if (!m_loadingRequested)
			{
				gameObject.SetActive(false);
			}
		}

		public static void Show(string text = "")
		{
			singleton.m_loadingRequested = true;
			singleton.gameObject.SetActive(true);
			singleton.ShowLoadingText(text);
		}

		private void ShowLoadingText(string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				if (m_loadingTextAnimation == null)
				{
					m_loadingTextAnimation = StartCoroutine(AnimateLoadingText());
				}
				return;
			}

			if (m_loadingTextAnimation != null)
			{
				StopCoroutine(m_loadingTextAnimation);
				m_loadingTextAnimation = null;
			}
			m_loadingText.text = text;
		}

		private IEnumerator AnimateLoadingText()
		{
			var interval = new WaitForSecondsRealtime(0.35f);
			int frame = 0;
			while (true)
			{
				m_loadingText.text = LoadingTextFrames[frame];
				yield return interval;
				frame = (frame + 1) % LoadingTextFrames.Length;
			}
		}

		public static void Hide()
		{
			singleton.m_loadingRequested = false;
			if (!singleton.m_splashScreenActivated)
			{
				singleton.gameObject.SetActive(false);
			}
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
			StopAllCoroutines();
			m_loadingTextAnimation = null;
		}

		private void ShowNextScreen()
		{
		}

		private IEnumerator WaitForNextSwap()
		{
			yield return waitDelay;
			ShowNextScreen();
		}

		private IEnumerator Swap(Image A, Image B)
		{
			Color c = Color.white;
			while (base.isActiveAndEnabled && A.color.a > 0.01f)
			{
				c.a = Mathf.Lerp(A.color.a, 0f, Time.deltaTime * m_fadeSpeed);
				A.color = c;
				if (!base.isActiveAndEnabled)
				{
					break;
				}
				yield return waitEndFrame;
			}
			A.sprite = B.sprite;
			A.color = Color.white;
			currenFront = currenBack;
			StartCoroutine(WaitForNextSwap());
		}
	}
}
