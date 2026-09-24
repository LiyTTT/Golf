using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ActionMonoLife : MonoBehaviour {
    [SerializeField] private UnityEvent AwakeAction;
    [SerializeField] private UnityEvent OnEnableAction;
    [SerializeField] private UnityEvent StartAction;
    [SerializeField] private UnityEvent OnDisableAction;
    [SerializeField] private UnityEvent OnDestroyAction;

    private void Awake() {
        AwakeAction?.Invoke();
    }

    private void OnEnable() {
        OnEnableAction?.Invoke();
    }

    private void Start() {
        StartAction?.Invoke();
    }

    private void OnDisable() {
        OnDisableAction?.Invoke();
    }

    private void OnDestroy() {
        OnDestroyAction?.Invoke();
    }
}