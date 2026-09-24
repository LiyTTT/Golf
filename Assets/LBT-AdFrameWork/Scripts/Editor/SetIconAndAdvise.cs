using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace LBT.AdFrame {
	public class SetIconAndAdvise {
		public const string ICON_REPLACE_PATH = "Assets/LBT-AdFrameWork/Extra/Sprites/UI/0启动页/icon.png";
		public const string ADVISE_IMG_REPLACE_PATH = "Assets/LBT-AdFrameWork/Extra/Sprites/UI/0启动页/advise.png";
		public static Texture2D LoadTextureFromPath(string assetPath = ICON_REPLACE_PATH) {
			if (string.IsNullOrEmpty(assetPath)) return null;
			Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
			if (tex == null) {
				Debug.LogWarning($"无法加载贴图: {assetPath}");
			}
			return tex;
		}

		public static bool ReplaceIconAndAdviseImg(AdParamScriptObject adParamScriptObject) {
			if (adParamScriptObject == null) {
				Debug.LogWarning("AdParamScriptObject为null，无法替换");
				return false;
			}
			return ReplaceIconAndAdviseImg(adParamScriptObject.GetAdParam());
		}

		public static bool ReplaceIconAndAdviseImg(AdParam param) {
			if (param == null) {
				Debug.LogWarning("无当前参数，无法替换");
				return false;
			}
			bool changed = false;
			if (param.Icon != null && !string.IsNullOrEmpty(ICON_REPLACE_PATH)) {
				string src = AssetDatabase.GetAssetPath(param.Icon);
				if (!string.IsNullOrEmpty(src) && CopyTextureToPath(src, ICON_REPLACE_PATH)) {
					changed = true;
				}
			}
			if (param.AdviseImg != null && !string.IsNullOrEmpty(ADVISE_IMG_REPLACE_PATH)) {
				string src = AssetDatabase.GetAssetPath(param.AdviseImg);
				if (!string.IsNullOrEmpty(src) && CopyTextureToPath(src, ADVISE_IMG_REPLACE_PATH)) {
					changed = true;
				}
			}
			if (changed) {
				AssetDatabase.Refresh();
				Debug.Log("已替换小黑图和Icon到指定路径");
			}
			else if (param.Icon == null && param.AdviseImg == null) {
				Debug.LogWarning("当前参数无Icon和小黑图，无法替换");
			}
			else if (string.IsNullOrEmpty(ICON_REPLACE_PATH) && string.IsNullOrEmpty(ADVISE_IMG_REPLACE_PATH)) {
				Debug.LogWarning("请先在广告参数SO中配置 iconReplacePath 和 adviseImgReplacePath");
			}
			return changed;
		}
		public static bool CopyTextureToPath(string srcAssetPath, string destAssetPath) {
			string projectRoot = Path.GetDirectoryName(Application.dataPath);
			if (string.IsNullOrEmpty(projectRoot)) return false;
			string srcFull = Path.Combine(projectRoot, srcAssetPath.Replace('/', Path.DirectorySeparatorChar));
			string destFull = Path.Combine(projectRoot, destAssetPath.Replace('/', Path.DirectorySeparatorChar));
			if (!File.Exists(srcFull)) return false;
			string destDir = Path.GetDirectoryName(destFull);
			if (!string.IsNullOrEmpty(destDir) && !Directory.Exists(destDir)) {
				Directory.CreateDirectory(destDir);
			}
			try {
				File.Copy(srcFull, destFull, true);
				return true;
			}
			catch (Exception ex) {
				Debug.LogError($"复制贴图失败: {ex.Message}");
				return false;
			}
		}
	}
}