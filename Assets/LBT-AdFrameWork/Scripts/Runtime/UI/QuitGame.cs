using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace LBT.AdFrame {
	public class QuitGame {
		public static void Quit() {
#if UNITY_EDITOR
			UnityEditor.EditorApplication.isPlaying = false;
#endif
#if UNITY_WEBGL && (WEB_VIVO || WEB_OPPO)
			QGMiniGame.QG.ExitApplication();
#elif UNITY_WEBGL && WEB_HUAWEI
                    HWWASM.QG.ExitApplication(null);
#elif UNITY_ANDROID
    Application.Quit();
#endif
		}
	}
}