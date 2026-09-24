using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LBT.AdFrame;

public class NativeOnEnable : MonoBehaviour
{
    [SerializeField] private NativeType nativeType = NativeType.Other;
    void OnEnable()
    {
        AdMgr.Instance.ShowNative(nativeType);
    }
}
