using System.Collections;
using System.Collections.Generic;
using LBT.AdFrame;
using UnityEngine;
using UnityEngine.UI;

public class NativeAdToggle : MonoBehaviour {
    private Toggle btn;
    [SerializeField] private NativeType nativeType = NativeType.Other;
    void Start() {
        btn = GetComponent<Toggle>();
        if (btn != null) {
            btn.onValueChanged.AddListener(OnValueChange);
        }
    }

    private void OnValueChange(bool _changeValue) {
        if (_changeValue)
            AdMgr.Instance.ShowNative(nativeType);
    }
}