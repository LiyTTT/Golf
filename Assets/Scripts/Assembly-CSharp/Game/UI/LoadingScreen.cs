using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
	public class LoadingScreen : MonoBehaviour
	{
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

		private static LoadingScreen singleton { get; set; }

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
			singleton.m_viewPortFront.gameObject.SetActive(true);
			singleton.m_viewPortBack.gameObject.SetActive(true);
			singleton.gameObject.SetActive(true);
			singleton.m_splashScreenActivated = true;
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
			singleton.m_viewPortFront.DOFade(0f, 0.2f).SetEase(Ease.OutQuad);
			singleton.m_viewPortBack.DOFade(0f, 0.2f).SetEase(Ease.OutQuad).OnComplete(OnFadeComplete);
			yield return false;
		}

		private void OnFadeComplete()
		{
			singleton.m_viewPortFront.gameObject.SetActive(false);
			singleton.m_viewPortBack.gameObject.SetActive(false);
			m_loader.SetActive(true);
			singleton.gameObject.SetActive(false);
			singleton.m_splashScreenActivated = false;
		}

		public static void Show(string text = "")
		{
			singleton.gameObject.SetActive(true);
			singleton.m_loadingText.text = text;
		}

		public static void Hide()
		{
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
