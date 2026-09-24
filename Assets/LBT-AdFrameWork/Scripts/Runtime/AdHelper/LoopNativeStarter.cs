using System.Collections;
using System.Collections.Generic;
using LBT.AdFrame;
using UnityEngine;

public class LoopNativeStarter : MonoBehaviour {
    void Start() {
        if (!AdMgr.HasLoopNative) {
            AdMgr.Instance.LoopNative();
        }
        else {
            Debug.Log("已经启动LoopNative了");
        }
    }
}