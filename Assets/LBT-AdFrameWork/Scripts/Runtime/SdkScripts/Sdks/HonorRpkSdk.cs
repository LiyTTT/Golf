using UnityEngine;
using System;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.Device;


#if UNITY_WEBGL && WEB_HONOR
using QGMiniGame;
#endif

namespace LBT.AdFrame {
	public class HonorRpkSdk : BaseSdk {
#if UNITY_WEBGL && WEB_HONOR
		public static QGBannerAd BannerAd;
		public static QGCustomAd customAd;
		private QGRewardedVideoAd rewardedVideoAd = null;
		private float delayTime = 10.0f;

		private QGSystemInfo qGSystemInfo;
		private float screenWidth;
		private float screenHeight;

		public override void OnInit(AdParam _param) {
			base.OnInit(_param);
			screenWidth = UnityEngine.Screen.width;
			screenHeight = UnityEngine.Screen.height;
			qGSystemInfo = QG.GetSystemInfoSync();
			Debug.Log("设备信息======" + JsonUtility.ToJson(qGSystemInfo));
			screenWidth = qGSystemInfo.screenWidth;
			screenHeight = qGSystemInfo.screenHeight;
		}

		private bool bannerShowed = false;
		private bool nativeShowed = false;


		#region  Splash广告
		public override void ShowSplashAd() {
			base.ShowSplashAd();
#if UNITY_EDITOR
			Debug.Log("当前为编辑器");
			return;
#endif
			// Honor平台不支持开屏广告，直接进入游戏
		}
		#endregion

		#region Banner广告
		public override void ShowBannerAd() {
			base.ShowBannerAd();
#if UNITY_EDITOR
			Debug.Log("当前为编辑器");
			return;
#endif
			if (String.IsNullOrEmpty(curBannerId)) return;
			PlatFormBannerAd(curBannerId);
		}
		private void PlatFormBannerAd(string adId) {
			if (BannerAd != null) {
				BannerAd.Destroy();
			}
			var qGCreateBannerAdParam = new QGCreateBannerAdParam();
			qGCreateBannerAdParam.adUnitId = adId;
			Style style = new Style();
			//left: (clientWidth - clientWidth / 2) / 2     top: clientHeight - 150
			style.left = (int)(screenWidth / 4);
			//style.top = (int)qGSystemInfo.screenHeight - 150;
			style.width = (int)(screenWidth / 2);
			qGCreateBannerAdParam.style = style;

			var bannerAd = QG.CreateBannerAd(qGCreateBannerAdParam);
			BannerAd = bannerAd;
			Debug.Log("准备加载" + bannerAd);
			Debug.Log("加载banner");
			BannerAd.OnLoad(() => {
				BannerAd.Show((msg) => {
					Debug.Log("QG.bannerAd.Show success = " + JsonUtility.ToJson(msg));
					AdMgr.InvokeOnBannerShow();
				}, (msg) => {
					AdMgr.InvokeOnBannerError();
					Debug.Log("QG.bannerAd.Show fail = " + msg.errMsg);
				});
			});

			BannerAd.Show((msg) => {
				Debug.Log("QG.bannerAd.Show success = " + JsonUtility.ToJson(msg));
				AdMgr.InvokeOnBannerShow();
			}, (msg) => {
				AdMgr.InvokeOnBannerError();
				Debug.Log("QG.bannerAd.Show fail = " + msg.errMsg);
			});

			BannerAd.OnClose(() => {
				Debug.Log("QG.bannerAd 关闭了！");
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
			PlatFormNativeAd(curNativeId);
		}


		private void PlatFormNativeAd(string adId) {
			ShowInsertAd();
			if (String.IsNullOrEmpty(adId)) return;
			var qGCreateCustomAdParam = new QGCreateCustomAdParam() {
				adUnitId = adId
			};
			if (customAd != null) {
				customAd.Destroy();
			}
			Debug.Log("创建原生模板广告开始运行");
			customAd = QG.CreateCustomAd(qGCreateCustomAdParam);
			Debug.Log("创建原生模板广告开始结束");

			customAd.OnLoad(() => { Debug.Log("原生模板广告加载成功"); });
			customAd.Show(
				(msg) => {
					AdMgr.InvokeOnNativeShow();
					Debug.Log("原生模板广告展示成功 = " + JsonUtility.ToJson(msg));
				},
				(msg) => {
					AdMgr.InvokeOnNativeError();
					Debug.Log("原生模板广告展示失败 = " + msg.errMsg);
				}
			);

			customAd.OnError((QGBaseResponse msg) => {
				AdMgr.InvokeOnNativeError();
				Debug.Log("QG.customAd.OnError success = " + JsonUtility.ToJson(msg));
			});
			customAd.OnClose(() => { Debug.Log("原生广告关闭！"); });
			customAd.OnHide(() => { Debug.Log("QG.customAd.OnHide success "); });
		}
		#endregion

		#region 激励视频广告
		public void ShowRewardVideoAd(Action<QGRewardedVideoResponse> response) {
			if (m_loadRewardVideoAdSuccess) {
				m_loadRewardVideoAdSuccess = false;
				rewardedVideoAd.Show(
					(msg) => {
						AdMgr.InvokeOnRewardShow();
						Debug.Log("QG.rewardedVideoAd.Show success  = " + JsonUtility.ToJson(msg));
					},
					(msg) => {
						AdMgr.InvokeOnRewardError();
						Debug.Log("QG.rewardedVideoAd.Show fail = " + msg.errMsg);
					}
				);
				rewardedVideoAd.OnClose(response);
			}
			else {
				CreateVideoAd();
			}
		}

		public override void Reward(Action _rewardSuccess = null) {
			base.Reward(_rewardSuccess);
#if UNITY_EDITOR
			Debug.Log("编辑器直接奖励");
			_rewardSuccess?.Invoke();
			return;
#endif
			if (string.IsNullOrEmpty(RewardVideoId)) return;
			var rewardedVideoAd = QG.CreateRewardedVideoAd(new QGCommonAdParam() {
				adUnitId = RewardVideoId
			});
			Debug.Log("创建激励视频开始运行");
			rewardedVideoAd.Load();
			rewardedVideoAd.OnLoad(() => {
				Debug.Log("激励视频广告加载成功");
				rewardedVideoAd.Show();
			});
			rewardedVideoAd.OnError((QGBaseResponse msg) => {
				m_loadRewardVideoAdSuccess = false;
				HUDMgr.ShowHUD(new HUDMessage("提示", "当前暂无广告，请稍后拉取！"));
				Debug.Log("QG.rewardedVideoAd.OnError success 1 = " + JsonUtility.ToJson(msg));
			});
			rewardedVideoAd.OnClose((QGRewardedVideoResponse msg) => {
				if (msg.isEnded) {
					_rewardSuccess?.Invoke();
					AdMgr.InvokeOnRewardFinish();
					Debug.Log("激励视频广告完成，发放奖励");
				}
				else {
					AdMgr.InvokeOnRewardClose();
					Debug.Log("激励视频广告取消关闭，不发放奖励");
				}
				rewardedVideoAd.Destroy();
				rewardedVideoAd = null;
			});
		}
		#endregion


		public override void ShowInsertAd() {
			base.ShowInsertAd();
#if UNITY_EDITOR || !WEB_HONOR
			return;
#endif
			if (string.IsNullOrEmpty(InsertId)) return;
			var qGCreateCustomAdParam = new QGCommonAdParam();
			qGCreateCustomAdParam.adUnitId = InsertId;
			QGInterstitialAd interstitialAd = QG.CreateInterstitialAd(qGCreateCustomAdParam);
			interstitialAd.OnLoad(() => {
			});
			interstitialAd.Show(
					(res) => { Debug.Log("插屏展示成功" + JsonUtility.ToJson(res)); },
					(err) => { Debug.Log("插屏展示失败" + JsonUtility.ToJson(err)); }
			);
			interstitialAd.OnError((err) => {
				Debug.Log("插屏加载失败" + JsonUtility.ToJson(err));
			});
		}
#endif

	}
}