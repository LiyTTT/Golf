#if UNITY_EDITOR
using System.Collections.Generic;

namespace LBT.AdFrame.Editor {
	public sealed class PlatformSdkPluginDescriptor {
		public string id;
		public int webDefineIndex;
		public string displayName;
		public string[] detectAssetPaths;
		public string sharedDetectionGroup;
	}

	public static class PlatformSdkPluginRegistry {
		// 索引与 SetWebDefine.DefineSymbolList 一致
		public static readonly PlatformSdkPluginDescriptor[] All = {
			new PlatformSdkPluginDescriptor {
				id = "vivo",
				webDefineIndex = 0,
				displayName = "VIVO 快游戏",
				detectAssetPaths = new[] { "VIVO-GAME-SDK" },
			},
			new PlatformSdkPluginDescriptor {
				id = "oppo",
				webDefineIndex = 1,
				displayName = "OPPO 快游戏",
				detectAssetPaths = new[] { "OPPO-GAME-SDK" },
			},
			new PlatformSdkPluginDescriptor {
				id = "huawei",
				webDefineIndex = 2,
				displayName = "华为快游戏",
				detectAssetPaths = new[] { "HW-WASM-SDK" },
			},
			new PlatformSdkPluginDescriptor {
				id = "xiaomi",
				webDefineIndex = 3,
				displayName = "小米快游戏",
				detectAssetPaths = new[] { "XIAOMI-minigame" },
			},
			new PlatformSdkPluginDescriptor {
				id = "honor",
				webDefineIndex = 4,
				displayName = "荣耀快游戏",
				detectAssetPaths = new[] { "QG-GAME-SDK" },
			},
			new PlatformSdkPluginDescriptor {
				id = "kuaishou",
				webDefineIndex = 5,
				displayName = "快手小游戏",
				detectAssetPaths = new[] { "KS-WASM-SDK-V2" },
			},
			new PlatformSdkPluginDescriptor {
				id = "tt",
				webDefineIndex = 6,
				displayName = "抖音小游戏",
				detectAssetPaths = new[] { "Plugins/ByteGame/com.bytedance.starksdk" },
				sharedDetectionGroup = "bytedance",
			},
			new PlatformSdkPluginDescriptor {
				id = "tiktok",
				webDefineIndex = 7,
				displayName = "TikTok",
				detectAssetPaths = new[] { "Plugins/ByteGame/com.bytedance.starksdk" },
				sharedDetectionGroup = "bytedance",
			},
			new PlatformSdkPluginDescriptor {
				id = "weixin",
				webDefineIndex = 8,
				displayName = "微信小游戏",
				detectAssetPaths = new[] { "WX-WASM-SDK-V2", "WebGLTemplates/WXTemplate" },
			},
			new PlatformSdkPluginDescriptor {
				id = "blibli",
				webDefineIndex = 9,
				displayName = "Blibli",
				detectAssetPaths = new[] { "Plugins/ByteGame/com.bytedance.starksdk" },
				sharedDetectionGroup = "bytedance",
			},
		};

		static readonly Dictionary<int, PlatformSdkPluginDescriptor> ByMacroIndex = BuildMacroIndex();
		static readonly Dictionary<string, PlatformSdkPluginDescriptor> ById = BuildIdIndex();

		static Dictionary<int, PlatformSdkPluginDescriptor> BuildMacroIndex() {
			var map = new Dictionary<int, PlatformSdkPluginDescriptor>();
			foreach (var item in All) {
				if (!map.ContainsKey(item.webDefineIndex))
					map[item.webDefineIndex] = item;
			}
			return map;
		}

		static Dictionary<string, PlatformSdkPluginDescriptor> BuildIdIndex() {
			var map = new Dictionary<string, PlatformSdkPluginDescriptor>();
			foreach (var item in All) {
				if (!string.IsNullOrEmpty(item.id))
					map[item.id] = item;
			}
			return map;
		}

		public static PlatformSdkPluginDescriptor GetByWebDefineIndex(int index) {
			return ByMacroIndex.TryGetValue(index, out var item) ? item : null;
		}

		public static PlatformSdkPluginDescriptor GetById(string id) {
			if (string.IsNullOrEmpty(id))
				return null;
			return ById.TryGetValue(id, out var item) ? item : null;
		}

		public static string GetMacroSymbol(int webDefineIndex) {
			if (webDefineIndex < 0 || webDefineIndex >= SetWebDefine.DefineSymbolList.Length)
				return null;
			return SetWebDefine.DefineSymbolList[webDefineIndex];
		}
	}
}
#endif
