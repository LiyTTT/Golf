#if UNITY_EDITOR
using System;
using System.Security.Cryptography;
using System.Text;
using UnityEngine.Networking;

namespace LBT.AdFrame.Editor {
	public static class AliyunOssSimpleUpload {
		public static bool PutObject(
			string endpoint,
			string bucket,
			string objectKey,
			byte[] body,
			string accessKeyId,
			string accessKeySecret,
			string contentType,
			out string error) {
			error = string.Empty;
			if (body == null) body = Array.Empty<byte>();
			if (string.IsNullOrWhiteSpace(contentType)) contentType = "application/octet-stream";

			string date = DateTime.UtcNow.ToString("r");
			string canonicalizedResource = "/" + bucket + "/" + objectKey;
			string stringToSign = "PUT\n\n" + contentType + "\n" + date + "\n" + canonicalizedResource;
			string signature = Convert.ToBase64String(
				new HMACSHA1(Encoding.UTF8.GetBytes(accessKeySecret)).ComputeHash(Encoding.UTF8.GetBytes(stringToSign)));

			string url = "https://" + bucket + "." + endpoint + "/" + objectKey;
			using var request = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPUT);
			request.uploadHandler = new UploadHandlerRaw(body);
			request.downloadHandler = new DownloadHandlerBuffer();
			request.SetRequestHeader("Date", date);
			request.SetRequestHeader("Content-Type", contentType);
			request.SetRequestHeader("Authorization", "OSS " + accessKeyId + ":" + signature);

			var operation = request.SendWebRequest();
			while (!operation.isDone) { }

			if (request.result == UnityWebRequest.Result.ConnectionError ||
				request.result == UnityWebRequest.Result.ProtocolError) {
				error = request.error + "\n" + request.downloadHandler?.text;
				return false;
			}
			return true;
		}
	}
}
#endif
