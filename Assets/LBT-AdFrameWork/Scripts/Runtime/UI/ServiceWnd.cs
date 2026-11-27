using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LBT.AdFrame {
	public class ServiceWnd : MonoBehaviour {
		public Transform StartAllPanel;

		private string YSCompany = "厦门格拇科技有限公司";
		private bool usingTextArea = false;
		private string YSCompanyTextArea = "";
		[SerializeField] private Text ysText;
		[Header("隐私按钮")][SerializeField] private Button ysok;
		[SerializeField] private Button ysno;
		[SerializeField] private Button ysknow;

		[Header("横竖屏")]
		public Vector2 portraitSize = new Vector2(800, 600); // 竖屏尺寸
		public Vector2 landscapeSize = new Vector2(1000, 500); // 横屏尺寸
		[SerializeField] private RectTransform scollViewRect;
		private RectTransform panelRect;
		private CanvasScaler canvasScaler;

		private static ServiceWnd instance;
		public static ServiceWnd Instance {
			get {
				if (instance == null) {
					lock (instanceLock) {
						ServiceWnd[] singletons = (ServiceWnd[])FindObjectsOfType(typeof(ServiceWnd));
						if (singletons.Length > 0) {
							instance = singletons[0];
						}
						else {
							if (Resources.Load<ServiceWnd>("UI/Wnd/" + nameof(ServiceWnd)) != null) {
								instance = Instantiate(
									Resources.Load<ServiceWnd>("UI/Wnd/" + nameof(ServiceWnd)));
							}
							else {
								Debug.Log("UI/Wnd/" + nameof(ServiceWnd));
							}
						}
						DontDestroyOnLoad(instance.gameObject);
						return instance;
					}
				}
				return instance;
			}
		}

		private static readonly object instanceLock = new object();

		private void Awake() {
			if (AdMgr.GetStaticAdParam() != null) {
				YSCompany = AdMgr.GetStaticAdParam().YSCompany;
				usingTextArea = AdMgr.GetStaticAdParam().UsingTextArea;
				YSCompanyTextArea = AdMgr.GetStaticAdParam().YSCompanyTextArea;
			}

			panelRect = StartAllPanel.GetComponent<RectTransform>();
			canvasScaler = GetComponentInParent<CanvasScaler>();
			AdjustPanelSize();
		}

		private void AdjustPanelSize() {
			bool isPortrait = false;
			if (panelRect != null) {
				isPortrait = Screen.height > Screen.width;
				panelRect.sizeDelta = isPortrait ? portraitSize : landscapeSize;
			}
			if (canvasScaler != null) {
				if (isPortrait)
					canvasScaler.referenceResolution = new Vector2(720, 1280);
				else
					canvasScaler.referenceResolution = new Vector2(1280, 720);
			}
			if (scollViewRect != null) {
				scollViewRect.sizeDelta = isPortrait ? new Vector2(720, 700) : new Vector2(1280, 300);
			}
		}

		void Start() {
			if (StartAllPanel != null) {
				ysok.onClick.AddListener(() => {
					gameObject.SetActive(false);
					PlayerPrefs.SetInt("ServiceWnd", 2);
#if UNITY_WEBGL && WEB_HUAWEI
					return;
#endif
					SceneManager.LoadSceneAsync(1);
				});
				ysno.onClick.AddListener(() => {
#if UNITY_EDITOR
					UnityEditor.EditorApplication.isPlaying = false;
					return;
#endif
#if UNITY_WEBGL && WEB_HUAWEI
                    HWWASM.QG.ExitApplication(null);
#elif UNITY_WEBGL && (WEB_VIVO || WEB_OPPO)
                    QGMiniGame.QG.ExitApplication();
#elif UNITY_WEBGL && WEB_XIAOMI
					MiBridge.Instance.ExitApp(null);
#elif UNITY_WEBGL && WEB_BLIBLI
					WeChatWASM.WX.ExitMiniProgram(null);
#elif UNITY_WEBGL && (WEB_WEIXIN || WEB_KUAISHOU || WEB_TT)//没有退出游戏的WEBGL接口
#elif UNITY_WEBGL && !WEB_EDITOR
#endif
				});
				ysknow.onClick.AddListener(() => { gameObject.SetActive(false); });

				if (ysText != null) {
					string ysString = ysText.text;
					// if (usingTextArea) {
					// 	ysString = YSCompanyTextArea;
					// }
					// else {
					// 	ysString = ysString.Replace("COMPANY", YSCompany);

					// }
					ysText.text = ysString;
				}
			}
		}

		public void ShowPrivacy() {
			gameObject.SetActive(true);
			StartAllPanel.gameObject.SetActive(true);
			ysok.gameObject.SetActive(true);
			ysno.gameObject.SetActive(true);
			ysknow.gameObject.SetActive(false);
		}

		public void ShowPrivacyAgain() {
			gameObject.SetActive(true);
			StartAllPanel.gameObject.SetActive(true);
			ysok.gameObject.SetActive(false);
			ysno.gameObject.SetActive(false);
			ysknow.gameObject.SetActive(true);
		}
	}
}