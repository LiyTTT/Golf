using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

#if UNITY_WEBGL && WEB_VIVO
using QGMiniGame;
#endif

namespace LBT.AdFrame {
	public class VivoRpkSdk : BaseSdk {

		public static bool IsBuyVolumeLaunch { get; private set; }
		public static string AdParams { get; private set; }
#if UNITY_WEBGL && WEB_VIVO
        public static QGBannerAd BannerAd;
        private QGRewardedVideoAd rewardedVideoAd = null;
        public override void OnInit(AdParam _param)
        {
            base.OnInit(_param);
            StartCoroutine(InitBuyVolumeCheckCoroutine());
        }
#if !UNITY_EDITOR
        // 你的 JS 交互方法（不变）
        [DllImport("__Internal")]
        private static extern string VIVO_GetEnterOptionsSync();
#else
        private static extern string VIVO_GetEnterOptionsSync(){
			return "";
		}
#endif
        // <summary>
        /// 协程方式：获取并判断买量
        /// </summary>
        public IEnumerator InitBuyVolumeCheckCoroutine()
        {
            IsBuyVolumeLaunch = false;
            AdParams = "";

            Debug.Log("开始获取 VIVO 买量启动参数...");

            // 等待一帧（确保 WebGL 环境已就绪）
            yield return null;

            string json = "";
            try
            {
                Debug.Log("开始启动");
                // 调用同步方法
                json = VIVO_GetEnterOptionsSync();
            }
            catch (Exception e)
            {
                Debug.LogError("获取参数异常：" + e);
                yield break;
            }

            // 等待结果返回后再执行后续逻辑
            yield return new WaitForEndOfFrame();

            if (string.IsNullOrEmpty(json))
            {
                Debug.LogWarning("qg.getEnterOptionsSync 不可用（版本<1105或非vivo）");
                yield break;
            }

            // 解析买量参数
            ParseEnterOptions(json);
        }

        // 解析买量逻辑（你的原逻辑，完全不变）
        private void ParseEnterOptions(string json)
        {
            EnterOptions opt = JsonUtility.FromJson<EnterOptions>(json);

            // 买量判断逻辑
            if (opt.type == 2)
            {
                IsBuyVolumeLaunch = true;
                Debug.Log("✅ 买量：广告直接拉起（type=2）");
            }
            else if (opt.query != null && opt.query.type == "ad")
            {
                IsBuyVolumeLaunch = true;
                Debug.Log("✅ 买量：vivo广告联盟（query.type=ad）");
            }
            else if (opt.query != null && opt.query.type == "ade")
            {
                IsBuyVolumeLaunch = true;
                Debug.Log("✅ 买量：外部买量渠道（query.type=ade）");
            }
            else
            {
                Debug.Log("❌ 非买量启动");
            }

            // 广告参数
            if (opt.query != null && !string.IsNullOrEmpty(opt.query.ad_params))
            {
                AdParams = WWW.UnEscapeURL(opt.query.ad_params);
                Debug.Log("ad_params：" + AdParams);
            }
        }

        // 数据结构（完全不变）
        [Serializable]
        public class EnterOptions
        {
            public int type;
            public QueryObj query;
        }

        [Serializable]
        public class QueryObj
        {
            public string type;
            public string ad_params;
        }
		#region Banner广告
        public override void ShowBannerAd()
        {
            base.ShowBannerAd();
            if (string.IsNullOrEmpty(BannerId))
            {
                Debug.Log("BannerId未设置");
                return;
            }
#if UNITY_EDITOR
            Debug.Log("当前为编辑器");
            return;
#endif
            PlatFormBannerAd(BannerId);
        }

        private void PlatFormBannerAd(string adId)
        {
            var qGCreateBannerAdParam = new QGCreateBannerAdParam();
            qGCreateBannerAdParam.posId = adId;
            var bannerAd = QG.CreateBannerAd(qGCreateBannerAdParam);
            BannerAd = bannerAd;
            Debug.Log("准备加载" + bannerAd);
            bannerAd.Show((msg) =>
            {
                Debug.Log("QG.bannerAd.Show success = " + JsonUtility.ToJson(msg));
                Debug.Log("显示Banner - 当前BannerId===" + BannerId);
            }, (msg) => { Debug.Log("QG.bannerAd.Show fail = " + msg.errMsg); });
        }
		#endregion

		#region 原生广告
        public override void ShowNativeAd(NativeType _nativeType)
        {
            base.ShowNativeAd(_nativeType);
            switch (_nativeType)
            {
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
            Debug.Log("请求调用" + _nativeType + "原生 - 当前NativeId===" + curNativeId);
#if UNITY_EDITOR
            Debug.Log("当前为编辑器");
            return;
#endif
            PlatFormNativeAd(curNativeId);
        }

        private void PlatFormNativeAd(string adId)
        {
            var qGCreateCustomAdParam = new QGCreateCustomAdParam();
            qGCreateCustomAdParam.posId = adId;

            if (isPortrait)
            {
                //获取屏幕宽高
                // 将 JSON 字符串转换为 Dictionary
                Style style = new Style();
                style.top = Screen.height / 3;
                style.left = 0;
                qGCreateCustomAdParam.style = style;
            }

            Debug.Log("创建原生模板广告开始运行");
            var customAd = QG.CreateCustomAd(qGCreateCustomAdParam);
            Debug.Log("创建原生模板广告开始结束");

            customAd.OnLoad(() =>
            {
                Debug.Log("QG.customAd.OnLoad success = ");
                customAd.Show(
                    (msg) =>
                    {
                        Debug.Log("QG.customAd.Show success = " + JsonUtility.ToJson(msg));
                        AdMgr.InvokeOnNativeShow();
                    },
                    (msg) => { Debug.Log("QG.customAd.Show fail = " + msg.errMsg); }
                );
            });
            // customAd.OnClick(() => { Debug.Log("QG.customAd.OnClick success "); });

            customAd.OnError((QGBaseResponse msg) =>
            {
                Debug.Log("QG.customAd.OnError success = " + JsonUtility.ToJson(msg));
                // ShowNativeAd(NativeType.Other);
            });
            customAd.OnHide(() => { Debug.Log("QG.customAd.OnHide success "); });
        }
		#endregion

		#region 激励视频广告
        public override void CreateVideoAd()
        {
            base.CreateVideoAd();

            Debug.Log("激励视频ID：" + RewardVideoId);
#if UNITY_EDITOR
            return;
#else
            rewardedVideoAd = QG.CreateRewardedVideoAd(new QGCommonAdParam()
            {
                posId = RewardVideoId
            });
            rewardedVideoAd.Load();
            rewardedVideoAd.OnLoad(() => { m_loadRewardVideoAdSuccess = true; });
            rewardedVideoAd.OnError((QGBaseResponse msg) =>
            {
                m_loadRewardVideoAdSuccess = false;
                HUDMgr.ShowHUD(new HUDMessage("提示", "初始化激励视频失败！"));
                Debug.Log("QG.rewardedVideoAd.OnError success 0 = " + JsonUtility.ToJson(msg));
            });
#endif
        }
        public void ShowRewardVideoAd(Action<QGRewardedVideoResponse> response)
        {
            if (m_loadRewardVideoAdSuccess)
            {
                m_loadRewardVideoAdSuccess = false;
                rewardedVideoAd.Show(
                    (msg) => { Debug.Log("QG.rewardedVideoAd.Show success  = " + JsonUtility.ToJson(msg)); },
                    (msg) => { Debug.Log("QG.rewardedVideoAd.Show fail = " + msg.errMsg); }
                );
                rewardedVideoAd.OnClose(response);
            }
            else
            {
                CreateVideoAd();
            }
        }
        public override void Reward(Action _rewardSuccess = null)        {
            base.Reward(_rewardSuccess);
#if UNITY_EDITOR
            Debug.Log("编辑器直接奖励");
            _rewardSuccess?.Invoke();
            return;
#endif
            ShowRewardVideoAd((msg) =>
            {
                Debug.Log("激励视频关闭===" + JsonUtility.ToJson(msg));
                CreateVideoAd();
                if (msg.isEnded)
                {
                    AdMgr.InvokeOnRewardFinish();
                    _rewardSuccess?.Invoke();
                }
            });
        }
		#endregion
#endif
	}
}