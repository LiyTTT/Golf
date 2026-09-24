using System.Collections;
using System.Collections.Generic;
using LBT.AdFrame;
using UnityEngine;

public class LoopBannerCancel : MonoBehaviour {
    void Start() {
        if (AdMgr.HasLoopBanner) {
            AdMgr.Instance.CancelLoopBanner();
        }
        else {
            Debug.Log("已经停止了Loop Banner");
        }
    }
}