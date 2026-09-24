using System.Runtime.InteropServices;
using UnityEngine;
namespace HWWASM {
    public class CustomNativeAdHandler : MonoBehaviour {
#if WEB_HUAWEI && WEB_TEST
        #region Instance
        private static CustomNativeAdHandler _instance = null;

        public static CustomNativeAdHandler Instance {
            get {
                if (_instance == null) {
                    _instance = new GameObject(
                        "CustomNativeAdHandler"
                    ).AddComponent<CustomNativeAdHandler>();
                    DontDestroyOnLoad(_instance.gameObject);
                }
                return _instance;
            }
        }

        protected void OnDestroy() {
            _instance = null;
        }
        #endregion
        #region C# 调用 JS 方法
#if UNITY_WEBGL  && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void QG_CreateNativeAd(string objname, string adUnitId, string callbackId);

        [DllImport("__Internal")]
        private static extern void QG_CustomNativeAdLoad();

        [DllImport("__Internal")]
        private static extern void QG_CustomNativeAdOnLoadError();

        [DllImport("__Internal")]
        private static extern void QG_CustomNativeAdOnLoad();

        [DllImport("__Internal")]
        private static extern void QG_CustomNativeAdOnNativeShow(string adUnitId);

        [DllImport("__Internal")]
        private static extern void QG_CustomNativeAdOnNativeClick(string adUnitId);

        // [DllImport("__Internal")]
        // private static extern void QG_QG_OnNativeDownload(string adUnitId);
        [DllImport("__Internal")]
        private static extern void QG_CustomNativeAdOnErrorCallback(string taskId);

        [DllImport("__Internal")]
        private static extern void QG_CustomNativeAdOnLoadCallback(string taskId);

        [DllImport("__Internal")]
        private static extern void QG_CustomNativeAdOffLoadCallback(string taskId);

        [DllImport("__Internal")]
        private static extern void QG_CustomNativeAdOnCloseCallback(string taskId);

        [DllImport("__Internal")]
        private static extern void QG_CustomNativeAdOffCloseCallback(string taskId);

#else
        private static void QG_CreateNativeAd(string objname, string adUnitId, string callbackId) {
        }

        private static void QG_CustomNativeAdLoad() {
        }

        private static void QG_CustomNativeAdOnLoadError() {
        }

        private static void QG_CustomNativeAdOnLoad() {
        }

        private static void QG_CustomNativeAdOnNativeShow(string adUnitId) {
        }

        private static void QG_CustomNativeAdOnNativeClick(string adUnitId) {
        }
        // private static void QG_CustomNativeAdOnNativeDownload(string adUnitId){
        // }

        private static void QG_CustomNativeAdOnErrorCallback(string taskId) {
        }

        private static void QG_CustomNativeAdOnLoadCallback(string taskId) {
        }

        private static void QG_CustomNativeAdOffLoadCallback(string taskId) {
        }

        private static void QG_CustomNativeAdOnCloseCallback(string taskId) {
        }

        private static void QG_CustomNativeAdOffCloseCallback(string taskId) {
        }
#endif
        #endregion

        public void CreateNativeAd(string objname, string adUnitId, string callbackId) {
            QG_CreateNativeAd(objname, adUnitId, callbackId);
        }
        public void CustomNativeAdLoad() {
            QG_CustomNativeAdLoad();
        }
        public void CustomNativeAdOnLoadError() {
            QG_CustomNativeAdOnLoadError();
        }
        public void CustomNativeAdOnLoad() {
            QG_CustomNativeAdOnLoad();
        }
        public void CustomNativeAdOnNativeClick(string adUnitId) {
            QG_CustomNativeAdOnNativeClick(adUnitId);
        }
        public void CustomNativeAdOnNativeShow(string adUnitId) {
            QG_CustomNativeAdOnNativeShow(adUnitId);
        }
        // public void CustomNativeAdOnNativeDownload(string adUnitId) {
        // QG_CustomNativeAdOnNativeDownload(adUnitId);
        // }

        // public void CustomNativeAdDestroy(CustomNativeAd customNativeAd) {
        // QG_CustomNativeAdDestroy(customNativeAd.taskId);
        //     CustomNativeAdCallBack.RemoveCallback(customNativeAd);
        // }

        #region  废弃方案
        // public void CustomNativeAdOnErrorCallback(CustomNativeAd customNativeAd) {
        //     QG_CustomNativeAdOnErrorCallback(customNativeAd.taskId);
        //     CustomNativeAdCallBack<CustomNativeAdCallbackResult>.AddCallback(customNativeAd);
        // }

        // public void CustomNativeAdOffErrorCallback(CustomNativeAd customNativeAd) {
        //     QG_CustomNativeAdOffCloseCallback(customNativeAd.taskId);
        //     if (customNativeAd.NoCallback()) {
        //         CustomNativeAdCallBack<CustomNativeAdCallbackResult>.RemoveCallback(customNativeAd);
        //     }
        // }

        // public void CustomNativeAdOnLoadCallback(CustomNativeAd customNativeAd) {
        //     QG_CustomNativeAdOnLoadCallback(customNativeAd.taskId);
        //     CustomNativeAdCallBack<CustomNativeAdCallbackResult>.AddCallback(customNativeAd);
        // }

        // public void CustomNativeAdOffLoadCallback(CustomNativeAd customNativeAd) {
        //     QG_CustomNativeAdOffLoadCallback(customNativeAd.taskId);
        //     if (customNativeAd.NoCallback()) {
        //         CustomNativeAdCallBack<CustomNativeAdCallbackResult>.RemoveCallback(customNativeAd);
        //     }
        // }

        // public void CustomNativeAdOnCloseCallback(CustomNativeAd customNativeAd) {
        //     QG_CustomNativeAdOnCloseCallback(customNativeAd.taskId);
        //     CustomNativeAdCallBack<CustomNativeAdCallbackResult> < CustomNativeAdCallbackResult >.AddCallback(customNativeAd);
        // }

        // public void CustomNativeAdOffCloseCallback(CustomNativeAd customNativeAd) {
        //     QG_CustomNativeAdOffCloseCallback(customNativeAd.taskId);
        //     if (customNativeAd.NoCallback()) {
        //         CustomNativeAdCallBack<CustomNativeAdCallbackResult>.RemoveCallback(customNativeAd);
        //     }
        // }
        #endregion
#endif
    }
}