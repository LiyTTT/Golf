using System;
using System.Collections;
using System.Collections.Generic;
using LBT.AdFrame;
using UnityEngine;
using UnityEngine.UI;
using System.Diagnostics;

#if UNITY_WEBGL && WEB_BLIBLI
using WeChatWASM;
#endif
#if UNITY_WEBGL && WEB_TT
using TTSDK;
#endif
public class FeedSubBtn : MonoBehaviour {
	private string feedSubKey = "FeedSubKey";
	private void Start() {
		if (AdMgr.Instance.Platform != Platform.TT && AdMgr.Instance.Platform != Platform.Blibli) {
			gameObject.SetActive(false);
			return;
		}
		if(String.IsNullOrEmpty(AdMgr.GetStaticAdParam().CustomFeedIds)){
			gameObject.SetActive(false);
			return;
		}
		if (!PlayerPrefs.HasKey(feedSubKey)) {
			PlayerPrefs.SetInt(feedSubKey, 0);
		}
		int flag = PlayerPrefs.GetInt(feedSubKey);
		if (flag > 0) {
			gameObject.SetActive(false);
			return;
		}

		if (gameObject.TryGetComponent(out Button btn)) {
			btn.onClick.AddListener(OnBtnClick);
		}
		FeedSubWnd.FeedSubWndCallBack += this.CheckCallBack;
		CheckScene();
	}
	void OnDestroy() {
		FeedSubWnd.FeedSubWndCallBack -= this.CheckCallBack;
	}

	public void CheckCallBack(int _resCode) {
		switch (_resCode) {
			case 1:
				PlayerPrefs.SetInt(feedSubKey, 1);
				PlayerPrefs.Save();
				gameObject.SetActive(false);
				// 具体发钻由游戏侧 MainSceneManager 监听 FeedSubWndCallBack 处理
				UnityEngine.Debug.Log("[FeedSubBtn] 订阅有奖已领取，隐藏入口");
				break;
			case 0:
				break;
			default:
				break;
		}
	}

	public void CheckScene() {
#if UNITY_WEBGL && WEB_TT
		TTSdk.CheckFeedSub(TTSdk.sceneId, (int _resCode) => {
			switch (_resCode) {
				case 0:
					break;
				case 1:
					gameObject.SetActive(false);
					break;
				default:
					gameObject.SetActive(false);
					break;
			}
		});
#endif
#if UNITY_WEBGL && WEB_BLIBLI
      
#endif
	}
	public void OnBtnClick() {
		FeedSubWnd.Instance.SetDescText("在首页推荐频道中展示游戏,可直接继续游戏!");
		FeedSubWnd.Instance.SetSubText("游戏订阅");
#if UNITY_EDITOR
		FeedSubWnd.Instance.Show();
		return;
#endif
#if UNITY_WEBGL && WEB_TT
		TTSdk.CheckFeedSub(TTSdk.sceneId, (int _resCode) => {
			switch (_resCode) {
				case 0:
					FeedSubWnd.Instance.Show();

					break;
				case 1:
					gameObject.SetActive(false);
					Toast.MakeToast(new ToastObj() {
						text = "已订阅",
						pos = ToastPos.CENTER,
					});
					break;
				default:
					gameObject.SetActive(false);
					Toast.MakeToast(new ToastObj() {
						text = "当前版本不支持订阅",
						pos = ToastPos.CENTER,
					});
					break;
			}
		});
#endif
	}
}