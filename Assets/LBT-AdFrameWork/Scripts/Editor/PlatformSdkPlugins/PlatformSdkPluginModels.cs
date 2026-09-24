#if UNITY_EDITOR
using System;

namespace LBT.AdFrame.Editor {
	[Serializable]
	public class PlatformSdkManifest {
		public PlatformSdkPackageEntry[] packages = Array.Empty<PlatformSdkPackageEntry>();
	}

	[Serializable]
	public class PlatformSdkPackageEntry {
		public string id;
		public string fileName;
		public string version;
		public string sha256;
		public string releaseNotes;
	}

	public enum PlatformSdkMatchStatus {
		Matched,
		MissingPlugin,
		WrongPluginInstalled,
		MultiplePluginsInstalled,
		MacroNotSet,
		MultipleMacros,
		EditorMode,
	}

	public sealed class PlatformSdkInstalledInfo {
		public PlatformSdkPluginDescriptor descriptor;
		public string matchedPath;
	}

	public sealed class PlatformSdkMatchReport {
		public PlatformSdkMatchStatus status;
		public string summary;
		public string recommendation;
		public string activeMacro;
		public int? activeMacroIndex;
		public PlatformSdkInstalledInfo[] installed = Array.Empty<PlatformSdkInstalledInfo>();
		public PlatformSdkPackageEntry suggestedDownload;
	}
}
#endif
