using LBT;
using LBT.AdFrame;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Advise : MonoBehaviour {
	[SerializeField] private string company = "著作权人：北京乐杰轮科技有限公司";
	[SerializeField] private string accession = "登记号：2024SR0509290";
	[SerializeField] private Age age = Age.Age_12;
	[SerializeField] private Transform age8, age12, age16;
	[SerializeField] private Text companyText;
	[SerializeField] private Text accessionText;
	[SerializeField] private Image AdviseImg;
	[SerializeField] private GameObject adviseImgGO;

	public GameObject page_hwlogin;
	public Button btn_Login;
	public Button btn_Exit;

	private void Start() {
		company = AdMgr.GetStaticAdParam().startAllData.company;
		accession = AdMgr.GetStaticAdParam().startAllData.accession;
		age = AdMgr.GetStaticAdParam().startAllData.age;

		if (page_hwlogin != null) page_hwlogin.SetActive(false);
		if (btn_Login != null) btn_Login.onClick.AddListener(OnClickBtnLogin);
		if (btn_Exit != null) btn_Exit.onClick.AddListener(OnClickBtnExit);


		age8.gameObject.SetActive(false);
		age12.gameObject.SetActive(false);
		age16.gameObject.SetActive(false);

		switch (age) {
			case Age.Age_8:
				age8.gameObject.SetActive(true);
				break;
			case Age.Age_12:
				age12.gameObject.SetActive(true);
				break;
			case Age.Age_16:
				age16.gameObject.SetActive(true);
				break;
		}
		Text accessionT;
		if (companyText == null)
			accessionT = transform.Find("accession").GetComponent<Text>();
		else
			accessionT = accessionText;
		Text companyT;
		if (companyText == null)
			companyT = transform.Find("company").GetComponent<Text>();
		else
			companyT = companyText;
		if (accessionT != null) accessionT.text = accession;
		if (companyT != null) companyT.text = company;

		SetAdviseImg();

#if !UNITY_WEBGL || WEB_KUAISHOU || WEB_TT || WEB_VIVO || WEB_WEIXIN || WEB_BLIBLI || WEB_EDITOR || WEB_TIKTOK
		PlayerPrefs.SetInt("PrivacyWnd", 1);
#endif
		if (PlayerPrefs.GetInt("PrivacyWnd", 0) <= 0) {// 首次进入,打开隐私界面
			PlayerPrefs.DeleteAll();
			Invoke(nameof(ShowPrivacy), 3f);
		}
		else {
#if UNITY_WEBGL //WEBGL下的平台延迟后直接尝试加载场景
			Invoke(nameof(LoadScene), 3f);
#endif
#if UNITY_ANDROID//安卓平台下等待GameCenter回调后加载场景
#endif
		}
		AdMgr.CurSdk.Login();
	}

	void OnEnable() {
		AdMgr.OnLoginSuccess += OnLoginSuccess;
		AdMgr.OnLoginFail += OnLoginFail;
		AndroidApkSdk.OnGameCenterResult += GameCenterResult;
		TTSdk.OnFeedDirectEnterGame += OnFeedDirectEnterGame;
	}



	public void OnDisable() {
		AdMgr.OnLoginSuccess -= OnLoginSuccess;
		AdMgr.OnLoginFail -= OnLoginFail;
		AndroidApkSdk.OnGameCenterResult -= GameCenterResult;
		TTSdk.OnFeedDirectEnterGame -= OnFeedDirectEnterGame;
	}

	private void OnFeedDirectEnterGame() {
#if WEB_TT
		SceneManager.LoadScene(1);
		CancelInvoke(nameof(LoadSceneAsync));
		CancelInvoke(nameof(ShowPrivacy));
		CancelInvoke(nameof(LoadScene));
#endif
	}

	void OnLoginSuccess() {
		Toast.MakeToast(new ToastObj() {
			text = "登录成功",
			pos = ToastPos.BOTTOM,
			length = ToastLength.LENGTH_SHORT
		});
		if (page_hwlogin != null) page_hwlogin.SetActive(false);
		AdMgr.Instance.ShowSplash();
		Invoke(nameof(LoadSceneAsync), 1f);
	}
	void OnLoginFail() {
		//FINISH: 打开登录失败界面
		if (page_hwlogin != null) page_hwlogin.SetActive(true);
		Toast.MakeToast(new ToastObj() {
			text = "登录失败，请检查网络后重试",
			pos = ToastPos.BOTTOM,
			length = ToastLength.LENGTH_SHORT
		});
	}

	void GameCenterResult(int code) {
		Debug.Log("安卓传来信息 游戏中心 : " + code);
		if (code == 1) {
			if (PlatformMessage.mChannel == PlatformMessage.PLATFORM_HUAWEI) {
				return;
			}
			else {
				Invoke(nameof(LoadScene), 3f);
			}
		}
	}

	private void OnClickBtnLogin() {
		AdMgr.CurSdk.LoginAgain();
	}
	private void OnClickBtnExit() {
		Application.Quit();
	}

	private void LoadScene() {
		if (PlatformMessage.mChannel == PlatformMessage.PLATFORM_HUAWEI
			|| PlatformMessage.mChannel == PlatformMessage.PLATFORM_XiaoMi
			|| AdMgr.Instance.Platform == Platform.Ohos
			|| AdMgr.Instance.Platform == Platform.HwRpk
			) {
			Debug.Log("当前平台不支持自动直接加载场景!!!");
			return;
		}
		LoadSceneAsync();
	}

	private void ShowPrivacy() {
		PrivacyWnd.Instance.ShowPrivacy();
	}
	private void LoadSceneAsync() {
		SceneManager.LoadSceneAsync(1);
	}
	[ContextMenu("OnValidate")]
	void OnValidate() {
#if UNITY_EDITOR
		SetAdviseImg();
#endif
	}
	private void SetAdviseImg() {
		if (AdMgr.GetStaticAdParam().UsingAdviseImg) {
			if (adviseImgGO != null) adviseImgGO.SetActive(true);
		}
		else {
			if (adviseImgGO != null) adviseImgGO.SetActive(false);
		}
	}
}