using System;
using UnityEngine;
namespace LBT.AdFrame {

	public class TestBannerAdOnEnable : MonoBehaviour {
		static bool hasShow = false;
		void Start() {
			AdMgr.OnBannerShow += ShowBanner;
		}
		void OnDestroy() {
			AdMgr.OnBannerShow -= ShowBanner;
		}

		private void ShowBanner() {
			hasShow = true;
		}


		void OnEnable() {
			if (!hasShow) {
				AdMgr.CurSdk.ShowBannerAd();
			}
		}

	}
}
