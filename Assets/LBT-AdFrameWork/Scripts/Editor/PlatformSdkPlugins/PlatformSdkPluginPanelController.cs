#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace LBT.AdFrame.Editor {
	public class PlatformSdkPluginPanelController {
		public AdFrameUpdateSettings settings;
		public PlatformSdkManifest manifest;
		public PlatformSdkMatchReport matchReport;
		public string statusMessage = "";
		public MessageType statusType = MessageType.Info;
		public Vector2 scrollPosition;

		VisualElement repaintTarget;

		public void BindRepaintTarget(VisualElement target) {
			repaintTarget = target;
		}

		void RequestRepaint() {
			repaintTarget?.MarkDirtyRepaint();
			if (repaintTarget?.panel != null) {
				foreach (var window in Resources.FindObjectsOfTypeAll<EditorWindow>()) {
					if (window.rootVisualElement == repaintTarget.panel.visualTree)
						window.Repaint();
				}
			}
		}

		public void Reload() {
			settings = AdFrameUpdateSettingsUtility.LoadOrCreate();
			ScanProject();
		}

		public void ScanProject() {
			matchReport = PlatformSdkPluginService.AnalyzeMacroMatch(manifest);
		}

		public void FetchManifest() {
			settings ??= AdFrameUpdateSettingsUtility.LoadOrCreate();
			var serverUrl = AdFrameUpdateSettingsUtility.GetPlatformSdkServerBaseUrl(settings);
			var result = PlatformSdkPluginService.FetchManifest(serverUrl);
			if (!result.success) {
				statusType = MessageType.Error;
				statusMessage = "获取 manifest 失败: " + result.error;
				return;
			}

			manifest = result.manifest;
			ScanProject();
			statusType = MessageType.Info;
			statusMessage = $"已加载 manifest（{manifest.packages.Length} 个平台包）。";
			RequestRepaint();
		}

		string GetPlatformSdkServerUrl() {
			settings ??= AdFrameUpdateSettingsUtility.LoadOrCreate();
			return AdFrameUpdateSettingsUtility.GetPlatformSdkServerBaseUrl(settings);
		}

		public void DownloadAndImport(PlatformSdkPackageEntry entry) {
			settings ??= AdFrameUpdateSettingsUtility.LoadOrCreate();
			if (entry == null || string.IsNullOrEmpty(entry.fileName)) {
				ShowDownloadError("包信息不完整，无法下载。");
				return;
			}

			var serverUrl = GetPlatformSdkServerUrl();
			var url = PlatformSdkPluginService.BuildPackageUrl(serverUrl, entry.fileName);
			statusType = MessageType.Info;
			statusMessage = "正在下载 " + entry.fileName + " …";
			RequestRepaint();

			try {
				if (!PlatformSdkPluginService.DownloadPackage(serverUrl, entry, out var path, out var error)) {
					ShowDownloadError(string.IsNullOrEmpty(error) ? "下载失败。" : error);
					return;
				}

				statusType = MessageType.Info;
				statusMessage = "已下载 " + entry.fileName + "，请在导入窗口中确认。";
				RequestRepaint();
				PlatformSdkPluginService.ImportDownloadedPackage(path);
				ScanProject();
				RequestRepaint();
			}
			catch (Exception ex) {
				ShowDownloadError(ex.Message + "\n" + url);
			}
			finally {
				EditorUtility.ClearProgressBar();
			}
		}

		void ShowDownloadError(string message) {
			statusType = MessageType.Error;
			statusMessage = message;
			RequestRepaint();
			EditorUtility.DisplayDialog("平台 SDK 下载失败", message, "确定");
		}

		public void OnGUI() {
			settings ??= AdFrameUpdateSettingsUtility.LoadOrCreate();
			matchReport ??= PlatformSdkPluginService.AnalyzeMacroMatch(manifest);

			scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
			EditorGUILayout.BeginVertical();
			EditorGUILayout.Space(4);
			EditorGUILayout.LabelField("平台 SDK 插件", EditorStyles.boldLabel);
			EditorGUILayout.LabelField(
				"从服务器下载各平台 unitypackage，并检测工程内 SDK 是否与当前 WebGL 宏匹配。",
				EditorStyles.wordWrappedMiniLabel);

			EditorGUILayout.Space(6);
			DrawMatchSection();
			EditorGUILayout.Space(8);
			DrawServerSettingsSection();
			EditorGUILayout.Space(8);
			DrawManifestSection();

			if (!string.IsNullOrEmpty(statusMessage))
				EditorGUILayout.HelpBox(statusMessage, statusType);
			EditorGUILayout.EndVertical();
			EditorGUILayout.EndScrollView();
		}

		void DrawMatchSection() {
			EditorGUILayout.LabelField("工程检测", EditorStyles.boldLabel);

			EditorGUILayout.BeginHorizontal();
			if (GUILayout.Button("重新扫描工程", GUILayout.Height(26))) {
				ScanProject();
				RequestRepaint();
			}
			EditorGUILayout.EndHorizontal();

			DrawMatchHelpBox(matchReport);

			EditorGUILayout.Space(4);
			EditorGUILayout.LabelField("当前 WebGL 宏", matchReport.activeMacro ?? "（未设置）");
			var activePlatform = SetWebDefine.GetPlatformFromDefineSymbol(matchReport.activeMacro);
			if (activePlatform.HasValue) {
				EditorGUILayout.LabelField("对应平台", SetWebDefine.GetPlatformDescription(activePlatform.Value));
			}
			else if (matchReport.activeMacroIndex != null && matchReport.activeMacroIndex >= 0) {
				EditorGUILayout.LabelField("对应平台", SetWebDefine.GetPlatformDescription(matchReport.activeMacroIndex.Value));
			}

			EditorGUILayout.Space(4);
			EditorGUILayout.LabelField("已检测到的 SDK", EditorStyles.miniBoldLabel);
			if (matchReport.installed == null || matchReport.installed.Length == 0) {
				EditorGUILayout.LabelField("（无）", EditorStyles.miniLabel);
			}
			else {
				foreach (var item in matchReport.installed) {
					EditorGUILayout.LabelField(
						$"• {item.descriptor.displayName}  →  Assets/{item.matchedPath}",
						EditorStyles.miniLabel);
				}
			}

			if (matchReport.suggestedDownload != null &&
			    matchReport.status != PlatformSdkMatchStatus.Matched &&
			    matchReport.status != PlatformSdkMatchStatus.EditorMode) {
				EditorGUILayout.Space(4);
				EditorGUILayout.LabelField("建议下载", EditorStyles.miniBoldLabel);
				DrawPackageEntry(matchReport.suggestedDownload, highlight: true);
			}
		}

		static void DrawMatchHelpBox(PlatformSdkMatchReport report) {
			if (report == null)
				return;

			var type = report.status switch {
				PlatformSdkMatchStatus.Matched => MessageType.Info,
				PlatformSdkMatchStatus.EditorMode => MessageType.None,
				PlatformSdkMatchStatus.MacroNotSet => MessageType.Warning,
				PlatformSdkMatchStatus.MultipleMacros => MessageType.Error,
				PlatformSdkMatchStatus.MissingPlugin => MessageType.Warning,
				PlatformSdkMatchStatus.WrongPluginInstalled => MessageType.Error,
				PlatformSdkMatchStatus.MultiplePluginsInstalled => MessageType.Error,
				_ => MessageType.Info,
			};

			var text = report.summary;
			if (!string.IsNullOrEmpty(report.recommendation))
				text += "\n\n" + report.recommendation;

			EditorGUILayout.HelpBox(text, type);
		}

		void DrawServerSettingsSection() {
			EditorGUILayout.LabelField("服务器设置", EditorStyles.boldLabel);
			EditorGUILayout.HelpBox(
				"平台 SDK 使用独立目录，与框架更新（manifest.json / zip）分开。\n" +
				"示例：IIS 物理路径 F:\\LBT_AdFrame\\platform-sdk\n" +
				"→ URL http://BF-202505151054:8088/platform-sdk\n\n" +
				"若 manifest 能加载但 .unitypackage 下载 404，需在 IIS 注册 MIME：\n" +
				"扩展名 .unitypackage → application/octet-stream",
				MessageType.Info);

			settings.platformSdkServerBaseUrl = EditorGUILayout.TextField(
				new GUIContent("插件服务器地址", "留空则自动使用「框架更新服务器/platform-sdk」"),
				settings.platformSdkServerBaseUrl ?? string.Empty);

			var effectiveUrl = GetPlatformSdkServerUrl();
			EditorGUILayout.LabelField("当前生效地址", effectiveUrl, EditorStyles.wordWrappedMiniLabel);
			EditorGUILayout.LabelField(
				"Manifest URL",
				PlatformSdkPluginService.BuildManifestUrl(effectiveUrl),
				EditorStyles.miniLabel);

			if (AdFrameMaintainerBridge.IsMaintainer) {
				settings.platformSdkPublishDirectory = EditorGUILayout.TextField(
					new GUIContent("本地发布目录", "维护者：将 manifest 与 unitypackage 复制到此目录"),
					settings.platformSdkPublishDirectory ?? string.Empty);
				EditorGUILayout.LabelField(
					"当前发布目录",
					AdFrameUpdateSettingsUtility.GetPlatformSdkPublishDirectory(settings),
					EditorStyles.miniLabel);

				if (GUILayout.Button("部署 IIS web.config（注册 .unitypackage MIME）", GUILayout.Height(26))) {
					var result = PlatformSdkPluginIisUtility.DeployWebConfigForSettings(settings);
					statusType = result.success ? MessageType.Info : MessageType.Error;
					statusMessage = result.success
						? "IIS web.config 已部署。请重启 IIS 站点或回收应用程序池后重试下载。\n" + result.message
						: "部署失败: " + result.message;
					RequestRepaint();
				}
			}

			if (GUILayout.Button("保存服务器设置", GUILayout.Height(24))) {
				AdFrameUpdateSettingsUtility.Save(settings);
				statusType = MessageType.Info;
				statusMessage = "已保存 platformSdk 服务器设置到 update-settings.json";
				RequestRepaint();
			}
		}

		void DrawManifestSection() {
			EditorGUILayout.LabelField("服务器插件包", EditorStyles.boldLabel);
			var serverUrl = GetPlatformSdkServerUrl();
			EditorGUILayout.LabelField("服务器地址", serverUrl);
			EditorGUILayout.LabelField("Manifest", PlatformSdkPluginService.ManifestFileName, EditorStyles.miniLabel);

			EditorGUILayout.BeginHorizontal();
			if (GUILayout.Button("获取插件列表", GUILayout.Height(26)))
				FetchManifest();
			GUI.enabled = manifest != null;
			if (GUILayout.Button("刷新检测", GUILayout.Height(26)))
				ScanProject();
			GUI.enabled = true;
			EditorGUILayout.EndHorizontal();

			if (manifest == null || manifest.packages == null || manifest.packages.Length == 0) {
				EditorGUILayout.HelpBox(
					"尚未加载 manifest。请将 platform-sdk-manifest.json 与各 .unitypackage 放到插件服务器目录。\n" +
					"示例见 Scripts/Editor/PlatformSdkPlugins/platform-sdk-manifest.example.json",
					MessageType.Info);
				return;
			}

			EditorGUILayout.Space(4);
			foreach (var entry in manifest.packages.OrderBy(p => PlatformSdkPluginRegistry.GetById(p.id)?.webDefineIndex ?? 99)) {
				var descriptor = PlatformSdkPluginRegistry.GetById(entry.id);
				var macro = descriptor != null ? PlatformSdkPluginRegistry.GetMacroSymbol(descriptor.webDefineIndex) : entry.id;
				var installed = matchReport?.installed?.Any(i =>
					string.Equals(i.descriptor.id, entry.id, StringComparison.OrdinalIgnoreCase) ||
					(descriptor != null && i.descriptor.webDefineIndex == descriptor.webDefineIndex)) == true;

				EditorGUILayout.BeginVertical("box");
				EditorGUILayout.LabelField(descriptor?.displayName ?? entry.id, EditorStyles.boldLabel);
				EditorGUILayout.LabelField("宏", macro ?? "-", EditorStyles.miniLabel);
				DrawPackageEntry(entry, highlight: false);
				if (installed)
					EditorGUILayout.LabelField("状态", "工程内已检测到 SDK", EditorStyles.miniLabel);
				EditorGUILayout.EndVertical();
				EditorGUILayout.Space(2);
			}
		}

		void DrawPackageEntry(PlatformSdkPackageEntry entry, bool highlight) {
			if (entry == null)
				return;

			EditorGUILayout.LabelField("文件", entry.fileName);
			if (!string.IsNullOrEmpty(entry.version))
				EditorGUILayout.LabelField("版本", entry.version);
			if (!string.IsNullOrEmpty(entry.releaseNotes))
				EditorGUILayout.LabelField("说明", entry.releaseNotes, EditorStyles.wordWrappedMiniLabel);

			EditorGUILayout.BeginHorizontal();
			GUI.backgroundColor = highlight ? new Color(0.55f, 0.78f, 0.95f) : Color.white;
			if (GUILayout.Button("下载并导入", GUILayout.Height(24)))
				DownloadAndImport(entry);
			GUI.backgroundColor = Color.white;
			EditorGUILayout.EndHorizontal();
		}

		public bool HasPluginMismatch() {
			matchReport ??= PlatformSdkPluginService.AnalyzeMacroMatch(manifest);
			return matchReport.status is PlatformSdkMatchStatus.MissingPlugin
				or PlatformSdkMatchStatus.WrongPluginInstalled
				or PlatformSdkMatchStatus.MultiplePluginsInstalled;
		}
	}
}
#endif
