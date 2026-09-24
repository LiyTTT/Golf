
using LBT.AdFrame;
using UnityEngine;
using UnityEngine.UI;

namespace LBT.AdFrame {

	public class ShowAdHelper : MonoBehaviour {
		[SerializeField] private AdType adType = AdType.Banner;
		[SerializeField] private WhenShow whenShow = WhenShow.OnButtonClick;
		private Button adButton;
		private Toggle adToggle;

		void Awake() {
			adButton = GetComponent<Button>();
			adToggle = GetComponent<Toggle>();
			if (adButton != null && whenShow == WhenShow.OnButtonClick)
				adButton.onClick.AddListener(OnAdButtonClick);

			if (adToggle != null && whenShow == WhenShow.OnToggleChangeOn)
				adToggle.onValueChanged.AddListener(OnAdToggleValueChanged);
		}

		void OnEnable() {
			if (whenShow != WhenShow.OnEnable) return;
			ShowAd();
		}

		void OnDisable() {
			if (whenShow != WhenShow.OnDisable) return;
			ShowAd();
		}

		private void OnAdButtonClick() {
			if (whenShow == WhenShow.OnButtonClick)
				ShowAd();
		}

		private void OnAdToggleValueChanged(bool isOn) {
			if (isOn)
				ShowAd();
		}

		private void ShowAd() {
			switch (adType) {
				case AdType.Banner:
					AdMgr.Instance.ShowBanner();
					break;
				case AdType.Native:
					AdMgr.Instance.ShowNative();
					break;
				case AdType.Reward:
					AdMgr.Instance.ShowReward();
					break;
				// case AdType.cinema:
				// 	TreasureWnd.Open();
				// 	break;

			}
		}
	}
}
