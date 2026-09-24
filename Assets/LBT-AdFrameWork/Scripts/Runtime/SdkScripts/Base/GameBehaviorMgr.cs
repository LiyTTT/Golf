using UnityEngine;
using UnityEngine.Networking;
using System;
using System.Collections;
using LBT.AdFrame;

/// <summary>
/// 游戏行为管理器：负责记录和上报用户行为数据到服务器
/// </summary>
public class GameBehaviorMgr : MonoBehaviour {
	public static GameBehaviorMgr Instance { get; private set; }

	[Header("服务器配置")]
	private const string baseUrl = "https://hwmail.slykji.com/api/index/"; // 查询API
	private const string baseUrlHonor = "https://kstfdata.zywxgames.com/api/game/honor"; // 荣耀行为接口
	private string actionUrl = "https://hwmail.slykji.com/api/index/huawei"; // 行为接口
	[SerializeField] private string packageName = "com.sjf.jklsd.xyx.huawei"; // 包名
	[SerializeField] private string appId = "C109429909"; // 包名

	// PlayerPrefs键值常量
	private const string UUID_KEY = "user_uuid"; // UUID存储键
	private const string BEHAVIOR_DATA_KEY = "behavior_data"; // 行为数据存储键
	private const string GAME_TIME_KEY = "game_time"; // 游戏时长键
	private const string ACTIVE_KEY = "is_active"; // 激活状态键
	private const string IS_MAILAING_KEY = "ismailiang"; // 买量标识键
	static bool oaidReceived = false;
	private string curBaseUrl = "";

	private const string CHARS = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"; // 可用字符集
	private const int UUID_LENGTH = 16; // UUID长度

	/// <summary>
	/// 用户行为数据结构
	/// </summary>
	[System.Serializable]
	private class BehaviorData {
		public int level_num; // 已完成关卡数量
		public int video_num; // 观看视频次数
		public int screen_num; // 插屏广告展示次数
		public int click_num; // 插屏广告点击次数
	}

	private BehaviorData behaviorData = new BehaviorData();
	private string userUUID;
	public static string oaid = " ";

	public bool IsBuyUser = false; // 是否为买量用户

	private void Awake() {
		if (Instance == null) {
			Instance = this;
			DontDestroyOnLoad(gameObject);
			Init();
		}
		else {
			Destroy(gameObject);
		}
	}

	public static void StaticReceiveOaid(string oaid) {
		GameBehaviorMgr.oaid = oaid;
		Debug.Log("Message from JavaScript: " + GameBehaviorMgr.oaid);
		GameBehaviorMgr.oaidReceived = true;
	}
	public void ReceiveOaid(string oaid) {
		GameBehaviorMgr.oaid = oaid;
		Debug.Log("Message from JavaScript: " + GameBehaviorMgr.oaid);
		GameBehaviorMgr.oaidReceived = true;
	}

	/// <summary>
	/// 初始化行为系统
	/// </summary>
	private void Init() {
		CheckPlatform();
		OnInit();
		StartCoroutine(InitAfterOaid());
		InitUUID();
		LoadBehaviorData();
		// 注册事件监听
		AdMgr.OnRewardFinish += VideoComplete;
		AdMgr.OnNativeShow += AdShow;
		AdMgr.OnNativeClick += AdClick;
	}
	private AdParamScriptObject adParamScriptObject;
	private void CheckPlatform() {
		curBaseUrl = baseUrl;
		if (AdMgr.GetStaticAdParam().platform == Platform.HwRpk) {
			actionUrl = "https://hwmail.slykji.com/api/game/hw";
		}
		else if (AdMgr.GetStaticAdParam().platform == Platform.HonorRpk) {
			actionUrl = "https://kstfdata.zywxgames.com/api/game/honor";
			curBaseUrl = baseUrlHonor;
		}
		else if (AdMgr.GetStaticAdParam().platform == Platform.Ohos) {
			actionUrl = "https://hwmail.slykji.com/api/index/hos";
		}
		else {
			actionUrl = "未接平台行为接口";
			curBaseUrl = baseUrlHonor;
		}
	}
	public virtual void OnInit() {
		packageName = AdMgr.GetStaticAdParam().PuryingPackName;
		appId = AdMgr.GetStaticAdParam().PuryingAppID;
	}

	/// <summary>
	/// 生成16位随机字符串UUID
	/// </summary>
	private string GenerateUUID() {
		// string guid = "";
		// guid = System.Guid.NewGuid().ToString("N");
		// Debug.Log(guid);
		char[] uuid = new char[UUID_LENGTH];
		System.Random random = new System.Random();

		for (int i = 0; i < UUID_LENGTH; i++) {
			uuid[i] = CHARS[random.Next(CHARS.Length)];
		}

		return new string(uuid);
	}

	/// <summary>
	/// 初始化或获取UUID
	/// </summary>
	private void InitUUID() {
		userUUID = PlayerPrefs.GetString(UUID_KEY, "");
		if (string.IsNullOrEmpty(userUUID)) {
			userUUID = GenerateUUID();
			PlayerPrefs.SetString(UUID_KEY, userUUID);
			PlayerPrefs.Save();
			Debug.Log($"[GameBehavior] Generated new UUID: {userUUID}");
		}
		else {
			Debug.Log($"[GameBehavior] Loaded existing UUID: {userUUID}");
		}
	}

	private IEnumerator InitAfterOaid() {
		// 等待获取OAID
		if (AdMgr.GetStaticAdParam().platform == Platform.HwRpk) {
			HuaweiDeviceHelper.GetQGOaid();
		}
		else if (AdMgr.GetStaticAdParam().platform == Platform.HonorRpk) {
			HonorDeviceHelper.GetQGOaid();
		}
		yield return new WaitUntil(() => oaidReceived == true);
		Debug.Log("[GameBehavior] OAID received: " + oaid);
		CheckIsBuyUser();
	}
	/// <summary>
	/// 从本地加载行为数据
	/// </summary>
	private void LoadBehaviorData() {
		string jsonData = PlayerPrefs.GetString(BEHAVIOR_DATA_KEY, "");
		if (!string.IsNullOrEmpty(jsonData)) {
			behaviorData = JsonUtility.FromJson<BehaviorData>(jsonData);
		}
		SaveBehaviorData();
	}

	/// <summary>
	/// 保存行为数据到本地
	/// </summary>
	private void SaveBehaviorData() {
		string jsonData = JsonUtility.ToJson(behaviorData);
		PlayerPrefs.SetString(BEHAVIOR_DATA_KEY, jsonData);
		PlayerPrefs.Save();
	}

	#region 行为上报方法
	/// <summary>
	/// 上报关卡完成
	/// </summary>
	public void LevelComplete(int levelNumber) {
		if (behaviorData.level_num >= 10) return;

		behaviorData.level_num++;
		SaveBehaviorData();

		if (levelNumber == 1 || levelNumber == 2 || levelNumber == 4 ||
			levelNumber == 6 || levelNumber == 8 || levelNumber == 10) {
			StartCoroutine(ReportAction($"L{levelNumber}"));
		}
	}

	/// <summary>
	/// 上报视频广告完成观看
	/// </summary>
	public void VideoComplete() {
		if (behaviorData.video_num >= 5) return;

		behaviorData.video_num++;
		SaveBehaviorData();
		StartCoroutine(ReportAction($"vclick{behaviorData.video_num}"));
	}

	/// <summary>
	/// 上报插屏广告展示
	/// </summary>
	public void AdShow() {
		if (behaviorData.screen_num >= 22) return;

		behaviorData.screen_num++;
		SaveBehaviorData();

		if (behaviorData.screen_num == 4 || behaviorData.screen_num == 6 ||
			behaviorData.screen_num == 8 || behaviorData.screen_num == 10 ||
			behaviorData.screen_num == 14 || behaviorData.screen_num == 18 ||
			behaviorData.screen_num == 22) {
			StartCoroutine(ReportAction($"screen{behaviorData.screen_num}"));
		}
	}

	/// <summary>
	/// 上报插屏广告点击
	/// </summary>
	public void AdClick() {
		if (behaviorData.click_num >= 5) return;

		behaviorData.click_num++;
		SaveBehaviorData();
		StartCoroutine(ReportAction($"click{behaviorData.click_num}"));
	}
	#endregion

	/// <summary>
	/// 游戏时长计数器
	/// </summary>
	private IEnumerator GameTimeCounter() {
		while (true) {
			int gameTime = PlayerPrefs.GetInt(GAME_TIME_KEY, 0) + 1;
			PlayerPrefs.SetInt(GAME_TIME_KEY, gameTime);
			PlayerPrefs.Save();

			if (gameTime == 60 || gameTime == 300 || gameTime == 600 ||
				gameTime == 900 || gameTime == 1200 || gameTime == 1500 ||
				gameTime == 1800) {
				int minutes = gameTime / 60;
				StartCoroutine(ReportAction($"time{minutes}"));
			}

			if (gameTime > 1810) break;
			yield return new WaitForSeconds(1);
		}
	}

	/// <summary>
	/// 上报用户激活
	/// </summary>
	private void UserActiveReport() {
		if (PlayerPrefs.GetInt(ACTIVE_KEY, 0) != 1) {
			StartCoroutine(ReportAction("active"));
			PlayerPrefs.SetInt(ACTIVE_KEY, 1);
			PlayerPrefs.Save();
		}
	}

	/// <summary>
	/// 检查是否为买量用户
	/// </summary>
	private void CheckIsBuyUser() {
		int isBuy = PlayerPrefs.GetInt(IS_MAILAING_KEY, -1);
		switch (isBuy) {
			case 1:
				IsBuyUser = true;
				IndexRes();
				break;
			case 2:
				IsBuyUser = false;
				break;
			default:
				StartCoroutine(CheckPackageConfig());
				break;
		}
	}

	/// <summary>
	/// 检查包配置
	/// </summary>
	private IEnumerator CheckPackageConfig() {
		string paramString = $"pkg={packageName}";
		string fullUrl = $"{curBaseUrl}?{paramString}";

		Debug.Log($"[GameBehavior] Checking package config: {fullUrl}");

		using (UnityWebRequest www = UnityWebRequest.Get(fullUrl)) {
			yield return www.SendWebRequest();
			if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError) {
				Debug.LogError($"[GameBehavior] Package config check failed: {www.error}");
				PlayerPrefs.SetInt(IS_MAILAING_KEY, 2);
				IsBuyUser = false;
				PlayerPrefs.Save();
			}
			else {
				string responseText = www.downloadHandler.text;
				Debug.Log($"[GameBehavior] Package config response: {responseText}");

				// 解析响应
				JsonResponse response = JsonUtility.FromJson<JsonResponse>(responseText);
				if (response.code == 1) {
					PlayerPrefs.SetInt(IS_MAILAING_KEY, 1);
					IsBuyUser = true;
				}
				else {
					PlayerPrefs.SetInt(IS_MAILAING_KEY, 2);
					IsBuyUser = false;
				}
				PlayerPrefs.Save();
			}

			IndexRes();
		}
	}

	/// <summary>
	/// 初始化买量相关数据
	/// </summary>
	private void IndexRes() {
		LoadBehaviorData();
		Debug.Log($"[GameBehavior] IsBuyUser: {IsBuyUser}");

		if (IsBuyUser) {
			StartCoroutine(GameTimeCounter());
			UserActiveReport();
		}
	}

	/// <summary>
	/// 向服务器发送行为报告
	/// </summary>
	private IEnumerator ReportAction(string action) {
		// 只有买量用户才发送请求
		if (!IsBuyUser) {
			Debug.Log("[GameBehavior] Not a buy user, skip reporting");
			yield break;
		}

		string paramString = $"pkg={packageName}&imei={userUUID}&oaid={oaid}&action={action}&APPID={appId}";
		string fullUrl = $"{actionUrl}?{paramString}";

		Debug.Log($"[GameBehavior] Request URL: {fullUrl}");

		using (UnityWebRequest www = UnityWebRequest.Get(fullUrl)) {
			yield return www.SendWebRequest();

			if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError) {
				Debug.LogError($"[GameBehavior] Request Failed:\n" +
							   $"URL: {fullUrl}\n" +
							   $"Action: {action}\n" +
							   $"Error: {www.error}");
			}
			else {
				string responseText = www.downloadHandler.text;
				Debug.Log($"[GameBehavior] Request Success:\n" +
						  $"URL: {fullUrl}\n" +
						  $"Action: {action}\n" +
						  $"Response: {responseText}");
			}
		}
	}
}

[System.Serializable]
public class JsonResponse {
	public int code;
	public int status;
}