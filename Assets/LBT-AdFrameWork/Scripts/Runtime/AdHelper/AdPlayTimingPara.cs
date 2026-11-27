using System;
using UnityEngine;

namespace LBT.AdFrame {
	/// <summary>插屏 CD、循环自弹间隔等玩法时间配置（在广告参数 SO 中配置）。</summary>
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
	}

	public static class AdPlayTimingController {
		static AdPlayTimingPara _config;
		static float _lastInsertShowTime = float.NegativeInfinity;
		static float _lastLoopNativeShowTime = float.NegativeInfinity;

		public static void Init(AdPlayTimingPara config) {
			_config = config ?? new AdPlayTimingPara();
			_lastInsertShowTime = float.NegativeInfinity;
			_lastLoopNativeShowTime = float.NegativeInfinity;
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
			return true;
		}

		public static void MarkInsertShown() {
			_lastInsertShowTime = Time.time;
		}

		public static void MarkLoopNativeShown() {
			_lastLoopNativeShowTime = Time.time;
		}

		static float GetLastSharedShowTime() {
			return Mathf.Max(_lastInsertShowTime, _lastLoopNativeShowTime);
		}
	}
}
