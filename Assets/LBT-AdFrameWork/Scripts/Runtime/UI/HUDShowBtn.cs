using System.Collections;
using System.Collections.Generic;
using LBT.AdFrame;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class HUDShowBtn : MonoBehaviour {
	// public string title;
	// public string content;
	// public bool btnShow;
	// public bool closeBtnEnable;
	// public bool closeEnable;
	// public string cancelText;
	// public string confirmText;
	public UnityEvent rewardEvent;
	private Button btn;
	private HUDWnd hudwnd;
	void Start() {
		btn = GetComponent<Button>();
		if (btn != null) {
			HUDMessage message = new HUDMessage() {
				Title = "提示",
				Content = "要观看视频解锁角色吗",
				BtnShow = true,
				CloseBtnEnable = false,
				CloseEnable = true,
				CancelText = "取消",
				ConfirmText = "观看",
				Scale = Scale.Middle,
				ConfirmAction = () => {
					if (rewardEvent == null) return;
					AdMgr.Instance.ShowReward(
							() => {
								rewardEvent?.Invoke();
							});
				},
				CancelAction = () => {
					hudwnd.CloseWnd();
					Debug.Log("取消观看视频");
				}
			};
			btn.onClick.AddListener(() => {
				hudwnd = HUDMgr.ShowHUD(message);
			});
		}
	}
}
