using System.Collections;
using System.Collections.Generic;
using LBT.AdFrame;
using UnityEngine;
using UnityEngine.UI;

public class NativeAdBtn : MonoBehaviour {
    private Button currentBtn;
    [SerializeField] private NativeType nativeType = NativeType.Other;
    void Start() {
        currentBtn = GetComponent<Button>();
        if (currentBtn != null) {
            currentBtn.onClick.AddListener(() => AdMgr.Instance.ShowNative(nativeType));
        }
    }
}