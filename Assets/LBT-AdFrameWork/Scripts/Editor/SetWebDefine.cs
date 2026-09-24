using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR
[InitializeOnLoad]
public class SetWebDefine {
	public static readonly string[] DefineSymbolList = {
		"WEB_VIVO",
		"WEB_OPPO",
		"WEB_HUAWEI",
		"WEB_XIAOMI",
		"WEB_HONOR",
		"WEB_KUAISHOU",
		"WEB_TT",
		"WEB_TICKTOK",
		"WEB_WEIXIN",
		"WEB_BLIBLI",
		"WEB_EDITOR",
	};

	static readonly Dictionary<Platform, string> PlatformDefineMap = new Dictionary<Platform, string> {
		{ Platform.VivoRpk, "WEB_VIVO" },
		{ Platform.VivoApk, "WEB_VIVO" },
		{ Platform.OppoRpk, "WEB_OPPO" },
		{ Platform.OppoApk, "WEB_OPPO" },
		{ Platform.HwRpk, "WEB_HUAWEI" },
		{ Platform.HwApk, "WEB_HUAWEI" },
		{ Platform.XmRpk, "WEB_XIAOMI" },
		{ Platform.XmApk, "WEB_XIAOMI" },
		{ Platform.HonorRpk, "WEB_HONOR" },
		{ Platform.HonorApk, "WEB_HONOR" },
		{ Platform.Kwai, "WEB_KUAISHOU" },
		{ Platform.TT, "WEB_TT" },
		{ Platform.TikTok, "WEB_TICKTOK" },
		{ Platform.Wx, "WEB_WEIXIN" },
		{ Platform.Blibli, "WEB_BLIBLI" },
		{ Platform.Editor, "WEB_EDITOR" },
	};

	static readonly Dictionary<string, Platform> DefinePlatformMap = BuildDefinePlatformMap();

	static Dictionary<string, Platform> BuildDefinePlatformMap() {
		var map = new Dictionary<string, Platform>();
		foreach (var pair in PlatformDefineMap) {
			if (!map.ContainsKey(pair.Value)) {
				map[pair.Value] = pair.Key;
			}
		}
		return map;
	}

	public static string GetWebGLDefineSymbols() {
		return PlayerSettings.GetScriptingDefineSymbolsForGroup(BuildTargetGroup.WebGL);
	}

	public static List<string> GetActiveWebDefineMacros() {
		var symbols = GetWebGLDefineSymbols();
		var result = new List<string>();
		foreach (var symbol in DefineSymbolList) {
			if (ContainsSymbol(symbols, symbol)) {
				result.Add(symbol);
			}
		}
		return result;
	}

	public static string GetDefineSymbol(Platform platform) {
		return PlatformDefineMap.TryGetValue(platform, out var symbol) ? symbol : null;
	}

	public static Platform? GetPlatformFromDefineSymbol(string symbol) {
		if (string.IsNullOrEmpty(symbol)) {
			return null;
		}
		return DefinePlatformMap.TryGetValue(symbol, out var platform) ? platform : (Platform?)null;
	}

	public static int? GetMacroIndex(string symbol) {
		if (string.IsNullOrEmpty(symbol)) {
			return null;
		}
		for (int i = 0; i < DefineSymbolList.Length; i++) {
			if (DefineSymbolList[i] == symbol) {
				return i;
			}
		}
		return null;
	}

	public static bool ContainsSymbol(string symbols, string symbol) {
		if (string.IsNullOrWhiteSpace(symbols) || string.IsNullOrEmpty(symbol)) {
			return false;
		}
		return symbols.Split(';').Select(s => s.Trim()).Any(s => s == symbol);
	}

	public static string GetPlatformDescription(Platform platform) {
		switch (platform) {
			case Platform.VivoRpk:
			case Platform.VivoApk: return "VIVO平台";
			case Platform.OppoRpk:
			case Platform.OppoApk: return "OPPO平台";
			case Platform.HwRpk:
			case Platform.HwApk: return "华为平台";
			case Platform.XmRpk:
			case Platform.XmApk: return "小米平台";
			case Platform.HonorRpk:
			case Platform.HonorApk: return "荣耀平台";
			case Platform.Kwai: return "快手平台";
			case Platform.TT: return "抖音平台";
			case Platform.TikTok: return "TikTok平台";
			case Platform.Wx: return "微信平台";
			case Platform.Blibli: return "Blibli平台";
			case Platform.Editor: return "Editor调试";
			default: return platform.ToString();
		}
	}

	public static string GetPlatformDescription(int index) {
		if (index < 0 || index >= DefineSymbolList.Length) {
			return "未知平台";
		}
		var platform = GetPlatformFromDefineSymbol(DefineSymbolList[index]);
		return platform.HasValue ? GetPlatformDescription(platform.Value) : "未知平台";
	}

	public static void SetWebDefineSymbols(Platform platform) {
		var targetSymbol = GetDefineSymbol(platform);
		if (string.IsNullOrEmpty(targetSymbol)) {
			Debug.LogWarning($"平台 {platform} 无对应 WebGL 宏，跳过设置。");
			return;
		}

		var defineSymbols = GetWebGLDefineSymbols();
		for (int i = 0; i < DefineSymbolList.Length; i++) {
			UpdateDefineSymbol(ref defineSymbols, DefineSymbolList[i], DefineSymbolList[i] == targetSymbol);
		}

		defineSymbols = defineSymbols.Replace(";;", ";").Trim(';');
		PlayerSettings.SetScriptingDefineSymbolsForGroup(BuildTargetGroup.WebGL, defineSymbols);
		Debug.Log($"平台设置已更新: {platform} → {targetSymbol} 已启用");
	}

	static void UpdateDefineSymbol(ref string symbols, string symbol, bool enable) {
		bool hasSymbol = ContainsSymbol(symbols, symbol);
		if (enable && !hasSymbol) {
			symbols += (symbols.Length > 0 ? ";" : "") + symbol;
		}
		else if (!enable && hasSymbol) {
			var parts = symbols.Split(';')
				.Select(s => s.Trim())
				.Where(s => !string.IsNullOrEmpty(s) && s != symbol);
			symbols = string.Join(";", parts);
		}
	}
}
#endif
