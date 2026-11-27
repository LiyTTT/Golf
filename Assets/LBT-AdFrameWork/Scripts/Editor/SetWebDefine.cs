using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR
[InitializeOnLoad]
public class SetWebDefine {
	private static int selectedPlatformIndex = 4;
	private static string defineSymbols;
	private static readonly string[] defineSymbolList = {
		"WEB_VIVO",
		"WEB_OPPO",
		"WEB_HUAWEI",
		"WEB_XIAOMI",
		"WEB_HONOR",
		"WEB_KUAISHOU",
		"WEB_TT",
		"WEB_TIKTOK",
		"WEB_WEIXIN",
		"WEB_BLIBLI",
		"WEB_EDITOR"
	};

	public static void ApplyDefineSymbols() {
		defineSymbols = PlayerSettings.GetScriptingDefineSymbolsForGroup(BuildTargetGroup.WebGL);
		// 处理每个平台的宏定义
		for (int i = 0; i < defineSymbolList.Length; i++) {
			UpdateDefineSymbol(defineSymbolList[i], selectedPlatformIndex == i);
		}
		// 清理多余的分号
		defineSymbols = defineSymbols.Replace(";;", ";").Trim(';');
		PlayerSettings.SetScriptingDefineSymbolsForGroup(BuildTargetGroup.WebGL, defineSymbols);
		Debug.Log($"平台设置已更新: {defineSymbolList[selectedPlatformIndex]} 已启用");
	}

	private static void UpdateDefineSymbol(string symbol, bool enable) {
		bool containsSymbol = defineSymbols.Contains(symbol);

		if (enable && !containsSymbol) {
			defineSymbols += (defineSymbols.Length > 0 ? ";" : "") + symbol;
		}
		else if (!enable && containsSymbol) {
			defineSymbols = defineSymbols.Replace(symbol + ";", "")
									   .Replace(";" + symbol, "")
									   .Replace(symbol, "");
		}
	}

	public static void SetWebDefineSymbols(Platform platform) {
		switch (platform) {
			case Platform.VivoRpk:
				selectedPlatformIndex = 0;
				break;
			case Platform.OppoRpk:
				selectedPlatformIndex = 1;
				break;
			case Platform.HwRpk:
				selectedPlatformIndex = 2;
				break;
			case Platform.XmRpk:
				selectedPlatformIndex = 3;
				break;
			case Platform.HonorRpk:
				selectedPlatformIndex = 4;
				break;
			case Platform.Kwai:
				selectedPlatformIndex = 5;
				break;
			case Platform.TT:
				selectedPlatformIndex = 6;
				break;
			case Platform.TikTok:
				selectedPlatformIndex = 7;
				break;
			case Platform.Wx:
				selectedPlatformIndex = 8;
				break;
			case Platform.Blibli:
				selectedPlatformIndex = 9;
				break;
			case Platform.Editor:
				selectedPlatformIndex = 10;
				break;
		}
		ApplyDefineSymbols();
	}
}
#endif