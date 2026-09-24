using UnityEngine;
using System;
using UnityEngine.SceneManagement;
using System.Collections;

#if UNITY_WEBGL && WEB_OPPO
using System.Collections.Generic;
using QGMiniGame;
#endif

namespace LBT.AdFrame {
	public class OppoRpkSdk : BaseSdk {
#if UNITY_WEBGL && WEB_OPPO
		public static QGBannerAd BannerAd;
		private QGRewardedVideoAd rewardedVideoAd = null;
		private float delayTime = 10.0f;

		#region 初始化
		public override void Login() { }
		#endregion

		#region Banner广告
		public override void ShowBannerAd() {
			base.ShowBannerAd();
#if UNITY_EDITOR
			Debug.Log("当前为编辑器");
			return;
#endif
			PlatFormBannerAd(curBannerId);
		}

		private void PlatFormBannerAd(string adId) {
			if (String.IsNullOrEmpty(adId)) return;
			var qGCreateBannerAdParam = new QGCreateBannerAdParam();
			qGCreateBannerAdParam.adUnitId = adId;
			var bannerAd = QG.CreateBannerAd(qGCreateBannerAdParam);
			BannerAd = bannerAd;
			Debug.Log("准备加载" + bannerAd);
			bannerAd.Show((msg) => {
				Debug.Log("QG.bannerAd.Show success = " + JsonUtility.ToJson(msg));
				AdMgr.InvokeOnBannerShow();
			}, (msg) => {
				AdMgr.InvokeOnBannerError();
				Debug.Log("QG.bannerAd.Show fail = " + msg.errMsg);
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
			if (String.IsNullOrEmpty(adId)) return;
			var qGCreateCustomAdParam = new QGCreateCustomAdParam();
			qGCreateCustomAdParam.adUnitId = adId;
			if (isPortrait) {
				//获取屏幕宽高
				var infoSync = QG.GetSystemInfoSync();
				Debug.Log("QG.GetSystemInfoSync====" + infoSync);
				String info = QG.GetSystemInfoSync();
				// 将 JSON 字符串转换为 Dictionary

				Style style = new Style();
				style.top = Screen.height / 3;
				style.left = 0;
				qGCreateCustomAdParam.style = style;
			}

			Debug.Log("创建原生模板广告开始运行");
			var customAd = QG.CreateCustomAd(qGCreateCustomAdParam);
			Debug.Log("创建原生模板广告开始结束");

			Debug.Log("创建原生模板广告开始运行");
			customAd.OnLoad(() => { Debug.Log("原生模板广告加载成功"); });
			customAd.Show((msg) => {
				AdMgr.InvokeOnNativeShow();
				Debug.Log("原生模板广告展示成功 = " + JsonUtility.ToJson(msg));
			},
				(msg) => {
					AdMgr.InvokeOnNativeError();
					Debug.Log("原生模板广告展示失败 = " + msg.errMsg);
				});

			customAd.OnError((QGBaseResponse msg) => {
				AdMgr.InvokeOnNativeError();
				Debug.Log("QG.customAd.OnError success = " + JsonUtility.ToJson(msg));
				// ShowNativeAd(NativeType.Other);
			});
			customAd.OnHide(() => { Debug.Log("QG.customAd.OnHide success "); });
		}
		#endregion

		#region 激励视频广告
		public override void Reward(Action _rewardSuccess = null) {
			base.Reward(_rewardSuccess);
#if UNITY_EDITOR
			Debug.Log("编辑器直接奖励");
			_rewardSuccess?.Invoke();
			return;
#endif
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
#endif
	}
}