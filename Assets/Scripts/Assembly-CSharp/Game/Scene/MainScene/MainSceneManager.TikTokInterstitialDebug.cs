#if UNITY_WEBGL && WEB_TIKTOK
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scene.MainScene
{
	public sealed partial class MainSceneManager
	{
		// Temporary planner-test display. Set false to remove it from release builds.
		private const bool ShowInterstitialTestHud = false;
		private GameObject m_interstitialDebugRoot;
		private Text m_interstitialDebugText;
		private RectTransform m_interstitialDebugSafeArea;
		private Coroutine m_interstitialDebugRoutine;
		private Rect m_interstitialDebugLastSafeArea;
		private int m_interstitialDebugWidth, m_interstitialDebugHeight;

		private void StartTikTokInterstitialDebugHud()
		{
			if (!ShowInterstitialTestHud || m_interstitialDebugRoot != null) return;
			CreateTikTokInterstitialDebugHud();
			m_interstitialDebugRoutine = StartCoroutine(UpdateTikTokInterstitialDebugHud());
		}

		private void CreateTikTokInterstitialDebugHud()
		{
			m_interstitialDebugRoot = new GameObject("InterstitialTestHUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
			m_interstitialDebugRoot.layer = gameObject.layer;
			m_interstitialDebugRoot.transform.SetParent(transform, false);
			var canvas = m_interstitialDebugRoot.GetComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.sortingOrder = 32000;
			var scaler = m_interstitialDebugRoot.GetComponent<CanvasScaler>();
			scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			scaler.referenceResolution = new Vector2(768, 1365);
			scaler.matchWidthOrHeight = 0;
			var safe = new GameObject("SafeArea", typeof(RectTransform));
			safe.transform.SetParent(m_interstitialDebugRoot.transform, false);
			m_interstitialDebugSafeArea = safe.GetComponent<RectTransform>();
			var bar = new GameObject("TopBar", typeof(RectTransform), typeof(Image));
			bar.transform.SetParent(safe.transform, false);
			var rect = bar.GetComponent<RectTransform>();
			rect.anchorMin = new Vector2(0, 1); rect.anchorMax = new Vector2(1, 1);
			rect.pivot = new Vector2(0.5f, 1); rect.sizeDelta = new Vector2(0, 96);
			var image = bar.GetComponent<Image>(); image.color = new Color(0, 0, 0, 0.78f); image.raycastTarget = false;
			var label = new GameObject("Status", typeof(RectTransform), typeof(Text));
			label.transform.SetParent(bar.transform, false);
			rect = label.GetComponent<RectTransform>(); rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
			rect.offsetMin = new Vector2(12, 4); rect.offsetMax = new Vector2(-12, -4);
			m_interstitialDebugText = label.GetComponent<Text>();
			m_interstitialDebugText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
			m_interstitialDebugText.fontSize = 24; m_interstitialDebugText.alignment = TextAnchor.UpperLeft;
			m_interstitialDebugText.horizontalOverflow = HorizontalWrapMode.Overflow;
			m_interstitialDebugText.color = Color.yellow; m_interstitialDebugText.raycastTarget = false;
			// No GraphicRaycaster: this overlay cannot intercept game or menu input.
		}

		private IEnumerator UpdateTikTokInterstitialDebugHud()
		{
			var wait = new WaitForSecondsRealtime(0.25f);
			while (m_interstitialDebugText != null)
			{
				var area = Screen.safeArea;
				if (area != m_interstitialDebugLastSafeArea || Screen.width != m_interstitialDebugWidth || Screen.height != m_interstitialDebugHeight)
				{
					m_interstitialDebugLastSafeArea = area; m_interstitialDebugWidth = Screen.width; m_interstitialDebugHeight = Screen.height;
					m_interstitialDebugSafeArea.anchorMin = new Vector2(area.xMin / Math.Max(1, Screen.width), area.yMin / Math.Max(1, Screen.height));
					m_interstitialDebugSafeArea.anchorMax = new Vector2(area.xMax / Math.Max(1, Screen.width), area.yMax / Math.Max(1, Screen.height));
					m_interstitialDebugSafeArea.offsetMin = m_interstitialDebugSafeArea.offsetMax = Vector2.zero;
				}
				string value = GetTikTokInterstitialDebugText();
				if (m_interstitialDebugText.text != value) m_interstitialDebugText.text = value;
				yield return wait;
			}
		}

		private string GetTikTokInterstitialDebugText()
		{
			if (m_tikTokSdk == null || s_tikTokPolicy == null) return "AD TEST | Waiting for SDK";
			var settings = ApplicationManager.config.TikTokInterstitials;
			var state = s_tikTokPolicy.GetDebugState(settings, ApplicationManager.datas.lifetimeShots,
				Time.realtimeSinceStartupAsDouble, m_tikTokSdk.ForegroundTime, m_tikTokSdk.LastRewardedCompletionTime, LocalDailyCounter.Today);
			string status = !ApplicationManager.isAdsEnabled || !settings.enabled ? "ADS DISABLED" :
				ApplicationManager.datas.noAds || ApplicationManager.datas.vip ? "NO ADS / VIP" :
				state.capped ? "AD LIMIT REACHED" :
				!state.lobbyClockStarted ? "WAIT FOR HOME" :
				state.protectedRounds > 0 ? "NEW PLAYER: complete " + state.protectedRounds + " more rounds" :
				m_tikTokSdk.IsFullscreenAdActive ? "AD IN PROGRESS" :
				!IsTikTokLobbyReady() ? "RETURN HOME / CLOSE POPUP" :
				state.seconds > 0 ? "COUNTDOWN - WAIT" : "CD=0: WAIT FOR TRIGGER";
			string ordinary = !settings.enabled ? "OFF" : !state.lobbyClockStarted ? "--" : Math.Ceiling(state.seconds) + "s";
			string club = !settings.i3Enabled ? "OFF" : !state.lobbyClockStarted ? "--" : Math.Ceiling(state.clubSeconds) + "s";
			return "AD TEST | AD CD: " + ordinary + " | CLUB CD: " + club + "\n" + status +
				"\nI1: " + (settings.i1Enabled ? "claim round #" + state.nextSettlementShot : "OFF") +
				" | Club: " + (settings.i3Enabled ? state.clubReturns + " returns" : "OFF");
		}

		private void StopTikTokInterstitialDebugHud()
		{
			if (m_interstitialDebugRoutine != null) StopCoroutine(m_interstitialDebugRoutine);
			m_interstitialDebugRoutine = null;
			if (m_interstitialDebugRoot != null) Destroy(m_interstitialDebugRoot);
			m_interstitialDebugRoot = null; m_interstitialDebugText = null; m_interstitialDebugSafeArea = null;
		}
	}
}
#endif
