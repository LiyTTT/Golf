#if UNITY_EDITOR
using System.IO;
using UnityEngine;

namespace LBT.AdFrame.Editor {
	public static class PlatformSdkPluginIisUtility {
		public const string WebConfigFileName = "web.config";
		public const string WebConfigTemplateAssetPath =
			"Assets/LBT-AdFrameWork/Scripts/Editor/PlatformSdkPlugins/iis-web.config.example";

		public static readonly string WebConfigContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<configuration>
  <system.webServer>
    <staticContent>
      <remove fileExtension="".unitypackage"" />
      <mimeMap fileExtension="".unitypackage"" mimeType=""application/octet-stream"" />
    </staticContent>
  </system.webServer>
</configuration>
";

		public struct DeployResult {
			public bool success;
			public string message;
		}

		public static DeployResult DeployWebConfigToDirectory(string directory) {
			if (string.IsNullOrWhiteSpace(directory))
				return Fail("目录为空");

			try {
				Directory.CreateDirectory(directory);
				var targetPath = Path.Combine(directory, WebConfigFileName);
				File.WriteAllText(targetPath, LoadTemplateContent());
				return new DeployResult {
					success = true,
					message = targetPath,
				};
			}
			catch (System.Exception ex) {
				return Fail(ex.Message);
			}
		}

		public static DeployResult DeployWebConfigForSettings(AdFrameUpdateSettings settings) {
			var sdkDir = AdFrameUpdateSettingsUtility.GetPlatformSdkPublishDirectory(settings);
			var sdkResult = DeployWebConfigToDirectory(sdkDir);
			if (!sdkResult.success)
				return sdkResult;

			var rootDir = settings?.iisPublishDirectory;
			if (string.IsNullOrWhiteSpace(rootDir))
				return new DeployResult {
					success = true,
					message = "已写入 platform-sdk 目录:\n" + sdkResult.message,
				};

			var rootResult = DeployWebConfigToDirectory(rootDir.Trim());
			if (!rootResult.success)
				return rootResult;

			return new DeployResult {
				success = true,
				message = "已写入:\n• " + rootResult.message + "\n• " + sdkResult.message,
			};
		}

		static string LoadTemplateContent() {
			var diskPath = Path.GetFullPath(WebConfigTemplateAssetPath.Replace('/', Path.DirectorySeparatorChar));
			if (File.Exists(diskPath))
				return File.ReadAllText(diskPath);
			return WebConfigContent;
		}

		static DeployResult Fail(string message) => new DeployResult { success = false, message = message };
	}
}
#endif
