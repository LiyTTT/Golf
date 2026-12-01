#if UNITY_WEBGL && WEB_TIKTOK
using System;
using System.Collections;
using Game.Scene.MainScene.UI;
using Game.UI;
using LBT.AdFrame;
using PaperPlaneTools;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.Scene.MainScene
{
	public sealed partial class MainSceneManager
	{
		private const string TikTokDailyCountKey = "TikTokInterstitialDailyCount";

		private static TikTokInterstitialPolicy s_tikTokPolicy;
		private TikTokSdk m_tikTokSdk;
		private TikTokInterstitialPlacement? m_tikTokSettlementPlacement;
		private double m_tikTokLastOfflinePopup = double.NegativeInfinity;
		private bool m_tikTokWorldTransition;
		private bool m_tikTokAdPausedGame;
		private float m_tikTokPreviousTimeScale;
		private bool m_tikTokPreviousAudioPause;
		private EventSystem m_tikTokInput;
		private bool m_tikTokPreviousInputEnabled;
		private Coroutine m_tikTokStartup;
		private Coroutine m_tikTokResume;

		internal bool IsTikTokInterstitialBlockingInput => m_tikTokAdPausedGame;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetTikTokSession()
		{
			s_tikTokPolicy = null;
		}

		private void StartTikTokInterstitials()
		{
			if (!(AdMgr.CurSdk is TikTokSdk sdk) || m_tikTokSdk != null)
			{
				return;
			}

			m_tikTokSdk = sdk;
			if (s_tikTokPolicy == null)
			{
				s_tikTokPolicy = new TikTokInterstitialPolicy(
					LocalDailyCounter.Today, LocalDailyCounter.Get(TikTokDailyCountKey));
			}

			m_tikTokSdk.ReturnedFromBackground += OnTikTokResume;
			AUIPopup.onPopupOpened += OnTikTokPopupOpened;
			m_tikTokStartup = StartCoroutine(MarkTikTokFirstLobbyReady());
			StartTikTokInterstitialDebugHud();
		}

		private void OnEnable()
		{
			if (m_mainPanel != null)
			{
				StartTikTokInterstitials();
			}
		}

		private void OnDisable()
		{
			StopTikTokInterstitialDebugHud();
			AUIPopup.onPopupOpened -= OnTikTokPopupOpened;
			if (m_tikTokSdk != null)
			{
				m_tikTokSdk.ReturnedFromBackground -= OnTikTokResume;
				if (m_tikTokAdPausedGame)
				{
					m_tikTokSdk.CancelInterstitial();
				}
			}

			if (m_tikTokStartup != null)
			{
				StopCoroutine(m_tikTokStartup);
				m_tikTokStartup = null;
			}
			if (m_tikTokResume != null)
			{
				StopCoroutine(m_tikTokResume);
				m_tikTokResume = null;
			}

			m_tikTokSdk = null;
			m_tikTokSettlementPlacement = null;
			m_tikTokWorldTransition = false;
			RestoreAfterTikTokInterstitial();
		}

		private IEnumerator MarkTikTokFirstLobbyReady()
		{
			yield return null;
			while (m_tikTokSdk != null && (!m_tikTokSdk.IsForeground || !IsTikTokLobbyReady()))
			{
				yield return null;
			}

			if (m_tikTokSdk != null)
			{
				s_tikTokPolicy.MarkLobbyReady(m_tikTokSdk.ForegroundTime);
			}
			m_tikTokStartup = null;
		}

		private bool IsTikTokLobbyReady()
		{
			return UI.IsLobbyVisible && m_gameManager.IsTeeInputReady &&
				!m_tikTokWorldTransition && !LoadingScreen.IsVisible && !BlackScreen.IsVisible &&
				!AlertManager.Instance.isOpen && !AdsManagement.AdsManager.IsRewardInFlight && !PopWin.IsOpen && !HUDMgr.IsOpen;
		}

		internal void NoteTikTokSettlement(TikTokInterstitialPlacement placement)
		{
			m_tikTokSettlementPlacement = placement;
		}

		private void EvaluateTikTokSettlement()
		{
			if (m_tikTokSdk == null || !m_tikTokSettlementPlacement.HasValue)
			{
				return;
			}

			TikTokInterstitialPlacement placement = m_tikTokSettlementPlacement.Value;
			m_tikTokSettlementPlacement = null;
			if (s_tikTokPolicy.TakeSettlementOpportunity(placement, ApplicationManager.datas.lifetimeShots,
				ApplicationManager.config.TikTokInterstitials))
			{
				TryShowTikTokInterstitial(placement);
			}
		}

		internal void OnTikTokClubReturn()
		{
			if (m_tikTokSdk != null &&
				s_tikTokPolicy.TakeClubReturnOpportunity(ApplicationManager.config.TikTokInterstitials))
			{
				TryShowTikTokInterstitial(TikTokInterstitialPlacement.I3);
			}
		}

		private void OnTikTokPopupOpened(AUIPopup popup)
		{
			if (popup is OfflineEarningsPopup && gameObject.scene == popup.gameObject.scene)
			{
				m_tikTokLastOfflinePopup = Time.realtimeSinceStartupAsDouble;
			}
		}

		private void OnTikTokResume(double hiddenAt, double awaySeconds)
		{
			if (m_tikTokResume != null)
			{
				StopCoroutine(m_tikTokResume);
				m_tikTokResume = null;
			}
			// Offline earnings first; when it opens, the I4 resume interstitial is skipped.
			if (IsTikTokLobbyReady())
			{
				TryOpenOfflineEarnings(awaySeconds);
			}
			if (awaySeconds > Math.Max(0f, ApplicationManager.config.TikTokInterstitials.backgroundThresholdSeconds))
			{
				m_tikTokResume = StartCoroutine(EvaluateTikTokResume(hiddenAt));
			}
		}

		private IEnumerator EvaluateTikTokResume(double hiddenAt)
		{
			// Allow the game's foreground handlers to open their UI first.
			yield return null;
			m_tikTokResume = null;
			if (m_tikTokLastOfflinePopup < hiddenAt)
			{
				TryShowTikTokInterstitial(TikTokInterstitialPlacement.I4);
			}
		}

		private void TryShowTikTokInterstitial(TikTokInterstitialPlacement placement)
		{
			string unavailable = m_tikTokSdk == null ? "sdk_missing" :
				!m_tikTokSdk.IsForeground ? "background" :
				m_tikTokSdk.IsFullscreenAdActive ? "ad_in_flight" :
				!IsTikTokLobbyReady() ? "lobby_not_ready" :
				!ApplicationManager.isAdsEnabled ? "ads_disabled" :
				ApplicationManager.datas.noAds ? "no_ads" :
				ApplicationManager.datas.vip ? "vip" :
				(AdMgr.CurLimit != null && !AdMgr.CurLimit.CanShowSlot(AdSlotType.Insert)) ? "slot_blocked" : null;
			if (unavailable != null)
			{
				TikTokAnalytics.Skip(placement.ToString(), unavailable);
				Debug.Log($"[TikTok] Interstitial {placement} skipped: {unavailable}.");
				return;
			}

			string skip = s_tikTokPolicy.SkipReason(placement, ApplicationManager.config.TikTokInterstitials,
				ApplicationManager.datas.lifetimeShots, Time.realtimeSinceStartupAsDouble, m_tikTokSdk.ForegroundTime,
				m_tikTokSdk.LastRewardedCompletionTime, LocalDailyCounter.Today);
			if (skip != null)
			{
				TikTokAnalytics.Skip(placement.ToString(), skip);
				return;
			}

			bool requested = m_tikTokSdk.TryShowInterstitial(PauseForTikTokInterstitial, shown =>
			{
				RestoreAfterTikTokInterstitial();
				if (!shown)
				{
					return;
				}

				s_tikTokPolicy.RecordImpression(Time.realtimeSinceStartupAsDouble, LocalDailyCounter.Today);
				LocalDailyCounter.Set(TikTokDailyCountKey, s_tikTokPolicy.dailyImpressions);
				Debug.Log($"[TikTok] Interstitial {placement} closed.");
				AnalyticsManager.NewDesignEvent("ad_shown_interstitial", true, true, true);
			}, placement.ToString());
			if (!requested)
			{
				string reason = m_tikTokSdk.InterstitialUnavailableReason ?? "not_ready";
				TikTokAnalytics.Skip(placement.ToString(), reason);
				Debug.Log($"[TikTok] Interstitial {placement} skipped: {reason}.");
			}
		}

		private void PauseForTikTokInterstitial()
		{
			m_tikTokAdPausedGame = true;
			m_tikTokPreviousTimeScale = Time.timeScale;
			m_tikTokPreviousAudioPause = AudioListener.pause;
			m_tikTokInput = EventSystem.current;
			if (m_tikTokInput != null)
			{
				m_tikTokPreviousInputEnabled = m_tikTokInput.enabled;
				m_tikTokInput.enabled = false;
			}
			Time.timeScale = 0f;
			AudioListener.pause = true;
		}

		private void RestoreAfterTikTokInterstitial()
		{
			if (!m_tikTokAdPausedGame)
			{
				return;
			}

			m_tikTokAdPausedGame = false;
			Time.timeScale = m_tikTokPreviousTimeScale;
			AudioListener.pause = m_tikTokPreviousAudioPause;
			if (m_tikTokInput != null)
			{
				m_tikTokInput.enabled = m_tikTokPreviousInputEnabled;
			}
			m_tikTokInput = null;
		}
	}
}
#endif
