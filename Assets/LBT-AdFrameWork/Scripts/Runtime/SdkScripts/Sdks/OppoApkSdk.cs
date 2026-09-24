
using UnityEngine;

namespace LBT.AdFrame {
	public class OppoApkSdk : AndroidApkSdk {
		public static void GameCenterMore() {
			SendUnityMessageToPlatform(EVENT_MORE, "");
		}
	}
}