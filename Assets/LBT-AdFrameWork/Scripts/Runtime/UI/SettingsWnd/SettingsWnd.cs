using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

namespace LBT.AdFrame {
	public class SettingsWnd : MonoBehaviour {
		public static SettingsWnd Instance;
		public Button closeBtn;
		public Toggle bgmToggle;
		public Toggle fxToggle;

		void Awake() {
			closeBtn?.onClick.AddListener(Close);
			// 初始化Toggle状态
			if (bgmToggle != null) {
				if (LBT.Audio.AudioMgr.Instance != null)
					bgmToggle.isOn = !LBT.Audio.AudioMgr.Instance.IsBgmMuted;
				bgmToggle.onValueChanged.AddListener(OnBGMToggle);
			}
			if (fxToggle != null) {
				if (LBT.Audio.AudioMgr.Instance != null)
					fxToggle.isOn = !LBT.Audio.AudioMgr.Instance.IsFxMuted;
				fxToggle.onValueChanged.AddListener(OnFXToggle);
			}
		}

		void OnBGMToggle(bool isOn) {
			if (LBT.Audio.AudioMgr.Instance != null) {
				LBT.Audio.AudioMgr.Instance.SetBGMMute(!isOn);
			}
		}

		void OnFXToggle(bool isOn) {
			if (LBT.Audio.AudioMgr.Instance != null) {
				LBT.Audio.AudioMgr.Instance.SetFXMute(!isOn);
			}
		}
		public void Close() {
			gameObject.SetActive(false);
		}

		public static void Open() {
			if(Instance != null) {
				Instance.gameObject.SetActive(true);
				return;
			}
			SettingsWnd settingsWnd = FindObjectOfType<SettingsWnd>();
			if (settingsWnd == null) {
				settingsWnd = Resources.Load<SettingsWnd>("UI/Wnd/SettingsWnd");
				if (settingsWnd == null) {
					Debug.Log("没有设置");
					return;
				}
				settingsWnd = Instantiate(settingsWnd);
				DontDestroyOnLoad(settingsWnd.gameObject);
			}
			settingsWnd.transform.gameObject.SetActive(true);
			Instance = settingsWnd;
		}
	}
}
