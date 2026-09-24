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

public class FeedSubWnd : MonoBehaviour {
	[SerializeField] private Button closeBtn;

	public Button confirmBtn;
	public Text confirmBtnText;
	public Text appName;
	public Image appIcon;
	[SerializeField] private Text descText;
	[SerializeField] private Text subText;
	public static event Action<int> FeedSubWndCallBack;
	public bool isRewarding;
	public static bool sideIn = false;
	private static FeedSubWnd instance;
	public static FeedSubWnd Instance {
		get {
			if (instance == null) {
				lock (instanceLock) {
					FeedSubWnd[] singletons = (FeedSubWnd[])FindObjectsOfType(typeof(FeedSubWnd));
					if (singletons.Length > 0) {
						instance = singletons[0];
					}
					else {
						if (Resources.Load<FeedSubWnd>("UI/Wnd/" + nameof(FeedSubWnd)) != null) {
							instance = Instantiate(Resources.Load<FeedSubWnd>("UI/Wnd/" + nameof(FeedSubWnd)));
						}
						else {
							Debug.Log("UI/Wnd/" + nameof(FeedSubWnd));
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
		if (closeBtn != null) closeBtn.onClick.AddListener(() => {
			gameObject.SetActive(false);
		});
		RefreshUI();
		confirmBtn.onClick.AddListener(ComfireBtn);
	}
	private static readonly object instanceLock = new object();

	public void Show() {
		appName.text = AdMgr.Instance.GetAppName();
		gameObject.SetActive(true);
	}

	public void RefreshUI() {
		if (!sideIn) confirmBtnText.text = "去订阅";
		else confirmBtnText.text = "领取奖励";
	}

	public void SetSubText(string _text) {
		if (subText != null) subText.text = _text;
	}
	public void SetDescText(string _text) {
		if (descText != null) descText.text = _text;
	}

	void ComfireBtn() {
		if (sideIn) {
			FeedSubWndCallBack?.Invoke(1);
			gameObject.SetActive(false);
		}
		else {
			NavigateToScene();
		}
	}

	public void NavigateToScene() {
#if UNITY_EDITOR
		sideIn = true;
		RefreshUI();
		return;
#endif
#if UNITY_WEBGL && WEB_TT
		TTSdk.RequestFeedSubscribe(TTSdk.sceneId, (int res) => {
			switch (res) {
				case -1:
					
					break;
				case 0:
					sideIn = true;
					TTSdk.StoreFeedData();
					RefreshUI();
					break;
				case 1:
					TTSdk.StoreFeedData();
					sideIn = true;
					RefreshUI();
					break;
			}
		});
#endif
#if UNITY_WEBGL && WEB_BLIBLI

#endif
	}


}
