// =========================================
// 
// @Author: 安醉LC
// @CreatTime: 2026-01-14 周三
// @Description: 
// =========================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using LBT.AdFrame;

#if UNITY_WEBGL && WEB_BLIBLI 
using LitJson;
using WeChatWASM;
#endif

namespace LBT.AdFrame {
    public class BlibliSdk : BaseSdk {
#if UNITY_WEBGL && WEB_BLIBLI
        static private WXBannerAd _bannerAd;
        static private WXCustomAd _nativeAd;
        static private WXInterstitialAd _interstitialAd;
        static private WXRewardedVideoAd _rewardedVideoAd;

        private bool _isBannerShow = false;
        private bool _isNativeShow = false;
        private bool _isRewardLoaded = false;
        private Action<WXRewardedVideoAdOnCloseResponse> rewardAction;

  
        public override void OnInit(AdParam _param) {
            base.OnInit(_param);
              WX.InitSDK(
                (code) => {
                    Debug.Log("InitSDK: " + code);

                    //CreateNativeAd(NativeType.Pause);
                    CreateVideoAd();

                    // WxSdk.ShareToFriend();
                }
            );
        }

        #region Banner广告
        public void CreateBannerAd() {
            _bannerAd = WX.CreateFixedBottomMiddleBannerAd(curBannerId, 30, 200);
            _bannerAd.OnLoad(
                (res) => {
                    Debug.Log("BannerAd OnLoad Result:" + JsonUtility.ToJson(res));
                }
            );
            _bannerAd.OnError(
                (res) => {
                    Debug.Log("BannerAd onError Result:" + JsonUtility.ToJson(res));
                }
            );
            _bannerAd.OnResize(
                (res) => {
                    Debug.Log("BannerAd onResize Result:" + JsonUtility.ToJson(res));
                }
            );
        }

        // 切换广告显示状态
        public override void ShowBannerAd() {
            if (_isBannerShow) {
                // 隐藏广告
                _bannerAd.Hide();
            }
            else {
                // 展示广告
                _bannerAd.Show();
            }
        }

        // 销毁广告
        private void DestroyBannerAd() {
            _bannerAd.Destroy();
        }

        private void OnBannerAdDestroy() {
            _bannerAd.Destroy();
        }
        #endregion

        #region 原生广告
        public void CreateNativeAd(NativeType _nativeType) {
            base.ShowNativeAd(_nativeType);
           
        }

        private void ShowNativeAd(NativeType _nativeType) {

        }

        // 销毁广告
        private void DestroyNativeAd() {
            _nativeAd.Destroy();
        }

        private void OnNativeAdDestroy() {
            _nativeAd.Destroy();
        }
        #endregion

        #region 插屏广告
        public void CreateInterstitialAd() {
            // 创建插屏广告
            _interstitialAd = WX.CreateInterstitialAd(
                new WXCreateInterstitialAdParam() {
                    // adUnitId 请填写自己的广告位 ID
                    adUnitId = curInsertId
                }
            );

            _interstitialAd.OnLoad(
                (res) => {
                    Debug.Log("InterstitialAd OnLoad Result:" + JsonUtility.ToJson(res));
                }
            );
            _interstitialAd.OnError(
                (res) => {
                    Debug.Log("InterstitialAd onError Result:" + JsonUtility.ToJson(res));
                }
            );
            _interstitialAd.OnClose(() => {
                Debug.Log("InterstitialAd onClose");
            });
            // 预加载广告
            _interstitialAd.Load();
        }

        public override void ShowInsertAd() {
            base.ShowInsertAd();
            //_interstitialAd.Show();
        }

        // 销毁广告
        private void DestroyInterstitialAd() {
            _interstitialAd.Destroy();
        }

        private void OnInterstitialAdDestroy() {
            _interstitialAd.Destroy();
        }
        #endregion

        #region 激励视频广告
        public override void CreateVideoAd() {
            base.CreateVideoAd();

            Debug.Log("加载视频广告");
            Debug.Log("激励视频ID：" + RewardVideoId);
#if UNITY_EDITOR
            return;
#endif
            // 创建激励视频广告组件
            _rewardedVideoAd = WX.CreateRewardedVideoAd(
                new WXCreateRewardedVideoAdParam() {
                    // adUnitId 请填写自己的广告位 ID
                    adUnitId = RewardVideoId
                }
            );

            _rewardedVideoAd.OnLoad(
                (res) => {
                    _isRewardLoaded = true;
                    Debug.Log("RewardedVideoAd OnLoad Result:" + JsonUtility.ToJson(res));
                }
            );
            _rewardedVideoAd.OnError(
                (res) => {
                    Debug.Log("RewardedVideoAd onError Result:" + JsonUtility.ToJson(res));
                    _rewardedVideoAd.Load();
                    HUDMgr.ShowHUD(new HUDMessage("提示", "加载激励视频失败！"));
                }
            );
            _rewardedVideoAd.Load();
        }

        public override void Reward(System.Action _rewardSuccess = null) {
#if UNITY_EDITOR || WEBGL_TEST
            Debug.Log("编辑器直接奖励");
            _rewardSuccess?.Invoke();
            return;
#endif

#if UNITY_WEBGL && WEB_BLIBLI && !WEBGL_TEST

            if (!_isRewardLoaded) {
                _rewardedVideoAd.Load();
                HUDMgr.ShowHUD(new HUDMessage("提示", "暂无广告，请稍后重试！"));
                return;
            }
            _rewardedVideoAd.OffClose(rewardAction);

            rewardAction = (res) => {
                Debug.Log("RewardedVideoAd onClose Result:" + JsonUtility.ToJson(res));

                if (res.isEnded) {
                    _rewardSuccess?.Invoke();
                }
                // else {
                //     _rewardFailed?.Invoke();
                // }
                _isRewardLoaded = false;
                _rewardedVideoAd.Load();
            };

            _rewardedVideoAd.OnClose(rewardAction);
            _rewardedVideoAd.Show();
#endif
        }

        // 展示广告
        private void ShowRewardAd() {
            _rewardedVideoAd?.Show();
        }

        // 销毁广告
        private void DestroyRewardAd() {
            _rewardedVideoAd?.Destroy();
        }

        private void OnDestroy() {
            _rewardedVideoAd?.Destroy();
        }
        #endregion

        #region 其它
#if UNITY_WEBGL && WEB_BLIBLI && !WEBGL_TEST
        public void Share() {
        }

        public void AddCommonUse() {
        }

        public void CheckCommonUse() {
        }

        public void AddShortcut() {
        }

        public void CheckShortcut() {
        }

        public void GetSystemInfo() {
        }
#endif


        public void VibrateShort() {

        }
        #endregion
#endif
    }
}