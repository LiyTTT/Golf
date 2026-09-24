using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.Device;


#if UNITY_WEBGL && WEB_XIAOMI
using static MiBridge;
using mi;
#endif

namespace LBT.AdFrame {


#if UNITY_WEBGL && WEB_XIAOMI
	public class myBack {
		public static mi.SystemInfo systemInfo = new mi.SystemInfo();
		public static void result(bool turnBack, mi.SystemInfo data) {
			systemInfo = data;
		}
	}
#endif
	public class XmRpkSdk : BaseSdk {
#if UNITY_WEBGL && WEB_XIAOMI
		private Action rewardSuccess = null;
		private bool isRewardVideoInit = false;

		void Awake() {
			MiBridge.Instance.Init();
		}

		void Start() {
			//快游戏小米账号登录
			MiBridge.Instance.Login((accountId, session) => {
				MiBridge.Instance.QGLog("login account id={0}, session={1}", accountId, session);
				MiBridge.Instance.GetUserInfo((nickName, avatarUrl, gender) => {
					MiBridge.Instance.QGLog("get user info nickName={0}, avatar={1}, gender={2}", nickName, avatarUrl, gender);
				}, (code, msg) => {
					MiBridge.Instance.QGLog("get user info error code={0}, msg={1}", code, msg);
				});
			}, (code, msg) => {
				MiBridge.Instance.QGLog("login error code={0}, msg={1}", code, msg);
			});

			MiBridge.Instance.GetSystemInfo(new GetSystemInfoListener(myBack.result));
		}

		#region Banner广告
		public override void ShowBannerAd() {
			base.ShowBannerAd();
#if !UNITY_EDITOR
            PlatFormBannerAd(BannerId);
#else
			Debug.Log("当前为编辑器");
#endif
		}

		private void PlatFormBannerAd(string adId) {
			//Toast.debugToast("banner 广告");
			//MiBridge.Instance.DestroyAd(adId);
			float left = myBack.systemInfo.screenWidth;
			left = (left - left / 2) / 2;
			float top = myBack.systemInfo.screenHeight;
			top = top - 80;
			MiBridge.Instance.CreateBannerAd(adId, (int)left, (int)top, 720, 360, new AdEventListener {
				onAdError = (code, msg) => {
					//Toast.debugToast("banner 广告错误！" + code + "====" + msg);
					MiBridge.Instance.QGLog("c# ad error");
				},

				onAdClose = (isEnd) => {
					MiBridge.Instance.QGLog("c# ad close");
				},

				onAdLoad = (info) => {
					//Toast.debugToast("banner 广告加载成功");
					MiBridge.Instance.QGLog("c# ad load");
					MiBridge.Instance.ShowAd(adId);
				},
			});
		}

		// /// <summary>
		// /// 隐藏广告
		// /// </summary>
		// /// <param name="adId"></param>
		// MiBridge.Instance.HideAd("81e6cbe35e56b53eebbc547fd1bc5614");

		// /// <summary>
		// /// 销毁广告，销毁后，如需重新显示，请先调用创建广告
		// /// </summary>
		// /// <param name="adId"></param>
		// MiBridge.Instance.DestroyAd("81e6cbe35e56b53eebbc547fd1bc5614");
		#endregion

		#region 原生广告
		public override void ShowNativeAd(NativeType _nativeType) {
			base.ShowNativeAd(_nativeType);
			switch (_nativeType) {
				case NativeType.Other:
					if (OtherNativeId.Length == 0 || OtherNativeId == null) return;
					break;
				case NativeType.Pause:
					if (PauseNativeId.Length == 0 || PauseNativeId == null) return;
					break;
				case NativeType.Result:
					if (ResultNativeId.Length == 0 || ResultNativeId == null) return;
					break;
			}
#if UNITY_EDITOR
			Debug.Log("当前为编辑器");

#endif
			PlatFormNativeAd(curNativeId);
		}

		private void PlatFormNativeAd(string adId) {
			ShowInsertAd();
			if (string.IsNullOrEmpty(adId)) {
				return;
			}
			MiBridge.Instance.DestroyAd(adId);
			MiBridge.Instance.CreateCustomAd(adId, 0, 30, 600, 300, new AdEventListener {
				onAdError = (code, msg) => {
					//Toast.debugToast("原生广告错误！" + code + "====" + msg);
					MiBridge.Instance.QGLog("c# native ad error");
				},

				onAdClose = (end) => {
					MiBridge.Instance.QGLog("c# native ad close");
				},

				onAdLoad = (info) => {
					//Toast.debugToast("原生 广告加载成功");
					MiBridge.Instance.QGLog("c# native ad load");
					MiBridge.Instance.ShowAd(adId);
				},
			});
		}
		#endregion

		#region 激励视频广告
		public override void CreateVideoAd() {
			base.CreateVideoAd();

			Debug.Log("加载视频广告");
			Debug.Log("激励视频ID：" + RewardVideoId);
			MiBridge.Instance.CreateRewardedVideoAd(RewardVideoId, new AdEventListener {
				onAdError = (code, msg) => {
					MiBridge.Instance.QGLog("c# reward ad error");
					m_loadRewardVideoAdSuccess = false;
					HUDMgr.ShowHUD(new HUDMessage("提示", "初始化激励视频失败！"));
					Debug.Log("QG.rewardedVideoAd.OnError success 0 = " + JsonUtility.ToJson(msg));
					isRewardVideoInit = false;
				},

				onAdClose = (end) => {
					string info = "success";
					if (!end) {
						// end == true 说明激励视频播放完毕，是正常结束
						info = "failure";
						AdMgr.InvokeOnRewardClose();
						Debug.Log("激励视频广告取消关闭，不发放奖励");
					}
					else {
						rewardSuccess?.Invoke();
						AdMgr.InvokeOnRewardFinish();
						Debug.Log("激励视频广告完成，发放奖励");
					}
					MiBridge.Instance.QGLog($"c# reward ad close end={info}");
				},

				onAdLoad = (info) => {
					MiBridge.Instance.QGLog("c# reward ad load");
					m_loadRewardVideoAdSuccess = true;
					isRewardVideoInit = true;
				},
			});
		}

		public override void Reward(Action _rewardSuccess = null) {
#if UNITY_EDITOR
			Debug.Log("编辑器直接奖励");
			_rewardSuccess?.Invoke();
			return;
#endif
			SetRewardAction(_rewardSuccess);
			if (!isRewardVideoInit) {
				CreateVideoAd();
			}
			MiBridge.Instance.LoadAd(RewardVideoId);
			MiBridge.Instance.ShowAd(RewardVideoId);
		}


		public override void ShowInsertAd() {
			base.ShowInsertAd();
#if UNITY_EDITOR
			return;
#endif
			if (string.IsNullOrEmpty(InsertId)) {
				return;
			}
			MiBridge.Instance.DestroyAd(InsertId);
			MiBridge.Instance.CreateInterstitialAd(InsertId, new AdEventListener {
				onAdError = (code, msg) => {
					//Toast.debugToast("插屏广告错误！" + code + "====" + msg);
					MiBridge.Instance.QGLog("c# ad error");
				},

				onAdClose = (isEnd) => {
					MiBridge.Instance.QGLog("c# ad close");
				},

				onAdLoad = (info) => {
					//Toast.debugToast("插屏 广告加载成功");
					MiBridge.Instance.QGLog("c# ad load");
					MiBridge.Instance.ShowAd(InsertId);
				},
			});

		}

		private void SetRewardAction(Action _rewardSuccess) {
			rewardSuccess = _rewardSuccess;
		}
		#endregion
#endif
	}
}
