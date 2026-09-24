#if UNITY_EDITOR
using System;

namespace LBT.AdFrame.Editor {
	[Serializable]
	public class AdFrameUpdateManifest {
		public string channel;
		public string latestVersion;
		public AdFramePackageEntry[] packages;
	}

	[Serializable]
	public class AdFramePackageEntry {
		public string version;
		public string fileName;
		public string sha256;
		public string releaseNotes;
	}

	[Serializable]
	public class AdFrameUpdateSettings {
		public string serverBaseUrl = "http://BF-202505151054:8088";
		public string platformSdkServerBaseUrl = "";
		public string platformSdkPublishDirectory = "";
		public string iisPublishDirectory = @"F:\LBT_AdFrame";
		public string[] preserveRelativePaths = Array.Empty<string>();
		public bool deleteOrphansOnUpdate;
	}

	[Serializable]
	public class AdFrameApplyUpdateResult {
		public bool success;
		public string message;
		public string backupPath;
		public int copiedFileCount;
		public int skippedPreserveCount;
		public int deletedOrphanCount;
		public string[] preservedConflictFiles = Array.Empty<string>();
	}
}
#endif
