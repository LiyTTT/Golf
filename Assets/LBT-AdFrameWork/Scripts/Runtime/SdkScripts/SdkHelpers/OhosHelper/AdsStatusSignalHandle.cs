using UnityEngine;
namespace LBT.AdFrame {
#if UNITY_OPENHARMONY 
	public class AdsStatusSignalHandle : MonoBehaviour {
		void ReceiveAdsStatusChanged(string data) {
			(AdMgr.CurSdk as OhosSdk).Received("AdsStatusSignal", data);
		}
		void ReceiveOAID(string data) {
			(AdMgr.CurSdk as OhosSdk).Received("Oaid", data);
		}
	}
#endif
}