namespace LBT.AdFrame {
	public struct AdLimitPresetContext {
		public AdLimitPresetGroup Group;
		public Platform Platform;
		public PackType PackType;

		public bool IsApk {
			get {
				switch (Platform) {
					case Platform.VivoApk:
					case Platform.OppoApk:
					case Platform.HwApk:
					case Platform.XmApk:
					case Platform.HonorApk:
						return true;
					default:
						return false;
				}
			}
		}

		public bool IsRpk {
			get {
				switch (Platform) {
					case Platform.VivoRpk:
					case Platform.OppoRpk:
					case Platform.HwRpk:
					case Platform.XmRpk:
					case Platform.HonorRpk:
						return true;
					default:
						return false;
				}
			}
		}
	}

	public interface IAdLimitPreset {
		string Id { get; }
		string DisplayName { get; }
		string Description { get; }
		AdLimitPresetGroup Group { get; }
		bool Matches(AdLimitPresetContext context);
		void Apply(AdLimitPara limitPara, AdParam adParam);
	}
}
