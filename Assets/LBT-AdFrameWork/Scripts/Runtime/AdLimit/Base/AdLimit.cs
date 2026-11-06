using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace LBT.AdFrame {
	public class AdLimit : MonoBehaviour {
		public static int[] getGGTypes = new int[0];
		public static int Gd = 0;
		public static bool GgReady = false;

		const string LocationApiUrl = "https://yxapi.tomatojoy.cn/getIp";

		protected List<AdSlotLimitRule> slotRules = new List<AdSlotLimitRule>();
		protected AdLimitPara limitPara;
		protected AdPlayTimingPara playTimingPara;
		private static SelectedDatesScriptObject selectedDatesSO;

		static bool locationReady;
		static bool locationFetchStarted;
		static string currentLocationText = string.Empty;

		public static int CurrentGg => GetGGType(0);

		public virtual void OnInit(AdParam _param, SelectedDatesScriptObject _selectedParam) {
			selectedDatesSO = _selectedParam;
			LoadSlotRules(_param);
			if (_param.AdLimitPara.slotRules == null || _param.AdLimitPara.slotRules.Count == 0) {
				slotRules = AdSlotLimitRuleDefaults.CreateLegacyNormalRules();
			}
			ResetLocationState();
			if (NeedsLocationCheck(limitPara, slotRules)) {
				StartLocationCheck();
			}
			if (NeedsGgFetch(_param, slotRules)) {
				StartGgFetch(_param);
			}
			else {
				GgReady = true;
				NotifyGgPlayTimingReady();
			}
		}

		public virtual bool CanShowSlot(AdSlotType slot) {
			return EvaluateSlotRule(slot);
		}

		public virtual bool CanShowBanner => CanShowSlot(AdSlotType.Banner);
		public virtual bool CanShowOtherNative => CanShowSlot(AdSlotType.OtherNative);
		public virtual bool CanShowPauseAndResultNative =>
			CanShowSlot(AdSlotType.PauseNative) && CanShowSlot(AdSlotType.ResultNative);
		public virtual bool CanShowLoopNative => CanShowSlot(AdSlotType.LoopNative);
		public virtual bool CanShowTreasure => CanShowSlot(AdSlotType.StartTreasure);

		public static int GetGGType(int index) {
			if (!GgReady || getGGTypes == null || getGGTypes.Length == 0) {
				return -1;
			}
			if (index < 0 || index >= getGGTypes.Length) {
				return -1;
			}
			return getGGTypes[index];
		}

		public static bool IsGgMeet(int index, int threshold) {
			if (threshold <= 0) {
				return true;
			}
			int gg = GetGGType(index);
			if (gg < 0) {
				return false;
			}
			return gg >= threshold;
		}

		protected void LoadSlotRules(AdParam _param) {
			limitPara = _param != null ? _param.AdLimitPara : null;
			playTimingPara = _param != null ? _param.playTiming : null;
			slotRules = limitPara != null ? limitPara.slotRules : null;
			if (slotRules == null) {
				slotRules = new List<AdSlotLimitRule>();
			}
		}

		protected AdSlotLimitRule FindSlotRule(AdSlotType slot) {
			if (slotRules == null) return null;
			for (int i = 0; i < slotRules.Count; i++) {
				if (slotRules[i].slotType == slot) {
					return slotRules[i];
				}
			}
			return null;
		}

		public SlotCdConfig GetSlotCdConfig(AdSlotType slot) {
			return GetResolvedSlotCd(slot).cd;
		}

		public float GetLoopInterval(AdSlotType slot) {
			var rule = FindSlotRule(slot);
			return GgTierPlayStrategyResolver.ResolveLoopInterval(rule, playTimingPara, slot);
		}

		public bool IsLoopPollEnabled(AdSlotType slot) {
			var rule = FindSlotRule(slot);
			return GgTierPlayStrategyResolver.IsLoopPollEnabled(rule, playTimingPara, slot);
		}

		public ResolvedSlotCd GetResolvedSlotCd(AdSlotType slot) {
			var rule = FindSlotRule(slot);
			SlotCdConfig ruleCd;
			if (rule != null) {
				ruleCd = SlotCdConfigUtility.FromSeconds(rule.slotCdSeconds);
			}
			else {
				ruleCd = AdSlotLimitRuleDefaults.GetDefaultSlotCd(slot);
			}
			return GgTierPlayStrategyResolver.ResolveSlotCd(playTimingPara, slot, ruleCd, rule);
		}

		static void NotifyGgPlayTimingReady() {
			AdMgr.RefreshPlayTimingForCurrentGg();
		}

		protected bool EvaluateSlotRule(AdSlotType slot) {
			var rule = FindSlotRule(slot);
			if (rule == null) {
				switch (slot) {
					case AdSlotType.Reward:
					case AdSlotType.PauseNative:
					case AdSlotType.ResultNative:
					case AdSlotType.Splash:
					case AdSlotType.Insert:
					case AdSlotType.LoopNative:
						// 无单独规则时默认放行：抖音等小游戏结算插屏 / 循环插屏依赖此路径
						return true;
					default:
						return false;
				}
			}
			if (rule.useBlackWhite && !rule.blackWhiteOpen) {
				LogSlotBlocked(slot, "非白包");
				return false;
			}
			if (rule.useBlackWhite && limitPara != null) {
				if (limitPara.useLimitTime && rule.useLimitTime && IsBeforeLimitTime(limitPara.limitTime)) {
					LogSlotBlocked(slot, "未到开放日期");
					return false;
				}
				if (limitPara.useWorkingTime && rule.useWorkingTime && IsWorkingTime(limitPara.limitStrategy)) {
					LogSlotBlocked(slot, "工作时段屏蔽");
					return false;
				}
				if (limitPara.useLocation && rule.useLocation && IsLocationLimited(limitPara.limitLocationType)) {
					LogSlotBlocked(slot, "地区屏蔽");
					return false;
				}
			}

			if (limitPara != null && limitPara.useGgType && rule.useGgType) {
				if (!GgReady) {
					LogSlotBlocked(slot, "GG未就绪");
					return false;
				}
				int gg = GetGGType(rule.indexOfGG);
				if (gg < 0) {
					LogSlotBlocked(slot, $"GG[{rule.indexOfGG}]- 无效 - {gg}");
					return false;
				}
			}

			if (!GgTierPlayStrategyResolver.IsSlotAllowedForCurrentGgTier(rule)) {
				LogSlotBlocked(slot, $"GG{GetGGType(rule.indexOfGG)}档位不展示");
				return false;
			}
			return true;
		}

		protected void LogSlotBlocked(AdSlotType slot, string reason) {
			Debug.Log($"{Const.AdFrameName} Block {AdSlotTypeUtility.GetDisplayName(slot)} - {reason}");
		}

		public static bool IsBeforeLimitTime(SerializableDateTime limitDateTime) {
			if (limitDateTime == null) {
				return false;
			}
			long limit = ToUnixEpochDate(limitDateTime.ToDateTime());
			long now = ToUnixEpochDate(DateTime.Now);
			if (limit > now) {
				Debug.Log($"{Const.AdFrameName} - NormalDate");
			}
			return limit > now;
		}

		public static bool IsWorkingDay(DateTime date) {
			return date.DayOfWeek != DayOfWeek.Saturday &&
				   date.DayOfWeek != DayOfWeek.Sunday;
		}

		public static bool IsWorkingDay() {
			return IsWorkingDay(DateTime.Now);
		}

		/// <summary>从指定日期起向后累加若干个工作日（不含起始日当天）。</summary>
		public static DateTime AddWorkingDaysFrom(DateTime fromDate, int workingDays) {
			if (workingDays <= 0) {
				return fromDate.Date;
			}
			var date = fromDate.Date;
			int count = 0;
			while (count < workingDays) {
				date = date.AddDays(1);
				if (IsWorkingDay(date)) {
					count++;
				}
			}
			return date;
		}

		public static bool IsWorkingHour(LimitStrategy strategy) {
			if (strategy == null || strategy.start == null || strategy.end == null) {
				return false;
			}
			var curDate = DateTime.Now;
			return curDate.Hour >= strategy.start.hour &&
				   (curDate.Hour < strategy.end.hour ||
					(curDate.Hour == strategy.end.hour &&
					 curDate.Minute <= strategy.end.minute));
		}

		public static bool IsWorkingTime(LimitStrategy strategy) {
			bool isWorkingTime = IsWorkingHour(strategy) && IsWorkingDay();
			if (isWorkingTime) {
				Debug.Log($"{Const.AdFrameName} - Time");
			}
			return isWorkingTime;
		}

		static bool IsLocationLimited(AdLocal locationType) {
			if (!locationReady) {
				Debug.Log("广告初始化失败");
				return true;
			}
			if (string.IsNullOrEmpty(currentLocationText)) {
				return false;
			}
			string[] limitLocation = AdLocationLimitData.GetCities(locationType);
			for (int i = 0; i < limitLocation.Length; i++) {
				if (currentLocationText.Contains(limitLocation[i])) {
					Debug.Log($"{Const.AdFrameName} - Pos");
					return true;
				}
			}
			return false;
		}

		static bool NeedsGgFetch(AdParam param, List<AdSlotLimitRule> rules) {
			if (param == null || param.AdLimitPara == null || !param.AdLimitPara.useGgType) {
				return false;
			}
			if (rules == null) return false;
			for (int i = 0; i < rules.Count; i++) {
				if (rules[i].useGgType) {
					return true;
				}
			}
			return false;
		}

		static bool NeedsLocationCheck(AdLimitPara para, List<AdSlotLimitRule> rules) {
			if (para == null || !para.useLocation || rules == null) return false;
			for (int i = 0; i < rules.Count; i++) {
				if (rules[i].useBlackWhite && rules[i].useLocation) {
					return true;
				}
			}
			return false;
		}

		static void ResetLocationState() {
			locationReady = false;
			locationFetchStarted = false;
			currentLocationText = string.Empty;
		}

		void StartLocationCheck() {
			if (locationFetchStarted) {
				return;
			}
			locationFetchStarted = true;
			StartCoroutine(FetchLocationAndCheckLimit(LocationApiUrl));
		}

		static IEnumerator FetchLocationAndCheckLimit(string jsonUrl) {
			using (var request = UnityWebRequest.Get(jsonUrl)) {
				yield return request.SendWebRequest();
				if (request.result == UnityWebRequest.Result.ConnectionError ||
					request.result == UnityWebRequest.Result.ProtocolError) {
					Debug.LogError(request.error);
					locationReady = true;
					yield break;
				}

				currentLocationText = request.downloadHandler.text;
				locationReady = true;
			}
		}

		void StartGgFetch(AdParam param) {
			GgReady = false;
			getGGTypes = new int[0];
			Gd = 0;
			if (param == null) return;
			if (string.IsNullOrWhiteSpace(param.HKT_PKG) || string.IsNullOrWhiteSpace(param.Changle)) {
				GgReady = true;
				return;
			}

			string[] pkgParams = param.HKT_PKG.Split(',');
			string[] changleParams = param.Changle.Split(',');
			int loopCount = Mathf.Min(pkgParams.Length, changleParams.Length);
			if (loopCount <= 0) {
				GgReady = true;
				return;
			}

			StartCoroutine(FetchGgValues(pkgParams, changleParams, loopCount));
		}

		private IEnumerator FetchGgValues(string[] pkgParams, string[] changleParams, int loopCount) {
			int[] ggValues = new int[loopCount];
			for (int i = 0; i < loopCount; i++) {
				string url = "http://datacenter.zywxgames.com:15855/api/index/params?pkm=" +
					pkgParams[i].Trim() + "&canshu=" + changleParams[i].Trim() + "&url=new&yys=yd";
				using (var request = UnityWebRequest.Get(url)) {
					yield return request.SendWebRequest();
					if (request.result == UnityWebRequest.Result.ConnectionError ||
						request.result == UnityWebRequest.Result.ProtocolError) {
						Debug.LogError(request.error);
						continue;
					}

					ParseGgResponse(request.downloadHandler.text, ggValues, i);
				}
			}

			getGGTypes = ggValues;
			GgReady = true;
			Debug.Log($"{Const.AdFrameName} GG=[{string.Join(",", getGGTypes)}] GD={Gd}");
			NotifyGgPlayTimingReady();
		}

		private static void ParseGgResponse(string data, int[] ggValues, int index) {
			if (string.IsNullOrEmpty(data) || index < 0 || index >= ggValues.Length) return;

			string[] ggarr_b = data.Split('&');
			string ggarr = ggarr_b[0];
			int gi = 0;
			if (ggarr_b.Length > 1) {
				int.TryParse(ggarr_b[1], out gi);
			}

			string[] ggar = ggarr.Split('#');
			if (gi < 0 || gi >= ggar.Length) return;
			string str = ggar[gi];

			int pos = str.IndexOf("GG", StringComparison.Ordinal);
			if (pos != -1 && str.Length > pos + 2) {
				if (int.TryParse(str.Substring(pos + 2, 1), out int num)) {
					ggValues[index] = num;
				}
			}

			pos = str.IndexOf("GD", StringComparison.Ordinal);
			if (pos != -1 && str.Length > pos + 2) {
				if (int.TryParse(str.Substring(pos + 2, 1), out int gdNum)) {
					Gd = gdNum;
				}
			}
		}

		static long ToUnixEpochDate(DateTime dateTime) {
			return new DateTimeOffset(dateTime).ToUniversalTime().ToUnixTimeSeconds();
		}

		public static int TodayEnforceAdType {
			get {
				if (selectedDatesSO == null) return 0;
				List<DateInfo> selectedDates = selectedDatesSO.GetSelectedDates();
				foreach (var date in selectedDates) {
					if (date.date.ToDateTime().Date == DateTime.Now.Date) {
						if (date.type != 0) {
							Debug.Log(" AD - Special Date" + date.type);
							return date.type;
						}
					}
				}
				return 0;
			}
		}
	}
}
