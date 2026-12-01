using AdsManagement;
using DG.Tweening;
using UnityEngine;

namespace Game.Scene.MainScene.UI
{
	public partial class GiftWheelPanel
	{
		private bool m_tikTokWheelMode;
		private bool m_tikTokSpinning;
		private bool m_tikTokShowingPrize;
		private bool m_tikTokPrizeGranted;
		private bool m_tikTokAdPending;
		private bool m_tikTokRevealing;
		private bool m_tikTokFreeSpin;
		private int m_tikTokWheelRequest;
		private Tween m_tikTokSpinTween;
		private string m_tdWheelRequest;

		private void ResetTikTokWheelState()
		{
			m_tikTokWheelMode = TikTokRuntimeConfig.IsActive;
			m_tdWheelRequest = null;
			m_tikTokWheelRequest++;
			m_tikTokSpinning = m_tikTokShowingPrize = m_tikTokAdPending = m_tikTokPrizeGranted = m_tikTokRevealing = false;
			if (!m_tikTokWheelMode) return;
			SetTikTokWheelLabel(m_collectX2Button, "Watch Ad\nSpin Again");
			SetTikTokWheelLabel(m_divideTimeButton, "Watch Ad\nHalve Wait");
			SetTikTokWheelLabel(m_spinButton, "Free Spin");
		}

		private static void SetTikTokWheelLabel(Game.UI.PushButton button, string label)
		{
			if (button == null) return;
			var text = button.GetComponentInChildren<UnityEngine.UI.Text>(true);
			if (text == null) return;
			var localize = text.GetComponent<I2.Loc.Localize>();
			if (localize != null) localize.enabled = false;
			text.resizeTextForBestFit = true;
			text.resizeTextMinSize = 60;
			text.resizeTextMaxSize = text.fontSize;
			button.text = label;
		}

		private void CancelTikTokWheelOperations()
		{
			if (!m_tikTokWheelMode) return;
			m_tikTokWheelRequest++;
			m_tikTokSpinTween?.Kill(); m_tikTokSpinTween = null;
			m_endSpinWheelSequence.Pause();
			m_endSpinGiftSequence.Pause();
			StopAllCoroutines();
			m_tikTokSpinning = m_tikTokAdPending = false;
		}

		private void RefreshTikTokWheel()
		{
			int remaining = GiftWheelRules.RemainingSeconds;
			bool busy = m_tikTokSpinning || m_tikTokAdPending || m_tikTokRevealing || m_collectCloseSequence != null;
			bool ready = remaining == 0;
			m_closeButton.isInteractable = !busy;
			m_spinButton.gameObject.SetActive(!busy && !m_tikTokShowingPrize && ready);
			m_spinButton.isInteractable = !busy && ready;
			bool reduce = !m_tikTokShowingPrize && !ready && TikTokRuntimeConfig.IsRewardEnabled("R5_reduce");
			m_divideTimeButton.gameObject.SetActive(reduce);
			TikTokAnalytics.EntryVisible(m_divideTimeButton, reduce && m_divideTimeButton.gameObject.activeInHierarchy, "R5_reduce", "wheel_halve");
			m_divideTimeButton.isInteractable = reduce && !busy && ApplicationManager.canWatchRewardedVideo;
			if (m_collectX2Button != null) {
				m_collectX2Button.gameObject.SetActive(m_tikTokShowingPrize && TikTokRuntimeConfig.IsRewardEnabled("R5_respin"));
				m_collectX2Button.isInteractable = !busy && ApplicationManager.canWatchRewardedVideo;
				TikTokAnalytics.EntryVisible(m_collectX2Button, m_collectX2Button.gameObject.activeInHierarchy, "R5_respin", "wheel_respin");
			}
			m_collectButton.isInteractable = !busy && m_tikTokShowingPrize;
			bool countdown = !m_tikTokShowingPrize && !ready && !m_tikTokSpinning;
			m_timeRemainingText.gameObject.SetActive(countdown);
			m_timeRemaining2Text.gameObject.SetActive(countdown && reduce);
			m_wheelHide.SetActive(countdown);
			if (m_wheelReadyText != null) m_wheelReadyText.gameObject.SetActive(!busy && !m_tikTokShowingPrize && ready);
			if (countdown) {
				var time = System.TimeSpan.FromSeconds(remaining);
				m_timeRemainingText.text = $"{(int)time.TotalHours:D2}:{time.Minutes:D2}:{time.Seconds:D2}";
				var half = System.TimeSpan.FromSeconds(remaining - remaining / 2);
				m_timeRemaining2Text.text = $"After ad: {(int)half.TotalHours:D2}:{half.Minutes:D2}:{half.Seconds:D2}";
			}
		}

		private void BeginTikTokSpin(bool rewarded)
		{
			if (m_tikTokSpinning || m_tikTokAdPending || m_tikTokRevealing || (!rewarded && (m_tikTokShowingPrize || GiftWheelRules.RemainingSeconds > 0))) return;
			m_tikTokSpinning = true;
			m_tikTokShowingPrize = m_tikTokPrizeGranted = false;
			m_tikTokFreeSpin = !rewarded;
			int request = ++m_tikTokWheelRequest;
			ShowWheelDisplay();
			RefreshTikTokWheel();
			m_tikTokSpinTween = m_giftWheel.DORotate(new Vector3(0, 0, Random.Range(1800f, 2160f)), 3f, RotateMode.LocalAxisAdd)
				.SetEase(m_spinCurve).OnComplete(() => {
					if (this != null && isActiveAndEnabled && request == m_tikTokWheelRequest && m_tikTokSpinning) StopSpin();
				});
			for (int i = 0; i < m_leftLightsAnim.Length; i++) {
				if (m_leftLightsAnim[i] != null) m_leftLightsAnim[i].SetFloat("Speed", 2);
				if (i < m_rightLightsAnim.Length && m_rightLightsAnim[i] != null) m_rightLightsAnim[i].SetFloat("Speed", 2);
			}
			m_sunBurst.DOKill();
			m_sunBurst.DORotate(new Vector3(0, 0, 360), 4, RotateMode.LocalAxisAdd).SetEase(Ease.Linear).SetLoops(-1, LoopType.Incremental);
		}

		private void RequestTikTokWheelAd(bool respin)
		{
			string placement = respin ? "R5_respin" : "R5_reduce";
			TikTokAnalytics.EntryClick(placement, respin ? "wheel_respin" : "wheel_halve");
			if (m_tikTokSpinning || m_tikTokAdPending || m_tikTokRevealing || !ApplicationManager.canWatchRewardedVideo || !TikTokRuntimeConfig.IsRewardEnabled(placement) ||
				(respin ? !m_tikTokShowingPrize : m_tikTokShowingPrize || GiftWheelRules.RemainingSeconds == 0)) return;
			int request = ++m_tikTokWheelRequest;
			m_tikTokAdPending = true;
			RefreshTikTokWheel();
			UIManager.sceneManager.ShowRewarded(adEvent => {
				if (this == null || !isActiveAndEnabled || request != m_tikTokWheelRequest || !m_tikTokAdPending) return;
				if (adEvent == RewardedVideoEvent.Rewarded) {
					m_tikTokAdPending = false;
					m_tikTokWheelRequest++;
					if (respin) { m_tdWheelRequest = TikTokAnalytics.CurrentRewardRequest; BeginTikTokSpin(true); }
					else {
						int before = GiftWheelRules.RemainingSeconds;
						GiftWheelRules.HalveRemaining();
						TikTokAnalytics.Reward(TikTokAnalytics.CurrentRewardRequest, "cooldown_seconds_saved", before - GiftWheelRules.RemainingSeconds);
						RefreshTikTokWheel();
					}
				} else if (adEvent == RewardedVideoEvent.Closed || adEvent == RewardedVideoEvent.Failed) {
					m_tikTokAdPending = false;
					m_tikTokWheelRequest++;
					RefreshTikTokWheel();
				}
			}, showLoadingScreen: false, placement: placement);
		}
	}
}
