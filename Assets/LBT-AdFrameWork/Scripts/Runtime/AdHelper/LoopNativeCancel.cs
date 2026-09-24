using System.Collections;
using System.Collections.Generic;
using LBT.AdFrame;
using UnityEngine;

public class LoopNativeCancel : MonoBehaviour {
    void Start() {
        if (AdMgr.HasLoopNative) {
            AdMgr.Instance.CancelLoopNative();
        }
        else {
            Debug.Log("已经停止了Loop Native");
        }
    }
}