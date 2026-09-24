using System.Collections;
using System.Collections.Generic;
using LBT.AdFrame;
using UnityEngine;

public class LoopBannerStarter : MonoBehaviour {
    void Start() {
        if (!AdMgr.HasLoopBanner) {
            AdMgr.Instance.LoopBanner();
        }
        else {
            Debug.Log("已经启动Loop Banner了");
        }
    }
}