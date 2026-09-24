using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BtnClickSound : MonoBehaviour {
	private Button btn;
	void Start() {
		if (btn == null) btn = GetComponent<Button>();
		if (btn != null) btn.onClick.AddListener(OnClick);
	}
	private void OnClick() {
		LBT.Audio.AudioMgr.Instance.PlayFx("ButtonClick");
	}
}
