using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;
using UnityEngine.Networking;
#if UNITY_WEBGL && WEB_HUAWEI
using HWWASM;
using CRWASM;
using LBT.AdFrame;
#endif

namespace LBT.AdFrame {
	public class HwRpkSdk : BaseSdk {
#if UNITY_WEBGL && WEB_HUAWEI
        private RewardedVideoAd rewardedVideoAd;
        private NativeAd nativeAd;
        private BannerAd bannerAd;

        public int top;
        private DateTime lastNativeTime = DateTime.MinValue;
        private HUDWnd hudwnd;

        public override void OnInit(AdParam _param) {
            base.OnInit(_param);
            RT.Init();
            Debug.Log("华为appID:" + appId);
            CreateVideoAd();
            RT.GetSystemInfo(
                (RTSystemInfo systemInfo) => {
                    Debug.Log("on GetSystemInfo: success");
                    top = systemInfo.screenHeight - 57; // bannerad 上顶点位置
                    Debug.Log("获取到屏幕高度：" + systemInfo.screenHeight);
                },
                (string errMsg) => { Debug.Log("on GetSystemInfo: fail"); },
                () => { Debug.Log("on GetSystemInfo: complete"); }
            );
        }

        public override void Login() {
			base.Login();
            Debug.Log("GameLogin");
            bool isLogin = false;
            GameLoginOption gameLoginOption = new GameLoginOption {
                forceLogin = 1,
                appid = appId,
                success = res => {
                    Debug.Log("GameLogin success playerId: " + res.playerId + ", displayName: " + res.displayName +
                              ", playerLevel: " + res.playerLevel + ", isAuth: " + res.isAuth + ", ts: " + res.ts +
                              ", gameAuthSign: " + res.gameAuthSign + ", hiResImageUri: " + res.hiResImageUri +
                              ", imageUri: " + res.imageUri);
                    isLogin = true;
                    //FINISH: 关闭提示框
					AdMgr.OnLoginSuccess?.Invoke();
                    hudwnd?.gameObject.SetActive(false);
                },
                fail = res => {
                    Debug.Log("GameLogin fail data: " + res.data + ", code: " + res.code);
                    isLogin = false;
                    string Title = "登陆提示";
                    string Content = "需登录才可以进入游戏";
                    //根据状态码处理游戏的逻辑。
                    //状态码为7004或者2012，表示玩家取消登录。
                    //此时，建议返回游戏界面，可以让玩家重新进行登录操作。
                    if (res.code == 7004 || res.code == 2012) {
                        Debug.Log("玩家取消登录，返回游戏界面让玩家重新登录。");
                        Title = "登陆提示";
                        Content = "需登录才可以进入游戏";
                    }
                    //状态码为7021表示玩家取消实名认证。
                    //在中国大陆的情况下，此时需要禁止玩家进入游戏。
                    else if (res.code == 7021) {
                        Debug.Log("玩家已取消身份验证，禁止玩家进入游戏。");
                        Title = "提示";
                        Content = "账号未实名认证，暂无法进入游戏\n确认后将退出游戏";
                    }
					//状态码为-1多半是参数问题
                    else if (res.code == -1) {
                        Debug.Log("AppId-或-包名不匹配 请确认");
                        Title = "登陆提示";
                        Content = "登陆失败,请检查网络设置重新加载登陆游戏";
                    }
                    else {
                        Title = "登陆提示";
                        Content = "登陆失败,请检查网络设置重新加载登陆游戏";
                    }
                    hudwnd = HUDMgr.ShowHUD(new HUDMessage() {
                        Title = Title,
                        Content = Content,
                        BtnShow = true,
                        CloseBtnEnable = false,
                        CloseEnable = false,
                        CancelText = "退出游戏",
                        ConfirmText = "登陆",
                        ConfirmAction = () => { Login(); },
                        CancelAction = () => {
                            Debug.Log("退出");
                            HWWASM.QG.ExitApplication(null);
                        }
                    });
                },
            };
            QG.GameLogin(gameLoginOption);
        }

		#region 激励视频广告
        public void CreateRewardedVideoAd(string adUnitId_index) {
            Debug.Log("RewardedVideoAd CreateRewardedVideoAd.");
            CreateRewardedVideoAdOption option = new CreateRewardedVideoAdOption {
                // 测试使用的广告位标识，开发者需要自行申请广告位标识
                adUnitId = adUnitId_index,
                success = result => {
                    Debug.Log("RewardedVideoAd CreateRewardedVideoAd success code: " + result.code);
                },
                fail = result => {
                    Debug.Log("RewardedVideoAd CreateRewardedVideoAd fail code: " + result.code + ", data: " +
                              result.data);
                },
                complete = () => { Debug.Log("RewardedVideoAd CreateRewardedVideoAd complete."); }
            };
            rewardedVideoAd = QG.CreateRewardedVideoAd(option);

            rewardedVideoAd.Load();
            rewardedVideoAd.OnLoad(() => {
                m_loadRewardVideoAdSuccess = true;
            });
            rewardedVideoAd.OnError((res) => {
                m_loadRewardVideoAdSuccess = false;
				Toast.MakeToast(new ToastObj() {
					text = "当前暂无广告，请稍后拉取！",
					pos = ToastPos.BOTTOM,
					length = ToastLength.LENGTH_SHORT
				});
                Debug.Log("QG.rewardedVideoAd.OnError success 0 = " + JsonUtility.ToJson(res));
                Invoke(nameof(CreateRewardedVideoAd), 10f);
            });
        }

        public override void Reward(Action action = null) {
            base.Reward(action);
#if UNITY_EDITOR
            action?.Invoke();
            Debug.Log("当前为编辑器");
            return;
#endif
            CreateRewardedVideoAd(RewardVideoId);
            Debug.Log("创建激励视频开始运行");
            rewardedVideoAd.Load();
            rewardedVideoAd.OnLoad(() => {
                Debug.Log("激励视频广告加载成功");
                rewardedVideoAd.Show();
                AdMgr.InvokeOnRewardShow();
            });
            rewardedVideoAd.OnError((res) => {
                m_loadRewardVideoAdSuccess = false;
				Toast.MakeToast(new ToastObj() {
					text = "当前暂无广告，请稍后拉取！",
					pos = ToastPos.BOTTOM,
					length = ToastLength.LENGTH_SHORT
				});

                Debug.Log("QG.rewardedVideoAd.OnError success 1 = " + JsonUtility.ToJson(res));
            });
            rewardedVideoAd.OnClose((res) => {
                if (res.isEnded) {
                    action?.Invoke();
                    AdMgr.InvokeOnRewardFinish();
                    Debug.Log("激励视频广告完成，发放奖励");
                }
                else {
                    AdMgr.InvokeOnRewardClose();
                    Debug.Log("激励视频广告取消关闭，不发放奖励");
                }
            });
        }
		#endregion

		#region 原生广告
        public override void ShowNativeAd(NativeType _nativeType) {
            base.ShowNativeAd(_nativeType);
            Debug.Log("显示" + _nativeType + "原生 - 当前NativeId===" + curNativeId);

#if UNITY_EDITOR
            Debug.Log("当前为编辑器");
            return;
#endif
            CreateNativeAdInstance(curNativeId);
        }
		#endregion

		#region 横幅广告
        public override void ShowBannerAd() {
            base.ShowBannerAd();
#if !UNITY_EDITOR
            CreateBannerAdInstance(curBannerId, top);
#else
            Debug.Log("当前为编辑器");
#endif
        }
		#endregion

		#region 创建banner广告
        // 创建banner广告
        public void CreateBannerAdInstance(string banneradId, int top) {
            bannerAd = CreateBannerAd(
                banneradId, // 广告位ID
                top // 上顶点位置
            );

            bannerAd.OnError(
                (LoadErrorStatus res) => { Debug.Log("OnError, errCode: " + res.errCode + " errMsg: " + res.errMsg); }
            );

            bannerAd.Load();
        }

        public static BannerAd CreateBannerAd(string adUnitId, int top) {
            BannerAd bannerad = BannerAdFactory.CreatBannerAd(adUnitId, top);
            if (bannerad == null) {
                Debug.Log("创建banner广告失败");
                return null;
            }
            AdMgr.InvokeOnBannerShow();
            return bannerad;
        }
		#endregion

		#region 创建原生广告
        public void CreateNativeAdInstance(string adUnitId) {
            if (nativeAd != null) {
                AdMgr.InvokeOnNativeShow();
                nativeAd.Load();
            }
            else {
                nativeAd = CreateNativeAd(
                    adUnitId, // adUnitId
                    (RTCreateNativeAdStatus res) => { Debug.Log("on onCreateNativeAdClick: success"); },
                    (RTCreateNativeAdStatus res) => {
                        Debug.Log("on onCreateNativeAdClick: fail" + " data: " + res.data + "\n code: " + res.code);
                    },
                    () => { Debug.Log("on onCreateNativeAdClick: complete"); }
                );

                // 先注销之前的事件处理器
                nativeAd.OnLoad(
                    (LoadSuccStatus res) => {
                        Debug.Log("OnLoad success原生大哥球球辣 " + res.adList[0].adId);
                        if (res.adList[0].adId != null) {
                            Debug.Log("on load success" +
                                      "\n adId: " + res.adList[0].adId +
                                      "\n titile: " + res.adList[0].title +
                                      "\n icon: " + res.adList[0].icon +
                                      "\n imgUrlList: " + res.adList[0].imgUrlList[0] +
                                      "\n creativeType: " + res.adList[0].creativeType +
                                      "\n interactionType: " + res.adList[0].interactionType +
                                      "\n clickBtnTxt: " + res.adList[0].clickBtnTxt);

                            CreateNativeAdObject(nativeAd, res.adList[0]);
                            AdMgr.InvokeOnNativeShow();
                        }
                    }
                );
                nativeAd.OnError(
                    (LoadErrorStatus res) => {
                        Debug.Log("OnError, errCode: " + res.errCode + " errMsg: " + res.errMsg);
                    }
                );
                nativeAd.Load();
            }
        }

        // 创建原生广告对象
        public void CreateNativeAdObject(NativeAd nativead, RTAdItem adItem) {
            Debug.Log("创建原生广告单例物体CreateNativeAdObject");
            GameObject nativedObj = GameObject.Instantiate(Resources.Load<GameObject>("UI/NativeAd"));
            Debug.Log("创建原生广告单例物体1");
            nativedObj.SetActive(true);
            Debug.Log("创建原生广告单例物体2");
            nativead.ReportAdShow(adItem.adId);
            Debug.Log("创建原生广告单例物体3");

            // 暂时使用GetComponent
            Image icon = nativedObj.transform.Find("NativeAd/Icon").GetComponent<Image>();
            Image img = nativedObj.transform.Find("NativeAd/Image").GetComponent<Image>();
            Text title = nativedObj.transform.Find("NativeAd/Title").GetComponent<Text>();
            Text desc = nativedObj.transform.Find("NativeAd/Desc").GetComponent<Text>();
            Text source = nativedObj.transform.Find("NativeAd/Source").GetComponent<Text>();
            Text btnTxt = nativedObj.transform.Find("NativeAd/Btn_click/Text").GetComponent<Text>();
            Button btn = nativedObj.transform.Find("NativeAd").GetComponent<Button>();
            Button btn_click = nativedObj.transform.Find("NativeAd/Btn_click").GetComponent<Button>();
            Button btn_close = nativedObj.transform.Find("NativeAd/Btn_close").GetComponent<Button>();

            title.text = adItem.title;
            desc.text = adItem.desc;
            source.text = adItem.source;
            btnTxt.text = adItem.clickBtnTxt;
            StartCoroutine(LoadIcon(icon, adItem.icon));
            StartCoroutine(LoadIcon(img, adItem.imgUrlList[0]));

            btn.onClick.AddListener(() => {
                AdMgr.InvokeOnNativeClick();
                nativead.ReportAdClick(adItem.adId);
                nativedObj.SetActive(false);
            });
            btn_click.onClick.AddListener(() => {
                AdMgr.InvokeOnNativeClick();
                nativead.ReportAdClick(adItem.adId);
                nativedObj.SetActive(false);
            });
            btn_close.onClick.AddListener(() => { nativedObj.SetActive(false); });
        }

        IEnumerator LoadIcon(Image icon, string url) {
            UnityWebRequest request = UnityWebRequestTexture.GetTexture(url);
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.ConnectionError ||
                request.result == UnityWebRequest.Result.ProtocolError) {
                Debug.LogError(request.error);
            }
            else {
                Texture2D texture = ((DownloadHandlerTexture)request.downloadHandler).texture;
                Rect rect = new Rect(0, 0, texture.width, texture.height);
                Vector2 pivot = new Vector2(0.5f, 0.5f);
                icon.sprite = Sprite.Create(texture, rect, pivot);
            }
        }

        public static NativeAd CreateNativeAd(string adUnitId, Action<RTCreateNativeAdStatus> success,
            Action<RTCreateNativeAdStatus> fail,
            Action complete) {
            NativeAd nativead = NativeAdFactory.CreatNaviteAd(adUnitId, success, fail, complete);
            if (nativead == null) {
                Debug.Log("创建原生广告失败");
                return null;
            }
            return nativead;
        }
		#endregion
#endif
	}
}