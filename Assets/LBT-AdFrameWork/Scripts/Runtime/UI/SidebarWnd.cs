using System;
using System.Collections;
using System.Collections.Generic;
using LBT.AdFrame;
using UnityEngine;
using UnityEngine.UI;

#if UNITY_WEBGL && WEB_BLIBLI
using WeChatWASM;
#endif

#if UNITY_WEBGL && WEB_TT
using TTSDK.UNBridgeLib.LitJson;
using TTSDK;
#endif
public class SidebarWnd : MonoBehaviour {
	public Transform guiderPanel;
	public Button confirmBtn;
	[SerializeField] private Button closeBtn;
	public Text confirmBtnText;

	public Text appName;
	public Image appIcon;

	public Text appName1;
	public static event Action OnSidebarReward;

	private bool sideIn = false;
	private static SidebarWnd instance;
	public static SidebarWnd Instance {
		get {
			if (instance == null) {
				lock (instanceLock) {
					SidebarWnd[] singletons = (SidebarWnd[])FindObjectsOfType(typeof(SidebarWnd));
					if (singletons.Length > 0) {
						instance = singletons[0];
					}
					else {
						if (Resources.Load<SidebarWnd>("UI/Wnd/" + nameof(SidebarWnd)) != null) {
							instance = Instantiate(
								Resources.Load<SidebarWnd>("UI/Wnd/" + nameof(SidebarWnd)));
						}
						else {
							Debug.Log("UI/Wnd/" + nameof(SidebarWnd));
						}
					}
					DontDestroyOnLoad(instance.gameObject);
					return instance;
				}
			}
			return instance;
		}
	}


	void Start() {
		confirmBtnText.text = "进入侧边栏";
		confirmBtn.onClick.AddListener(ComfireBtn);
		closeBtn.onClick.AddListener(() => {
			gameObject.SetActive(false);
		});
	}
	private static readonly object instanceLock = new object();

	public void Show() {
		appName.text = AdMgr.Instance.GetAppName();
		appName1.text = AdMgr.Instance.GetAppName();
		gameObject.SetActive(true);
	}

	void ComfireBtn() {
		if (sideIn) {
			OnSidebarReward?.Invoke();
			gameObject.SetActive(false);
			guiderPanel.gameObject.SetActive(false);
		}
		else {
			NavigateToScene();
		}
	}

	public void NavigateToScene() {
#if UNITY_WEBGL && WEB_TT
		JsonData data = new JsonData();
		data["scene"] = "sidebar";
		TT.NavigateToScene(data, () => {
			Debug.Log("navigate to scene success");
			RequestPromotionActivity();
		},
			() => { Debug.Log("navigate to scene complete"); },
			(errCode, errMsg) => { Debug.Log($"navigate to scene error, errCode:{errCode}, errMsg:{errMsg}"); });
#endif
#if UNITY_WEBGL && WEB_BLIBLI
        var option = new NavigeateToSceneOption()
        {
            scene = "sidebar",
            success = (res) =>
            {
                sideIn = true;
                confirmBtnText.text = "领取奖励";
                Debug.Log("Bl_NavigateToScene success");
                Debug.Log(res.errMsg);
            },

            fail = (res) =>
            {
                Debug.Log("Bl_NavigateToScene fail");
                Debug.Log(res.errMsg);
            },

            complete = (res) =>
            {
                Debug.Log("Bl_NavigateToScene complete");
                Debug.Log(res.errMsg);
            }
        };

        WX.NavigateToScene(option);
#endif
	}


	public void RequestPromotionActivity() {
#if UNITY_WEBGL && WEB_TT
		JsonData data = new JsonData();
		data["scene"] = "sidebar";
		Debug.Log($"Test Case RequestPromotionActivity -->{data}");

		TT.RequestPromotionActivity(data, (jsonData) => {
			Debug.Log($"Test Case RequestPromotionActivity success callback -->{jsonData}");
			// var activityId = jsonData.OptGetString("activityId");
			// Debug.Log($"RequestPromotionActivity success, activityId-->{activityId}");
			// showReward();
			sideIn = true;
			confirmBtnText.text = "领取奖励";
		}, () => { Debug.Log($"Test Case RequestPromotionActivity complete"); },
			(errCode, errMsg) => {
				Debug.Log($"Test Case RequestPromotionActivity failed, errCode-->{errCode}, errMsg-->{errMsg}");
			});
#endif
	}
}
