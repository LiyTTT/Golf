using System.Collections.Generic;

namespace LBT.AdFrame {
	static class AdLimitPresetApplyHelpers {
		internal static void ApplyGgProfile(AdLimitPara limitPara, AdParam adParam, GgBehaviorProfileKind kind) {
			if (adParam.playTiming == null) {
				adParam.playTiming = new AdPlayTimingPara();
			}
			GgBehaviorProfileLibrary.ApplyFull(limitPara, adParam.playTiming, kind, false, adParam.platform);
		}

		internal static void ApplyLocationThreeDayGg(AdLimitPara limitPara, AdParam adParam, GgBehaviorProfileKind kind) {
			if (adParam.playTiming == null) {
				adParam.playTiming = new AdPlayTimingPara();
			}
			GgBehaviorProfileLibrary.ApplyLocationThreeDayWithGgShield(limitPara, kind, adParam.platform);
			GgBehaviorProfileLibrary.ApplyPlayTiming(adParam.playTiming, kind, adParam.platform);
		}
	}

	static class FanZongPresets {
		internal static readonly IAdLimitPreset[] All = {
			new AdLimitPresetDefinition(
				"fanzong_vivo_rpk_normal",
				"VIVO RPK · 普通 · GG三档",
				AdLimitPresetGroup.FanZong,
				"GG=1审核无宝箱/Banner/Other；GG=2提AP；GG=3提激励。",
				AdLimitPresetMatchers.PlatformAndRpk(Platform.VivoRpk),
				(p, _) => AdLimitPresetBuilder.ApplyGgTierStandard(p)),
			new AdLimitPresetDefinition(
				"fanzong_vivo_rpk_xiaodeng",
				"VIVO RPK · 小邓",
				AdLimitPresetGroup.FanZong,
				"GG三档 + 小邓：暂停/结算原生(Pause+Result)；Other原生；无Insert。GG1暂停结算CD60无自弹；GG2/3 Other+循环自弹；GG3双宝箱。",
				AdLimitPresetMatchers.PlatformAndRpk(Platform.VivoRpk),
				(p, ad) => AdLimitPresetApplyHelpers.ApplyGgProfile(p, ad, GgBehaviorProfileKind.XiaoDeng)),
			new AdLimitPresetDefinition(
				"fanzong_vivo_rpk_xiaowei",
				"VIVO RPK · 小韦",
				AdLimitPresetGroup.FanZong,
				"GG三档 + 小韦：暂停/结算原生(Pause+Result)；Other原生；无Insert。GG1暂停结算无CD；GG2/3 Other+40s自弹；GG3宝箱。",
				AdLimitPresetMatchers.PlatformAndRpk(Platform.VivoRpk),
				(p, ad) => AdLimitPresetApplyHelpers.ApplyGgProfile(p, ad, GgBehaviorProfileKind.XiaoWei)),
			new AdLimitPresetDefinition(
				"fanzong_vivo_apk",
				"VIVO APK · 少量地区+3工作日",
				AdLimitPresetGroup.FanZong,
				"少量地区加部分屏蔽 + 3工作日开放日期，作用于 Banner/OtherNative。",
				AdLimitPresetMatchers.PlatformAndApk(Platform.VivoApk),
				(p, _) => AdLimitPresetBuilder.ApplyLocationPartialThreeDayBannerOther(p)),
			new AdLimitPresetDefinition(
				"fanzong_oppo_rpk_normal",
				"OPPO RPK · 普通 · GG三档",
				AdLimitPresetGroup.FanZong,
				"GG=1审核；GG=2提AP(含自弹)；GG=3提激励宝箱。",
				AdLimitPresetMatchers.PlatformAndRpk(Platform.OppoRpk),
				(p, _) => AdLimitPresetBuilder.ApplyGgTierStandard(p)),
			new AdLimitPresetDefinition(
				"fanzong_oppo_rpk_xiaodeng",
				"OPPO RPK · 小邓",
				AdLimitPresetGroup.FanZong,
				"GG三档 + 小邓(OPPO)：暂停/结算原生+Other原生；无Insert。GG1暂停结算CD60；GG2 Other CD60+100s自弹(最小20s)。",
				AdLimitPresetMatchers.PlatformAndRpk(Platform.OppoRpk),
				(p, ad) => AdLimitPresetApplyHelpers.ApplyGgProfile(p, ad, GgBehaviorProfileKind.XiaoDeng)),
			new AdLimitPresetDefinition(
				"fanzong_oppo_rpk_xiaowei",
				"OPPO RPK · 小韦",
				AdLimitPresetGroup.FanZong,
				"GG三档 + 小韦(OPPO)：暂停/结算原生+Other原生；无Insert。GG1暂停结算CD90；GG2/3 90s自弹。",
				AdLimitPresetMatchers.PlatformAndRpk(Platform.OppoRpk),
				(p, ad) => AdLimitPresetApplyHelpers.ApplyGgProfile(p, ad, GgBehaviorProfileKind.XiaoWei)),
			new AdLimitPresetDefinition(
				"fanzong_oppo_apk",
				"OPPO APK · 无屏蔽",
				AdLimitPresetGroup.FanZong,
				"不配置屏蔽规则。",
				AdLimitPresetMatchers.PlatformAndApk(Platform.OppoApk),
				(p, _) => AdLimitPresetBuilder.ApplyNone(p)),
		};
	}

	static class YeZiPresets {
		internal static readonly IAdLimitPreset[] All = {
			new AdLimitPresetDefinition(
				"yezi_vivo_rpk_formal",
				"VIVO RPK · 正规包",
				AdLimitPresetGroup.YeZi,
				"无Banner/自弹/宝箱；OtherNative 套用开放日期(3工作日)+工作时段屏蔽。Pause/Result/Reward/Splash 不检查。",
				AdLimitPresetMatchers.PlatformAndRpk(Platform.VivoRpk),
				(p, _) => AdLimitPresetBuilder.ApplyYeZiFormalVivoRpk(p)),
			new AdLimitPresetDefinition(
				"yezi_vivo_rpk_switch",
				"VIVO RPK · 开关0/1/2",
				AdLimitPresetGroup.YeZi,
				"开关0正规(无Other/宝箱)；1提AP(有Other)；2提激励(有Other+宝箱)。永久禁Banner/自弹。",
				AdLimitPresetMatchers.PlatformAndRpk(Platform.VivoRpk),
				(p, _) => AdLimitPresetBuilder.ApplyYeZiVivoRpkSwitch(p)),
			new AdLimitPresetDefinition(
				"yezi_vivo_apk",
				"VIVO APK · 少量地区+3工作日",
				AdLimitPresetGroup.YeZi,
				"少量地区加部分 + 3工作日，Banner/OtherNative。",
				AdLimitPresetMatchers.PlatformAndApk(Platform.VivoApk),
				(p, _) => AdLimitPresetBuilder.ApplyLocationPartialThreeDayBannerOther(p)),
			new AdLimitPresetDefinition(
				"yezi_oppo_rpk_new",
				"OPPO RPK · 新包(不接开关)",
				AdLimitPresetGroup.YeZi,
				"无屏蔽；禁Banner/自弹/宝箱；OtherNative 放行。Pause/Result 用不同ID请在广告ID区配置。",
				AdLimitPresetMatchers.PlatformAndRpk(Platform.OppoRpk),
				(p, _) => AdLimitPresetBuilder.ApplyYeZiOppoRpkNoSwitch(p)),
			new AdLimitPresetDefinition(
				"yezi_oppo_rpk_switch",
				"OPPO RPK · 开关0/1/2",
				AdLimitPresetGroup.YeZi,
				"开关0正规；1/2 正规+OtherNative+激励。永久禁Banner/自弹/宝箱。",
				AdLimitPresetMatchers.PlatformAndRpk(Platform.OppoRpk),
				(p, _) => AdLimitPresetBuilder.ApplyYeZiOppoRpkSwitch(p)),
			new AdLimitPresetDefinition(
				"yezi_oppo_apk",
				"OPPO APK · 工作时间屏蔽",
				AdLimitPresetGroup.YeZi,
				"工作日工作时段屏蔽 Banner/OtherNative。",
				AdLimitPresetMatchers.PlatformAndApk(Platform.OppoApk),
				(p, _) => AdLimitPresetBuilder.ApplyWorkingTimeBannerOther(p)),
		};
	}

	static class LuPingPresets {
		internal static readonly IAdLimitPreset[] All = {
			new AdLimitPresetDefinition(
				"luping_vivo_rpk",
				"VIVO RPK · VIVOH5/VIVOCP",
				AdLimitPresetGroup.LuPing,
				"GG[0]控制宝箱；GG[1]控制 Banner/Other/Loop。",
				AdLimitPresetMatchers.PlatformAndRpk(Platform.VivoRpk),
				(p, _) => AdLimitPresetBuilder.ApplyLuPingVivoGg(p)),
			new AdLimitPresetDefinition(
				"luping_vivo_apk",
				"VIVO APK · 少量地区+3工作日",
				AdLimitPresetGroup.LuPing,
				"少量地区加部分 + 3工作日。",
				AdLimitPresetMatchers.PlatformAndApk(Platform.VivoApk),
				(p, _) => AdLimitPresetBuilder.ApplyLocationPartialThreeDayBannerOther(p)),
			new AdLimitPresetDefinition(
				"luping_oppo_rpk",
				"OPPO RPK · OPPOCP",
				AdLimitPresetGroup.LuPing,
				"GG[0]控制 Banner/Other/Loop。",
				AdLimitPresetMatchers.PlatformAndRpk(Platform.OppoRpk),
				(p, _) => AdLimitPresetBuilder.ApplyLuPingOppoGg(p)),
			new AdLimitPresetDefinition(
				"luping_oppo_apk",
				"OPPO APK · 工作时间屏蔽",
				AdLimitPresetGroup.LuPing,
				"工作日工作时段屏蔽 Banner/OtherNative。",
				AdLimitPresetMatchers.PlatformAndApk(Platform.OppoApk),
				(p, _) => AdLimitPresetBuilder.ApplyWorkingTimeBannerOther(p)),
		};
	}

	static class WangYongPresets {
		internal static readonly IAdLimitPreset[] All = AdLimitPresetTemplates.CreateStandardTriple(
			AdLimitPresetGroup.WangYong, "wangyong");
	}

	static class LiYiFanPresets {
		internal static readonly IAdLimitPreset[] All = AdLimitPresetTemplates.CreateStandardTriple(
			AdLimitPresetGroup.LiYiFan, "liyifan");
	}

	static class WangLingYiPresets {
		internal static readonly IAdLimitPreset[] All = AdLimitPresetTemplates.CreateStandardTriple(
			AdLimitPresetGroup.WangLingYi, "wanglingyi");
	}

	static class LaoWanPresets {
		internal static readonly IAdLimitPreset[] All = {
			new AdLimitPresetDefinition(
				"laowan_vivo_rpk",
				"VIVO RPK · 3工作日",
				AdLimitPresetGroup.LaoWan,
				"3工作日开放日期，Banner/OtherNative。",
				AdLimitPresetMatchers.PlatformAndRpk(Platform.VivoRpk),
				(p, _) => AdLimitPresetBuilder.ApplyThreeDayBannerOther(p)),
			new AdLimitPresetDefinition(
				"laowan_vivo_apk",
				"VIVO APK · 3工作日",
				AdLimitPresetGroup.LaoWan,
				"3工作日开放日期，Banner/OtherNative。",
				AdLimitPresetMatchers.PlatformAndApk(Platform.VivoApk),
				(p, _) => AdLimitPresetBuilder.ApplyThreeDayBannerOther(p)),
			new AdLimitPresetDefinition(
				"laowan_oppo_rpk",
				"OPPO RPK · 少量地区+部分",
				AdLimitPresetGroup.LaoWan,
				"少量地区加部分屏蔽 Banner/OtherNative。",
				AdLimitPresetMatchers.PlatformAndRpk(Platform.OppoRpk),
				(p, _) => AdLimitPresetBuilder.ApplyLocationPartialBannerOther(p)),
			new AdLimitPresetDefinition(
				"laowan_oppo_apk",
				"OPPO APK · 无屏蔽",
				AdLimitPresetGroup.LaoWan,
				"不配置屏蔽。",
				AdLimitPresetMatchers.PlatformAndApk(Platform.OppoApk),
				(p, _) => AdLimitPresetBuilder.ApplyNone(p)),
		};
	}

	static class ChenZhiQingPresets {
		internal static readonly IAdLimitPreset[] All = {
			new AdLimitPresetDefinition(
				"chenzhiqing_vivo_rpk",
				"VIVO RPK · 少量地区+3工作日",
				AdLimitPresetGroup.ChenZhiQing,
				"少量地区加部分 + 3工作日。",
				AdLimitPresetMatchers.PlatformAndRpk(Platform.VivoRpk),
				(p, _) => AdLimitPresetBuilder.ApplyLocationPartialThreeDayBannerOther(p)),
			new AdLimitPresetDefinition(
				"chenzhiqing_vivo_apk",
				"VIVO APK · 无屏蔽",
				AdLimitPresetGroup.ChenZhiQing,
				"表格未指定 APK 屏蔽。",
				AdLimitPresetMatchers.PlatformAndApk(Platform.VivoApk),
				(p, _) => AdLimitPresetBuilder.ApplyNone(p)),
			new AdLimitPresetDefinition(
				"chenzhiqing_oppo_rpk",
				"OPPO RPK · 少量地区",
				AdLimitPresetGroup.ChenZhiQing,
				"少量地区屏蔽 Banner/OtherNative。",
				AdLimitPresetMatchers.PlatformAndRpk(Platform.OppoRpk),
				(p, _) => AdLimitPresetBuilder.ApplyLocationSmallBannerOther(p)),
			new AdLimitPresetDefinition(
				"chenzhiqing_oppo_apk",
				"OPPO APK · 无屏蔽",
				AdLimitPresetGroup.ChenZhiQing,
				"表格未指定。",
				AdLimitPresetMatchers.PlatformAndApk(Platform.OppoApk),
				(p, _) => AdLimitPresetBuilder.ApplyNone(p)),
		};
	}

	static class ChenZhiWenPresets {
		internal static readonly IAdLimitPreset[] All = {
			new AdLimitPresetDefinition(
				"chenzhiwen_vivo_rpk",
				"VIVO RPK · 少量地区+3工作日",
				AdLimitPresetGroup.ChenZhiWen,
				"少量地区加部分 + 3工作日。",
				AdLimitPresetMatchers.PlatformAndRpk(Platform.VivoRpk),
				(p, _) => AdLimitPresetBuilder.ApplyLocationPartialThreeDayBannerOther(p)),
			new AdLimitPresetDefinition(
				"chenzhiwen_vivo_apk",
				"VIVO APK · 无屏蔽",
				AdLimitPresetGroup.ChenZhiWen,
				"表格未指定。",
				AdLimitPresetMatchers.PlatformAndApk(Platform.VivoApk),
				(p, _) => AdLimitPresetBuilder.ApplyNone(p)),
			new AdLimitPresetDefinition(
				"chenzhiwen_oppo_rpk",
				"OPPO RPK · 正规包",
				AdLimitPresetGroup.ChenZhiWen,
				"Banner+OtherNative 全部屏蔽(正规包)。",
				AdLimitPresetMatchers.PlatformAndRpk(Platform.OppoRpk),
				(p, _) => AdLimitPresetBuilder.ApplyFormalBlockBannerOther(p)),
			new AdLimitPresetDefinition(
				"chenzhiwen_oppo_apk",
				"OPPO APK · 工作时间",
				AdLimitPresetGroup.ChenZhiWen,
				"工作日工作时段屏蔽 Banner/OtherNative。",
				AdLimitPresetMatchers.PlatformAndApk(Platform.OppoApk),
				(p, _) => AdLimitPresetBuilder.ApplyWorkingTimeBannerOther(p)),
		};
	}

	static class WuQiLePresets {
		internal static readonly IAdLimitPreset[] All = {
			new AdLimitPresetDefinition(
				"wuqile_vivo_rpk",
				"VIVO RPK · 少量地区+3工作日",
				AdLimitPresetGroup.WuQiLe,
				"少量地区加部分 + 3工作日。",
				AdLimitPresetMatchers.PlatformAndRpk(Platform.VivoRpk),
				(p, _) => AdLimitPresetBuilder.ApplyLocationPartialThreeDayBannerOther(p)),
			new AdLimitPresetDefinition(
				"wuqile_vivo_apk",
				"VIVO APK · 无屏蔽",
				AdLimitPresetGroup.WuQiLe,
				"表格未指定。",
				AdLimitPresetMatchers.PlatformAndApk(Platform.VivoApk),
				(p, _) => AdLimitPresetBuilder.ApplyNone(p)),
			new AdLimitPresetDefinition(
				"wuqile_oppo_rpk",
				"OPPO RPK · 工作时间",
				AdLimitPresetGroup.WuQiLe,
				"工作日工作时段屏蔽 Banner/OtherNative。",
				AdLimitPresetMatchers.PlatformAndRpk(Platform.OppoRpk),
				(p, _) => AdLimitPresetBuilder.ApplyWorkingTimeBannerOther(p)),
			new AdLimitPresetDefinition(
				"wuqile_oppo_apk",
				"OPPO APK · 无屏蔽",
				AdLimitPresetGroup.WuQiLe,
				"表格未指定。",
				AdLimitPresetMatchers.PlatformAndApk(Platform.OppoApk),
				(p, _) => AdLimitPresetBuilder.ApplyNone(p)),
			new AdLimitPresetDefinition(
				"wuqile_special_va_vr",
				"特殊 · Va+Vr · 仅3工作日",
				AdLimitPresetGroup.WuQiLe,
				"蔡诚杰+徐成哲：无地区屏蔽，仅 3 工作日开放日期。",
				ctx => ctx.Platform == Platform.VivoApk || ctx.Platform == Platform.VivoRpk,
				(p, _) => AdLimitPresetBuilder.ApplyWuQiLeSpecialNoLocation(p)),
			new AdLimitPresetDefinition(
				"wuqile_special_oppo",
				"特殊 · OPPO · 无屏蔽",
				AdLimitPresetGroup.WuQiLe,
				"蔡诚杰+徐成哲 OPPO：无屏蔽，后台自控广告。",
				ctx => ctx.Platform == Platform.OppoApk || ctx.Platform == Platform.OppoRpk,
				(p, _) => AdLimitPresetBuilder.ApplyNone(p)),
		};
	}

	static class GuoZongPresets {
		internal static readonly IAdLimitPreset[] All = AdLimitPresetTemplates.CreateGuoZongStyle(AdLimitPresetGroup.GuoZong, "guozong");
	}

	static class ZongKaiPresets {
		internal static readonly IAdLimitPreset[] All = AdLimitPresetTemplates.CreateGuoZongStyle(AdLimitPresetGroup.ZongKai, "zongkai");
	}

	static class YeChenLinPresets {
		internal static readonly IAdLimitPreset[] All = {
			new AdLimitPresetDefinition(
				"yechenlin_vivo_rpk",
				"VIVO RPK · 3工作日",
				AdLimitPresetGroup.YeChenLin,
				"3工作日开放日期 Banner/OtherNative。",
				AdLimitPresetMatchers.PlatformAndRpk(Platform.VivoRpk),
				(p, _) => AdLimitPresetBuilder.ApplyThreeDayBannerOther(p)),
			new AdLimitPresetDefinition(
				"yechenlin_vivo_apk",
				"VIVO APK · 无屏蔽",
				AdLimitPresetGroup.YeChenLin,
				"表格未指定。",
				AdLimitPresetMatchers.PlatformAndApk(Platform.VivoApk),
				(p, _) => AdLimitPresetBuilder.ApplyNone(p)),
			new AdLimitPresetDefinition(
				"yechenlin_oppo_rpk",
				"OPPO RPK · 无屏蔽",
				AdLimitPresetGroup.YeChenLin,
				"表格未指定。",
				AdLimitPresetMatchers.PlatformAndRpk(Platform.OppoRpk),
				(p, _) => AdLimitPresetBuilder.ApplyNone(p)),
			new AdLimitPresetDefinition(
				"yechenlin_oppo_apk",
				"OPPO APK · 无屏蔽",
				AdLimitPresetGroup.YeChenLin,
				"表格未指定。",
				AdLimitPresetMatchers.PlatformAndApk(Platform.OppoApk),
				(p, _) => AdLimitPresetBuilder.ApplyNone(p)),
		};
	}

	static class SunBoPresets {
		internal static readonly IAdLimitPreset[] All = {
			new AdLimitPresetDefinition(
				"sunbo_vivo_rpk",
				"VIVO RPK · 3工作日",
				AdLimitPresetGroup.SunBo,
				"3工作日开放日期 Banner/OtherNative。",
				AdLimitPresetMatchers.PlatformAndRpk(Platform.VivoRpk),
				(p, _) => AdLimitPresetBuilder.ApplyThreeDayBannerOther(p)),
			new AdLimitPresetDefinition(
				"sunbo_vivo_apk",
				"VIVO APK · 无屏蔽",
				AdLimitPresetGroup.SunBo,
				"表格未指定。",
				AdLimitPresetMatchers.PlatformAndApk(Platform.VivoApk),
				(p, _) => AdLimitPresetBuilder.ApplyNone(p)),
			new AdLimitPresetDefinition(
				"sunbo_oppo_rpk",
				"OPPO RPK · 无屏蔽",
				AdLimitPresetGroup.SunBo,
				"后台自控；提版本更新包需另配 3 工作日。",
				AdLimitPresetMatchers.PlatformAndRpk(Platform.OppoRpk),
				(p, _) => AdLimitPresetBuilder.ApplyNone(p)),
			new AdLimitPresetDefinition(
				"sunbo_oppo_apk",
				"OPPO APK · 无屏蔽",
				AdLimitPresetGroup.SunBo,
				"表格未指定。",
				AdLimitPresetMatchers.PlatformAndApk(Platform.OppoApk),
				(p, _) => AdLimitPresetBuilder.ApplyNone(p)),
		};
	}

	static class HuanYouPresets {
		internal static readonly IAdLimitPreset[] All = AdLimitPresetTemplates.CreateStandardTriple(
			AdLimitPresetGroup.HuanYou, "huanyou");
	}

	static class CommonPresets {
		internal static readonly IAdLimitPreset[] All = {
			new AdLimitPresetDefinition(
				"common_xm_apk_formal",
				"小米 APK · 正规包",
				AdLimitPresetGroup.Common,
				"Banner+OtherNative 全部屏蔽。",
				AdLimitPresetMatchers.PlatformAndApk(Platform.XmApk),
				(p, _) => AdLimitPresetBuilder.ApplyFormalBlockBannerOther(p)),
			new AdLimitPresetDefinition(
				"common_honor_apk_formal", 
				"荣耀 APK · 正规包",
				AdLimitPresetGroup.Common,
				"Banner+OtherNative 全部屏蔽。",
				AdLimitPresetMatchers.PlatformAndApk(Platform.HonorApk),
				(p, _) => AdLimitPresetBuilder.ApplyFormalBlockBannerOther(p)),
			new AdLimitPresetDefinition(
				"common_honor_rpk_formal",
				"荣耀 RPK · 正规包",
				AdLimitPresetGroup.Common,
				"Banner+OtherNative 全部屏蔽；若接开关则改用 GG 预设。",
				AdLimitPresetMatchers.PlatformAndRpk(Platform.HonorRpk),
				(p, _) => AdLimitPresetBuilder.ApplyFormalBlockBannerOther(p)),
			new AdLimitPresetDefinition(
				"common_hw_location_large",
				"华为 APK+RPK · 大量地区",
				AdLimitPresetGroup.Common,
				"大量地区屏蔽 Banner/OtherNative。",
				ctx => ctx.Platform == Platform.HwApk || ctx.Platform == Platform.HwRpk,
				(p, _) => AdLimitPresetBuilder.ApplyLocationLargeBannerOther(p)),
			new AdLimitPresetDefinition(
				"common_more_games_5day",
				"更多游戏模块 · 5天",
				AdLimitPresetGroup.Common,
				"开放日期屏蔽 5 个工作日。",
				ctx => true,
				(p, _) => AdLimitPresetBuilder.ApplyFiveDayBannerOther(p)),
			new AdLimitPresetDefinition(
				"common_location_3day_gg_standard",
				"通用 · 地区+3天+GG三档",
				AdLimitPresetGroup.Common,
				"少量地区+3工作日+GG1/2/3：Banner/Other 受地区/日期/GG 控制；同步写入玩法间隔。",
				ctx => true,
				(p, ad) => AdLimitPresetApplyHelpers.ApplyLocationThreeDayGg(p, ad, GgBehaviorProfileKind.Standard)),
		};
	}

	static class SpecialPresets {
		internal static readonly IAdLimitPreset[] All = {
			new AdLimitPresetDefinition(
				"special_kwai",
				"快手 RPK · 刺客",
				AdLimitPresetGroup.Special,
				"无自弹；OtherNative 3工作日；删小黑图需项目内处理。",
				AdLimitPresetMatchers.Platform(Platform.Kwai),
				(p, _) => AdLimitPresetBuilder.ApplySpecialKwai(p)),
			new AdLimitPresetDefinition(
				"special_wx_white",
				"微信 RPK · 白包",
				AdLimitPresetGroup.Special,
				"白包：屏蔽 Banner/Other/Loop/宝箱；激励直接给奖励。",
				AdLimitPresetMatchers.Platform(Platform.Wx),
				(p, _) => AdLimitPresetBuilder.ApplySpecialWxWhitePackage(p)),
			new AdLimitPresetDefinition(
				"special_tt_violation",
				"头条 RPK · 违规包",
				AdLimitPresetGroup.Special,
				"Banner+OtherNative 屏蔽；不接 30s 自弹等需项目内配置。",
				ctx => ctx.Platform == Platform.TT || ctx.Platform == Platform.TikTok,
				(p, _) => AdLimitPresetBuilder.ApplySpecialTtViolation(p)),
		};
	}

	static class AdLimitPresetTemplates {
		internal static IAdLimitPreset[] CreateStandardTriple(AdLimitPresetGroup group, string prefix) {
			return new IAdLimitPreset[] {
				new AdLimitPresetDefinition(
					$"{prefix}_vivo_rpk",
					"VIVO RPK · 初始3工作日",
					group,
					"3工作日开放日期 Banner/OtherNative。",
					AdLimitPresetMatchers.PlatformAndRpk(Platform.VivoRpk),
					(p, _) => AdLimitPresetBuilder.ApplyThreeDayBannerOther(p)),
				new AdLimitPresetDefinition(
					$"{prefix}_vivo_apk",
					"VIVO APK · 工作时间",
					group,
					"工作日工作时段屏蔽 Banner/OtherNative。",
					AdLimitPresetMatchers.PlatformAndApk(Platform.VivoApk),
					(p, _) => AdLimitPresetBuilder.ApplyWorkingTimeBannerOther(p)),
				new AdLimitPresetDefinition(
					$"{prefix}_oppo_rpk",
					"OPPO RPK · 少量地区+部分",
					group,
					"少量地区加部分屏蔽 Banner/OtherNative。",
					AdLimitPresetMatchers.PlatformAndRpk(Platform.OppoRpk),
					(p, _) => AdLimitPresetBuilder.ApplyLocationPartialBannerOther(p)),
				new AdLimitPresetDefinition(
					$"{prefix}_oppo_apk",
					"OPPO APK · 无屏蔽",
					group,
					"表格未指定 APK 屏蔽。",
					AdLimitPresetMatchers.PlatformAndApk(Platform.OppoApk),
					(p, _) => AdLimitPresetBuilder.ApplyNone(p)),
			};
		}

		internal static IAdLimitPreset[] CreateGuoZongStyle(AdLimitPresetGroup group, string prefix) {
			return new IAdLimitPreset[] {
				new AdLimitPresetDefinition(
					$"{prefix}_vivo_rpk",
					"VIVO RPK · 少量地区+3工作日",
					group,
					"少量地区加部分 + 3工作日。",
					AdLimitPresetMatchers.PlatformAndRpk(Platform.VivoRpk),
					(p, _) => AdLimitPresetBuilder.ApplyLocationPartialThreeDayBannerOther(p)),
				new AdLimitPresetDefinition(
					$"{prefix}_vivo_apk",
					"VIVO APK · 无屏蔽",
					group,
					"表格未指定。",
					AdLimitPresetMatchers.PlatformAndApk(Platform.VivoApk),
					(p, _) => AdLimitPresetBuilder.ApplyNone(p)),
				new AdLimitPresetDefinition(
					$"{prefix}_oppo_rpk",
					"OPPO RPK · 工作时间",
					group,
					"工作日工作时段屏蔽 Banner/OtherNative。",
					AdLimitPresetMatchers.PlatformAndRpk(Platform.OppoRpk),
					(p, _) => AdLimitPresetBuilder.ApplyWorkingTimeBannerOther(p)),
				new AdLimitPresetDefinition(
					$"{prefix}_oppo_apk",
					"OPPO APK · 无屏蔽",
					group,
					"表格未指定。",
					AdLimitPresetMatchers.PlatformAndApk(Platform.OppoApk),
					(p, _) => AdLimitPresetBuilder.ApplyNone(p)),
			};
		}
	}
}
