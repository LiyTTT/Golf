using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading;
using Game.Types;
using Game.UI;
using I2.Loc;
using LBT.AdFrame;
using UnityEngine;

namespace Game
{
	[CreateAssetMenu(fileName = "GameDatas", menuName = "Game/GameDatas", order = 1)]
	public class GameDatas : ScriptableObject
	{
		[Serializable]
		public class PlayerPrefDatas
		{
			public bool soundActive = true;

			public bool vibrationActive = true;

			public float sfxVolume = 1f;

			public float musicVolume = 1f;

			public Language language = Language.English;

			public static PlayerPrefDatas LoadDatas()
			{
				PlayerPrefDatas playerPrefDatas = new PlayerPrefDatas();
				playerPrefDatas.vibrationActive = PlayerPrefs.GetInt(AdMgr.VirbeToggleKey, 1) != 0;
				if (PlayerPrefs.HasKey("muM46mbgv4674mblh353"))
				{
					playerPrefDatas.soundActive = PlayerPrefs.GetInt("muM46mbgv4674mblh353") != 0;
				}
				if (PlayerPrefs.HasKey("387649jvukg3563jv2gvhjkh"))
				{
					playerPrefDatas.musicVolume = PlayerPrefs.GetFloat("387649jvukg3563jv2gvhjkh");
				}
				if (PlayerPrefs.HasKey("35ljnmh3546754jkbj078jh"))
				{
					playerPrefDatas.sfxVolume = PlayerPrefs.GetFloat("35ljnmh3546754jkbj078jh");
				}
				return playerPrefDatas;
			}

			public void SaveDatas()
			{
				PlayerPrefs.SetInt("muM46mbgv4674mblh353", soundActive ? 1 : 0);
				PlayerPrefs.SetFloat("387649jvukg3563jv2gvhjkh", musicVolume);
				PlayerPrefs.SetFloat("35ljnmh3546754jkbj078jh", sfxVolume);
				PlayerPrefs.SetInt("lhzgr8762lkhgL254386hkkdf", (int)Language.English);
			}
		}

		private static class PlayerPrefKey
		{
			public const string NoAds = "kb457hfj343jbj3535l2";

			public const string SoundActive = "muM46mbgv4674mblh353";

			public const string SfxVolume = "35ljnmh3546754jkbj078jh";

			public const string MusicVolume = "387649jvukg3563jv2gvhjkh";

			public const string Language = "lhzgr8762lkhgL254386hkkdf";
		}

		[Serializable]
		public class SavedDatas
		{
			[Serializable]
			public class WorldData
			{
				public int goldMultiplier;

				public int currentGoal;

				public int finishedGoal;

				public int highScore;

				public WorldData(int goldMultiplier, int currentGoal, int highScore)
				{
					this.goldMultiplier = goldMultiplier;
					this.currentGoal = currentGoal;
					this.highScore = highScore;
				}
			}

			public const string FILENAME = "product.sav";

			public uint lastApplicationLaunchTime;

			public uint consecutiveDaysLaunches;

			public uint lastFreeGiftTime;

			public uint lastVIPDailyGiftTime;

			public uint lastNoAdSubPopupSeenTime;

			public uint lastWeeklySubPopupSeenTime;

			public bool firstLaunch = true;

			public bool tutorialDone;

			public int bestScore;

			public int selectedCharacterId;

			public bool isSelectedCharacterPremium;

			public int coins;

			public int diamonds;

			public int strengthLevel;

			public int speedLevel;

			public int bounceLevel;

			public int bonusLevel;

			public int characterLevel;

			public List<int> unlockedCharacters = new List<int>();

			public List<int> unlockedBalls = new List<int>();

			public List<int> unlockedWorlds = new List<int>();

			public Dictionary<int, int> temporaryBallLaunches = new Dictionary<int, int>();

			public int selectedWorldId;

			public int selectedBallId;

			public bool isFirstJackpot = true;

			public int jackpotProgression;

			public int goldenBallCount;

			public int lifetimeShots;

			public Dictionary<int, WorldData> worldDatas = new Dictionary<int, WorldData>();

			public DaytimeMaterial.DayTime dayTime = DaytimeMaterial.DayTime.Day;

			public bool noAds;

			public bool vip;

			public bool GDPRConsent;

			public bool alreadyUsedAGoldenBall;

			public int rateboxShown;

			public int sessionCount;

			public static string path
			{
				get
				{
					return Application.persistentDataPath + "/product.sav";
				}
			}

			public SavedDatas()
			{
				unlockedCharacters.Add(0);
				unlockedWorlds.Add(0);
				worldDatas.Add(0, new WorldData(1, 0, 0));
				unlockedBalls.Add(0);
			}

			public static SavedDatas LoadDatas()
			{
				SavedDatas savedDatas = new SavedDatas();
				string currentPath = path;
				string savePath = currentPath;
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
				if (!File.Exists(currentPath))
				{
					// Windows local storage uses the product name as the directory name.
					const string previousProductName = "\u53D1\u6CC4\u89E3\u538B\u5927\u4F5C\u6218";
					string companyPath = Path.GetDirectoryName(Application.persistentDataPath);
					if (!string.IsNullOrEmpty(companyPath))
					{
						savePath = Path.Combine(companyPath, previousProductName, "product.sav");
					}
				}
#endif
				if (File.Exists(savePath))
				{
					try
					{
						SavedDatas loadedData;
						using (FileStream fileStream = File.OpenRead(savePath))
						{
							loadedData = (SavedDatas)new BinaryFormatter().Deserialize(fileStream);
						}
						loadedData.UpdateSaveDatas();
						SaveDatas(loadedData);
						savedDatas = loadedData;
					}
					catch
					{
						if (savePath == currentPath)
						{
							File.Delete(currentPath);
						}
					}
				}
				return savedDatas;
			}

			public static void SaveDatas(SavedDatas data)
			{
				try
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					FileStream fileStream = File.Create(path);
					binaryFormatter.Serialize(fileStream, data);
					fileStream.Close();
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogError(ex.Message);
				}
			}

			private void UpdateSaveDatas()
			{
				if (worldDatas == null)
				{
					worldDatas = new Dictionary<int, WorldData>();
				}
				if (unlockedWorlds.Count == 0)
				{
					unlockedWorlds.Add(0);
				}
				if (unlockedBalls.Count == 0)
				{
					unlockedBalls.Add(0);
				}
				for (int i = 0; i < unlockedWorlds.Count; i++)
				{
					if (!worldDatas.ContainsKey(unlockedWorlds[i]))
					{
						worldDatas.Add(unlockedWorlds[i], new WorldData(1, characterLevel, (unlockedWorlds[i] == selectedWorldId) ? bestScore : 0));
					}
				}
				if (goldenBallCount > 0)
				{
					temporaryBallLaunches.Add(1, goldenBallCount);
					goldenBallCount = 0;
				}
			}

			public static void LoadCloudDatas(Action<SavedDatas> callback)
			{
#if UNITY_EDITOR || WEB_TT || WEB_WEIXIN
				// Load the cloud save after login in Editor, Douyin, or WeChat.
				Game.Net.MiniGameAccountService.Instance.LoginAndFetchSave(delegate(SavedDatas cloud)
				{
					if (callback != null)
					{
						callback(cloud);
					}
				});
#else
				if (callback != null)
				{
					callback(null);
				}
#endif
			}

			public static void SaveCloudDatas(SavedDatas data)
			{
#if UNITY_EDITOR || WEB_TT || WEB_WEIXIN
				if (data == null)
				{
					return;
				}
				Game.Net.MiniGameAccountService.Instance.UploadSave(data);
#endif
			}
		}

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static Action onLoadComplete__BackingField;

		[SerializeField]
		[ShowOnly]
		private SavedDatas m_savedDatas = new SavedDatas();

		[SerializeField]
		[ShowOnly]
		private PlayerPrefDatas m_playerPrefDatas = new PlayerPrefDatas();

		private bool dirty { get; set; }

		public bool noAds
		{
			get
			{
				return m_savedDatas.noAds;
			}
			set
			{
				dirty = true;
				m_savedDatas.noAds = value;
			}
		}

		public bool vip
		{
			get
			{
				return m_savedDatas.vip;
			}
			set
			{
				dirty = true;
				m_savedDatas.vip = value;
			}
		}

		public bool alreadyUsedAGoldenBall
		{
			get
			{
				return m_savedDatas.alreadyUsedAGoldenBall;
			}
			set
			{
				dirty = true;
				m_savedDatas.alreadyUsedAGoldenBall = value;
			}
		}

		public int sessionCount
		{
			get
			{
				return m_savedDatas.sessionCount;
			}
			set
			{
				dirty = true;
				m_savedDatas.sessionCount = value;
			}
		}

		public bool haveGDPRConsent
		{
			get
			{
				return m_savedDatas.GDPRConsent;
			}
			set
			{
				dirty = true;
				m_savedDatas.GDPRConsent = value;
			}
		}

		public int rateboxShown
		{
			get
			{
				return m_savedDatas.rateboxShown;
			}
			set
			{
				dirty = true;
				m_savedDatas.rateboxShown = value;
			}
		}

		public uint lastApplicationLaunchTime
		{
			get
			{
				return m_savedDatas.lastApplicationLaunchTime;
			}
			set
			{
				dirty = true;
				m_savedDatas.lastApplicationLaunchTime = value;
			}
		}

		public uint lastFreeGiftTime
		{
			get
			{
				return m_savedDatas.lastFreeGiftTime;
			}
			set
			{
				dirty = true;
				m_savedDatas.lastFreeGiftTime = value;
			}
		}

		public uint lastVIPDailyGiftTime
		{
			get
			{
				return m_savedDatas.lastVIPDailyGiftTime;
			}
			set
			{
				dirty = true;
				m_savedDatas.lastVIPDailyGiftTime = value;
			}
		}

		public uint lastNoAdSubPopupSeenTime
		{
			get
			{
				return m_savedDatas.lastNoAdSubPopupSeenTime;
			}
			set
			{
				dirty = true;
				m_savedDatas.lastNoAdSubPopupSeenTime = value;
			}
		}

		public uint lastWeeklySubPopupSeenTime
		{
			get
			{
				return m_savedDatas.lastWeeklySubPopupSeenTime;
			}
			set
			{
				dirty = true;
				m_savedDatas.lastWeeklySubPopupSeenTime = value;
			}
		}

		public uint consecutiveDaysLaunches
		{
			get
			{
				return m_savedDatas.consecutiveDaysLaunches;
			}
			set
			{
				dirty = true;
				m_savedDatas.consecutiveDaysLaunches = value;
			}
		}

		public bool isSoundActive
		{
			get
			{
				return m_playerPrefDatas.soundActive;
			}
			set
			{
				dirty = true;
				m_playerPrefDatas.soundActive = value;
				ApplicationManager.assets.audioMixer.SetFloat("Master", (!value) ? (-80f) : 0f);
			}
		}

		public bool isVibrationActive
		{
			get
			{
				return m_playerPrefDatas.vibrationActive;
			}
			set
			{
				m_playerPrefDatas.vibrationActive = value;
				AdMgr.VirbeToggleIsOn = value;
				PlayerPrefs.SetInt(AdMgr.VirbeToggleKey, value ? 1 : 0);
				PlayerPrefs.Save();
			}
		}

		public float musicVolume
		{
			get
			{
				return m_playerPrefDatas.musicVolume;
			}
			set
			{
				dirty = true;
				m_playerPrefDatas.musicVolume = value;
				ApplicationManager.assets.audioMixer.SetFloat("Music", -80f + value * 80f);
			}
		}

		public float sfxVolume
		{
			get
			{
				return m_playerPrefDatas.sfxVolume;
			}
			set
			{
				dirty = true;
				m_playerPrefDatas.sfxVolume = value;
				ApplicationManager.assets.audioMixer.SetFloat("Sfx", -80f + value * 80f);
			}
		}

		public Language language
		{
			get
			{
				return m_playerPrefDatas.language;
			}
			set
			{
				dirty = true;
				m_playerPrefDatas.language = Language.English;
				LocalizationManager.CurrentLanguage = nameof(Language.English);
			}
		}

		public int bestScore
		{
			get
			{
				return m_savedDatas.bestScore;
			}
			set
			{
				dirty = true;
				m_savedDatas.bestScore = value;
			}
		}

		public int coins
		{
			get
			{
				return m_savedDatas.coins;
			}
			set
			{
				dirty = true;
				m_savedDatas.coins = value;
			}
		}

		public int diamonds
		{
			get
			{
				return m_savedDatas.diamonds;
			}
			set
			{
				dirty = true;
				m_savedDatas.diamonds = value;
			}
		}

		public int strengthLevel
		{
			get
			{
				return m_savedDatas.strengthLevel;
			}
			set
			{
				dirty = true;
				m_savedDatas.strengthLevel = value;
			}
		}

		public int speedLevel
		{
			get
			{
				return m_savedDatas.speedLevel;
			}
			set
			{
				dirty = true;
				m_savedDatas.speedLevel = value;
			}
		}

		public int bounceLevel
		{
			get
			{
				return m_savedDatas.bounceLevel;
			}
			set
			{
				dirty = true;
				m_savedDatas.bounceLevel = value;
			}
		}

		public int bonusLevel
		{
			get
			{
				return m_savedDatas.bonusLevel;
			}
			set
			{
				dirty = true;
				m_savedDatas.bonusLevel = value;
			}
		}

		public int characterLevel
		{
			get
			{
				return m_savedDatas.characterLevel;
			}
			set
			{
				dirty = true;
				m_savedDatas.characterLevel = value;
			}
		}

		public bool isFirstJackpot
		{
			get
			{
				return m_savedDatas.isFirstJackpot;
			}
			set
			{
				dirty = true;
				m_savedDatas.isFirstJackpot = value;
			}
		}

		public int jackpotProgression
		{
			get
			{
				return m_savedDatas.jackpotProgression;
			}
			set
			{
				dirty = true;
				m_savedDatas.jackpotProgression = value;
			}
		}

		public int lifetimeShots
		{
			get
			{
				return m_savedDatas.lifetimeShots;
			}
			set
			{
				dirty = true;
				m_savedDatas.lifetimeShots = value;
			}
		}

		public DaytimeMaterial.DayTime dayTime
		{
			get
			{
				return m_savedDatas.dayTime;
			}
			set
			{
				dirty = true;
				m_savedDatas.dayTime = value;
			}
		}

		public int selectedCharacterId
		{
			get
			{
				return m_savedDatas.selectedCharacterId;
			}
			set
			{
				dirty = true;
				m_savedDatas.selectedCharacterId = value;
			}
		}

		public bool isSelectedCharacterPremium
		{
			get
			{
				return m_savedDatas.isSelectedCharacterPremium;
			}
			set
			{
				dirty = true;
				m_savedDatas.isSelectedCharacterPremium = value;
			}
		}

		public int unlockedCharacterCount
		{
			get
			{
				return m_savedDatas.unlockedCharacters.Count;
			}
		}

		public int selectedBallId
		{
			get
			{
				return m_savedDatas.selectedBallId;
			}
			set
			{
				dirty = true;
				m_savedDatas.selectedBallId = value;
			}
		}

		public int unlockedBallCount
		{
			get
			{
				return m_savedDatas.unlockedBalls.Count;
			}
		}

		public int selectedWorldId
		{
			get
			{
				return m_savedDatas.selectedWorldId;
			}
			set
			{
				dirty = true;
				m_savedDatas.selectedWorldId = value;
			}
		}

		public int unlockedWorldCount
		{
			get
			{
				return m_savedDatas.unlockedWorlds.Count;
			}
		}

		public static event Action onLoadComplete
		{
			add
			{
				Action action = onLoadComplete__BackingField;
				Action action2;
				do
				{
					action2 = action;
					action = Interlocked.CompareExchange(ref onLoadComplete__BackingField, (Action)Delegate.Combine(action2, value), action);
				}
				while ((object)action != action2);
			}
			remove
			{
				Action action = onLoadComplete__BackingField;
				Action action2;
				do
				{
					action2 = action;
					action = Interlocked.CompareExchange(ref onLoadComplete__BackingField, (Action)Delegate.Remove(action2, value), action);
				}
				while ((object)action != action2);
			}
		}

		public int GetUpgradeLevel(UIShopButton.UpgradeType type)
		{
			switch (type)
			{
			case UIShopButton.UpgradeType.Strength:
				return strengthLevel;
			case UIShopButton.UpgradeType.Speed:
				return speedLevel;
			case UIShopButton.UpgradeType.Bounce:
				return bounceLevel;
			default:
				return 0;
			}
		}

		public void SetUpgradeLevel(UIShopButton.UpgradeType type, int level)
		{
			switch (type)
			{
			case UIShopButton.UpgradeType.Strength:
				strengthLevel = level;
				break;
			case UIShopButton.UpgradeType.Speed:
				speedLevel = level;
				break;
			case UIShopButton.UpgradeType.Bounce:
				bounceLevel = level;
				break;
			}
		}

		public bool IsCharacterUnlocked(int characterId)
		{
			return m_savedDatas.unlockedCharacters.Contains(characterId);
		}

		public void UnlockCharacter(int characterId)
		{
			if (!m_savedDatas.unlockedCharacters.Contains(characterId))
			{
				m_savedDatas.unlockedCharacters.Add(characterId);
			}
		}

		public int UnlockRandomCharacter()
		{
			if (m_savedDatas.unlockedCharacters.Count >= ApplicationManager.assets.golfers.Length)
			{
				return -1;
			}
			// Unlock golfers in list order to match the Clubhouse milestones.
			for (int i = 0; i < ApplicationManager.assets.golfers.Length; i++)
			{
				if (!m_savedDatas.unlockedCharacters.Contains(i))
				{
					m_savedDatas.unlockedCharacters.Add(i);
					dirty = true;
					TikTokAnalytics.GolferUnlocked(i, "distance");
					return i;
				}
			}
			return -1;
		}

		public bool IsBallUnlocked(int ballId)
		{
			if (ballId == 1)
			{
				return vip || m_savedDatas.unlockedBalls.Contains(1);
			}
			return m_savedDatas.unlockedBalls.Contains(ballId);
		}

		public void UnlockBall(int ballId)
		{
			if (!m_savedDatas.unlockedBalls.Contains(ballId))
			{
				m_savedDatas.unlockedBalls.Add(ballId);
			}
			dirty = true;
		}

		public int GetBallCount(int ballId)
		{
			if (m_savedDatas.temporaryBallLaunches.ContainsKey(ballId))
			{
				return m_savedDatas.temporaryBallLaunches[ballId];
			}
			return 0;
		}

		public void AddBalls(int ballId, int count)
		{
			if (m_savedDatas.temporaryBallLaunches.ContainsKey(ballId))
			{
				m_savedDatas.temporaryBallLaunches[ballId] += count;
			}
			else
			{
				m_savedDatas.temporaryBallLaunches.Add(ballId, count);
			}
			dirty = true;
		}

		public int RemoveBall(int ballId)
		{
			if (m_savedDatas.temporaryBallLaunches.ContainsKey(ballId))
			{
				dirty = true;
				return --m_savedDatas.temporaryBallLaunches[ballId];
			}
			return 0;
		}

		public bool IsWorldUnlocked(int worldId)
		{
			return m_savedDatas.unlockedWorlds.Contains(worldId);
		}

		public void UnlockWorld(int worldId)
		{
			if (!m_savedDatas.unlockedWorlds.Contains(worldId))
			{
				m_savedDatas.unlockedWorlds.Add(worldId);
				m_savedDatas.worldDatas.Add(worldId, new SavedDatas.WorldData(1, 0, 0));
			}
			dirty = true;
		}

		public int GetWorldMultiplier(int worldId)
		{
			if (m_savedDatas.worldDatas.ContainsKey(worldId))
			{
				return m_savedDatas.worldDatas[worldId].goldMultiplier;
			}
			return 1;
		}

		public void SetWorldMultiplier(int worldId, int multiplier)
		{
			if (m_savedDatas.worldDatas.ContainsKey(worldId))
			{
				m_savedDatas.worldDatas[worldId].goldMultiplier = multiplier;
			}
		}

		public int GetWorldCurrentGoal(int worldId)
		{
			if (m_savedDatas.worldDatas.ContainsKey(worldId))
			{
				return m_savedDatas.worldDatas[worldId].currentGoal;
			}
			return 0;
		}

		public void IncrementWorldCurrentGoal(int worldId)
		{
			if (m_savedDatas.worldDatas.ContainsKey(worldId))
			{
				m_savedDatas.worldDatas[worldId].currentGoal++;
			}
		}

		public int GetWorldBestScore(int worldId)
		{
			if (m_savedDatas.worldDatas.ContainsKey(worldId))
			{
				return m_savedDatas.worldDatas[worldId].highScore;
			}
			return 0;
		}

		public void SetWorldBestScore(int worldId, int score)
		{
			if (m_savedDatas.worldDatas.ContainsKey(worldId))
			{
				m_savedDatas.worldDatas[worldId].highScore = score;
			}
		}

		public void LoadSettings()
		{
			isSoundActive = isSoundActive;
			musicVolume = musicVolume;
			sfxVolume = sfxVolume;
			language = Language.English;
			dirty = false;
		}

		public void LoadDatas()
		{
			m_playerPrefDatas = PlayerPrefDatas.LoadDatas();
			AdMgr.VirbeToggleIsOn = m_playerPrefDatas.vibrationActive;
			SavedDatas.LoadCloudDatas(OnCloudDatasLoaded);
		}

		private void OnCloudDatasLoaded(SavedDatas savedDatas)
		{
			if (savedDatas != null)
			{
				// Persist the server save locally.
				m_savedDatas = savedDatas;
				ApplicationManager.NormalizeOwnedGolferSelection();
				SavedDatas.SaveDatas(m_savedDatas);
				UnityEngine.Debug.Log("[GameDatas] Applied the server save.");
			}
			else
			{
				// Load the local save when there is no cloud save and upload it after login.
				m_savedDatas = SavedDatas.LoadDatas();
				ApplicationManager.NormalizeOwnedGolferSelection();
				if (dirty) SavedDatas.SaveDatas(m_savedDatas);
#if UNITY_EDITOR || WEB_TT || WEB_WEIXIN
				if (Game.Net.MiniGameAccountService.IsLoggedIn)
				{
					Game.Net.MiniGameAccountService.Instance.UploadSave(m_savedDatas, true);
				}
#endif
			}
			dirty = false;
			if (onLoadComplete__BackingField != null)
			{
				onLoadComplete__BackingField();
			}
		}

		public void SaveDatas()
		{
			if (dirty)
			{
				SavedDatas.SaveDatas(m_savedDatas);
				SavedDatas.SaveCloudDatas(m_savedDatas);
				m_playerPrefDatas.SaveDatas();
				dirty = false;
			}
		}

		/// <summary>Save to local and cloud storage immediately, even if there are no pending changes.</summary>
		public void ForceSaveDatas()
		{
			dirty = true;
			SaveDatas();
		}
	}
}
