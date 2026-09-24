#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace LBT.AdFrame.Editor {
	public class AdFrameUpdatePanelController {
		public enum SubTab {
			Update = 0,
			Restore = 1,
			Settings = 2,
			Pack = 99,
		}

		public SubTab currentTab = SubTab.Update;
		public AdFrameUpdateSettings settings;
		public string statusMessage = "";
		public MessageType statusType = MessageType.Info;

		AdFrameUpdateManifest fetchedManifest;
		AdFramePackageEntry fetchedPackage;
		AdFramePackageEntry[] sortedPackages = Array.Empty<AdFramePackageEntry>();
		public string localVersion = "?";
		public string remoteVersion = "?";
		public int selectedPackageIndex;

		public int selectedBackupIndex;
		public string[] backupLabels = Array.Empty<string>();
		public string[] backupPaths = Array.Empty<string>();

		public string packOutputDirectory = "";
		public string packReleaseNotes = "";
		public string lastPackReport = "";
		public string packVersionDraft = "";
		public string packChangelogDraft = "";
		bool maintainerDraftsLoaded;

		public bool IsMaintainer => AdFrameMaintainerBridge.IsMaintainer;

		public void Reload() {
			settings = AdFrameUpdateSettingsUtility.LoadOrCreate();
			localVersion = AdFrameVersion.ReadLocalVersion();
			packOutputDirectory = string.IsNullOrWhiteSpace(settings.iisPublishDirectory)
				? System.IO.Path.Combine(AdFrameVersion.GetProjectRootPath(), "AdFramePublish")
				: settings.iisPublishDirectory;
			maintainerDraftsLoaded = false;
			RefreshBackupList();
		}

		public void EnsureMaintainerDraftsLoaded() {
			if (maintainerDraftsLoaded)
				return;
			LoadMaintainerDraftsFromReadme();
		}

		public void LoadMaintainerDraftsFromReadme() {
			packVersionDraft = AdFrameVersion.ReadLocalVersion();
			packChangelogDraft = ReadLatestChangelogBlock();
			maintainerDraftsLoaded = true;
		}

		static string ReadLatestChangelogBlock() {
			var diskPath = System.IO.Path.GetFullPath(
				AdFrameVersion.ReadmeAssetPath.Replace('/', System.IO.Path.DirectorySeparatorChar));
			if (!System.IO.File.Exists(diskPath))
				return string.Empty;

			var lines = System.IO.File.ReadAllLines(diskPath);
			var version = AdFrameVersion.ReadLocalVersion();
			var header = $"=============================version{version}=============================";
			var start = -1;
			for (var i = 0; i < lines.Length; i++) {
				if (string.Equals(lines[i].Trim(), header, StringComparison.OrdinalIgnoreCase)) {
					start = i + 1;
					break;
				}
			}

			if (start < 0)
				return string.Empty;

			var bodyLines = new System.Collections.Generic.List<string>();
			for (var i = start; i < lines.Length; i++) {
				var line = lines[i].Trim();
				if (line.StartsWith("====") || line.StartsWith("----"))
					break;
				if (string.IsNullOrEmpty(line))
					continue;
				bodyLines.Add(line.TrimStart('+'));
			}

			return string.Join("\n", bodyLines);
		}

		public string[] GetSubTabLabels() {
			return new[] { "检查更新", "恢复备份", "设置", "发布打包" };
		}

		public SubTab GetSubTabFromToolbarIndex(int index) {
			return index switch {
				0 => SubTab.Update,
				1 => SubTab.Restore,
				2 => SubTab.Settings,
				3 => SubTab.Pack,
				_ => SubTab.Update,
			};
		}

		public int GetToolbarIndexFromSubTab(SubTab tab) {
			return tab switch {
				SubTab.Update => 0,
				SubTab.Restore => 1,
				SubTab.Settings => 2,
				SubTab.Pack => 3,
				_ => 0,
			};
		}

		public void OnGUI() {
			settings ??= AdFrameUpdateSettingsUtility.LoadOrCreate();
			localVersion = AdFrameVersion.ReadLocalVersion();

			EditorGUILayout.BeginVertical();
			EditorGUILayout.Space(4);
			EditorGUILayout.LabelField("LBT 广告框架", EditorStyles.boldLabel);
			EditorGUILayout.LabelField("当前版本", AdFrameVersion.FormatDisplayVersion(localVersion));

			var labels = GetSubTabLabels();
			var toolbarIndex = GetToolbarIndexFromSubTab(currentTab);

			toolbarIndex = GUILayout.Toolbar(toolbarIndex, labels);
			currentTab = GetSubTabFromToolbarIndex(toolbarIndex);

			EditorGUILayout.Space(4);
			switch (currentTab) {
				case SubTab.Update:
					DrawUpdateTab();
					break;
				case SubTab.Restore:
					DrawRestoreTab();
					break;
				case SubTab.Settings:
					DrawSettingsTab();
					break;
				case SubTab.Pack:
					if (!AdFrameMaintainerBridge.TryDrawPackTab(this))
						EditorGUILayout.HelpBox("发布模块未加载。", MessageType.Warning);
					break;
			}

			if (!string.IsNullOrEmpty(statusMessage))
				EditorGUILayout.HelpBox(statusMessage, statusType);
			EditorGUILayout.EndVertical();
		}

		void DrawUpdateTab() {
			EditorGUILayout.HelpBox(
				"更新前会自动备份整个 Assets/LBT-AdFrameWork 到工程根目录 LBT-AdFrameWork_Backups。\n" +
				"update-settings.json 中列出的「保留路径」不会被覆盖。\n" +
				"广告参数 SO 在 Assets/Resources 与 Assets/Editor/Lbt，不在框架包内，不会受影响。",
				MessageType.Info);

			EditorGUILayout.LabelField("更新服务器", settings.serverBaseUrl);

			EditorGUILayout.BeginHorizontal();
			if (GUILayout.Button("检查更新", GUILayout.Height(28)))
				CheckForUpdates();

			var selected = GetSelectedPackage();
			GUI.enabled = selected != null;
			if (GUILayout.Button("下载并应用更新", GUILayout.Height(28)))
				DownloadAndApplyUpdate();
			GUI.enabled = true;
			EditorGUILayout.EndHorizontal();

			if (sortedPackages.Length == 0)
				return;

			EditorGUILayout.Space(6);
			EditorGUILayout.LabelField("服务器版本列表", EditorStyles.boldLabel);

			var versionLabels = sortedPackages
				.Select(p => {
					var v = AdFrameVersion.FormatDisplayVersion(p.version);
					var cmp = AdFrameVersion.CompareVersion(p.version, localVersion);
					if (cmp > 0) v += " ↑";
					else if (cmp == 0) v += " (当前)";
					return v;
				})
				.ToArray();

			selectedPackageIndex = EditorGUILayout.Popup("选择版本", selectedPackageIndex, versionLabels);
			selectedPackageIndex = Mathf.Clamp(selectedPackageIndex, 0, sortedPackages.Length - 1);
			fetchedPackage = sortedPackages[selectedPackageIndex];
			remoteVersion = AdFrameVersion.NormalizeVersion(fetchedPackage.version);

			EditorGUILayout.LabelField("安装包", fetchedPackage.fileName);
			if (!string.IsNullOrEmpty(fetchedPackage.releaseNotes)) {
				EditorGUILayout.LabelField("更新说明", EditorStyles.wordWrappedLabel);
				EditorGUILayout.SelectableLabel(fetchedPackage.releaseNotes, EditorStyles.wordWrappedLabel, GUILayout.MinHeight(48));
			}

			var compare = AdFrameVersion.CompareVersion(remoteVersion, localVersion);
			if (compare > 0)
				EditorGUILayout.HelpBox("所选版本高于本地，可点击「下载并应用更新」。", MessageType.Warning);
			else if (compare == 0)
				EditorGUILayout.HelpBox("所选版本与本地相同。", MessageType.Info);
			else
				EditorGUILayout.HelpBox("所选版本低于本地（可用于回退到服务器上的历史版本）。", MessageType.None);
		}

		void DrawRestoreTab() {
			EditorGUILayout.HelpBox(
				"从 LBT-AdFrameWork_Backups 恢复整包框架。恢复前会把当前框架再备份一份。",
				MessageType.Warning);

			if (backupPaths.Length == 0) {
				EditorGUILayout.LabelField("暂无备份");
				if (GUILayout.Button("刷新列表"))
					RefreshBackupList();
				return;
			}

			selectedBackupIndex = EditorGUILayout.Popup("选择备份", selectedBackupIndex, backupLabels);
			if (GUILayout.Button("刷新列表"))
				RefreshBackupList();

			if (!GUILayout.Button("恢复所选备份", GUILayout.Height(28)))
				return;

			if (selectedBackupIndex < 0 || selectedBackupIndex >= backupPaths.Length)
				return;

			if (!EditorUtility.DisplayDialog(
				    "恢复框架备份",
				    "将用所选备份覆盖 Assets/LBT-AdFrameWork。\n当前版本会先自动备份。\n是否继续？",
				    "恢复",
				    "取消"))
				return;

			var result = AdFrameUpdateUtility.RestoreBackup(backupPaths[selectedBackupIndex]);
			statusType = result.success ? MessageType.Info : MessageType.Error;
			statusMessage = result.message;
			if (result.success)
				RefreshBackupList();
		}

		void DrawSettingsTab() {
			settings.serverBaseUrl = EditorGUILayout.TextField("服务器地址", settings.serverBaseUrl);
			settings.platformSdkServerBaseUrl = EditorGUILayout.TextField(
				new GUIContent("平台 SDK 地址", "留空则使用 服务器地址/platform-sdk"),
				settings.platformSdkServerBaseUrl ?? string.Empty);

			EditorGUILayout.LabelField("保留路径（相对 LBT-AdFrameWork，更新时不覆盖）");
			var preserveCount = settings.preserveRelativePaths?.Length ?? 0;
			var newCount = Mathf.Max(1, EditorGUILayout.IntField("条目数", preserveCount));
			if (newCount != preserveCount)
				Array.Resize(ref settings.preserveRelativePaths, newCount);

			if (settings.preserveRelativePaths != null) {
				for (var i = 0; i < settings.preserveRelativePaths.Length; i++) {
					settings.preserveRelativePaths[i] =
						EditorGUILayout.TextField($"  [{i}]", settings.preserveRelativePaths[i] ?? "");
				}
			}

			settings.deleteOrphansOnUpdate = EditorGUILayout.Toggle(
				new GUIContent("删除包内已移除的旧文件", "默认关闭。开启后会删除本地存在但新包未包含的文件（保留路径除外）。"),
				settings.deleteOrphansOnUpdate);

			EditorGUILayout.Space(8);
			if (GUILayout.Button("保存设置")) {
				AdFrameUpdateSettingsUtility.Save(settings);
				statusType = MessageType.Info;
				statusMessage = "已保存 update-settings.json";
			}

			if (GUILayout.Button("打开 update-settings.json")) {
				var obj = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(AdFrameVersion.SettingsAssetPath);
				if (obj != null)
					Selection.activeObject = obj;
				EditorGUIUtility.PingObject(obj);
			}
		}

		public void CheckForUpdates() {
			statusMessage = "正在检查更新…";
			statusType = MessageType.Info;

			var fetch = AdFrameUpdateUtility.FetchManifest(settings.serverBaseUrl);
			if (!fetch.success) {
				fetchedManifest = null;
				fetchedPackage = null;
				sortedPackages = Array.Empty<AdFramePackageEntry>();
				statusType = MessageType.Error;
				statusMessage = fetch.error;
				return;
			}

			fetchedManifest = fetch.manifest;
			sortedPackages = AdFrameUpdateUtility.GetSortedPackages(fetchedManifest);
			selectedPackageIndex = 0;
			fetchedPackage = sortedPackages.Length > 0 ? sortedPackages[0] : fetch.latestPackage;
			remoteVersion = AdFrameVersion.NormalizeVersion(
				fetchedPackage?.version ?? fetchedManifest.latestVersion);
			statusType = MessageType.Info;
			statusMessage = $"检查完成。共 {sortedPackages.Length} 个版本。";
		}

		AdFramePackageEntry GetSelectedPackage() {
			if (sortedPackages.Length == 0)
				return fetchedPackage;
			selectedPackageIndex = Mathf.Clamp(selectedPackageIndex, 0, sortedPackages.Length - 1);
			return sortedPackages[selectedPackageIndex];
		}

		public void DownloadAndApplyUpdate() {
			var package = GetSelectedPackage();
			if (package == null) {
				statusType = MessageType.Error;
				statusMessage = "请先检查更新并选择版本";
				return;
			}

			var version = AdFrameVersion.NormalizeVersion(package.version);
			if (!EditorUtility.DisplayDialog(
				    "应用框架更新",
				    $"即将更新到 {AdFrameVersion.FormatDisplayVersion(version)}。\n\n" +
				    "• 会先备份当前框架\n" +
				    "• 保留路径不会被覆盖\n" +
				    "• 广告参数 SO 不受影响\n\n是否继续？",
				    "继续",
				    "取消"))
				return;

			statusMessage = "正在下载…";

			if (!AdFrameUpdateUtility.DownloadPackage(settings.serverBaseUrl, package, out var zipPath, out var error)) {
				statusType = MessageType.Error;
				statusMessage = error;
				return;
			}

			statusMessage = "正在应用更新…";
			var result = AdFrameUpdateUtility.ApplyDownloadedPackage(zipPath, settings, version);
			statusType = result.success ? MessageType.Info : MessageType.Error;
			statusMessage = result.message;
			localVersion = AdFrameVersion.ReadLocalVersion();
			RefreshBackupList();
		}

		void RefreshBackupList() {
			backupPaths = AdFrameUpdateUtility.ListBackups().ToArray();
			backupLabels = backupPaths.Select(System.IO.Path.GetFileName).ToArray();
			if (selectedBackupIndex >= backupPaths.Length)
				selectedBackupIndex = 0;
		}
	}
}
#endif
