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
using TTSDK;
using TTSDK.UNBridgeLib.LitJson;
#endif
public class SideBarBtn : MonoBehaviour {
	private string siderBarString = "siderBarString";
	private string entranceMissionString = "entranceMission";

	private void Start() {
# if UNITY_WEBGL && WEB_TT
		if (!PlayerPrefs.HasKey(siderBarString)) {
			PlayerPrefs.SetInt(siderBarString, 0);
		}
		int flag = PlayerPrefs.GetInt(siderBarString);
		if (flag > 0) {
			gameObject.SetActive(false);
			return;
		}
# endif
# if UNITY_WEBGL && WEB_TIKTOK
		if (!PlayerPrefs.HasKey(entranceMissionString)) {
			PlayerPrefs.SetInt(entranceMissionString, 0);
		}
		int flag = PlayerPrefs.GetInt(entranceMissionString);
		if (flag > 0) {
			gameObject.SetActive(false);
			return;
		}
# endif
		if (AdMgr.Instance.Platform != Platform.TT && AdMgr.Instance.Platform != Platform.Blibli
		&& AdMgr.Instance.Platform != Platform.TikTok) {
			gameObject.SetActive(false);
			return;
		}

		if (gameObject.TryGetComponent(out Button btn)) {
			btn.onClick.AddListener(ShowSiderBar);
		}

		SidebarWnd.OnSidebarReward += this.CheckScene;

		this.CheckScene();
	}
	private void OnDestroy() {
		SidebarWnd.OnSidebarReward -= this.CheckScene;
	}

	public void CheckScene() {

#if UNITY_WEBGL && WEB_TT
		TT.CheckScene(TTSideBar.SceneEnum.SideBar, b => {
			Debug.Log("check scene success，" + b);
		}, () => { Debug.Log("check scene complete"); }, (errCode, errMsg) => {
			Debug.Log($"check scene error, errCode:{errCode}, errMsg:{errMsg}");
			gameObject.SetActive(false);
		});
#endif
#if UNITY_WEBGL && WEB_BLIBLI
        var option = new CheckSceneOption()
        {
            scene = "sidebar",
            success = (res) =>
            {
                Debug.Log($"check scene success, res:{res}");
            },

            fail = (err) =>
            {
                gameObject.SetActive(false);
                Debug.Log($"check scene fail, res:{err}");
            },

            complete = (res) =>
            {
                Debug.Log("check scene complete");
                Debug.Log($"check scene complete, res:{res}");
            }
        };
        WX.CheckScene(option);
#endif

	}

	void ShowSiderBar() {
		SidebarWnd.Instance.Show();
	}
}