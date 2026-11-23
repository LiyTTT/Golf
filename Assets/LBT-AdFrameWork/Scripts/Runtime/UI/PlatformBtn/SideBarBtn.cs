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
using TTSDK;
#endif
public class SideBarBtn : MonoBehaviour {
	private string siderBarString = "siderBarString";

	private void Start() {
		if (!PlayerPrefs.HasKey(siderBarString)) {
			PlayerPrefs.SetInt(siderBarString, 0);
		}
		int flag = PlayerPrefs.GetInt(siderBarString);
		if (flag > 0) {
			gameObject.SetActive(false);
			return;
		}

		if (AdMgr.Instance.Platform != Platform.TT && AdMgr.Instance.Platform != Platform.Blibli) {
			gameObject.SetActive(false);
			return;
		}

		if (gameObject.TryGetComponent(out Button btn)) {
			btn.onClick.AddListener(ShowSiderBar);
		}

		SidebarWnd.OnSidebarReward += OnSidebarRewardClaimed;

		this.CheckScene();
	}
	private void OnDestroy() {
		SidebarWnd.OnSidebarReward -= OnSidebarRewardClaimed;
	}

	/// <summary>侧边栏完成后领取：标记已领并隐藏入口（具体发奖由游戏侧监听 OnSidebarReward）。</summary>
	private void OnSidebarRewardClaimed() {
		PlayerPrefs.SetInt(siderBarString, 1);
		PlayerPrefs.Save();
		gameObject.SetActive(false);
		Debug.Log("[SideBarBtn] 侧边栏奖励已领取，隐藏入口");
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