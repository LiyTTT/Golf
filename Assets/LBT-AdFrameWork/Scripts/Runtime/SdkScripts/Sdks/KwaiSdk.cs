using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_WEBGL && WEB_KUAISHOU
using KSWASM;
#endif

namespace LBT.AdFrame {
	public class KwaiSdk : BaseSdk {
#if UNITY_WEBGL && WEB_KUAISHOU
		static RewardVideoAd rewardedVideoAd = null;

		void Start() {
#if UNITY_EDITOR
			return;
#endif
			KS.Login(new LoginOption {
				success = (res) => {
					Debug.Log(res.code);
				},
				fail = (error) => {
					Debug.LogError(error);
				},
				complete = (result) => {
					Debug.Log("login complete");
				}
			});

			KS.CheckSession(new CheckSessionOption {
				success = (res) => {
					Debug.Log("[CheckSession]: 登录态有效");
				},
				fail = (error) => {
					// 需要重新调用KS.Login获取code 然后调用server端接口code2session
					Debug.Log("[CheckSession] 登录态无效: " + error.code + ":" + error.msg);
				}
			});
		}

		#region Banner广告
		public override void ShowBannerAd() {
			// Debug.Log("显示Banner广告");
			// 暂无
			base.ShowBannerAd();
#if UNITY_EDITOR
			return;
#endif
#if WEB_KUAISHOU
			var bannerAdParam = new KSWASM.KSCreateBannerAdParam() {
				adUnitId = curBannerId
			};
			var bannerAd = KS.CreateBannerAd(bannerAdParam);
			if (bannerAd != null) {
				bannerAd.OnClose(() => {
					Debug.Log("Banner广告已关闭");
				});
				bannerAd.OnError((err) => {
					Debug.LogError("Banner广告出错: " + JsonUtility.ToJson(err));
					if (err != null && err.code == -10005) {
						Debug.LogWarning("当前app版本不支持Banner广告，可以提醒用户升级app版本");
					}
				});
				bannerAd.Show((result) => {
					Debug.Log("show banner ad success, result is " + JsonUtility.ToJson(result));
				}, (error) => {
					Debug.LogError("show banner ad failed, error is " + JsonUtility.ToJson(error));
					if (error != null && error.errCode == -10005) {
						Debug.LogWarning("当前app版本不支持Banner广告，可以提醒用户升级app版本");
					}
				});
			}
			else {
				Debug.LogError("创建Banner广告组件失败");
			}
#endif
		}
		#endregion

		#region 原生广告
		public override void ShowNativeAd(NativeType _nativeType) {
			base.ShowNativeAd();
#if UNITY_EDITOR
			return;
#endif
#if WEB_KUAISHOU
			var interstitialAd = KS.CreateInterstitialAd(curNativeId);
			if (interstitialAd != null) {
				interstitialAd.OnClose(() => {
					// 插屏广告关闭事件  
					Debug.Log("插屏广告已关闭");
				});
				interstitialAd.OnError((err) => {
					// 插屏广告Error事件  
					Debug.LogError("插屏广告出错: " + JsonUtility.ToJson(err));
					if (err != null && err.code == -10005) {
						Debug.LogWarning("当前app版本不支持插屏广告，可以提醒用户升级app版本");
					}
				});
				interstitialAd.Show((result) => {
					// 插屏广告展示成功  
					Debug.Log("show interstitial ad success, result is " + JsonUtility.ToJson(result));
				}, (error) => {
					// 插屏广告展示失败  
					Debug.LogError("show interstitial ad failed, error is " + JsonUtility.ToJson(error));
					if (error != null && error.errCode == -10005) {
						Debug.LogWarning("当前app版本不支持插屏广告，可以提醒用户升级app版本");
					}
				});
			}
			else {
				Debug.LogError("创建插屏广告组件失败");
			}
#endif
		}
		#endregion

		#region 激励视频广告
		public override void CreateVideoAd() {
			base.CreateVideoAd();

			Debug.Log("激励视频ID：" + RewardVideoId);
#if UNITY_EDITOR
			return;
#endif
			// 创建并加载广告
			if (rewardedVideoAd != null) {
				rewardedVideoAd = null;
			}

			rewardedVideoAd = KS.CreateRewardedVideoAd(RewardVideoId);
			if (rewardedVideoAd != null) {
				m_loadRewardVideoAdSuccess = true;
				rewardedVideoAd.OnClose((res) => {
					Debug.Log("[激励广告] onClose : " + JsonUtility.ToJson(res));
					AdMgr.InvokeOnRewardFinish();
					m_loadRewardVideoAdSuccess = false;
				});
				rewardedVideoAd.OnError((err) => {
					m_loadRewardVideoAdSuccess = false;
					HUDMgr.ShowHUD(new HUDMessage("提示", "加载激励视频失败！"));
					Debug.Log("[激励广告] onError : " + JsonUtility.ToJson(err));
				});
			}
		}

		public void ShowRewardVideoAd() {
			if (!m_loadRewardVideoAdSuccess) {
				HUDMgr.ShowHUD(new HUDMessage("提示", "广告尚未准备好，请稍后再试！"));
				return;
			}
			rewardedVideoAd.Show();
		}

		public override void Reward(System.Action _rewardSuccess = null) {
#if UNITY_EDITOR
			Debug.Log("编辑器直接奖励");
			_rewardSuccess?.Invoke();
			return;
#endif

			// 每次调用Reward时都重新创建广告
			CreateVideoAd();

			if (rewardedVideoAd != null) {
				// 更新奖励回调
				rewardedVideoAd.OnClose((data) => {
					Debug.Log("[激励广告] onClose : " + JsonUtility.ToJson(data));
					if (data.isEnded) {
						Debug.Log("激励视频结束，发放奖励");
						AdMgr.InvokeOnRewardFinish();
						_rewardSuccess?.Invoke();
					}
					else {
						Debug.Log("激励视频未看完，不发放奖励");
					}
					m_loadRewardVideoAdSuccess = false;
				});
			}

			ShowRewardVideoAd();
		}
		#endregion

		#region 其它
		public void Share() {
			//clearLog();
			ShareParam param = new ShareParam();
			param.templateId = "";// 分享模板id，有默认分享文案
			param.query = "";// 分享参数，可以为空
			KS.ShareAppMessage(new ShareAppMessageOption {
				templateId = param.templateId,
				query = param.query,
				success = (res) => {
					Debug.Log("[Share] 成功 ");
				},
				fail = (res) => {
					Debug.Log("[Share] 失败 : " + "code " + res + " " + res.errMsg);
				}
			});
		}

		public void AddCommonUse() {
			Debug.Log("调用KS.AddCommonUse");
			KS.AddCommonUse(new AddCommonUseOption {
				success = (res) => {
					Debug.Log("调用KS.AddCommonUse成功" + JsonUtility.ToJson(res));
				},
				fail = (res) => {
					Debug.Log("fail: " + res.code + res.msg);
				},
				complete = (res) => {
					Debug.Log("complete");
				}
			});
		}

		public void CheckCommonUse() {
			Debug.Log("调用KS.CheckCommonUse");
			KS.CheckCommonUse(new CheckCommonUseOption {
				success = (res) => {
					Debug.Log("调用KS.CheckCommonUse成功" + JsonUtility.ToJson(res));
				},
				fail = (res) => {
					Debug.Log("fail: " + res.code + res.msg);
				},
				complete = (res) => {
					Debug.Log("complete");
				}
			});
		}

		public void AddShortcut() {
			Debug.Log("调用KS.AddShortcut");
			KS.AddShortcut(new AddShortcutOption {
				success = (res) => {
					Debug.Log("调用KS.AddShortcut成功" + JsonUtility.ToJson(res));
				},
				fail = (res) => {
					Debug.Log("fail: " + res.code + res.msg);
				},
				complete = (res) => {
					Debug.Log("complete");
				}
			});
		}

		public void CheckShortcut() {
			Debug.Log("调用KS.CheckShortcut");
			KS.CheckShortcut(new CheckShortcutOption {
				success = (res) => {
					Debug.Log("调用KS.CheckShortcut成功" + JsonUtility.ToJson(res));
				},
				fail = (res) => {
					Debug.Log("fail: " + res.code + res.msg);
				},
				complete = (res) => {
					Debug.Log("complete");
				}
			});
		}

		public void GetSystemInfo() {
			Debug.Log("调用KS.GetSystemInfoSync");
			KS.GetSystemInfo(new GetSystemInfoOption {
				success = (res) => {
					Debug.Log("调用KS.GetSystemInfoSync成功" + JsonUtility.ToJson(res));
				},
				fail = (res) => {
					Debug.Log("fail");
				},
				complete = (res) => {
					Debug.Log("complete");
				}
			});
		}

#if UNITY_WEBGL && !UNITY_EDITOR
        // 在类的开头添加这行代码来声明外部JavaScript方法
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void TryVibrate();
#endif

		public void VibrateShort() {
#if UNITY_WEBGL && !UNITY_EDITOR
            // 调用JavaScript方法
            TryVibrate();
#endif
		}
		#endregion
#endif
	}
}