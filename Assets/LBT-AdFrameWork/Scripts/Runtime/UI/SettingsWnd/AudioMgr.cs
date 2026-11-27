using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace LBT.Audio {
	public class AudioMgr : MonoBehaviour {
		private static readonly object instanceLock = new object();
		private static AudioMgr instance;
		public static AudioMgr Instance {
			get {
				if (instance == null) {
					lock (instanceLock) {
						instance = FindObjectOfType<AudioMgr>();
						if (instance == null) {
							if (Resources.Load("Audio/AudioMgr") != null) {
								instance = Instantiate(Resources.Load<AudioMgr>("Audio/AudioMgr"));
							}
							else {
								Debug.Log("Create AudioMgr");
								instance = new GameObject("AudioMgr").AddComponent<AudioMgr>();
							}
						}
						instance.LoadMuteState();
						DontDestroyOnLoad(instance.gameObject);
						return instance;
					}
				}
				return instance;
			}
		}
		public List<AudioMixer> bgmAMList = new List<AudioMixer>();
		public List<AudioMixer> fxAMList = new List<AudioMixer>();

		public Dictionary<string, AudioSource> bgmDict = new Dictionary<string, AudioSource>();
		public Dictionary<string, AudioSource> fxDict = new Dictionary<string, AudioSource>();

		// 静音状态变量
		public bool IsBgmMuted { get; private set; }
		public bool IsFxMuted { get; private set; }


		// 可get的音量属性
		public float BgmVolume {
			get {
				if (bgmAMList != null && bgmAMList.Count > 0) {
					float volume;
					bgmAMList[0].GetFloat("Volume", out volume);
					return volume;
				}
				return 0f;
			}
		}

		public float FXVolume {
			get {
				if (fxAMList != null && fxAMList.Count > 0) {
					float volume;
					fxAMList[0].GetFloat("Volume", out volume);
					return volume;
				}
				return 0f;
			}
		}

		void Start() {
			if (instance == null || instance == this) {
				instance = this;
				DontDestroyOnLoad(gameObject);
				LoadMuteState();
			}
			else {
				Destroy(this.gameObject);
			}
		}
		void LoadMuteState() {
			// 从PlayerPrefs加载静音状态
			IsBgmMuted = PlayerPrefs.GetInt("BGM_MUTED", 0) == 1;
			IsFxMuted = PlayerPrefs.GetInt("FX_MUTED", 0) == 1;

			// 应用静音状态到AudioMixer
			SetBGMMute(IsBgmMuted);
			SetFXMute(IsFxMuted);
		}

		void SaveMuteState() {
			// 保存静音状态到PlayerPrefs
			PlayerPrefs.SetInt("BGM_MUTED", IsBgmMuted ? 1 : 0);
			PlayerPrefs.SetInt("FX_MUTED", IsFxMuted ? 1 : 0);
			PlayerPrefs.Save();
		}

		public void SetBGMVolume(float volume) {
			if (bgmAMList != null) {
				foreach (var mixer in bgmAMList) {
					if (mixer != null) {
						mixer.SetFloat("Volume", volume);
					}
				}
			}
		}

		public void SetFXVolume(float volume) {
			if (fxAMList != null) {
				foreach (var mixer in fxAMList) {
					if (mixer != null) {
						mixer.SetFloat("Volume", volume);
					}
				}
			}
		}

		public void SetBGMMute(bool mute) {
			if (bgmAMList != null) {
				foreach (var mixer in bgmAMList) {
					if (mixer != null) {
						mixer.SetFloat("Volume", mute ? -80f : 0f);
					}
				}
			}
			IsBgmMuted = mute;
			SaveMuteState();
		}

		public void SetFXMute(bool mute) {
			if (fxAMList != null) {
				foreach (var mixer in fxAMList) {
					if (mixer != null) {
						mixer.SetFloat("Volume", mute ? -80f : 0f);
						mixer.GetFloat("Volume", out float x);
					}
				}
			}
			IsFxMuted = mute;
			SaveMuteState();
		}

		public void PlayBgm(string name) {
			if (IsBgmMuted) return;
			if (string.IsNullOrEmpty(name)) return;
			if (!bgmDict.ContainsKey(name)) {
				bgmDict[name] = gameObject.AddComponent<AudioSource>();
			}
			AudioSource audioSource = bgmDict[name];
			if (audioSource != null) {
				audioSource.clip = Resources.Load<AudioClip>(name);
				if (bgmAMList != null && bgmAMList.Count > 0 && bgmAMList[0] != null) audioSource.outputAudioMixerGroup = bgmAMList[0].FindMatchingGroups("Master")[0];
				audioSource.Play();
			}
		}

		public void PlayFx(string name) {
			if (IsFxMuted) return;
			if (string.IsNullOrEmpty(name)) return;
			if (!fxDict.ContainsKey(name)) {
				fxDict[name] = gameObject.AddComponent<AudioSource>();
			}
			AudioSource audioSource = fxDict[name];
			if (audioSource != null) {
				audioSource.clip = Resources.Load<AudioClip>(name);
				if (fxAMList != null && fxAMList.Count > 0 && fxAMList[0] != null) audioSource.outputAudioMixerGroup = fxAMList[0].FindMatchingGroups("Master")[0];
				audioSource.Play();
			}
		}

		public void PlayBgmByAudioClip(AudioClip clip) {
			if (IsBgmMuted) return;
			if (clip == null) return;
			if (!bgmDict.ContainsKey(clip.name)) {
				bgmDict[clip.name] = gameObject.AddComponent<AudioSource>();
			}
			AudioSource audioSource = bgmDict[clip.name];
			if (audioSource != null) {
				audioSource.clip = clip;
				if (bgmAMList != null && bgmAMList.Count > 0 && bgmAMList[0] != null) audioSource.outputAudioMixerGroup = bgmAMList[0].FindMatchingGroups("Master")[0];
				audioSource.Play();
			}
		}

		public void PlayFxByAudioClip(AudioClip clip) {
			if (IsFxMuted) return;
			if (clip == null) return;
			if (!fxDict.ContainsKey(clip.name)) {
				fxDict[clip.name] = gameObject.AddComponent<AudioSource>();
			}
			AudioSource audioSource = fxDict[clip.name];
			if (audioSource != null) {
				audioSource.clip = clip;
				if (fxAMList != null && fxAMList.Count > 0 && fxAMList[0] != null) audioSource.outputAudioMixerGroup = fxAMList[0].FindMatchingGroups("Master")[0];
				audioSource.Play();
			}
		}

		public void PlayFxByAudioClip(AudioClip clip, bool a = false)
		{
			if (!a)
			{
				PlayFxByAudioClip(clip);
			}
			else
			{
				if (IsFxMuted) return;
				if (clip == null) return;
				if (!fxDict.ContainsKey(clip.name))
				{
					fxDict[clip.name] = gameObject.AddComponent<AudioSource>();
				}
				AudioSource audioSource = new GameObject("TempAudioSource").AddComponent<AudioSource>();
				if (audioSource != null)
				{
					audioSource.clip = clip;
					if (fxAMList != null && fxAMList.Count > 0 && fxAMList[0] != null) audioSource.outputAudioMixerGroup = fxAMList[0].FindMatchingGroups("Master")[0];
					audioSource.Play();
					StartCoroutine(WaitForAudioComplete(audioSource)); // 启动协程监听
				}
			}
		}

		// 协程：等待音频播放完成
		private IEnumerator WaitForAudioComplete(AudioSource audioSource)
		{
			// 等待音频播放的总时长（需减去微小误差，避免提前触发）
			yield return new WaitForSeconds(audioSource.clip.length - 0.01f);
			// 额外判断：确保音频确实停止播放（防止中途暂停/停止）
			if (audioSource != null)
			{
				Destroy(audioSource.gameObject); // 触发完成事件
			}
		}
	
	}
}