using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using LBT.AdFrame;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Networking;
using UnityEngine.UI;
#if UNITY_WEBGL && WEB_WEIXIN
using WeChatWASM;
#endif
#if UNITY_WEBGL && WEB_TT
using TTSDK;
using TTSDK.UNBridgeLib.LitJson;
using System;
#endif
public class SubscribeBtn : MonoBehaviour {
	[SerializeField] private List<string> subscribeIds;
	private string SubscribeStringKey = "SubscribeString";
	private bool isSubscribing = false; // 防止重复调用
	private RectTransform rectTransform; // 用于检测触摸点是否在按钮上
	private Canvas canvas; // 用于坐标转换

	private void Start() {
		rectTransform = GetComponent<RectTransform>();
		canvas = GetComponentInParent<Canvas>();
		int flag = PlayerPrefs.GetInt(SubscribeStringKey, 0);
		if (flag > 0) {
			Debug.Log("订阅消息已显示，隐藏按钮");
			gameObject.SetActive(false);
			return;
		}
		if (AdMgr.Instance.Platform != Platform.TT && AdMgr.Instance.Platform != Platform.Wx) {
			Debug.Log("非对应平台");
			gameObject.SetActive(false);
			return;
		}
		string SubscribeString = AdMgr.GetStaticAdParam().SubscribeString;
		// 从字符串中获取订阅ID列表，使用逗号作为分隔符
		if (!string.IsNullOrEmpty(SubscribeString)) {
			string[] ids = SubscribeString.Split(',');
			subscribeIds = new List<string>();
			foreach (string id in ids) {
				string trimmedId = id.Trim();
				if (!string.IsNullOrEmpty(trimmedId)) {
					subscribeIds.Add(trimmedId);
				}
			}
			Debug.Log($"从SubscribeString解析到 {subscribeIds.Count} 个订阅ID: {string.Join(", ", subscribeIds)}");
		}
		else {
			Debug.LogWarning("SubscribeString为空，无法获取订阅ID");
			gameObject.SetActive(false);
			return;
		}
		this.CheckScene();
		// 同时支持按钮点击和指针抬起事件
		if (gameObject.TryGetComponent(out Button btn)) {
			btn.onClick.AddListener(SubscribeMessage);
		}

#if UNITY_WEBGL && WEB_WEIXIN
		WX.OnTouchEnd(OnWxTouchEnd);
#endif
	}

	private void OnDestroy() {
#if UNITY_WEBGL && WEB_WEIXIN
		// 取消注册微信的 touchend 事件监听
		WX.OffTouchEnd(OnWxTouchEnd);
#endif
	}

#if UNITY_WEBGL && WEB_WEIXIN
	/// <summary>
	/// 微信 touchend 事件处理
	/// 在微信的 touchend 事件中直接调用订阅消息API，确保满足微信的要求
	/// </summary>
	private void OnWxTouchEnd(OnTouchStartListenerResult touchEvent) {
		if (isSubscribing || !gameObject.activeInHierarchy) {
			return;
		}

		// 检查触摸点是否在当前按钮上
		foreach (var wxTouch in touchEvent.changedTouches) {
			Vector2 touchPos = new Vector2(wxTouch.clientX, wxTouch.clientY);
			// 将屏幕坐标转换为UI坐标
			Vector2 localPoint;
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
				rectTransform, touchPos, canvas != null ? canvas.worldCamera : null, out localPoint)) {

				// 检查触摸点是否在按钮的RectTransform范围内
				if (rectTransform.rect.Contains(localPoint)) {
					Debug.Log("检测到按钮上的 touchend 事件，调用订阅消息");
					// 在微信的 touchend 事件中直接调用，确保满足微信的要求
					SubscribeMessageInTouchEnd();
					break; // 只处理一次
				}
			}
		}
	}
#endif

	public void CheckScene() {
#if UNITY_WEBGL && (WEB_TT || WEB_WEIXIN)
		if (!PlayerPrefs.HasKey(SubscribeStringKey)) {
			PlayerPrefs.SetInt(SubscribeStringKey, 0);
		}
		int flag = PlayerPrefs.GetInt(SubscribeStringKey);
		if (flag > 0) {
			Debug.Log("侧边栏已显示，隐藏按钮");
			gameObject.SetActive(false);
			return;
		}
#endif

	}

	/// <summary>
	/// 订阅消息按钮点击事件
	/// 
	/// </summary>
	void SubscribeMessage() {
#if UNITY_WEBGL && WEB_TT
		//抖音平台 请求订阅消息
		SubscribeMessageTT();
#endif
#if UNITY_WEBGL && WEB_WEIXIN
		return;
		// 微信平台：请求订阅消息
		// 重要：必须在用户交互事件（如按钮点击）中直接调用，不能在异步回调中调用
		// 注意：此方法可能不是从微信的 touchend 事件中调用的，可能仍然会报错
		// 建议使用 SubscribeMessageInTouchEnd() 方法
		// SubscribeMessageInTouchEnd();
#endif
	}

	private void SubscribeMessageTT() {
#if UNITY_WEBGL && WEB_TT
		if (isSubscribing) {
			Debug.LogWarning("订阅消息请求正在进行中，请勿重复调用");
			return;
		}

		// 检查订阅ID列表是否为空
		if (subscribeIds == null || subscribeIds.Count == 0) {
			Debug.LogWarning("订阅ID列表为空，无法请求订阅消息");
			return;
		}
		// 标记为正在订阅
		isSubscribing = true;
		// 字节跳动平台：请求订阅消息
		TT.RequestSubscribeMessage(subscribeIds,
			(Dictionary<string, string> res) => {
				PlayerPrefs.SetInt(SubscribeStringKey, 1);
				PlayerPrefs.Save();
				// 使用协程延迟处理，避免在回调中直接操作
				StartCoroutine(HandleSubscribeResult(true));
				Toast.ShowToast("订阅请求成功", ToastLength.LENGTH_SHORT);
			},
			() => {
				isSubscribing = false;
			},
			(int errcode, string msg) => {
				Toast.ShowToast("订阅请求失败", ToastLength.LENGTH_SHORT);
				Debug.LogError($"订阅消息请求失败: {errcode} - {msg}");
				isSubscribing = false;
			});
		return;
#endif

	}

	/// <summary>
	/// 在微信 touchend 事件中调用订阅消息
	/// 这个方法专门用于在微信的 touchend 事件中直接调用，确保满足微信的要求
	/// </summary>
	private void SubscribeMessageInTouchEnd() {
#if UNITY_WEBGL && WEB_WEIXIN
		// 防止重复调用
		if (isSubscribing) {
			Debug.LogWarning("订阅消息请求正在进行中，请勿重复调用");
			return;
		}

		// 检查订阅ID列表是否为空
		if (subscribeIds == null || subscribeIds.Count == 0) {
			Debug.LogWarning("订阅ID列表为空，无法请求订阅消息");
			return;
		}

		// 标记为正在订阅
		isSubscribing = true;

		// 微信平台：请求订阅消息
		// 重要：必须在微信的 touchend 事件中直接调用，不能在异步回调中调用
		Debug.Log($"在 touchend 事件中请求订阅消息，模板ID数量: {subscribeIds.Count}");
		WX.RequestSubscribeMessage(new RequestSubscribeMessageOption() {
			tmplIds = subscribeIds.ToArray(), // 将List转换为数组
			success = (res) => {
				// 检查接口是否调用成功
				if (res.errMsg == "requestSubscribeMessage:ok") {
					// 检查是否有至少一个模板ID被用户接受
					bool hasAccepted = false;
					foreach (string tmplId in subscribeIds) {
						// 通过反射或动态访问检查该模板ID的值
						// 注意：res是动态对象，需要通过反射或转换为字典来访问动态键
						try {
							// 尝试获取动态属性值
							var tmplIdValue = GetDynamicPropertyValue(res, tmplId);
							if (tmplIdValue != null && tmplIdValue.ToString() == "accept") {
								hasAccepted = true;
								Debug.Log($"模板ID {tmplId} 订阅成功 (accept)");
								Toast.ShowToast("订阅成功", ToastLength.LENGTH_SHORT);
							}
							else if (tmplIdValue != null) {
								Debug.Log($"模板ID {tmplId} 订阅结果: {tmplIdValue} (可能为 reject/ban/filter)");
							}
						}
						catch (System.Exception ex) {
							Debug.LogWarning($"无法获取模板ID {tmplId} 的订阅结果: {ex.Message}");
						}
					}

					// 使用协程延迟处理，避免在回调中直接操作UI或调用需要用户交互的API
					StartCoroutine(HandleSubscribeResult(hasAccepted));
				}
				else {
					Debug.LogError($"订阅消息接口调用失败: {res.errMsg}");
				}
			},
			fail = (res) => {
				Toast.ShowToast("订阅请求失败", ToastLength.LENGTH_SHORT);
				Debug.LogError($"订阅消息请求失败: {res.errCode} - {res.errMsg}");
				// 重置标记，允许再次尝试
				isSubscribing = false;
			}, // 用户拒绝授权或网络错误
			complete = (res) => {
				Debug.Log($"订阅消息请求完成: {res.errMsg}");
				// 在complete回调中重置标记
				isSubscribing = false;
			},
		});
#endif
	}

	/// <summary>
	/// 处理订阅结果的协程（延迟处理，避免在回调中直接操作）
	/// </summary>
	private IEnumerator HandleSubscribeResult(bool hasAccepted) {
		// 等待一帧，确保不在用户交互回调中直接操作
		yield return null;

		if (hasAccepted) {
			Debug.Log("至少有一个模板消息订阅成功，标记为已订阅");
			PlayerPrefs.SetInt(SubscribeStringKey, 1);
			PlayerPrefs.Save();
			gameObject.SetActive(false);

			// 订阅成功后，可以调用服务器API发送模板消息
			// 注意：实际发送应该在服务器端完成，这里只是示例
			// 注意：不要在回调中调用其他需要用户交互的API（如再次调用订阅消息API）
			// SendSubscribeTemplateMessage 不涉及用户交互，可以在协程中调用
			if (subscribeIds != null && subscribeIds.Count > 0) {
				SendSubscribeTemplateMessage(subscribeIds[0]);
			}
		}
		else {
			isSubscribing = false;
			Debug.LogWarning("接口调用成功，但用户拒绝了所有模板消息订阅");
		}
	}

	/// <summary>
	/// 获取动态对象的属性值（用于访问订阅结果中的动态键）
	/// </summary>
	private object GetDynamicPropertyValue(object obj, string propertyName) {
		if (obj == null) return null;

		// 尝试通过反射获取属性
		var type = obj.GetType();
		var prop = type.GetProperty(propertyName);
		if (prop != null) {
			return prop.GetValue(obj);
		}

		// 尝试通过字段获取
		var field = type.GetField(propertyName);
		if (field != null) {
			return field.GetValue(obj);
		}

		// 如果是字典类型
		if (obj is System.Collections.IDictionary dict) {
			if (dict.Contains(propertyName)) {
				return dict[propertyName];
			}
		}

		return null;
	}

	/// <summary>
	/// 发送微信订阅模板消息
	/// 
	/// 注意：此功能应该在服务器端实现，因为：
	/// 1. access_token需要appid和secret，这些敏感信息不应该暴露在客户端
	/// 2. 需要用户的openid
	/// 3. 安全性考虑
	/// 
	/// 如果需要在客户端调用，应该通过自己的服务器作为中转：
	/// 客户端 -> 自己的服务器 -> 微信API
	/// 
	/// 微信API文档：
	/// POST https://api.weixin.qq.com/cgi-bin/message/subscribe/send?access_token=ACCESS_TOKEN
	/// 
	/// 请求参数示例：
	/// {
	///   "touser": "用户的openid",
	///   "template_id": "模板ID",
	///   "page": "点击模板消息后跳转的页面路径",
	///   "data": {
	///     "key1": {"value": "内容1"},
	///     "key2": {"value": "内容2"}
	///   },
	///   "miniprogram_state": "developer" // 可选：跳转小程序类型
	/// }
	/// 
	/// 场景值说明：
	/// - 从模板消息进入游戏时，场景值为 1014
	/// - 可以通过场景值区分用户来源
	/// </summary>
	/// <param name="templateId">模板ID</param>
	/// <param name="serverUrl">服务器API地址（应该由自己的服务器处理）</param>
	/// <param name="page">点击模板消息后跳转的页面路径（可选）</param>
	/// <param name="data">模板数据（可选）</param>
	public void SendSubscribeTemplateMessage(string templateId, string serverUrl = "", string page = "", Dictionary<string, string> data = null) {
		if (string.IsNullOrEmpty(serverUrl)) {
			Debug.LogWarning("服务器URL为空，无法发送模板消息。请配置服务器API地址。");
			return;
		}

		StartCoroutine(SendTemplateMessageCoroutine(templateId, serverUrl, page, data));
	}

	/// <summary>
	/// 发送模板消息的协程（通过自己的服务器中转）
	/// </summary>
	private IEnumerator SendTemplateMessageCoroutine(string templateId, string serverUrl, string page, Dictionary<string, string> data) {
		// 构建请求数据
		Dictionary<string, object> requestData = new Dictionary<string, object>();
		requestData["template_id"] = templateId;

		if (!string.IsNullOrEmpty(page)) {
			requestData["page"] = page;
		}

		// 构建模板数据
		if (data != null && data.Count > 0) {
			Dictionary<string, object> templateData = new Dictionary<string, object>();
			foreach (var kvp in data) {
				templateData[kvp.Key] = new Dictionary<string, string> { { "value", kvp.Value } };
			}
			requestData["data"] = templateData;
		}

		// 将字典转换为JSON
		string jsonData = JsonUtility.ToJson(requestData);
		// 注意：JsonUtility可能无法正确处理嵌套字典，建议使用LitJson或其他JSON库
		// 这里使用简单的字符串拼接作为示例
		StringBuilder jsonBuilder = new StringBuilder();
		jsonBuilder.Append("{");
		jsonBuilder.Append($"\"template_id\":\"{templateId}\"");
		if (!string.IsNullOrEmpty(page)) {
			jsonBuilder.Append($",\"page\":\"{page}\"");
		}
		if (data != null && data.Count > 0) {
			jsonBuilder.Append(",\"data\":{");
			bool first = true;
			foreach (var kvp in data) {
				if (!first) jsonBuilder.Append(",");
				jsonBuilder.Append($"\"{kvp.Key}\":{{\"value\":\"{kvp.Value}\"}}");
				first = false;
			}
			jsonBuilder.Append("}");
		}
		jsonBuilder.Append("}");
		jsonData = jsonBuilder.ToString();

		Debug.Log($"发送模板消息请求: {serverUrl}");
		Debug.Log($"请求数据: {jsonData}");

		// 发送POST请求到自己的服务器
		using (UnityWebRequest request = new UnityWebRequest(serverUrl, "POST")) {
			byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
			request.uploadHandler = new UploadHandlerRaw(bodyRaw);
			request.downloadHandler = new DownloadHandlerBuffer();
			request.SetRequestHeader("Content-Type", "application/json");

			yield return request.SendWebRequest();

			if (request.result == UnityWebRequest.Result.ConnectionError ||
				request.result == UnityWebRequest.Result.ProtocolError) {
				Debug.LogError($"发送模板消息失败: {request.error}");
				Debug.LogError($"响应: {request.downloadHandler.text}");
			}
			else {
				string response = request.downloadHandler.text;
				Debug.Log($"模板消息发送成功: {response}");
			}
		}
	}
}