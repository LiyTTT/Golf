using AdsManagement;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scene.MainScene.UI
{
	public class OfflineEarningsPopup : DailyVipPopup
	{
		// Set by MainSceneManager before opening; computed by EconomyRules (was a fixed 150000).
		public static int pendingCoins;
		private int PreviewCoinGain;
		private int RewardedMultiplier;
		private bool m_rewardEnabled;
		private const float StandardClaimDelay = 1.5f;

		[SerializeField]
		private Text m_gainText;
		[SerializeField]
		private Text m_coinText;
		[SerializeField]
		private Button m_3get;
		[SerializeField]
		private Text m_3coinText;

		private float m_panelContainerBaseYPosition;
		private Tween m_revealStandardClaim;
		private bool m_hasStarted;
		private bool m_hasClaimed;
		private bool m_rewardInProgress;
		private int m_rewardRequestId;

		protected override void OnEnable()
		{
			PreviewCoinGain = pendingCoins;
			RewardedMultiplier = EconomyRules.OfflineRewardedMultiplier;
			m_rewardEnabled = TikTokRuntimeConfig.IsRewardEnabled("R9");
			if (TikTokRuntimeConfig.IsActive && m_3get is Game.UI.PushButton button) button.text = "Claim " + RewardedMultiplier + "x";
			m_hasClaimed = false;
			m_rewardInProgress = false;
			m_closeAnimButton.gameObject.SetActive(!m_rewardEnabled);
			if (m_3get != null) m_3get.gameObject.SetActive(m_rewardEnabled);
			TikTokAnalytics.EntryVisible(m_3get, m_3get != null && m_3get.gameObject.activeInHierarchy && m_rewardEnabled, "R9", "offline_x3");
			SetClaimButtonsInteractable(true);
			RefreshCoinTexts();
			if (m_rewardEnabled) m_revealStandardClaim = DOVirtual.DelayedCall(StandardClaimDelay, ShowStandardClaim);
			if (m_hasStarted)
			{
				m_background.DOFade(0.45f, 0.5f).SetEase(Ease.OutQuint);
				AnimateOpen();
			}
			base.OnEnable();
		}

		protected override void Start()
		{
			base.Start();
			if (m_3get != null)
			{
				m_3get.onClick.AddListener(OnRewardedClick);
			}
			m_panelContainerBaseYPosition = m_panel.localPosition.y;
			m_hasStarted = true;
			AnimateOpen();
		}

		protected override void OnDisable()
		{
			m_rewardRequestId++;
			m_revealStandardClaim?.Kill();
			m_revealStandardClaim = null;
			m_panel.DOKill();
			m_background.DOKill();
			base.OnDisable();
		}

		protected override void OnDestroy()
		{
			if (m_3get != null)
			{
				m_3get.onClick.RemoveListener(OnRewardedClick);
			}
			base.OnDestroy();
		}

		public override bool IsClosable()
		{
			return !m_rewardInProgress && !m_hasClaimed;
		}

		private void AnimateOpen()
		{
			m_panel.localPosition = new Vector3(m_panel.localPosition.x, m_panelContainerScreenYDelta, 0f);
			m_panel.DOLocalMoveY(m_panelContainerBaseYPosition, 0.5f).SetEase(Ease.OutBack, 1f);
		}

		private void RefreshCoinTexts()
		{
			string coinText = PreviewCoinGain.ToString("n0", ApplicationManager.currentCulture);
			m_gainText.text = coinText;
			if (m_coinText != null)
			{
				m_coinText.text = coinText;
			}
			if (m_3coinText != null)
			{
				m_3coinText.text = TikTokRuntimeConfig.ClampCoins((double)PreviewCoinGain * RewardedMultiplier).ToString("n0", ApplicationManager.currentCulture);
			}
		}

		private void ShowStandardClaim()
		{
			m_revealStandardClaim = null;
			m_closeAnimButton.gameObject.SetActive(true);
		}

		private void SetClaimButtonsInteractable(bool interactable)
		{
			m_closeAnimButton.isInteractable = interactable;
			if (m_3get != null)
			{
				m_3get.interactable = interactable && m_rewardEnabled && ApplicationManager.canWatchRewardedVideo;
			}
		}

		protected override void OnCloseClick()
		{
			if (!m_rewardInProgress && m_closeAnimButton.gameObject.activeSelf)
			{
				ClaimCoins(PreviewCoinGain);
			}
		}

		private void OnRewardedClick()
		{
			TikTokAnalytics.EntryClick("R9", "offline_x3");
			if (m_hasClaimed || m_rewardInProgress || !m_rewardEnabled || !ApplicationManager.canWatchRewardedVideo)
			{
				return;
			}

			m_rewardInProgress = true;
			SetClaimButtonsInteractable(false);
			int requestId = ++m_rewardRequestId;
			// A second popup would replace and close this one.
			UIManager.sceneManager.ShowRewarded(adEvent => OnRewardedEvent(requestId, adEvent), showLoadingScreen: false, placement: "R9");
		}

		private void OnRewardedEvent(int requestId, RewardedVideoEvent adEvent)
		{
			if (!isActiveAndEnabled || requestId != m_rewardRequestId || !m_rewardInProgress)
			{
				return;
			}

			switch (adEvent)
			{
				case RewardedVideoEvent.Rewarded:
					m_rewardInProgress = false;
					UIManager.sceneManager.rewardedShown = true;
					ClaimCoins(TikTokRuntimeConfig.ClampCoins((double)PreviewCoinGain * RewardedMultiplier));
					break;
				case RewardedVideoEvent.Closed:
				case RewardedVideoEvent.Failed:
					m_rewardInProgress = false;
					SetClaimButtonsInteractable(true);
					break;
			}
		}

		private void ClaimCoins(int amount)
		{
			if (m_hasClaimed)
			{
				return;
			}

			m_hasClaimed = true;
			m_revealStandardClaim?.Kill();
			m_revealStandardClaim = null;
			SetClaimButtonsInteractable(false);
			UIManager.sceneManager.AddCoins(amount);
			m_panel.DOKill();
			m_background.DOKill();
			base.OnCloseClick();
		}
	}
}
