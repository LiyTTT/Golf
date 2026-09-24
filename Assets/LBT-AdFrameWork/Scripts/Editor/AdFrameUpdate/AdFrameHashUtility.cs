#if UNITY_EDITOR
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace LBT.AdFrame.Editor {
	public static class AdFrameHashUtility {
		public static string ComputeSha256(string filePath) {
			using var sha = SHA256.Create();
			using var stream = File.OpenRead(filePath);
			var hash = sha.ComputeHash(stream);
			var sb = new StringBuilder(hash.Length * 2);
			foreach (var b in hash)
				sb.Append(b.ToString("x2"));
			return sb.ToString();
		}
	}
}
#endif
