using System;
using System.Collections.Generic;
using UnityEngine;

namespace LBT.AdFrame {
	/// <summary>插屏 CD、循环自弹间隔、GG 档位策略等玩法时间配置。</summary>
	[Serializable]
	public class AdPlayTimingPara {
		[Tooltip("循环原生自弹间隔（秒）")]
		public float loopNativeInterval = 30f;

		[Tooltip("循环 Banner 间隔（秒）")]
		public float loopBannerInterval = 30f;

		[Tooltip("开启插屏 CD（不与循环原生共用时的独立插屏冷却）")]
		public bool useInsertCd = true;

		[Tooltip("插屏 CD 时长（秒）")]
		public float insertCdSeconds = 60f;

		[Tooltip("插屏与循环原生共用 CD（展示任一后，两者都进入冷却）")]
		public bool shareInsertLoopNativeCd = false;

		[Tooltip("共用 CD 时长（秒）")]
		public float sharedCdSeconds = 60f;

		[Tooltip("LoopNative 自弹全局 CD（展示后冷却，仅作用于循环自弹）")]
		public bool useLoopCd = false;

		[Tooltip("LoopNative 全局 CD 时长（秒）")]
		public float loopCdSeconds = 60f;

		[Header("GG 档位策略")]
		[Tooltip("开启后按当前 GG 档位读取下方机制列表，覆盖各广告位独立 CD")]
		public bool useGgTierPlayStrategy = false;

		[Tooltip("各 GG 档位对应的玩法机制")]
		public List<GgTierPlayStrategy> ggTierStrategies = new List<GgTierPlayStrategy>();
	}

	public static class AdPlayTimingController {
		static AdPlayTimingPara _config;
		static float _lastInsertShowTime = float.NegativeInfinity;
		static float _lastLoopNativeShowTime = float.NegativeInfinity;
		static readonly Dictionary<AdSlotType, float> _lastSlotShowTimes = new Dictionary<AdSlotType, float>();
		static readonly Dictionary<GgCdGroup, float> _lastGroupShowTimes = new Dictionary<GgCdGroup, float>();

		public static void Init(AdPlayTimingPara config) {
			_config = config ?? new AdPlayTimingPara();
			_lastInsertShowTime = float.NegativeInfinity;
			_lastLoopNativeShowTime = float.NegativeInfinity;
			_lastSlotShowTimes.Clear();
			_lastGroupShowTimes.Clear();
		}

		public static float LoopNativeInterval {
			get => _config == null ? 30f : Mathf.Max(_config.loopNativeInterval, 1f);
		}

		public static float LoopBannerInterval {
			get => _config == null ? 30f : Mathf.Max(_config.loopBannerInterval, 1f);
		}

		public static bool CanShowInsert() {
			if (_config == null) return true;
			if (_config.shareInsertLoopNativeCd) {
				return Time.time - GetLastSharedShowTime() >= Mathf.Max(_config.sharedCdSeconds, 0f);
			}
			if (!_config.useInsertCd) return true;
			return Time.time - _lastInsertShowTime >= Mathf.Max(_config.insertCdSeconds, 0f);
		}

		public static bool CanShowLoopNative() {
			if (_config == null) return true;
			if (_config.shareInsertLoopNativeCd) {
				return Time.time - GetLastSharedShowTime() >= Mathf.Max(_config.sharedCdSeconds, 0f);
			}
			return CanShowLoopCd();
		}

		public static bool CanShowLoopCd() {
			if (_config == null || !_config.useLoopCd) return true;
			return Time.time - _lastLoopNativeShowTime >= Mathf.Max(_config.loopCdSeconds, 0f);
		}

		public static bool CanShowSlotCd(AdSlotType slot, bool useSlotCd, float slotCdSeconds) {
			return CanShowSlotCd(slot, useSlotCd, slotCdSeconds, GgCdGroup.None);
		}

		public static bool CanShowSlotCd(AdSlotType slot, bool useSlotCd, float slotCdSeconds, GgCdGroup group) {
			if (!useSlotCd || slotCdSeconds <= 0f) return true;
			if (group != GgCdGroup.None) {
				if (!_lastGroupShowTimes.TryGetValue(group, out float groupLast)) return true;
				return Time.time - groupLast >= slotCdSeconds;
			}
			if (!_lastSlotShowTimes.TryGetValue(slot, out float lastShowTime)) return true;
			return Time.time - lastShowTime >= slotCdSeconds;
		}

		public static void MarkInsertShown() {
			_lastInsertShowTime = Time.time;
		}

		public static void MarkLoopNativeShown() {
			_lastLoopNativeShowTime = Time.time;
		}

		public static void MarkLoopShown() {
			_lastLoopNativeShowTime = Time.time;
		}

		public static void MarkSlotShown(AdSlotType slot, bool useSlotCd) {
			MarkSlotShown(slot, useSlotCd, 0f, GgCdGroup.None);
		}

		public static void MarkSlotShown(AdSlotType slot, bool useSlotCd, GgCdGroup group) {
			MarkSlotShown(slot, useSlotCd, useSlotCd ? 1f : 0f, group);
		}

		public static void MarkSlotShown(AdSlotType slot, bool useSlotCd, float slotCdSeconds, GgCdGroup group) {
			if (!useSlotCd || slotCdSeconds <= 0f) return;
			if (group != GgCdGroup.None) {
				_lastGroupShowTimes[group] = Time.time;
				return;
			}
			_lastSlotShowTimes[slot] = Time.time;
		}

		static float GetLastSharedShowTime() {
			return Mathf.Max(_lastInsertShowTime, _lastLoopNativeShowTime);
		}
	}
}
