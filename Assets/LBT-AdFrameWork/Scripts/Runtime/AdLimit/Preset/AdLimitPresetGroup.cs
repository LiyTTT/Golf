namespace LBT.AdFrame {
	/// <summary>发行组别，对应运营表格中的「组」。</summary>
	public enum AdLimitPresetGroup {
		FanZong,
		YeZi,
		LuPing,
		WangYong,
		LiYiFan,
		WangLingYi,
		LaoWan,
		ChenZhiQing,
		ChenZhiWen,
		WuQiLe,
		GuoZong,
		ZongKai,
		YeChenLin,
		SunBo,
		HuanYou,
		Common,
		Special,
		Custom,
	}

	public static class AdLimitPresetGroupUtility {
		public static string GetDisplayName(AdLimitPresetGroup group) {
			switch (group) {
				case AdLimitPresetGroup.FanZong: return "樊总";
				case AdLimitPresetGroup.YeZi: return "烨子";
				case AdLimitPresetGroup.LuPing: return "路平";
				case AdLimitPresetGroup.WangYong: return "王勇";
				case AdLimitPresetGroup.LiYiFan: return "李一帆";
				case AdLimitPresetGroup.WangLingYi: return "王灵义";
				case AdLimitPresetGroup.LaoWan: return "老万";
				case AdLimitPresetGroup.ChenZhiQing: return "陈志晴";
				case AdLimitPresetGroup.ChenZhiWen: return "陈志文";
				case AdLimitPresetGroup.WuQiLe: return "吴其乐";
				case AdLimitPresetGroup.GuoZong: return "郭总";
				case AdLimitPresetGroup.ZongKai: return "宗凯";
				case AdLimitPresetGroup.YeChenLin: return "叶晨琳";
				case AdLimitPresetGroup.SunBo: return "孙波";
				case AdLimitPresetGroup.HuanYou: return "焕游";
				case AdLimitPresetGroup.Common: return "通用(所有组)";
				case AdLimitPresetGroup.Special: return "特殊渠道";
				case AdLimitPresetGroup.Custom: return "自定义(Custom)";
				default: return group.ToString();
			}
		}

		public static AdLimitPresetGroup[] AllGroups() {
			return (AdLimitPresetGroup[])System.Enum.GetValues(typeof(AdLimitPresetGroup));
		}
	}
}
