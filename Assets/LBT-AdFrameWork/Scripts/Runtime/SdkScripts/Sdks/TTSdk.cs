using System;
using System.Reflection;
using UnityEngine;

#if UNITY_WEBGL && WEB_TT
using TTSDK;
using TTSDK.UNBridgeLib.LitJson;
#endif

namespace LBT.AdFrame {
	public class TTSdk : BaseSdk {
		//从短视频刷到游戏页签进入
		public static bool GameLiveIn = false;
		//短视频获客true 复访问false
		public static bool FeedEnterIn = false;
		/// <summary>直流进入时直接进入游戏，可订阅此事件做跳转</summary>
		public static event Action OnFeedDirectEnterGame;
#if UNITY_WEBGL && WEB_TT
		TTBannerAd m_bannerAd = null;
		TTInterstitialAd m_InterAdIns = null;
		TTRewardedVideoAd rewardedVideoAd = null;
		TTSystemInfo tTSystemInfo = null;
		TTBannerStyle m_style = new TTBannerStyle();


		/// <summary>游戏复访问进入、就绪状态ID</summary>
		private static string[] feedGameIdArr = { "CONTENT13183949314" };

		/// <summary>游戏获客ID</summary>
		private static string[] customFeedIdArr = { "CONTENT13265210370" };

		private static string TTLastFeedTimeKey = "TTFeedTime";
		public static int sceneId = 3;
		public override void OnInit(AdParam _param) {
			base.OnInit(_param);
			feedGameIdArr = adParam.FeedGameIds.Split(',');
			customFeedIdArr = adParam.CustomFeedIds?.Split(',');
		}

		void Start() {
			TT.InitSDK((code, env) => {
				GetLaunchInfoAndCheckSession();
			});
			GetSystemInfo();
		}

		public override void Login() {
			base.Login();
			if (LoginSuccess) return;
		}
		public void TTLogin(Action<int> loginCallBack) {
			TTLoginForServer((success, code) => {
				if (success) {
					loginCallBack?.Invoke(1);
				}
				else {
					Toast.MakeToast(new ToastObj() { text = "当前游戏暂未登录可能会影响到某些功能", pos = ToastPos.CENTER });
					loginCallBack?.Invoke(0);
				}
			});
		}

		/// <summary>
		/// 抖音登录并回传 code，供服务器 MiniGame/login 换 openid。
		/// </summary>
		public void TTLoginForServer(Action<bool, string> loginCallBack) {
#if UNITY_EDITOR
			// Editor 无真实抖音 code，传空给服务器
			Debug.Log("[TTSdk] Editor 联调，code 传空");
			loginCallBack?.Invoke(true, string.Empty);
			return;
#endif
#if UNITY_WEBGL && WEB_TT
			TTAccount.OnLoginSuccessCallback loginSuccessCallback = (string code, string msg, bool isLogin) => {
				Debug.Log("[TTSdk] Login success isLogin=" + isLogin + " codeLen=" + (code != null ? code.Length : 0));
				LoginSuccess = true;
				loginCallBack?.Invoke(true, code);
			};
			TTAccount.OnLoginFailedCallback loginFailedCallback = (string errmsg) => {
				Debug.LogWarning("[TTSdk] Login fail: " + errmsg);
				Toast.MakeToast(new ToastObj() { text = "当前游戏暂未登录可能会影响到某些功能", pos = ToastPos.CENTER });
				loginCallBack?.Invoke(false, null);
			};
			TT.Login(loginSuccessCallback, loginFailedCallback);
#else
			loginCallBack?.Invoke(false, null);
#endif
		}

		#region Banner广告

		public override void ShowBannerAd() {
			base.ShowBannerAd();
#if UNITY_EDITOR
			Debug.Log("当前为编辑器");
			return;
#endif
			PlatFormBannerAd(curBannerId);
		}

		#endregion


		private void PlatFormBannerAd(string adId) {
			if (m_bannerAd != null) {
				m_bannerAd.Destroy();
				m_bannerAd = null;
			}

			if (m_bannerAd == null) {
				m_style.width = (Screen.width * 1);
				m_style.left = 0;
				m_style.top = Screen.height - 100;
				CreateBannerAdParam bannerAdParam = new CreateBannerAdParam {
					BannerAdId = adId,
					Style = m_style
				};
				m_bannerAd = TT.CreateBannerAd(bannerAdParam);
			}
			else {
				m_bannerAd.Show();
			}
		}

		#region 原生广告

		public override void ShowNativeAd(NativeType _nativeType) {
			base.ShowNativeAd(_nativeType);
#if UNITY_EDITOR
			Debug.Log("当前为编辑器");
			return;
#endif
			PlatFormNativeAd(curNativeId);
		}

		#endregion


		private void PlatFormNativeAd(string adId) {
			ShowInsertAd();
		}

		public override void ShowInsertAd() {
#if UNITY_EDITOR
			Debug.Log("当前为编辑器");
			return;
#endif
			ShowInterstitialAd();
		}


		void CreateInterstitialAd() {
			var param = new CreateInterstitialAdParam { InterstitialAdId = InsertId };
			m_InterAdIns = TT.CreateInterstitialAd(param);
			m_InterAdIns.OnClose += () => Debug.Log("插屏广告关闭");
			m_InterAdIns.OnLoad += () => Debug.Log("插屏广告加载");
			m_InterAdIns.OnError += (code, message) => Debug.Log($"错误 ： {code}  {message}");
			m_InterAdIns.Load();
			m_InterAdIns.Show();
		}

		void LoadInterstitialAd() {
			if (m_InterAdIns != null)
				m_InterAdIns.Load();
			else {
				CreateInterstitialAd();
				Debug.Log("插屏AD未创建 创建");
			}
		}

		void ShowInterstitialAd() {
			Debug.Log("显示插屏AD");
			if (m_InterAdIns != null)
				m_InterAdIns.Show();
			else {
				Debug.Log("插屏AD未创建 执行Load");
				LoadInterstitialAd();
			}
		}

		void DestroyInterstitialAd() {
			Debug.Log("销毁插屏AD");
			if (m_InterAdIns != null)
				m_InterAdIns.Destroy();
			m_InterAdIns = null;
		}


		#region 激励视频广告

		public override void CreateVideoAd() {
			base.CreateVideoAd();
			Debug.Log("激励视频ID：" + RewardVideoId);
#if UNITY_EDITOR
			return;
#endif
		}

		public void ShowRewardVideoAd() {
			if (!m_loadRewardVideoAdSuccess) {
				Toast.MakeToast(new ToastObj() { text = "广告尚未准备好，请稍后再试！" });
				return;
			}
		}

		public override void Reward(System.Action _rewardSuccess = null) {

#if UNITY_EDITOR
			Debug.Log("编辑器直接奖励");
			_rewardSuccess?.Invoke();
			return;
#endif
			rewardedVideoAd = TT.CreateRewardedVideoAd(RewardVideoId, (bool end, int code) => {
				if (end) {
					Debug.Log("激励视频看完，发放奖励");
					AdMgr.InvokeOnRewardFinish();
					_rewardSuccess?.Invoke();
				}
				else {
					// 未看完关闭：必须通知 Close，否则结算页 Loading（ProcessingPopup）会一直卡住
					Debug.Log("激励视频未看完关闭，不发放奖励");
					AdMgr.InvokeOnRewardClose();
				}
			}, (int code, string err) => {
				Debug.LogError("激励广告 错误 ： " + code + "  " + err);
				AdMgr.InvokeOnRewardError();
				Toast.MakeToast(new ToastObj() { text = "广告尚未准备好，请稍后再试！" });
			});
			rewardedVideoAd.Load();
			rewardedVideoAd.Show();
		}

		#endregion

		#region 其它

		public void Share() {
		}

		public void AddCommonUse() {
			Debug.Log("调用TT.AddCommonUse");
		}

		public void CheckCommonUse() {
			Debug.Log("调用TT.CheckCommonUse");
		}

		public override void AddShortcut() {
			Debug.Log("调用TT.AddShortcut");
#if UNITY_EDITOR
			Toast.ShowToast("编辑器模式：添加到桌面", ToastLength.LENGTH_SHORT);
			return;
#endif
#if UNITY_WEBGL && WEB_TT
			TT.AddShortcut((bool install) => { Debug.Log("调用TT.AddShortcut结果" + install); });
#endif
		}

		public override void CheckShortcut(Action<bool> onResult = null) {
			Debug.Log("调用TT.CheckShortcut");
#if UNITY_EDITOR
			onResult?.Invoke(false);
			return;
#endif
#if UNITY_WEBGL && WEB_TT
			TT.CheckShortcut((bool install) => {
				Debug.Log("调用当前桌面是否添加icon结果" + install);
				onResult?.Invoke(install);
			});
#else
			onResult?.Invoke(false);
#endif
		}

		public void GetSystemInfo() {
			TTSystemInfo tTSystemInfo = TT.GetSystemInfo();
			Debug.Log("TT.GetSystemInfoSync" + JsonUtility.ToJson(tTSystemInfo));
		}

		public void GetAppInfo() {
		}

		/// <summary>直流和复访问都走此逻辑，根据返回的 feedEnterIn 区分</summary>
		void GetLaunchInfoAndCheckSession() {
			LaunchOption launchOption = TT.GetLaunchOptionsSync();
			launchOption.Query.TryGetValue("feed_game_content_id", out string feed_game_content_id);
			if (!string.IsNullOrEmpty(launchOption.Scene) && launchOption.Scene.Contains("3041")) {
				GameLiveIn = true;

				TT.OnFeedStatusChange((OnFeedStatusChangeResult res) => {
					switch (res.Type) {
						case FeedStatusEnum.FeedEnter:
							Debug.Log("触发从Feed流进入小游戏事件回调");
							break;
						case FeedStatusEnum.FeedExit:
							Debug.Log("触发从小游戏退回到Feed流事件回调");
							break;
						default:
							Debug.Log("触发Feed流状态变化事件回调" + res.Type);
							break;
					}
				});
				if (Array.Exists(customFeedIdArr, item => item == feed_game_content_id)) {
					FeedEnterIn = true;
				}
			}
			TT.CheckSession(
				successCallback: () => {
					Debug.Log("session 未过期");
					OnCheckSessionResult();
				},
				failedCallback: (errMsg) => {
					Debug.LogWarning("session 查询失败回调" + errMsg + "重新登录");
					this.TTLogin((res) => {
						if (res != 1) return;
						OnCheckSessionResult();
					});
				}
			);
		}

		private void OnCheckSessionResult() {
			// 查询用户直玩订阅的授权情况
			JsonData checkFeedParam = new JsonData();
			checkFeedParam["type"] = "play";
			checkFeedParam["scene"] = sceneId;
			CheckFeedSub(sceneId, (int _resCode) => {
				switch (_resCode) {
					case 0:
						Debug.Log("用户未订阅");
						break;
					case 1:
						Debug.Log("用户已订阅");
						break;
					default:
						Debug.Log("查询用户订阅状态失败");
						break;
				}
			});

			if (GameLiveIn) {
				//直流进入直接进入游戏
				OnFeedDirectEnterGame?.Invoke();
				JsonData param = new JsonData();
				int id = 7001;
				long time = 100;
				param["sceneId"] = id;
				param["costTime"] = time;
				TT.ReportScene(param, (res) => {
					Debug.Log("上报场景成功回调" + res);
				}, (code, err) => {
					Debug.LogWarning($"上报场景失败回调: {code} {err}");
				});
				// 获取游戏是否直玩就绪状态数据
				GetFeedDataParam getFeedParam = new GetFeedDataParam {
					Scene = sceneId,
					ContentID = feedGameIdArr[0],
					Complete = () => {
						if (!FeedEnterIn) {
							Debug.Log("游戏直玩就绪状态回调，当前用户未订阅，且未从feed流进入，建议在此处引导用户订阅或进入feed流");
							// SettingMgr.Instance.showModel({
							//     title: '体力恢复',
							//     btnNo: '继续游戏',
							//     btnYes: '已知晓',
							//     context: '体力已恢复'
							// });
						}
					},
					Success = (res) => {
						Debug.Log("获取游戏直玩就绪状态回调 " + res?.ToString() ?? "null");
					},
					Fail = (ErrorInfo) => { Debug.LogWarning($"[TTSdk] GetFeedData fail: {ErrorInfo.ErrorCode} {ErrorInfo.ErrMsg}"); },
				};
				TT.GetFeedData(getFeedParam);
			}
			StoreFeedData();
		}

		public static void StoreFeedData() {
			DateTimeOffset currentTime = DateTimeOffset.UtcNow;
			long milliseconds = currentTime.ToUnixTimeMilliseconds();
			string lastFeedTime = PlayerPrefs.GetString(TTLastFeedTimeKey, milliseconds.ToString());
			long feedTime = 10 * 1000;
			long timeStamp = long.Parse(lastFeedTime);
			if (timeStamp <= milliseconds) {
				timeStamp = milliseconds + feedTime;
			}
			PlayerPrefs.SetString(TTLastFeedTimeKey, $"{timeStamp}");
			StoreFeedDataParam storeFeedData = new StoreFeedDataParam() {
				Scene = TTSdk.sceneId,
				ContentID = feedGameIdArr[0],
				LeftValue = "timeStampMs",
				Operator = ">=",
				RightValue = timeStamp.ToString(),
				Status = 1,
				Extra = "ExtraInfo",
				Success = (res) => {
					Debug.Log($"StoreFeedData success.");
				},
				Complete = () => {
					Debug.Log("storeFeedData complete");
				},
				Fail = (res) => {
					Debug.Log("storeFeedData Fail" + res);
				}
			};
			TT.StoreFeedData(storeFeedData);
		}

		public override void Vibrate(long milliseconds = 0) {
			base.Vibrate(milliseconds);
			if (milliseconds > 1000) {
				VibrateLong();
			}
			else {
				VibrateShort();
			}
		}

		public void VibrateShort() {
#if UNITY_EDITOR
			Debug.Log("编辑器震动");
			return;
#endif
			TT.VibrateShort(new VibrateShortParam() {
				Success = (res) => {
					Debug.Log("TT.VibrateShort Success");
				},
				Fail = (errInfo) => {
					Debug.Log($"TT.VibrateShort Fail, {errInfo.ToString()}");
				},
				Complete = () => {
					Debug.Log("TT.VibrateShort Complete");
				}
			});
		}

		public void VibrateLong() {
			TT.VibrateLong(new VibrateLongParam() {
				Success = (res) => {
					Debug.Log("TT.VibrateLong Success");
				},
				Fail = (errInfo) => {
					Debug.Log($"TT.VibrateLong Fail, {errInfo.ToString()}");
				},
				Complete = () => {
					Debug.Log("TT.VibrateLong Complete");
				}
			});
		}

		/// <summary>
		/// 请求 feed 订阅（适用于 Unity），用户自定义参数为 sceneId 和 callback
		/// 内部构造 JsonData 参数，传递给原生方法
		/// </summary>
		/// <param name="sceneId">场景ID</param>
		/// <param name="callback">回调, int: 0成功, -1失败</param>
		public static void RequestFeedSubscribe(int sceneId, Action<int> callback) {
#if UNITY_EDITOR
			Debug.Log("编辑器不支持 RequestFeedSubscribe，跳过");
			callback?.Invoke(-1);
			return;
#endif
#if UNITY_WEBGL && WEB_TT
			JsonData optionJson = new JsonData();
			optionJson["type"] = "play";

			bool allScene = false; // 可在此处自定义处理
			if (allScene) {
				optionJson["allScene"] = true;
			}
			else {
				optionJson["scene"] = sceneId;
				JsonData contentIdArrJson = new JsonData();
				foreach (var id in feedGameIdArr) {
					contentIdArrJson.Add(id);
				}
				optionJson["contentIDs"] = contentIdArrJson;
			}
			Action<JsonData> callBackSuccess = (res) => {
				if ((bool)res["success"] == true) {
					callback?.Invoke(1);
				}
				else {
					callback?.Invoke(0);
				}

			};
			Action<int, string> callBackFail = (errCode, errMsg) => {
				Debug.LogWarning($"请求 feed 订阅失败: {errCode} {errMsg}");
				switch (errCode) {
					case 10301:
						Toast.MakeToast(new ToastObj() {
							text = "请检查通知设置",
							pos = ToastPos.CENTER,
							length = ToastLength.LENGTH_SHORT
						});
						break;
					case 21100:
						Toast.MakeToast(new ToastObj() {
							text = "请检查App版本和通知设置",
							pos = ToastPos.CENTER,
							length = ToastLength.LENGTH_SHORT
						});
						break;
					case 21101:
						Toast.MakeToast(new ToastObj() {
							text = "该游戏当前未开通订阅权限",
							pos = ToastPos.CENTER,
							length = ToastLength.LENGTH_SHORT
						});
						break;
					case 10601:
						Toast.MakeToast(new ToastObj() {
							text = "订阅失败:未登录",
							pos = ToastPos.CENTER,
							length = ToastLength.LENGTH_SHORT
						});
						break;
					case 20001:
						// Toast.MakeToast(new ToastObj() {
						// 	text = "开发者传参错误",
						// 	pos = ToastPos.CENTER,
						// 	length = ToastLength.LENGTH_SHORT
						// });
						break;
					case 21102:
						Toast.MakeToast(new ToastObj() {
							text = "网络异常，请检查网络后重试",
							pos = ToastPos.CENTER,
							length = ToastLength.LENGTH_SHORT
						});
						break;
					case 21103:
						Toast.MakeToast(new ToastObj() {
							text = "网络请求失败",
							pos = ToastPos.CENTER,
							length = ToastLength.LENGTH_SHORT
						});
						break;
					case 21104:
						Toast.MakeToast(new ToastObj() {
							text = "弹窗跳转失败",
							pos = ToastPos.CENTER,
							length = ToastLength.LENGTH_SHORT
						});
						break;
					case 21105:
						Toast.MakeToast(new ToastObj() {
							text = "请求过于频繁,请稍后再试",
							pos = ToastPos.CENTER,
							length = ToastLength.LENGTH_SHORT
						});
						break;
					default:
						Toast.MakeToast(new ToastObj() {
							text = $"订阅失败",
							pos = ToastPos.CENTER,
							length = ToastLength.LENGTH_SHORT
						});
						break;
				}
				callback?.Invoke(-1);
			};
			TT.RequestFeedSubscribe(optionJson, callBackSuccess, callBackFail);
#endif
		}

		public static void CheckFeedSub(int sceneId, Action<int> callback) {
#if UNITY_EDITOR
			// Feed 订阅依赖 UNBridge，仅抖音宿主支持，Editor 会抛 NotSupportedException
			Debug.Log("编辑器不支持 CheckFeedSubscribeStatus，跳过");
			callback?.Invoke(-1);
			return;
#endif
#if UNITY_WEBGL && WEB_TT
			JsonData optionJson = new JsonData();
			optionJson["type"] = "play";
			bool allScene = false; // 可在此处自定义处理
			if (allScene) {
				optionJson["allScene"] = true;
			}
			else {
				optionJson["scene"] = sceneId;
			}
			TT.CheckFeedSubscribeStatus(
				param: optionJson,
				success: (res) => {
					if (res["status"].ToString().Equals("true", StringComparison.OrdinalIgnoreCase)) {
						callback?.Invoke(1);
					}
					else {
						callback?.Invoke(0);
						Debug.Log(res["errMsg"]);
					}
				},
			 	failed: (errCode, errMsg) => {
					 callback?.Invoke(-1);
					 Debug.LogWarning($"查询用户订阅状态失败: {errCode} {errMsg}");
				 }
			);
#endif
		}

		#endregion

#endif
	}
}