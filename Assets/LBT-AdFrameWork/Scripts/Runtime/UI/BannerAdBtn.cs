using System.Collections;
using System.Collections.Generic;
using LBT.AdFrame;
using UnityEngine;
using UnityEngine.UI;

public class BannerAdBtn : MonoBehaviour {
    private Button currentBtn;
    void Start() {
        currentBtn = GetComponent<Button>();
        if (currentBtn != null) {
            currentBtn.onClick.AddListener(() => AdMgr.Instance.ShowBanner());
        }
    }
}