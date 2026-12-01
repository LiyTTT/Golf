using System;
using System.Collections;
using AdsManagement;
using Game.Scene.MainScene.UI;
using Game.UI;
using I2.Loc;
using LBT.AdFrame;
using PaperPlaneTools;
using UnityEngine;

namespace Game.Scene.MainScene
{
	public sealed partial class MainSceneManager : ASceneManager
	{
		[SerializeField]
		private GameManager m_gameManager;

		private float m_bestDistanceContainerSize;

		private MainPanel m_mainPanel;

		private GameManager.HoleScores m_holeScore;

		private WorldElement.WorldElementType m_landingElementType;

		public bool characterUnlocked;

		public bool newWorldUnlocked;

		private bool m_worldChange;

		private int m_sessionShotCount;

		private int m_sessionInterstitialCount;

		public int lastUnlockedCharacter;

		public bool rewardedShown;

		private new MainSceneUIManager UI
		{
			get
			{
				return base.UI as MainSceneUIManager;
			}
		}

		protected override void Awake()
		{
			base.Awake();
			if (ApplicationManager.isInitialized)
			{
			}
		}

		protected override void Start()
		{
			base.Start();
			GameManager gameManager = m_gameManager;
			gameManager.onGameOver = (Action)Delegate.Combine(gameManager.onGameOver, new Action(OnGameOver));
			GameManager gameManager2 = m_gameManager;
			gameManager2.onStartGame = (Action)Delegate.Combine(gameManager2.onStartGame, new Action(StartGame));
			GameManager gameManager3 = m_gameManager;
			gameManager3.onFirstGreenLanding = (Action)Delegate.Combine(gameManager3.onFirstGreenLanding, new Action(FirstGreenLanding));
			GameManager gameManager4 = m_gameManager;
			gameManager4.onOtherGreenLanding = (Action)Delegate.Combine(gameManager4.onOtherGreenLanding, new Action(OtherGreenLanding));
			GameManager gameManager5 = m_gameManager;
			gameManager5.onHoleLanding = (Action<GameManager.HoleScores>)Delegate.Combine(gameManager5.onHoleLanding, new Action<GameManager.HoleScores>(OnHoleLanding));
			GameManager gameManager6 = m_gameManager;
			gameManager6.onWorldLanding = (Action<WorldElement.WorldElementType>)Delegate.Combine(gameManager6.onWorldLanding, new Action<WorldElement.WorldElementType>(WorldLanding));
			GameManager gameManager7 = m_gameManager;
			gameManager7.onOrbit = (Action)Delegate.Combine(gameManager7.onOrbit, new Action(OpenOrbitPanel));
			GameManager gameManager8 = m_gameManager;
			gameManager8.onDistanceChange = (Action<int>)Delegate.Combine(gameManager8.onDistanceChange, new Action<int>(UpdateDistance));
			GameManager gameManager9 = m_gameManager;
			gameManager9.onOrbitShot = (Action)Delegate.Combine(gameManager9.onOrbitShot, new Action(HideScore));
			m_mainPanel = UI.OpenPanelAllTime<MainPanel>();
			m_mainPanel.UpdateCurrentDistance(GetDistanceFromUnlock(0), 0);
			UI.OpenPanel<FakeMainPanel>();
			UI.SetCurrentPanelAsRoot();
			if (UI.GetPopup<RatingPopup>().GetComponent<IAlertPlatformAdapter>() != null)
			{
				RateBox.Instance.AlertAdapter = UI.GetPopup<RatingPopup>().GetComponent<IAlertPlatformAdapter>();
			}
			UI.GetPanel<ClubHousePanel>().Init();
			UI.GetPopup<CharacterUnlockPopup>().Init();
			SetSceneReady();
			TikTokRuntimeConfig.Changed += OnTikTokConfigChanged;
#if UNITY_WEBGL && WEB_TIKTOK
			StartTikTokInterstitials();
#endif
			StartCoroutine(CheckOfflineEarningsOnLaunch());
			// Grant 50 gems after a sidebar or subscription reward.
			SidebarWnd.OnSidebarReward += OnSidebarReward;
			FeedSubWnd.FeedSubWndCallBack += OnFeedSubReward;
			// Auto VIP/subscription popup disabled (IAP stub / not needed for local play).
		}

		public override void OnQuit()
		{
			TikTokRuntimeConfig.Changed -= OnTikTokConfigChanged;
			SidebarWnd.OnSidebarReward -= OnSidebarReward;
			FeedSubWnd.FeedSubWndCallBack -= OnFeedSubReward;
			GameManager gameManager = m_gameManager;
			gameManager.onGameOver = (Action)Delegate.Remove(gameManager.onGameOver, new Action(OnGameOver));
			GameManager gameManager2 = m_gameManager;
			gameManager2.onStartGame = (Action)Delegate.Remove(gameManager2.onStartGame, new Action(StartGame));
			GameManager gameManager3 = m_gameManager;
			gameManager3.onFirstGreenLanding = (Action)Delegate.Remove(gameManager3.onFirstGreenLanding, new Action(FirstGreenLanding));
			GameManager gameManager4 = m_gameManager;
			gameManager4.onOtherGreenLanding = (Action)Delegate.Remove(gameManager4.onOtherGreenLanding, new Action(OtherGreenLanding));
			GameManager gameManager5 = m_gameManager;
			gameManager5.onHoleLanding = (Action<GameManager.HoleScores>)Delegate.Remove(gameManager5.onHoleLanding, new Action<GameManager.HoleScores>(OnHoleLanding));
			GameManager gameManager6 = m_gameManager;
			gameManager6.onWorldLanding = (Action<WorldElement.WorldElementType>)Delegate.Remove(gameManager6.onWorldLanding, new Action<WorldElement.WorldElementType>(WorldLanding));
			GameManager gameManager7 = m_gameManager;
			gameManager7.onOrbit = (Action)Delegate.Remove(gameManager7.onOrbit, new Action(OpenOrbitPanel));
			GameManager gameManager8 = m_gameManager;
			gameManager8.onDistanceChange = (Action<int>)Delegate.Remove(gameManager8.onDistanceChange, new Action<int>(UpdateDistance));
			GameManager gameManager9 = m_gameManager;
			gameManager9.onOrbitShot = (Action)Delegate.Remove(gameManager9.onOrbitShot, new Action(HideScore));
			ApplicationManager.Quit();
		}

		public void StartGame()
		{
			m_mainPanel.OnStartGame();
			UI.OpenPanel<GamePanel>();
			RateBox.Instance.IncrementCustomCounter();
		}

		public void UpdateDistance(int distance)
		{
			m_mainPanel.UpdateCurrentDistance(GetDistanceFromUnlock(distance), distance);
		}

		public void StopGame()
		{
			m_holeScore = GameManager.HoleScores.None;
			m_gameManager.StopGame();
		}

		public void OnGameOver()
		{
			ApplicationManager.GolferTrial.CompleteRound();
			AddDiamonds();
#if UNITY_WEBGL && WEB_TIKTOK
			m_tikTokSettlementPlacement = null;
#else
			// Show a native ad on the result screen. Douyin uses an interstitial.
			AdsManager.ShowNative(NativeType.Result);
#endif
			EndGamePanel endGamePanel = UI.OpenPanel<EndGamePanel>();
			endGamePanel.SetScore(m_gameManager.GetScore(), m_gameManager.lastEarnedCoins, m_gameManager.lastEarnedDiamonds, m_holeScore, m_landingElementType);
		}

		public void ResetGame()
		{
			ResetGame(returnDirectly: false);
		}

		internal void ResetGame(bool returnDirectly)
		{
			bool isFirstGoldenBall = m_gameManager.ResetGame();
			StartCoroutine(WaitToCloseEndPanel(UI.GetPanel<EndGamePanel>().Close(), isFirstGoldenBall, returnDirectly));
			m_mainPanel.ResetGame();
		}

		private static bool s_offlineLaunchChecked;
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetOfflineLaunchCheck() { s_offlineLaunchChecked = false; }

		/// <summary>Offer offline earnings once per launch, after loading has finished.</summary>
		private IEnumerator CheckOfflineEarningsOnLaunch()
		{
			if (s_offlineLaunchChecked)
			{
				yield break;
			}
			s_offlineLaunchChecked = true;
			double awaySeconds = EconomyRules.SecondsSinceLastActive;
			float timeout = 10f;
			while (timeout > 0f && (LoadingScreen.IsVisible || BlackScreen.IsVisible
#if UNITY_WEBGL && WEB_TIKTOK
				|| !UI.IsLobbyVisible
#endif
				))
			{
				timeout -= Time.unscaledDeltaTime;
				yield return null;
			}
			yield return new WaitForSecondsRealtime(0.5f);
			TryOpenOfflineEarnings(awaySeconds);
		}

		/// <summary>Open the offline earnings popup when the away time earns coins (5 min to 2 h).</summary>
		public bool TryOpenOfflineEarnings(double awaySeconds)
		{
			int coins = EconomyRules.GetOfflineCoins(awaySeconds);
			EconomyRules.MarkActive();
			if (coins <= 0)
			{
				return false;
			}
			OfflineEarningsPopup.pendingCoins = coins;
			UI.OpenPopup<OfflineEarningsPopup>();
			return true;
		}

		public void OpenShop()
		{
			// Open the rewarded coin prompt from the shop.
			ClaimCoinsByRewarded();
		}

		// Scales with the next upgrade price (doc 13); was a fixed 3000.
		public static int RewardedCoinAmount => EconomyRules.RewardedCoinAmount;

		public static int RewardedDiamondAmount => EconomyRules.RewardedDiamondAmount;

		private void LateUpdate()
		{
			if (m_mainPanel != null && UI.IsLobbyVisible && m_gameManager.IsTeeInputReady &&
				!LoadingScreen.IsVisible && !BlackScreen.IsVisible && !AlertManager.Instance.isOpen &&
				!AdsManagement.AdsManager.IsRewardInFlight && !PopWin.IsOpen && !HUDMgr.IsOpen) TikTokAnalytics.LoadDone();
			if (m_mainPanel != null) m_mainPanel.RefreshTrialStatus(UI.IsTrialHudVisible);
			if (ApplicationManager.GolferTrial.Active || TikTokRuntimeConfig.IsActive) {
				bool transitionBlocked = false;
#if UNITY_WEBGL && WEB_TIKTOK
				transitionBlocked = m_tikTokWorldTransition || m_tikTokAdPausedGame;
#endif
				if (m_mainPanel != null && UI.IsLobbyVisible && m_gameManager.IsTeeInputReady && !HUDMgr.IsOpen && !PopWin.IsOpen &&
					!transitionBlocked && !LoadingScreen.IsVisible && !BlackScreen.IsVisible && !AlertManager.Instance.isOpen &&
					!AdsManagement.AdsManager.IsRewardInFlight && ApplicationManager.TakeTrialExpiredNotice())
					Toast.ShowToast("Golfer trial ended. Your previous golfer is back.", ToastLength.LENGTH_SHORT);
			}
			if (TikTokRuntimeConfig.IsActive && m_mainPanel != null && Time.unscaledTime >= m_nextDailyRefresh)
			{
				m_nextDailyRefresh = Time.unscaledTime + 1f;
				int today = LocalDailyCounter.Today;
				if (today != m_rewardEntryDay) { m_rewardEntryDay = today; UpdateCurrencies(); }
			}
			if (!TikTokRuntimeConfig.HasPending || m_mainPanel == null || !UI.IsLobbyVisible ||
				!m_gameManager.IsTeeInputReady || LoadingScreen.IsVisible || BlackScreen.IsVisible ||
				AdsManagement.AdsManager.IsRewardInFlight || PopWin.IsOpen || HUDMgr.IsOpen || AlertManager.Instance.isOpen) return;
#if UNITY_WEBGL && WEB_TIKTOK
			if (m_tikTokSdk != null && (!m_tikTokSdk.IsForeground || m_tikTokSdk.IsFullscreenAdActive)) return;
#endif
			TikTokRuntimeConfig.ApplyPendingAtLobby();
		}
		private int m_rewardEntryDay;
		private float m_nextDailyRefresh;

		private void OnTikTokConfigChanged()
		{
			UpdateCurrencies();
			if (!TikTokRuntimeConfig.AdsAllowed) AdsManager.HideBanner();
		}

		private void OnDestroy() { TikTokRuntimeConfig.Changed -= OnTikTokConfigChanged; }

		private PopWin m_popWin;

		private PopWin GetPopWin()
		{
			if (m_popWin == null)
			{
				m_popWin = UnityEngine.Object.FindObjectOfType<PopWin>(true);
			}
			return m_popWin;
		}

		/// <summary>
		/// Show the rewarded HUD for rewards such as golfer trials.
		/// </summary>
		public void ShowRewardedClaim(string title, string content, Action onRewarded, string successMessage = "Reward claimed.", string placement = "default")
		{
			bool granted = false;
			HUDMessage message = new HUDMessage
			{
				Title = title,
				Content = content,
				BtnShow = true,
				MiddleBtnShow = false,
				CloseBtnEnable = false,
				CloseEnable = true,
				ConfirmText = "Watch Ad",
				CancelText = "Cancel",
				ConfirmVideo = true,
				Scale = Scale.Middle,
				CloseOnConfirm = true,
				CloseOnCancel = true,
				ConfirmAction = delegate
				{
					if (!ApplicationManager.canWatchRewardedVideo || !CanStartRewardPlacement(placement))
					{
						HUDMgr.ShowHUD(new HUDMessage("Notice", "Ad unavailable. Try again.")
						{
							BtnShow = true,
							ConfirmText = "OK",
							CancelText = "Close",
							ConfirmVideo = false
						});
						return;
					}
					ShowRewarded(delegate(RewardedVideoEvent adEvent)
					{
						if (adEvent == RewardedVideoEvent.Rewarded && !granted)
						{
							granted = true;
							if (onRewarded != null)
							{
								onRewarded();
							}
							ApplicationManager.SaveGameDatas();
							UpdateCurrencies();
							HUDMgr.ShowHUD(new HUDMessage("Reward Claimed", successMessage)
							{
								BtnShow = true,
								ConfirmText = "OK",
								CancelText = "Close",
								ConfirmVideo = false
							});
						}
					}, false, placement: placement);
				}
			};
			HUDMgr.ShowHUD(message);
		}

		public void ClaimCoinsByRewarded()
		{
			TikTokAnalytics.EntryClick("R6", "coin_plus");
			if (!TikTokRuntimeConfig.IsRewardEnabled("R6")) { Toast.ShowToast("Coin rewards are disabled.", ToastLength.LENGTH_SHORT); return; }
			if (!EconomyRules.CanClaimRewardedCoins)
			{
				Toast.ShowToast("No more coin rewards today. Come back tomorrow!", ToastLength.LENGTH_SHORT);
				return;
			}
			int amount = RewardedCoinAmount;
			string content = $"Watch an ad to get {amount.ToString("N0", ApplicationManager.currentCulture)} coins.";
			Action grant = delegate
			{
				EconomyRules.RecordRewardedCoins();
				ApplicationManager.datas.coins = TikTokRuntimeConfig.ClampCoins((double)ApplicationManager.datas.coins + amount);
			};
			PopWin popWin = GetPopWin();
			if (popWin == null)
			{
				Debug.LogWarning("[MainSceneManager] PopWin not found, fallback HUD");
				ShowRewardedClaim("Get Coins", content, grant, placement: "R6");
				return;
			}
			popWin.Show(PopWin.RewardType.Coins, "Get Coins", content, grant, "R6");
		}

		public void ClaimDiamondsByRewarded()
		{
			TikTokAnalytics.EntryClick("R7", "gem_plus");
			if (!TikTokRuntimeConfig.IsRewardEnabled("R7")) { Toast.ShowToast("Gem rewards are disabled.", ToastLength.LENGTH_SHORT); return; }
			if (!EconomyRules.CanClaimRewardedDiamonds)
			{
				Toast.ShowToast("No more gem rewards today. Come back tomorrow!", ToastLength.LENGTH_SHORT);
				return;
			}
			int amount = RewardedDiamondAmount;
			string content = $"Watch an ad to get {amount.ToString("N0", ApplicationManager.currentCulture)} gems.";
			Action grant = delegate
			{
				EconomyRules.RecordRewardedDiamonds();
				ApplicationManager.datas.diamonds = TikTokRuntimeConfig.ClampCoins((double)ApplicationManager.datas.diamonds + amount);
			};
			PopWin popWin = GetPopWin();
			if (popWin == null)
			{
				Debug.LogWarning("[MainSceneManager] PopWin not found, fallback HUD");
				ShowRewardedClaim("Get Gems", content, grant, placement: "R7");
				return;
			}
			popWin.Show(PopWin.RewardType.Diamonds, "Get Gems", content, grant, "R7");
		}

		public void ClaimFreeGiftByRewarded()
		{
			UI.OpenPanel<GiftWheelPanel>();
		}

		/// <summary>
		/// Unlock VIP through a rewarded ad.
		/// </summary>
		public void ClaimVipByRewarded(string title = "Try VIP", string content = "Watch an ad to unlock all VIP perks.")
		{
			TikTokAnalytics.EntryClick("vip_unlock", "vip_unlock");
			ShowRewardedClaim(title, content, delegate
			{
				bool owned = ApplicationManager.datas.vip;
				ApplicationManager.GrantVipFromRewarded();
				if (!owned && ApplicationManager.datas.vip && TikTokAnalytics.Enabled) {
					for (int i = 0; i < ApplicationManager.assets.premiumGolfers.Length; i++) TikTokAnalytics.GolferUnlocked(i, "ad", true);
				}
				UpdateBall();
				UpdateGolfer();
			}, "VIP unlocked.", placement: "vip_unlock");
		}

		/// <summary>
		/// Grant gem packs or VIP access through a rewarded ad.
		/// </summary>
		public void ClaimIapProductByRewarded(GameAssets.IAPAsset.Id productId)
		{
			switch (productId)
			{
			case GameAssets.IAPAsset.Id.HandfullOfGems:
				ShowRewardedClaim("Get Gems", $"Watch an ad to get {ApplicationManager.config.game.iap.handfullOfGemsAmount.ToString("N0", ApplicationManager.currentCulture)} gems.", delegate
				{
					ApplicationManager.datas.diamonds += ApplicationManager.config.game.iap.handfullOfGemsAmount;
				}, "Gems claimed.", placement: "gem_pack_" + productId);
				break;
			case GameAssets.IAPAsset.Id.BagOfGems:
				ShowRewardedClaim("Get Gems", $"Watch an ad to get {ApplicationManager.config.game.iap.pileOfGems.ToString("N0", ApplicationManager.currentCulture)} gems.", delegate
				{
					ApplicationManager.datas.diamonds += ApplicationManager.config.game.iap.pileOfGems;
				}, "Gems claimed.", placement: "gem_pack_" + productId);
				break;
			case GameAssets.IAPAsset.Id.CupOfGems:
				ShowRewardedClaim("Get Gems", $"Watch an ad to get {ApplicationManager.config.game.iap.cupOfGemsAmount.ToString("N0", ApplicationManager.currentCulture)} gems.", delegate
				{
					ApplicationManager.datas.diamonds += ApplicationManager.config.game.iap.cupOfGemsAmount;
				}, "Gems claimed.", placement: "gem_pack_" + productId);
				break;
			case GameAssets.IAPAsset.Id.ChestOfGems:
				ShowRewardedClaim("Get Gems", $"Watch an ad to get {ApplicationManager.config.game.iap.chestOfGemsAmount.ToString("N0", ApplicationManager.currentCulture)} gems.", delegate
				{
					ApplicationManager.datas.diamonds += ApplicationManager.config.game.iap.chestOfGemsAmount;
				}, "Gems claimed.", placement: "gem_pack_" + productId);
				break;
			case GameAssets.IAPAsset.Id.WeeklyVIP:
			case GameAssets.IAPAsset.Id.MonthlyVIP:
			case GameAssets.IAPAsset.Id.yearlyVIP:
				ClaimVipByRewarded();
				break;
			default:
				ClaimDiamondsByRewarded();
				break;
			}
		}

		/// <summary>
		/// Permanently unlock the Golden Ball through a rewarded ad.
		/// </summary>
		public void ClaimGoldenBallByRewarded()
		{
			TikTokAnalytics.EntryClick("R2", "golden_ball_unlock");
			ShowRewardedClaim("Get Golden Ball", "Watch an ad to keep the Golden Ball.", delegate
			{
				ApplicationManager.datas.UnlockBall(1);
				ApplicationManager.datas.selectedBallId = 1;
				UpdateBall();
			}, "Golden Ball unlocked.", placement: "R2");
		}

		public void WorldLanding(WorldElement.WorldElementType elementType)
		{
			m_landingElementType = elementType;
			m_holeScore = GameManager.HoleScores.None;
		}

		public void UpdateCurrencies()
		{
			m_mainPanel.CoinPurchase();
			m_mainPanel.DiamondPurchase();
			m_mainPanel.RefreshRewardEntries();
			if (UI.currentPanel is ShopPanel shopPanel)
			{
				shopPanel.RefreshCurrencies();
			}
		}

		private const int SidebarRewardDiamonds = 50;

		private const int FeedSubRewardDiamonds = 50;

		/// <summary>Grant 50 gems for the Douyin or Bilibili sidebar reward.</summary>
		private void OnSidebarReward()
		{
			ApplicationManager.datas.diamonds += SidebarRewardDiamonds;
			ApplicationManager.SaveGameDatas();
			UpdateCurrencies();
			Toast.ShowToast($"Sidebar reward +{SidebarRewardDiamonds} gems.", ToastLength.LENGTH_SHORT);
			Debug.Log("[MainSceneManager] Sidebar reward +" + SidebarRewardDiamonds + " gems.");
		}

		/// <summary>Grant 50 gems for the feed subscription reward.</summary>
		private void OnFeedSubReward(int resCode)
		{
			if (resCode != 1)
			{
				return;
			}
			ApplicationManager.datas.diamonds += FeedSubRewardDiamonds;
			ApplicationManager.SaveGameDatas();
			UpdateCurrencies();
			Toast.ShowToast($"Subscription reward +{FeedSubRewardDiamonds} gems.", ToastLength.LENGTH_SHORT);
			Debug.Log("[MainSceneManager] Subscription reward +" + FeedSubRewardDiamonds + " gems.");
		}

		public void ResetFreeGift()
		{
			m_mainPanel.ResetFreeGift();
		}

		public void OpenJackpotPanel(int lastEarnedCoins)
		{
			JackpotPanel jackpotPanel = UI.OpenPanel<JackpotPanel>(true, true);
			jackpotPanel.SetLastEarnedCoin(lastEarnedCoins);
		}

		private IEnumerator WaitToCloseEndPanel(float time, bool isFirstGoldenBall, bool returnDirectly)
		{
			yield return new WaitForSeconds(time);
			UI.ClosePanel<EndGamePanel>();
			UI.OpenPanel<FakeMainPanel>();
			UI.SetCurrentPanelAsRoot();
			bool shouldOfferGoldenBall = !ApplicationManager.datas.alreadyUsedAGoldenBall
				&& ApplicationManager.datas.sessionCount > 1 && ++m_sessionShotCount > 3;
			if (!returnDirectly && shouldOfferGoldenBall)
			{
				ApplicationManager.datas.AddBalls(1, 1);
				ApplicationManager.datas.selectedBallId = 1;
				UI.OpenPopup<GoldenBallPopup>();
				m_gameManager.UpdateBall();
			}
#if !(UNITY_WEBGL && WEB_TIKTOK)
			else if (!returnDirectly && !m_worldChange && !newWorldUnlocked && !characterUnlocked)
			{
				if (!isFirstGoldenBall)
				{
					if (!rewardedShown)
					{
						int canWatchInterstitial = ApplicationManager.canWatchInterstitial;
						if (canWatchInterstitial > 0 && m_sessionInterstitialCount >= 4 && (int)(28800 - (ApplicationManager.utcTime - ApplicationManager.datas.lastNoAdSubPopupSeenTime)) <= 0)
						{
							// Skip the VIP and remove-ads subscription prompts on results.
							ApplicationManager.datas.lastNoAdSubPopupSeenTime = ApplicationManager.utcTime;
							ApplicationManager.datas.SaveDatas();
						}
						else
						{
							switch (canWatchInterstitial)
							{
							case 1:
								m_sessionInterstitialCount++;
								AdsManager.ShowInterstitial(OnInterstitialEvent);
								AnalyticsManager.NewDesignEvent("ad_shown_interstitial", true, true, true);
								break;
							case 2:
								if (ApplicationManager.ShowCrossPromoInterstitial(OnInterstitialEvent))
								{
									AnalyticsManager.NewDesignEvent("crosspromo_shown_interstitial", true, true, true);
								}
								break;
							default:
								// The rating prompt is disabled.
								break;
							}
						}
					}
				}
				// The first Golden Ball skips the unlimited Golden Ball trial prompt.
			}
#endif
			m_worldChange = false;
			newWorldUnlocked = false;
			characterUnlocked = false;
			rewardedShown = false;
			m_mainPanel.OnTeeOpened();
			yield return null;
#if UNITY_WEBGL && WEB_TIKTOK
			if (returnDirectly)
			{
				m_tikTokSettlementPlacement = null;
			}
			else if (!m_tikTokWorldTransition)
			{
				EvaluateTikTokSettlement();
			}
#endif
		}

		public void TutoGreenShot(Vector2 axis, bool isThumbDown)
		{
			m_gameManager.PrepareGreenShot(axis, isThumbDown);
		}

		public Vector3 GetGolferDirection()
		{
			Vector3 one = Vector3.one;
			one.x *= m_gameManager.GetGolferScaleSign();
			return one;
		}

		public void FirstGreenLanding()
		{
			GamePanel panel = UI.GetPanel<GamePanel>();
			panel.OnFirstGreenLanding();
			m_holeScore = GameManager.HoleScores.None;
		}

		public void OtherGreenLanding()
		{
			GamePanel panel = UI.GetPanel<GamePanel>();
			panel.OnOtherGreenLanding();
		}

		public void OnHoleLanding(GameManager.HoleScores score)
		{
			GamePanel panel = UI.GetPanel<GamePanel>();
			panel.OnHoleLanding(score);
			m_holeScore = score;
		}

		public void OneMoreChance()
		{
			m_gameManager.OneMoreChance();
		}

		public void AddCoins(int coinGain)
		{
			ApplicationManager.datas.coins = TikTokRuntimeConfig.ClampCoins((double)ApplicationManager.datas.coins + coinGain);
			ApplicationManager.SaveGameDatas();
		}

		private void AddDiamonds()
		{
			ApplicationManager.datas.diamonds += m_gameManager.lastEarnedDiamonds;
			ApplicationManager.SaveGameDatas();
		}

		private void OnInterstitialEvent(InterstitialEvent AdEvent)
		{
			switch (AdEvent)
			{
			case InterstitialEvent.Opened:
				return;
			}
			UI.CloseActivePopup(true);
		}

		public static bool CanStartRewardPlacement(string placement)
		{
			if (!TikTokRuntimeConfig.IsRewardEnabled(placement)) return false;
			if (placement == "R6") return EconomyRules.CanClaimRewardedCoins;
			if (placement == "R7") return EconomyRules.CanClaimRewardedDiamonds;
			return true;
		}

		public void ShowRewarded(Action<RewardedVideoEvent> adEvent, bool showLoadingScreen = true, bool openLoadingScreen = false, string placement = "default")
		{
			if (!ApplicationManager.canWatchRewardedVideo || !CanStartRewardPlacement(placement))
			{
				TikTokAnalytics.Skip(placement, !CanStartRewardPlacement(placement) ? "disabled_or_cap" : "not_ready");
				adEvent?.Invoke(RewardedVideoEvent.Failed);
				adEvent?.Invoke(RewardedVideoEvent.Closed);
				return;
			}
			// Editor mode grants the simulated reward immediately.
			if (showLoadingScreen && !AdsManager.ShouldSimulateRewardedReward())
			{
				ProcessingPopup popup = UI.OpenPopup<ProcessingPopup>();
				popup.message = "Watch an ad to claim your reward.";
			}
			AdsManager.ShowRewardedVideo(placement, adEvent);
		}

		public void OpenSettingsPanel()
		{
#if !(UNITY_WEBGL && WEB_TIKTOK)
			// Request a native ad when opening Settings. Douyin uses an interstitial.
			AdsManager.ShowNative(NativeType.Pause);
#endif
			UI.OpenPanel<SettingsPanel>();
		}

		public void OpenPlanetQuitPopup(int worldId)
		{
			PlanetQuitPopup planetQuitPopup = UI.OpenPopup<PlanetQuitPopup>();
			planetQuitPopup.Initialize(worldId);
		}

		public void UpdateGolfer()
		{
			m_gameManager.UpdateGolfer();
		}

		public void UpdateBall()
		{
			m_gameManager.UpdateBall();
		}

		private void HideScore()
		{
			m_mainPanel.HideUI();
		}

		private void OpenOrbitPanel()
		{
			UI.OpenPanel<OrbitPanel>();
		}

		public void OnWorldStay()
		{
			int num = ApplicationManager.datas.selectedWorldId + 1;
			if (num < ApplicationManager.assets.planets.Length)
			{
#if UNITY_WEBGL && WEB_TIKTOK
				if (!ApplicationManager.datas.IsWorldUnlocked(num))
				{
					NoteTikTokSettlement(TikTokInterstitialPlacement.I2);
				}
#endif
				ApplicationManager.datas.UnlockWorld(num);
			}
			ApplicationManager.datas.SetWorldMultiplier(ApplicationManager.datas.selectedWorldId, ApplicationManager.config.game.worldEndedGoldMultiplier);
			BlackScreen.Show(0.5f);
			StartCoroutine(UpdateWorld(0.5f));
		}

		public void OnNextWorld()
		{
			m_worldChange = true;
			ApplicationManager.datas.SetWorldMultiplier(ApplicationManager.datas.selectedWorldId, ApplicationManager.config.game.worldEndedGoldMultiplier);
			int num = ApplicationManager.datas.selectedWorldId + 1;
			if (num < ApplicationManager.assets.planets.Length)
			{
#if UNITY_WEBGL && WEB_TIKTOK
				if (!ApplicationManager.datas.IsWorldUnlocked(num))
				{
					NoteTikTokSettlement(TikTokInterstitialPlacement.I2);
				}
#endif
				ApplicationManager.datas.UnlockWorld(num);
			}
			ApplicationManager.datas.selectedWorldId = num;
			WorldResetDatas();
			BlackScreen.Show(0.5f);
			StartCoroutine(UpdateWorld(0.5f));
		}

		public void OnWorldChange(int worldId)
		{
			m_worldChange = true;
			if (worldId < ApplicationManager.assets.planets.Length)
			{
				ApplicationManager.datas.UnlockWorld(worldId);
				AnalyticsManager.NewDesignEvent("world_unlock", "type", ApplicationManager.assets.planets[worldId].name);
				ApplicationManager.datas.selectedWorldId = worldId;
				WorldResetDatas();
				UI.GetPanel<ClubHousePanel>().OnWorldUpdate();
				BlackScreen.Show(0.5f);
				StartCoroutine(UpdateWorld(0.5f));
			}
		}

		private IEnumerator UpdateWorld(float delay)
		{
#if UNITY_WEBGL && WEB_TIKTOK
			m_tikTokWorldTransition = true;
#endif
			yield return new WaitForSeconds(0.5f);
			LoadingScreen.Show(ScriptLocalization.travelling_loading + " " + LocalizationManager.GetTermTranslation(ApplicationManager.assets.planets[ApplicationManager.datas.selectedWorldId].name) + "...");
			yield return new WaitForSeconds(0.1f);
			m_gameManager.UpdateWorld();
			OnWorldUpdate();
			StartCoroutine(WaitForReset());
			yield return null;
		}

		private IEnumerator WaitForReset()
		{
			yield return new WaitForSeconds(0.05f);
			ResetGame();
			yield return new WaitForSeconds(0.5f);
			m_mainPanel.ShowUI();
			BlackScreen.Hide(0.5f);
			LoadingScreen.Hide();
#if UNITY_WEBGL && WEB_TIKTOK
			while (BlackScreen.IsVisible)
			{
				yield return null;
			}
			m_tikTokWorldTransition = false;
			EvaluateTikTokSettlement();
#endif
		}

		public void OnWorldUpdate()
		{
			m_gameManager.StopOrbit();
		}

		public void WorldResetDatas()
		{
			ApplicationManager.datas.coins = 0;
			ApplicationManager.datas.speedLevel = 0;
			ApplicationManager.datas.strengthLevel = 0;
			ApplicationManager.datas.bounceLevel = 0;
			ApplicationManager.SaveGameDatas();
			UpdateCurrencies();
			UpdateDistance(0);
		}

		private IEnumerator CloseLoadingScreen(float delay)
		{
			yield return new WaitForSeconds(delay);
			LoadingScreen.Hide();
			yield return false;
		}

		public Vector2 GetDistanceFromUnlock(int distance)
		{
			Vector2 one = Vector2.one;
			int num = Mathf.Min(ApplicationManager.datas.GetWorldCurrentGoal(ApplicationManager.datas.selectedWorldId), ApplicationManager.config.game.characterUnlockDistance.Length - 1);
			one.x = Mathf.Clamp((float)distance / ApplicationManager.config.game.characterUnlockDistance[num], 0f, 1f);
			return one;
		}

		public int GetMaxCharacterUnlock()
		{
			return ApplicationManager.config.game.characterUnlockDistance.Length - 1;
		}

		public bool IsLastPlanet()
		{
			return ApplicationManager.datas.selectedWorldId == ApplicationManager.assets.planets.Length - 1;
		}

		public bool IsLastPlanetGoal()
		{
			return ApplicationManager.datas.GetWorldCurrentGoal(ApplicationManager.datas.selectedWorldId) >= ApplicationManager.config.game.characterUnlockDistance.Length;
		}
	}
}
