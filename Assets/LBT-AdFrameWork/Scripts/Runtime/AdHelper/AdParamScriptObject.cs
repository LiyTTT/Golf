using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.Serialization;

namespace LBT.AdFrame {
	[CreateAssetMenu(fileName = "广告参数SO", menuName = "广告/广告参数", order = 1)]
	public class AdParamScriptObject : ScriptableObject {
		[Header("广告参数，将打包参数放到第一个")] public AdParam[] adParams = new AdParam[1];
		[Header("当前使用的参数索引")] public int currentParamIndex = 0;

		public AdParam GetAdParam() {
			if (adParams == null || adParams.Length == 0 || currentParamIndex < 0 || currentParamIndex >= adParams.Length)
				return null;
			return adParams[currentParamIndex];
		}
	}

	[System.Serializable]
	public class AdParam {
		public string projectName = "广告名称";
		public Platform platform = Platform.VivoRpk;
		public int VersionCode = 100;
		public string VersionName = "1.0.0";
		[Header("包名")] public string PackageName = "";
		[Header("Icon")] public Texture2D Icon;
		[Header("显示了就说明要填AppId")]
		public string AppId = "AppId";
		public string ClientId = "ClientId";
		public bool UsingTextArea = false;
		public string YSCompany = "厦门格拇科技有限公司";
		[TextArea] public string YSCompanyTextArea = "";

		[Header("隐私窗口在此填")]
		public StartAllData startAllData;
		public bool UsingAdviseImg;
		[Header("Advise界面图片(贴图)")]
		public Texture2D AdviseImg;
		public string SplashId = "SplashId";
		public string BannerId = "BannerId";
		public string RewardVideoId = "RewardVideoId";
		public string TreasureRewardVideoId = "TreasureRewardVideoId";
		public string LoopNativeId = "LoopNativeId";
		public string OtherNativeId = "OtherNativeId";
		public string PauseNativeId = "PauseNativeId";
		public string ResultNativeId = "ResultNativeId";
		public string InsertId = "InsertId";
		public string SubscribeString = "";
		public string ImgUrl = "";
		/**游戏复访问进入、就绪状态ID */
		public string FeedGameIds = "CONTENT13183949314";
		/**游戏获客ID */
		public string CustomFeedIds = "CONTENT13265210370";

		[Space(20)] public AdLimitPara AdLimitPara = new AdLimitPara();

		[Header("玩法间隔（CD/循环自弹）")]
		public AdPlayTimingPara playTiming = new AdPlayTimingPara();

		[Header("GG服务器参数")]
		public string HKT_PKG = "";
		public string Changle = "";

		[Header("包类型")] public PackType PackType = PackType.正常包;
		public string PuryingPackName = "com.sjf.jklsd.xyx.huawei";
		public string PuryingAppID = "C109429909";

		[Header("已应用的广告策略预设")]
		public string appliedPresetId = "";
		public int appliedPresetGroup = -1;
		[HideInInspector] public string appliedPresetSnapshot = "";
	}

	[System.Serializable]
	public class SerializableDateTime {
		public int year = 2026;
		public int month = 1;
		public int day = 1;
		public int hour = 7;
		public int minute = 0;
		public int second = 0;

		public SerializableDateTime() { }

		public SerializableDateTime(DateTime dateTime) {
			year = dateTime.Year;
			month = dateTime.Month;
			day = dateTime.Day;
			hour = dateTime.Hour;
			minute = dateTime.Minute;
			second = dateTime.Second;
		}

		public SerializableDateTime(int year, int month, int day) {
			this.year = year;
			this.month = month;
			this.day = day;
			this.hour = 0;
			this.minute = 0;
			this.second = 0;
		}

		public DateTime ToDateTime() {
			return new DateTime(year, month, day, hour, minute, second);
		}
	}

	[System.Serializable]
	public class LimitStrategy {
		public time_h_m start;
		public time_h_m end;

		public LimitStrategy() {
			start = new time_h_m(7, 0);
			end = new time_h_m(19, 0);
		}
	}

	[System.Serializable]
	public class time_h_m {
		public int hour;
		public int minute;

		public time_h_m(int hour, int minute) {
			this.hour = hour;
			this.minute = minute;
		}

		public time_h_m() {
			hour = 0;
			minute = 0;
		}
	}

	[System.Serializable]
	public class StartAllData {
		public string company = "著作权人：北京乐杰轮科技有限公司";
		public string accession = "登记号：2024SR0509290";
		public Age age = Age.Age_12;
	}

	[Serializable]
	public class AdLimitPara {
		[Header("通用屏蔽条件（全广告位共用）")]
		[Tooltip("开启后：到达指定日期时间前，不展示广告")]
		public bool useLimitTime = true;
		public SerializableDateTime limitTime = new SerializableDateTime() {
			year = 2026,
			month = 1,
			day = 1,
			hour = 19,
			minute = 0,
			second = 0
		};

		[Tooltip("开启后：工作日指定时段内，不展示广告")]
		public bool useWorkingTime = true;
		public LimitStrategy limitStrategy = new LimitStrategy();

		[Tooltip("开启后：命中屏蔽地区的用户，不展示广告")]
		public bool useLocation = false;
		public AdLocal limitLocationType = AdLocal.少量地区屏蔽加部分屏蔽;

		[Tooltip("开启后：按服务器 GG 值判断是否展示广告")]
		public bool useGgType = false;

		[Header("各广告位套用规则（按需添加条目）")]
		public List<AdSlotLimitRule> slotRules = new List<AdSlotLimitRule>();
	}

	public static class AdSlotGgTierSettingUtility {
		/// <summary>按最低展示档位生成 GG1/2/3 配置（原 ggValue=2 即 minShowLevel=2）。</summary>
		public static List<AdSlotGgTierSetting> CreateMinLevelShowTiers(
			int minShowLevel,
			bool withLoopInterval = false,
			float loopSeconds = 30f) {
			var list = new List<AdSlotGgTierSetting>(3);
			for (int level = 1; level <= 3; level++) {
				list.Add(new AdSlotGgTierSetting {
					ggLevel = level,
					allowShow = level >= minShowLevel,
					slotCdSeconds = 0f,
					useLoopInterval = withLoopInterval,
					loopIntervalSeconds = loopSeconds,
				});
			}
			return list;
		}
	}

	[Serializable]
	public class AdSlotGgTierSetting {
		[Tooltip("GG 档位（与服务器 GG 值匹配）")]
		public int ggLevel = 1;
		[Tooltip("该档位下是否允许展示此广告位")]
		public bool allowShow = true;
		[Tooltip("内置 CD 时长（秒）；0 或 -1 表示无冷却")]
		public float slotCdSeconds = 0f;
		[Tooltip("该档位下是否使用独立循环间隔（LoopNative/LoopBanner）")]
		public bool useLoopInterval = false;
		[Tooltip("循环调用间隔（秒）；≤0 表示该档位不轮询自弹")]
		public float loopIntervalSeconds = 30f;
	}

	[Serializable]
	public class AdSlotLimitRule {
		public AdSlotType slotType = AdSlotType.OtherNative;

		[Tooltip("开启后：检查黑白包状态")]
		public bool useBlackWhite = true;
		[Tooltip("白包=允许展示；关闭=不展示")]
		public bool blackWhiteOpen = true;

		[Tooltip("对本广告位套用「开放日期」规则")]
		public bool useLimitTime = true;
		[Tooltip("对本广告位套用「工作时段」规则")]
		public bool useWorkingTime = true;
		[Tooltip("对本广告位套用「地区屏蔽」规则")]
		public bool useLocation = false;
		[Tooltip("对本广告位套用「GG 值」规则")]
		public bool useGgType = false;

		[FormerlySerializedAs("ggIndex")]
		[Tooltip("GG 序号（从 0 开始，对应 HKT/Changle 逗号分隔的第几项）")]
		public int indexOfGG = 0;

		[Tooltip("按 GG 档位分别配置展示/内置CD")]
		public bool useGgTierSettings = false;
		public List<AdSlotGgTierSetting> ggTierSettings = new List<AdSlotGgTierSetting>();

		[Tooltip("默认内置 CD（秒）；未启用档位细分或档位未匹配时使用；0 或 -1 表示无冷却")]
		public float slotCdSeconds = 0f;

		[Tooltip("启用循环调用间隔（LoopNative / LoopBanner）")]
		public bool useLoopInterval = false;

		[Tooltip("循环调用间隔（秒）")]
		public float loopIntervalSeconds = 30f;
	}

	public enum Age {
		Age_8,
		Age_12,
		Age_16,
	}
}
