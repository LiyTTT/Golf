using System;
using LBT.AdFrame;
using UnityEngine;
using UnityEngine.UI;
#if UNITY_WEBGL && WEB_WEIXIN
using WeChatWASM;
#endif
#if UNITY_WEBGL && WEB_TT
using TTSDK;
using TTSDK.UNBridgeLib.LitJson;
using System.Collections.Generic;
#endif
public class ShareBtn : MonoBehaviour {
	public static event Action ShareSuccessEvent;
	private const string ShareDateKey = "ShareLastDate";

	/// <summary>
	/// 检查今天是否已经分享过（基于日期，12点刷新）
	/// </summary>
	private bool HasSharedToday() {
		string lastShareDate = PlayerPrefs.GetString(ShareDateKey, "");
		DateTime now = DateTime.Now;
		// 如果当前时间已过12点，使用今天的日期；否则使用昨天的日期
		DateTime today = now.Hour >= 12 ? now.Date : now.Date.AddDays(-1);
		string todayStr = today.ToString("yyyy-MM-dd");

		return lastShareDate == todayStr;
	}

	/// <summary>
	/// 标记今天已分享
	/// </summary>
	private void MarkSharedToday() {
		DateTime now = DateTime.Now;
		// 如果当前时间已过12点，使用今天的日期；否则使用昨天的日期
		DateTime today = now.Hour >= 12 ? now.Date : now.Date.AddDays(-1);
		string todayStr = today.ToString("yyyy-MM-dd");

		PlayerPrefs.SetString(ShareDateKey, todayStr);
		PlayerPrefs.Save();
	}

	private void Start() {
		// 按钮始终显示，不因分享状态而隐藏
		if (gameObject.TryGetComponent(out Button btn)) {
			btn.onClick.AddListener(OnShareClick);
		}
		if (String.IsNullOrEmpty(AdMgr.GetStaticAdParam().ImgUrl)) {
			Debug.LogWarning("分享图片地址为空，隐藏分享按钮");
			gameObject.SetActive(false);
			return;
		}
		if (AdMgr.Instance.Platform != Platform.TT && AdMgr.Instance.Platform != Platform.Wx) {
			Debug.Log("非对应平台");
			gameObject.SetActive(false);
			return;
		}
	}
	/// <summary>
	/// 分享按钮点击事件
	/// </summary>
	void OnShareClick() {
		// 检查今天是否已经分享过，如果已分享则不再处理
		if (HasSharedToday()) {
			Toast.ShowToast("今天已经领取奖励，分享奖励在每日12点刷新");
		}

#if UNITY_WEBGL && WEB_TT
		// 字节跳动平台：添加快捷方式（分享功能）
		TT.ShareAppMessage(AdMgr.GetStaticAdParam().ImgUrl, (Dictionary<string, object> res) => {
			if (!HasSharedToday()) {
				ShareSuccessEvent?.Invoke();
				MarkSharedToday();
			}
		});
#endif
#if UNITY_WEBGL && WEB_WEIXIN
		// 微信平台：分享小程序
		WX.ShareAppMessage(new ShareAppMessageOption() {
			imageUrl = AdMgr.GetStaticAdParam().ImgUrl,
		});
		// 微信这里也判定为奖励领取，实际场景请开发者自行判断分享成功条件
		if (!HasSharedToday()) {
			ShareSuccessEvent?.Invoke();
			MarkSharedToday();
		}
#endif
#if UNITY_EDITOR
		if (!HasSharedToday()) {
			ShareSuccessEvent?.Invoke();
			MarkSharedToday();
		}
#endif
	}
}
