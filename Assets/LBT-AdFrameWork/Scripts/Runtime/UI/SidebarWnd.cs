using System;
using System.Collections;
using System.Collections.Generic;
using LBT.AdFrame;
using UnityEngine;
using UnityEngine.UI;

#if UNITY_WEBGL && WEB_BLIBLI
using WeChatWASM;
#endif

#if UNITY_WEBGL && WEB_TT || WEB_TIKTOK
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
	private string entranceMissionRewardString = "entranceMissionReward";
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
# if UNITY_WEBGL && WEB_TT
		confirmBtnText.text = "进入侧边栏";
# elif UNITY_WEBGL && WEB_WEB_TIKTOK
		confirmBtnText.text = "Entrance Bar";
#endif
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
# if UNITY_WEBGL && WEB_TIKTOK
		TT.StartEntranceMission(new TTStartEntranceMissionParam
            {
                success = r => PlayerPrefs.SetInt(entranceMissionRewardString, 1),
                fail = err => Debug.Log($"  ← StartEntranceMission fail: {err?.ErrMsg}"),
                complete = r => Debug.Log("  ← StartEntranceMission complete"),
            });
			RequestPromotionActivity();
# endif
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
# if UNITY_WEBGL && WEB_TIKTOK
		if (PlayerPrefs.GetInt(entranceMissionRewardString) > 0)
        {
            confirmBtnText.text = "Claim";
			sideIn = true;
			TT.GetEntranceMissionReward(new TTGetEntranceMissionRewardParam
				{
					success = r => Debug.Log($"  ← GetEntranceMissionReward canReceiveReward={r?.canReceiveReward}"),
					fail = err => Debug.Log($"  ← GetEntranceMissionReward fail: {err?.ErrMsg}"),
					complete = r => Debug.Log("  ← GetEntranceMissionReward complete"),
				});
        }
		else
        {
            confirmBtnText.text = "Entrance Bar";
        }
		
# endif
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
