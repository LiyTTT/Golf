using System.Collections;
using System.Collections.Generic;
using LBT.AdFrame;
using UnityEngine;
using UnityEngine.UI;

public class TreasureBtn : MonoBehaviour
{
    private Button btn;
    void Start()
    {
        btn = GetComponent<Button>();
        if (btn != null)
        {
            if (AdMgr.Instance.CanShowTreasure())
            {
                btn.onClick.AddListener(() => TreasureWnd.Open());
            }
        }
    }
}
