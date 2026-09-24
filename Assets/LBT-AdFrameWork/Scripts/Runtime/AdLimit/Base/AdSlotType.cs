namespace LBT.AdFrame {
	/// <summary>
	/// 可单独配置屏蔽策略的广告位类型。
	/// </summary>
	public enum AdSlotType {
		Banner = 0,
		LoopBanner = 1,
		LoopNative = 2,
		OtherNative = 3,
		PauseNative = 4,
		ResultNative = 5,
		StartTreasure = 6,
		ResultTreasure = 7,
		Insert = 8,
		Splash = 9,
		Reward = 10,
	}

	public static class AdSlotTypeUtility {
		public static string GetDisplayName(AdSlotType slot) {
			switch (slot) {
				case AdSlotType.Banner: return "Banner";
				case AdSlotType.LoopBanner: return "LoopBanner";
				case AdSlotType.LoopNative: return "LoopNative";
				case AdSlotType.OtherNative: return "OtherNative";
				case AdSlotType.PauseNative: return "PauseNative";
				case AdSlotType.ResultNative: return "ResultNative";
				case AdSlotType.StartTreasure: return "StartTreasure";
				case AdSlotType.ResultTreasure: return "ResultTreasure";
				case AdSlotType.Insert: return "Insert";
				case AdSlotType.Splash: return "Splash";
				case AdSlotType.Reward: return "Reward";
				default: return slot.ToString();
			}
		}

		public static AdSlotType FromNativeType(NativeType nativeType) {
			switch (nativeType) {
				case NativeType.Loop: return AdSlotType.LoopNative;
				case NativeType.Pause: return AdSlotType.PauseNative;
				case NativeType.Result: return AdSlotType.ResultNative;
				default: return AdSlotType.OtherNative;
			}
		}

		public static AdSlotType[] AllTypes() {
			return (AdSlotType[])System.Enum.GetValues(typeof(AdSlotType));
		}

		public static bool SupportsBuiltInCd(AdSlotType slot) {
			return true;
		}

		public static bool IsLoopSlot(AdSlotType slot) {
			return slot == AdSlotType.LoopNative || slot == AdSlotType.LoopBanner;
		}
	}
}
