using System;
using System.Collections.Generic;
using UnityEngine;

namespace HWWASM {
    public class CustomNativeAdCallBack<T> where T : CustomNativeAdCallbackResultBase {
#if WEB_HUAWEI && WEB_TEST
        public Action<T> successCallback = null;
        public Action<T> failCallback = null;
        public Action completeCallback = null;

        private static Dictionary<string, CustomNativeAdCallBack<T>> _callbackDict = new Dictionary<string, CustomNativeAdCallBack<T>>();
        public static string AddCallback(Action<T> successCallback, Action<T> failCallback, Action completeCallback) {
            CustomNativeAdCallBack<T> callback = new CustomNativeAdCallBack<T>();
            if (successCallback != null) {
                callback.successCallback += successCallback;
            }
            if (failCallback != null) {
                callback.failCallback += failCallback;
            }
            if (completeCallback != null) {
                callback.completeCallback += completeCallback;
            }
            string callbackId = Guid.NewGuid().ToString();
            _callbackDict.Add(callbackId, callback);
            return callbackId;
        }

        public static void OnCallback(string res) {
            T obj = JsonUtility.FromJson<T>(res);
            CustomNativeAdCallBack<T> callback = _callbackDict[obj._callbackId];
            switch (obj._callbackType) {
                case  CustomNativeAdCallbackType.SUCCESS:
                    if (callback.successCallback != null) {
                        callback.successCallback.Invoke(obj);
                        callback.successCallback = null;
                    }
                    break;
                case  CustomNativeAdCallbackType.FAIL:
                    if (callback.failCallback != null) {
                        callback.failCallback.Invoke(obj);
                        callback.failCallback = null;
                    }
                    break;
                case  CustomNativeAdCallbackType.COMPLETE:
                    if (callback.completeCallback != null) {
                        callback.completeCallback.Invoke();
                        callback.completeCallback = null;
                    }
                    _callbackDict.Remove(obj._callbackId);
                    break;
            }
        }
#endif
    }
}