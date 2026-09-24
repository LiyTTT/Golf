using System.Collections.Generic;
using System.IO;
using UnityEngine;

internal abstract class GPCTools
{
	private static string udid;

	private static char[] characters = new char[62];

	private static readonly Dictionary<SystemLanguage, string> langCodes = new Dictionary<SystemLanguage, string>
	{
		{
			SystemLanguage.Afrikaans,
			"af"
		},
		{
			SystemLanguage.Arabic,
			"ar"
		},
		{
			SystemLanguage.Basque,
			"eu"
		},
		{
			SystemLanguage.Belarusian,
			"be"
		},
		{
			SystemLanguage.Bulgarian,
			"bg"
		},
		{
			SystemLanguage.Catalan,
			"ca"
		},
		{
			SystemLanguage.Chinese,
			"zh"
		},
		{
			SystemLanguage.ChineseSimplified,
			"zh"
		},
		{
			SystemLanguage.ChineseTraditional,
			"zh"
		},
		{
			SystemLanguage.Czech,
			"cs"
		},
		{
			SystemLanguage.Danish,
			"da"
		},
		{
			SystemLanguage.Dutch,
			"nl"
		},
		{
			SystemLanguage.English,
			"en"
		},
		{
			SystemLanguage.Estonian,
			"et"
		},
		{
			SystemLanguage.Faroese,
			"fo"
		},
		{
			SystemLanguage.Finnish,
			"fi"
		},
		{
			SystemLanguage.French,
			"fr"
		},
		{
			SystemLanguage.German,
			"de"
		},
		{
			SystemLanguage.Greek,
			"el"
		},
		{
			SystemLanguage.Hebrew,
			"he"
		},
		{
			SystemLanguage.Hungarian,
			"hu"
		},
		{
			SystemLanguage.Icelandic,
			"is"
		},
		{
			SystemLanguage.Indonesian,
			"id"
		},
		{
			SystemLanguage.Italian,
			"it"
		},
		{
			SystemLanguage.Japanese,
			"ja"
		},
		{
			SystemLanguage.Korean,
			"ko"
		},
		{
			SystemLanguage.Latvian,
			"lv"
		},
		{
			SystemLanguage.Lithuanian,
			"lt"
		},
		{
			SystemLanguage.Norwegian,
			"no"
		},
		{
			SystemLanguage.Polish,
			"pl"
		},
		{
			SystemLanguage.Portuguese,
			"pt"
		},
		{
			SystemLanguage.Romanian,
			"ro"
		},
		{
			SystemLanguage.Russian,
			"ru"
		},
		{
			SystemLanguage.SerboCroatian,
			"sr"
		},
		{
			SystemLanguage.Slovak,
			"sk"
		},
		{
			SystemLanguage.Slovenian,
			"sl"
		},
		{
			SystemLanguage.Spanish,
			"es"
		},
		{
			SystemLanguage.Swedish,
			"sv"
		},
		{
			SystemLanguage.Thai,
			"th"
		},
		{
			SystemLanguage.Turkish,
			"tr"
		},
		{
			SystemLanguage.Ukrainian,
			"uk"
		},
		{
			SystemLanguage.Vietnamese,
			"vi"
		},
		{
			SystemLanguage.Unknown,
			"en"
		}
	};

	internal static string GetUDID()
	{
		if (udid != null)
		{
			return udid;
		}
		if (SystemInfo.deviceUniqueIdentifier != "n/a")
		{
			return udid = SystemInfo.deviceUniqueIdentifier;
		}
		if (IsAndroid())
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("android.telephony.TelephonyManager");
			string text = androidJavaObject.Call<string>("getDeviceId", new object[0]);
			if (text != null)
			{
				return udid = text;
			}
		}
		return GetCustomUDID();
	}

	private static string GetCustomUDID()
	{
		if (PlayerPrefs.HasKey("udid"))
		{
			return udid = PlayerPrefs.GetString("udid");
		}
		udid = BuildNewKey();
		PlayerPrefs.SetString("udid", udid);
		PlayerPrefs.Save();
		return udid;
	}

	private static string BuildNewKey()
	{
		for (int i = 0; i < 26; i++)
		{
			characters[i] = (char)(97 + i);
			characters[i + 26] = (char)(65 + i);
		}
		for (int j = 0; j < 10; j++)
		{
			characters[52 + j] = (char)(48 + j);
		}
		string text = "gp";
		for (int k = 0; k < 32; k++)
		{
			int num = Random.Range(0, characters.Length);
			text += characters[num];
		}
		return text;
	}

	internal static bool IsTablet()
	{
		string deviceModel = SystemInfo.deviceModel;
		if (deviceModel.Contains("iPhone"))
		{
			return false;
		}
		if (deviceModel.Contains("iPad"))
		{
			return true;
		}
		if (IsAndroid() && DeviceDiagonalSizeInInches() > 6.5f)
		{
			return true;
		}
		return false;
	}

	private static float DeviceDiagonalSizeInInches()
	{
		float f = (float)Screen.width / Screen.dpi;
		float f2 = (float)Screen.height / Screen.dpi;
		float num = Mathf.Sqrt(Mathf.Pow(f, 2f) + Mathf.Pow(f2, 2f));
		GPCLogs.Log("Getting device inches: " + num, GPCLogs.LogLevel.ALL_EVENTS);
		return num;
	}

	internal static string GetCountry()
	{
		string text = PreciseLocale.GetRegion();
		if (text == null)
		{
			text = "US";
		}
		if (text.Length > 2)
		{
			text = text[0] + string.Empty + text[1];
		}
		return text;
	}

	internal static string GetLanguage()
	{
		if (langCodes.ContainsKey(Application.systemLanguage))
		{
			return langCodes[Application.systemLanguage];
		}
		return langCodes[SystemLanguage.Unknown];
	}

	internal static bool IsLandscape()
	{
		return Screen.width > Screen.height;
	}

	internal static bool IsAndroid()
	{
		return Application.platform == RuntimePlatform.Android;
	}

	internal static GPCPlacement FindPlacementsByInfos(List<GPCPlacement> placementList, GPCPlacement.AppInfos infos)
	{
		for (int i = 0; i < placementList.Count; i++)
		{
			if (placementList[i].Match(infos))
			{
				return placementList[i];
			}
		}
		GPCLogs.LogError("Could not find searched placement");
		return null;
	}

	internal static GPCPlacement FindPlacementsByInfos(List<GPCPlacement> placementList, GPCPlacement.SquareInfos infos)
	{
		for (int i = 0; i < placementList.Count; i++)
		{
			if (placementList[i].Match(infos))
			{
				return placementList[i];
			}
		}
		GPCLogs.LogError("Could not find searched placement");
		return null;
	}

	internal static string FilenameFromURL(string url)
	{
		string fileName = Path.GetFileName(url);
		DirectoryInfo directoryInfo = new DirectoryInfo(Application.persistentDataPath + "/.GPCTemp/");
		if (!directoryInfo.Exists)
		{
			directoryInfo.Create();
		}
		return Application.persistentDataPath + "/.GPCTemp/" + fileName;
	}

	internal static void LoadTextureFromFile(Texture2D texture, string filename)
	{
		texture.LoadImage(File.ReadAllBytes(filename));
	}
}
