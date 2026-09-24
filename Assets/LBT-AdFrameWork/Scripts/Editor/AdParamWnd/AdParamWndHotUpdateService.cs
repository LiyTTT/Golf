#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;

namespace LBT.AdFrame.Editor {
	[Serializable]
	public class AdParamWndRemoteVersionData {
		public string version;
		public string packageUrl;
		public string packageUrlIntranet;
		public string changelog;
		public string publishedAt;
	}

	public static class AdParamWndHotUpdateService {
		public const string DefaultPublicBaseUrl =
			"https://klt-minigame.oss-cn-hangzhou.aliyuncs.com/UnityAD/AdParamWnd";

		public static string LastSuccessfulBaseUrl { get; private set; } = string.Empty;

		public static string UpdateBaseUrl {
			get {
				var urls = AdParamWndUpdateConfig.GetOrderedBaseUrls();
				return urls.Count > 0 ? urls[0] : DefaultPublicBaseUrl;
			}
		}

		public static bool TryFetchRemoteVersion(out AdParamWndRemoteVersionData remote, out string error) {
			remote = null;
			error = string.Empty;
			LastSuccessfulBaseUrl = string.Empty;

			var baseUrls = AdParamWndUpdateConfig.GetOrderedBaseUrls();
			if (baseUrls.Count == 0) {
				error = "未配置热更地址";
				return false;
			}

			var errors = new List<string>();
			for (int i = 0; i < baseUrls.Count; i++) {
				string baseUrl = baseUrls[i];
				string manifestUrl = CombineUrl(baseUrl, "version.json");
				if (TryFetchManifest(manifestUrl, out remote, out string singleError)) {
					LastSuccessfulBaseUrl = baseUrl;
					return true;
				}
				errors.Add($"{baseUrl}: {singleError}");
			}

			error = string.Join("\n", errors);
			return false;
		}

		static bool TryFetchManifest(string manifestUrl, out AdParamWndRemoteVersionData remote, out string error) {
			remote = null;
			error = string.Empty;
			using var request = UnityWebRequest.Get(manifestUrl);
			request.timeout = 8;
			var operation = request.SendWebRequest();
			while (!operation.isDone) { }

			if (request.result == UnityWebRequest.Result.ConnectionError ||
				request.result == UnityWebRequest.Result.ProtocolError) {
				error = request.error;
				return false;
			}

			try {
				remote = JsonUtility.FromJson<AdParamWndRemoteVersionData>(request.downloadHandler.text);
				if (remote == null || string.IsNullOrWhiteSpace(remote.version)) {
					error = "version.json 格式无效";
					return false;
				}
				return true;
			}
			catch (Exception ex) {
				error = ex.Message;
				return false;
			}
		}

		public static bool HasUpdate(AdParamWndRemoteVersionData remote) {
			if (remote == null || string.IsNullOrWhiteSpace(remote.version)) return false;
			return AdParamWndVersionUtility.CompareVersion(remote.version, AdParamWndVersionUtility.Current) > 0;
		}

		public static bool DownloadAndApplyUpdate(AdParamWndRemoteVersionData remote, out string error) {
			error = string.Empty;
			if (remote == null) {
				error = "远程版本信息为空";
				return false;
			}

			string packageUrl = ResolvePackageDownloadUrl(remote);
			if (string.IsNullOrWhiteSpace(packageUrl)) {
				error = "无法解析热更包下载地址";
				return false;
			}

			string tempZip = Path.Combine(Path.GetTempPath(), "LBT_AdFrameWork_" + remote.version + ".zip");
			try {
				EditorUtility.DisplayProgressBar("下载更新", "正在下载热更包…", 0.2f);
				if (!DownloadFileWithFallback(packageUrl, remote, tempZip, out error)) {
					return false;
				}

				string targetDir = Path.GetFullPath(AdParamWndVersionUtility.FrameworkRoot);
				if (!Directory.Exists(targetDir)) {
					error = "找不到框架目录: " + AdParamWndVersionUtility.FrameworkRoot;
					return false;
				}

				EditorUtility.DisplayProgressBar("下载更新", "正在解压并覆盖…", 0.7f);
				ExtractZipToDirectory(tempZip, targetDir);

				AdParamWndVersionUtility.SaveLocal(new AdParamWndVersionData {
					version = remote.version,
					changelog = remote.changelog ?? string.Empty,
				});

				AssetDatabase.Refresh();
				EditorUtility.DisplayProgressBar("下载更新", "完成", 1f);
				return true;
			}
			catch (Exception ex) {
				error = ex.Message;
				return false;
			}
			finally {
				EditorUtility.ClearProgressBar();
				if (File.Exists(tempZip)) {
					try { File.Delete(tempZip); } catch { }
				}
			}
		}

		public static string ResolvePackageDownloadUrl(AdParamWndRemoteVersionData remote) {
			if (remote == null) return string.Empty;

			var config = AdParamWndUpdateConfig.Load();
			bool fromIntranet = AdParamWndUpdateConfig.IsIntranetBase(LastSuccessfulBaseUrl);

			if (fromIntranet && !string.IsNullOrWhiteSpace(remote.packageUrlIntranet)) {
				return remote.packageUrlIntranet.Trim();
			}

			if (!string.IsNullOrWhiteSpace(remote.packageUrl)) {
				if (fromIntranet) {
					string rewritten = TryRewritePackageUrl(
						remote.packageUrl,
						config.publicBaseUrl,
						LastSuccessfulBaseUrl);
					if (!string.IsNullOrWhiteSpace(rewritten)) {
						return rewritten;
					}
				}
				return remote.packageUrl.Trim();
			}

			if (!string.IsNullOrWhiteSpace(LastSuccessfulBaseUrl)) {
				string zipName = "LBT-AdFrameWork-" + remote.version + ".zip";
				return CombineUrl(LastSuccessfulBaseUrl, "packages/" + zipName);
			}

			return string.Empty;
		}

		public static bool PublishVersion(string newVersion, string changelog, out string error) {
			error = string.Empty;
			var publisher = AdParamWndPublisherAuth.Load();
			if (publisher == null || !AdParamWndPublisherAuth.CanPublish) {
				error = "未配置发布权限。请使用菜单「广告/配置发布权限（仅本机）」";
				return false;
			}

			if (string.IsNullOrWhiteSpace(newVersion)) {
				error = "版本号不能为空";
				return false;
			}

			string zipName = "LBT-AdFrameWork-" + newVersion + ".zip";
			string tempZip = Path.Combine(Path.GetTempPath(), zipName);
			string sourceDir = Path.GetFullPath(AdParamWndVersionUtility.FrameworkRoot);
			var updateConfig = AdParamWndUpdateConfig.Load();

			try {
				EditorUtility.DisplayProgressBar("发布版本", "写入版本信息…", 0.1f);
				AdParamWndVersionUtility.SaveLocal(new AdParamWndVersionData {
					version = newVersion,
					changelog = changelog ?? string.Empty,
				});

				EditorUtility.DisplayProgressBar("发布版本", "打包框架目录…", 0.3f);
				if (File.Exists(tempZip)) File.Delete(tempZip);
				ZipFile.CreateFromDirectory(
					sourceDir,
					tempZip,
					System.IO.Compression.CompressionLevel.Optimal,
					false);

				byte[] zipBytes = File.ReadAllBytes(tempZip);
				string packageObjectKey = NormalizeObjectKey(publisher.ossObjectPrefix, "packages/" + zipName);
				string versionObjectKey = NormalizeObjectKey(publisher.ossObjectPrefix, "version.json");

				string publicPackageUrl = BuildPublicUrl(publisher, packageObjectKey);
				string intranetPackageUrl = string.Empty;
				if (!string.IsNullOrWhiteSpace(updateConfig.intranetBaseUrl)) {
					intranetPackageUrl = CombineUrl(updateConfig.intranetBaseUrl, "packages/" + zipName);
				}

				var remote = new AdParamWndRemoteVersionData {
					version = newVersion,
					packageUrl = publicPackageUrl,
					packageUrlIntranet = intranetPackageUrl,
					changelog = changelog ?? string.Empty,
					publishedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
				};
				byte[] versionBytes = Encoding.UTF8.GetBytes(JsonUtility.ToJson(remote, true));

				if (publisher.HasOssCredentials) {
					EditorUtility.DisplayProgressBar("发布版本", "上传热更包到公网…", 0.5f);
					if (!AliyunOssSimpleUpload.PutObject(
						publisher.ossEndpoint, publisher.ossBucket, packageObjectKey, zipBytes,
						publisher.ossAccessKeyId, publisher.ossAccessKeySecret, "application/zip", out error)) {
						return false;
					}

					EditorUtility.DisplayProgressBar("发布版本", "上传 version.json 到公网…", 0.65f);
					if (!AliyunOssSimpleUpload.PutObject(
						publisher.ossEndpoint, publisher.ossBucket, versionObjectKey, versionBytes,
						publisher.ossAccessKeyId, publisher.ossAccessKeySecret, "application/json", out error)) {
						return false;
					}
				}
				else if (publisher.HasHttpPublish) {
					if (!HttpPublishZip(publisher, zipBytes, zipName, out error)) return false;
					if (!HttpPublishVersionJson(publisher, versionBytes, out error)) return false;
				}
				else {
					error = "发布配置无效";
					return false;
				}

				if (!string.IsNullOrWhiteSpace(updateConfig.intranetBaseUrl)) {
					EditorUtility.DisplayProgressBar("发布版本", "同步到内网…", 0.82f);
					if (!PublishToIntranetHttp(updateConfig, publisher, zipBytes, versionBytes, zipName, out string intranetError)) {
						error = "公网发布成功，但内网同步失败:\n" + intranetError;
						return false;
					}
				}

				EditorUtility.DisplayProgressBar("发布版本", "完成", 1f);
				return true;
			}
			catch (Exception ex) {
				error = ex.Message;
				return false;
			}
			finally {
				EditorUtility.ClearProgressBar();
				if (File.Exists(tempZip)) {
					try { File.Delete(tempZip); } catch { }
				}
			}
		}

		static bool PublishToIntranetHttp(
			AdParamWndUpdateConfigData updateConfig,
			AdParamWndPublisherLocalConfig publisher,
			byte[] zipBytes,
			byte[] versionBytes,
			string zipName,
			out string error) {
			error = string.Empty;
			if (string.IsNullOrWhiteSpace(updateConfig.intranetBaseUrl)) {
				error = "内网地址为空";
				return false;
			}

			if (!string.IsNullOrWhiteSpace(publisher.intranetPublishUrl)) {
				if (!HttpPublishToBase(publisher.intranetPublishUrl, publisher.publishToken, zipBytes, zipName, versionBytes, out error)) {
					return false;
				}
				return true;
			}

			if (!string.IsNullOrWhiteSpace(publisher.publishUrl) && publisher.HasHttpPublish) {
				string intranetPublish = updateConfig.intranetBaseUrl.TrimEnd('/');
				if (!HttpPublishToBase(intranetPublish, publisher.publishToken, zipBytes, zipName, versionBytes, out error)) {
					return false;
				}
				return true;
			}

			error = "内网发布需要配置 intranetPublishUrl 或 publishUrl+Token";
			return false;
		}

		static bool HttpPublishToBase(
			string baseUrl,
			string token,
			byte[] zipBytes,
			string zipName,
			byte[] versionBytes,
			out string error) {
			string publishUrl = baseUrl.TrimEnd('/');
			if (!HttpPostRaw(publishUrl, zipBytes, "application/zip", zipName, token, out error)) {
				return false;
			}
			return HttpPostRaw(publishUrl + "/version.json", versionBytes, "application/json", "version.json", token, out error);
		}

		static bool HttpPostRaw(string url, byte[] body, string contentType, string fileName, string token, out string error) {
			error = string.Empty;
			using var request = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST);
			request.uploadHandler = new UploadHandlerRaw(body);
			request.downloadHandler = new DownloadHandlerBuffer();
			request.timeout = 30;
			request.SetRequestHeader("Content-Type", contentType);
			if (!string.IsNullOrWhiteSpace(fileName)) {
				request.SetRequestHeader("X-File-Name", fileName);
			}
			if (!string.IsNullOrWhiteSpace(token)) {
				request.SetRequestHeader("X-Publish-Token", token);
			}

			var operation = request.SendWebRequest();
			while (!operation.isDone) { }

			if (request.result == UnityWebRequest.Result.ConnectionError ||
				request.result == UnityWebRequest.Result.ProtocolError) {
				error = url + " => " + request.error + "\n" + request.downloadHandler?.text;
				return false;
			}
			return true;
		}

		static bool DownloadFileWithFallback(
			string primaryUrl,
			AdParamWndRemoteVersionData remote,
			string savePath,
			out string error) {
			error = string.Empty;
			var urls = new List<string>();
			void AddUrl(string url) {
				if (!string.IsNullOrWhiteSpace(url) && !urls.Contains(url)) urls.Add(url.Trim());
			}

			AddUrl(primaryUrl);
			if (!string.IsNullOrWhiteSpace(remote.packageUrl)) AddUrl(remote.packageUrl);
			if (!string.IsNullOrWhiteSpace(remote.packageUrlIntranet)) AddUrl(remote.packageUrlIntranet);

			var config = AdParamWndUpdateConfig.Load();
			if (!string.IsNullOrWhiteSpace(LastSuccessfulBaseUrl)) {
				string zipName = "LBT-AdFrameWork-" + remote.version + ".zip";
				AddUrl(CombineUrl(LastSuccessfulBaseUrl, "packages/" + zipName));
			}
			if (!string.IsNullOrWhiteSpace(config.intranetBaseUrl)) {
				string zipName = "LBT-AdFrameWork-" + remote.version + ".zip";
				AddUrl(CombineUrl(config.intranetBaseUrl, "packages/" + zipName));
			}
			if (!string.IsNullOrWhiteSpace(config.publicBaseUrl) && !string.IsNullOrWhiteSpace(remote.packageUrl)) {
				AddUrl(remote.packageUrl);
			}

			var errors = new List<string>();
			for (int i = 0; i < urls.Count; i++) {
				if (DownloadFile(urls[i], savePath, out string singleError)) {
					return true;
				}
				errors.Add(urls[i] + ": " + singleError);
			}

			error = string.Join("\n", errors);
			return false;
		}

		static bool DownloadFile(string url, string savePath, out string error) {
			error = string.Empty;
			using var request = UnityWebRequest.Get(url);
			request.timeout = 120;
			var operation = request.SendWebRequest();
			while (!operation.isDone) { }

			if (request.result == UnityWebRequest.Result.ConnectionError ||
				request.result == UnityWebRequest.Result.ProtocolError) {
				error = request.error;
				return false;
			}

			File.WriteAllBytes(savePath, request.downloadHandler.data);
			return true;
		}

		static void ExtractZipToDirectory(string zipPath, string targetDir) {
			using var archive = ZipFile.OpenRead(zipPath);
			foreach (var entry in archive.Entries) {
				if (string.IsNullOrEmpty(entry.Name)) continue;

				string destPath = Path.Combine(targetDir, entry.FullName);
				string destDir = Path.GetDirectoryName(destPath);
				if (!string.IsNullOrEmpty(destDir) && !Directory.Exists(destDir)) {
					Directory.CreateDirectory(destDir);
				}
				entry.ExtractToFile(destPath, true);
			}
		}

		static string TryRewritePackageUrl(string packageUrl, string publicBase, string intranetBase) {
			if (string.IsNullOrWhiteSpace(packageUrl) || string.IsNullOrWhiteSpace(publicBase) ||
				string.IsNullOrWhiteSpace(intranetBase)) {
				return string.Empty;
			}

			string pub = publicBase.Trim().TrimEnd('/');
			string intra = intranetBase.Trim().TrimEnd('/');
			string url = packageUrl.Trim();

			if (url.StartsWith(pub, StringComparison.OrdinalIgnoreCase)) {
				return intra + url.Substring(pub.Length);
			}

			int packagesIdx = url.IndexOf("/packages/", StringComparison.OrdinalIgnoreCase);
			if (packagesIdx >= 0) {
				return intra + url.Substring(packagesIdx);
			}

			return string.Empty;
		}

		static string CombineUrl(string baseUrl, string relative) {
			if (string.IsNullOrWhiteSpace(baseUrl)) return relative;
			return baseUrl.TrimEnd('/') + "/" + relative.TrimStart('/');
		}

		static string NormalizeObjectKey(string prefix, string relative) {
			string key = (prefix ?? string.Empty).Trim('/') + "/" + relative.TrimStart('/');
			return key.TrimStart('/');
		}

		static string BuildPublicUrl(AdParamWndPublisherLocalConfig publisher, string objectKey) {
			return "https://" + publisher.ossBucket + "." + publisher.ossEndpoint + "/" + objectKey;
		}

		static bool HttpPublishZip(
			AdParamWndPublisherLocalConfig publisher,
			byte[] zipBytes,
			string zipName,
			out string error) {
			return HttpPostRaw(publisher.publishUrl, zipBytes, "application/zip", zipName, publisher.publishToken, out error);
		}

		static bool HttpPublishVersionJson(
			AdParamWndPublisherLocalConfig publisher,
			byte[] jsonBytes,
			out string error) {
			string versionUrl = publisher.publishUrl.TrimEnd('/') + "/version.json";
			return HttpPostRaw(versionUrl, jsonBytes, "application/json", "version.json", publisher.publishToken, out error);
		}
	}
}
#endif
