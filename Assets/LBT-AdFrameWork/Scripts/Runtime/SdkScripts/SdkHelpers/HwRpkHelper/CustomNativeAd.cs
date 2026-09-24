using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

namespace HWWASM {
    [Preserve]
    [Serializable]
    public class CustomNativeAd : MonoBehaviour {
#if WEB_HUAWEI && WEB_TEST
        public string taskId;

        static int i = 0;
        public static CustomNativeAd Instance;
        /// <summary>
        /// 监听 CustomNativeAd 广告加载事件。
        /// </summary>
        public Action<CustomNativeAdSuccessCallbackResult> OnLoadCallback = null;

        /// <summary>
        /// 监听 CustomNativeAd 广告错误事件。
        /// </summary>
        public Action<CustomNativeAdErrorCallbackResult> OnErrorCallbak = null;

        /// <summary>
        /// 监听 CustomNativeAd 广告关闭事件。
        /// </summary>
        public Action OnCloseCallback = null;

        /// <summary>
        /// 监听 CustomNativeAd 广告尺寸变化事件（华为暂未实现功能）。
        /// </summary>
        public Action OnResizeCallback = null;

        public bool NoCallback() {
            return OnLoadCallback == null && OnErrorCallbak == null && OnCloseCallback == null &&
                   OnResizeCallback == null;
        }

        /// <summary>
        /// 加载展示Native广告，出错的时候回调 onError，分为加载和展示两个阶段，加载成功回调onLoad。
        /// </summary>
        public void Show() {
            // QGSDKManagerHandler.Instance.BannerAdShow(taskId);
        }

        /// <summary>
        /// 隐藏 CustomNativeAd 广告。
        /// </summary>
        public void Hide() {
            // QGSDKManagerHandler.Instance.BannerAdHide(taskId);
        }

        /// <summary>
        /// 销毁 CustomNativeAd 广告。
        /// </summary>
        public void Destroy() {
            // QGSDKManagerHandler.Instance.BannerAdDestroy(this);
        }

        public void OnClick(string _adUnitId) {
            CustomNativeAdHandler.Instance.CustomNativeAdOnNativeClick(_adUnitId);
        }

        /// <summary>
        /// 监听 banner 广告错误事件。
        /// </summary>
        /// <param name="callback"></param>
        public void OnError(Action<CustomNativeAdErrorCallbackResult> callback) {
            this.OnErrorCallbak = callback;
            // QGSDKManagerHandler.Instance.BannerAdOnErrorCallback(this);
            CustomNativeAdHandler.Instance.CustomNativeAdOnLoadError();

        }

        /// <summary>
        /// 移除 banner 广告错误监听。
        /// </summary>
        public void OffError() {
            this.OnErrorCallbak = null;
            // QGSDKManagerHandler.Instance.BannerAdOffErrorCallback(this);
        }


        public void Load() {
            CustomNativeAdHandler.Instance.CustomNativeAdLoad();
        }

        public void Show(string _adUnitId) {
            CustomNativeAdHandler.Instance.CustomNativeAdOnNativeShow(_adUnitId);
        }
        public void Click(string _adUnitId) {
            CustomNativeAdHandler.Instance.CustomNativeAdOnNativeClick(_adUnitId);
        }


        /// <summary>
        /// 监听 banner 广告加载事件。
        /// </summary>
        /// <param name="callback"></param>
        public void OnLoad(Action<CustomNativeAdSuccessCallbackResult> callback) {
            if (callback == null) {
                return;
            }
            this.OnLoadCallback = callback;
            if (OnLoadCallback.GetInvocationList().Length == 1) {
                CustomNativeAdHandler.Instance.CustomNativeAdOnLoad();
            }
        }

        /// <summary>
        /// 移除 banner 广告加载事件
        /// </summary>
        public void OffLoad() {
            this.OnLoadCallback = null;
        }

        /// <summary>
        /// 监听 banner 广告关闭事件。
        /// </summary>
        /// <param name="callback"></param>
        public void OnClose(Action callback) {
            this.OnCloseCallback = callback;
        }

        /// <summary>
        /// 移除 banner 广告关闭事件。
        /// </summary>
        public void OffClose() {
            this.OnCloseCallback = null;
        }

        /// <summary>
        /// 监听 banner 广告尺寸变化事件（华为暂未实现功能）。
        /// </summary>
        /// <param name="callback"></param>
        public void OnResize(Action callback) {
        }

        /// <summary>
        /// 移除 banner 广告尺寸变化事件 （华为暂未实现功能）。
        /// </summary>
        public void OffResize() {
        }

        #region JS 回调
        private void _onCreateNativeAd(string res) {
            CustomNativeAdCallBack<CustomNativeAdCallbackResult>.OnCallback(res);
        }

        private void _onLoadErrorCallback(string res) {
            if (CustomNativeAd.Instance != null) {
                CustomNativeAdErrorCallbackResult loadErrorStatus = JsonUtility.FromJson<CustomNativeAdErrorCallbackResult>(res);
                CustomNativeAd.Instance.OnErrorCallbak?.Invoke(loadErrorStatus);
            }
        }

        private void _onLoadSuccCallback(string res) {
            if (CustomNativeAd.Instance != null) {
                CustomNativeAdSuccessCallbackResult successStatus = JsonUtility.FromJson<CustomNativeAdSuccessCallbackResult>(res);
                CustomNativeAd.Instance.OnLoadCallback?.Invoke(successStatus);
            }
        }
        #endregion
        public static CustomNativeAd Create(string adUnitId, Action<CustomNativeAdCallbackResult> success, Action<CustomNativeAdCallbackResult> fail, Action complete) {
            string objName = "NativeAd" + (i++);
            Instance = new GameObject(objName).AddComponent<CustomNativeAd>();
            DontDestroyOnLoad(Instance.gameObject);
            string callbackId = CustomNativeAdCallBack<CustomNativeAdCallbackResult>.AddCallback(success, fail, complete);
            CustomNativeAdHandler.Instance.CreateNativeAd(objName, adUnitId, callbackId);
            return Instance;
        }
#endif
    }
    public enum CustomNativeAdCallbackType {
        SUCCESS = 0,
        FAIL = 1,
        COMPLETE = 2
    }
    [Preserve]
    public class CustomNativeAdCallbackResultBase {
        public string _callbackId = null;
        public CustomNativeAdCallbackType _callbackType = CustomNativeAdCallbackType.FAIL;
    }
    [Preserve]
    public class CustomNativeAdCallbackResult : CustomNativeAdCallbackResultBase {
        /// <summary>
        /// 返回状态码。
        /// </summary>
        public int code;
        /// <summary>
        /// 返回的消息内容。
        /// </summary>
        public string msg;
    }
    public class CustomNativeAdErrorCallbackResult : CustomNativeAdCallbackResultBase {
        public int errCode;
        public string errMsg;
    }
    public class CustomNativeAdSuccessCallbackResult : CustomNativeAdCallbackResultBase {
        public List<CustomNativeAdItem> adList;
    }
    [System.Serializable]
    public class CustomNativeAdItem {
        public string adId;
        public string title;
        public string desc;
        public string source;
        public string icon;
        public List<string> imgUrlList;
        public List<string> videoUrlList;
        public List<string> videoRatio;
        public string logoUrl;
        public string clickBtnTxt;
        public int creativeType;
        public int interactionType;
    }
}

