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
	public sealed class MainSceneManager : ASceneManager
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
			// 侧边栏 / 订阅有奖完成后发 50 钻石
			SidebarWnd.OnSidebarReward += OnSidebarReward;
			FeedSubWnd.FeedSubWndCallBack += OnFeedSubReward;
			// Auto VIP/subscription popup disabled (IAP stub / not needed for local play).
		}

		public override void OnQuit()
		{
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
			AddDiamonds();
			// 击球结束、奖励页出现时播原生插屏（抖音 TTSdk 原生走插屏）
			AdsManager.ShowNative(NativeType.Result);
			EndGamePanel endGamePanel = UI.OpenPanel<EndGamePanel>();
			endGamePanel.SetScore(m_gameManager.GetScore(), m_gameManager.lastEarnedCoins, m_gameManager.lastEarnedDiamonds, m_holeScore, m_landingElementType);
		}

		public void ResetGame()
		{
			bool isFirstGoldenBall = m_gameManager.ResetGame();
			StartCoroutine(WaitToCloseEndPanel(UI.GetPanel<EndGamePanel>().Close(), isFirstGoldenBall));
			m_mainPanel.ResetGame();
		}

		public void OpenShop()
		{
			// 原商店面板不再打开，改为金币激励领取 HUD
			ClaimCoinsByRewarded();
		}

		public const int RewardedCoinAmount = 3000;

		public const int RewardedDiamondAmount = 500;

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
		/// 通用激励领取（如角色免费试用），仍走 HUD。
		/// </summary>
		public void ShowRewardedClaim(string title, string content, Action onRewarded, string successMessage = "奖励已发放")
		{
			HUDMessage message = new HUDMessage
			{
				Title = title,
				Content = content,
				BtnShow = true,
				MiddleBtnShow = false,
				CloseBtnEnable = false,
				CloseEnable = true,
				ConfirmText = "观看视频",
				CancelText = "取消",
				ConfirmVideo = true,
				Scale = Scale.Middle,
				CloseOnConfirm = true,
				CloseOnCancel = true,
				ConfirmAction = delegate
				{
					if (!ApplicationManager.canWatchRewardedVideo)
					{
						HUDMgr.ShowHUD(new HUDMessage("提示", "当前无法播放激励视频")
						{
							BtnShow = true,
							ConfirmText = "确定",
							CancelText = "关闭",
							ConfirmVideo = false
						});
						return;
					}
					ShowRewarded(delegate(RewardedVideoEvent adEvent)
					{
						if (adEvent == RewardedVideoEvent.Rewarded)
						{
							if (onRewarded != null)
							{
								onRewarded();
							}
							ApplicationManager.SaveGameDatas();
							UpdateCurrencies();
							HUDMgr.ShowHUD(new HUDMessage("领取成功", successMessage)
							{
								BtnShow = true,
								ConfirmText = "确定",
								CancelText = "关闭",
								ConfirmVideo = false
							});
						}
					}, false);
				}
			};
			HUDMgr.ShowHUD(message);
		}

		public void ClaimCoinsByRewarded()
		{
			PopWin popWin = GetPopWin();
			if (popWin == null)
			{
				Debug.LogWarning("[MainSceneManager] PopWin not found, fallback HUD");
				ShowRewardedClaim("获取金币", "观看激励视频获取 " + RewardedCoinAmount + " 金币", delegate
				{
					ApplicationManager.datas.coins += RewardedCoinAmount;
				});
				return;
			}
			popWin.Show(PopWin.RewardType.Coins, "获取金币", "观看激励视频获取 " + RewardedCoinAmount + " 金币", delegate
			{
				ApplicationManager.datas.coins += RewardedCoinAmount;
			});
		}

		public void ClaimDiamondsByRewarded()
		{
			PopWin popWin = GetPopWin();
			if (popWin == null)
			{
				Debug.LogWarning("[MainSceneManager] PopWin not found, fallback HUD");
				ShowRewardedClaim("获取钻石", "观看激励视频获取 " + RewardedDiamondAmount + " 钻石", delegate
				{
					ApplicationManager.datas.diamonds += RewardedDiamondAmount;
				});
				return;
			}
			popWin.Show(PopWin.RewardType.Diamonds, "获取钻石", "观看激励视频获取 " + RewardedDiamondAmount + " 钻石", delegate
			{
				ApplicationManager.datas.diamonds += RewardedDiamondAmount;
			});
		}

		public void ClaimFreeGiftByRewarded()
		{
			UI.OpenPanel<GiftWheelPanel>();
		}

		/// <summary>
		/// 激励视频解锁 VIP（替代订阅界面）。
		/// </summary>
		public void ClaimVipByRewarded(string title = "免费试用 VIP", string content = "观看激励视频可解锁全部 VIP 内容")
		{
			ShowRewardedClaim(title, content, delegate
			{
				ApplicationManager.GrantVipFromRewarded();
				UpdateBall();
				UpdateGolfer();
			}, "VIP 已解锁");
		}

		/// <summary>
		/// 激励视频发放原内购商品（钻石包 / VIP 订阅）。
		/// </summary>
		public void ClaimIapProductByRewarded(GameAssets.IAPAsset.Id productId)
		{
			switch (productId)
			{
			case GameAssets.IAPAsset.Id.HandfullOfGems:
				ShowRewardedClaim("获取钻石", "观看激励视频获取 " + ApplicationManager.config.game.iap.handfullOfGemsAmount + " 钻石", delegate
				{
					ApplicationManager.datas.diamonds += ApplicationManager.config.game.iap.handfullOfGemsAmount;
				}, "钻石已发放");
				break;
			case GameAssets.IAPAsset.Id.BagOfGems:
				ShowRewardedClaim("获取钻石", "观看激励视频获取 " + ApplicationManager.config.game.iap.pileOfGems + " 钻石", delegate
				{
					ApplicationManager.datas.diamonds += ApplicationManager.config.game.iap.pileOfGems;
				}, "钻石已发放");
				break;
			case GameAssets.IAPAsset.Id.CupOfGems:
				ShowRewardedClaim("获取钻石", "观看激励视频获取 " + ApplicationManager.config.game.iap.cupOfGemsAmount + " 钻石", delegate
				{
					ApplicationManager.datas.diamonds += ApplicationManager.config.game.iap.cupOfGemsAmount;
				}, "钻石已发放");
				break;
			case GameAssets.IAPAsset.Id.ChestOfGems:
				ShowRewardedClaim("获取钻石", "观看激励视频获取 " + ApplicationManager.config.game.iap.chestOfGemsAmount + " 钻石", delegate
				{
					ApplicationManager.datas.diamonds += ApplicationManager.config.game.iap.chestOfGemsAmount;
				}, "钻石已发放");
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
		/// 激励视频永久解锁金球（替代「免费试用无限金球」订阅页）。
		/// </summary>
		public void ClaimGoldenBallByRewarded()
		{
			ShowRewardedClaim("获取金球", "观看激励视频可永久解锁金球", delegate
			{
				ApplicationManager.datas.UnlockBall(1);
				ApplicationManager.datas.selectedBallId = 1;
				UpdateBall();
			}, "金球已解锁");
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
			if (UI.currentPanel is ShopPanel shopPanel)
			{
				shopPanel.RefreshCurrencies();
			}
		}

		private const int SidebarRewardDiamonds = 50;

		private const int FeedSubRewardDiamonds = 50;

		/// <summary>抖音/B站侧边栏引导完成领取：发放 50 钻石。</summary>
		private void OnSidebarReward()
		{
			ApplicationManager.datas.diamonds += SidebarRewardDiamonds;
			ApplicationManager.SaveGameDatas();
			UpdateCurrencies();
			Toast.ShowToast("侧边栏奖励：+" + SidebarRewardDiamonds + " 钻石", ToastLength.LENGTH_SHORT);
			Debug.Log("[MainSceneManager] 侧边栏奖励 +" + SidebarRewardDiamonds + " 钻石");
		}

		/// <summary>订阅有奖（FeedSubWnd）领取：发放 50 钻石。</summary>
		private void OnFeedSubReward(int resCode)
		{
			if (resCode != 1)
			{
				return;
			}
			ApplicationManager.datas.diamonds += FeedSubRewardDiamonds;
			ApplicationManager.SaveGameDatas();
			UpdateCurrencies();
			Toast.ShowToast("订阅奖励：+" + FeedSubRewardDiamonds + " 钻石", ToastLength.LENGTH_SHORT);
			Debug.Log("[MainSceneManager] 订阅有奖 +" + FeedSubRewardDiamonds + " 钻石");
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

		private IEnumerator WaitToCloseEndPanel(float time, bool isFirstGoldenBall)
		{
			yield return new WaitForSeconds(time);
			UI.ClosePanel<EndGamePanel>();
			UI.OpenPanel<FakeMainPanel>();
			UI.SetCurrentPanelAsRoot();
			// 每 3~6 轮弹出添加桌面 HUD（弹出后重置轮数），并播原生插屏
			DesktopShortcutPrompt.OnRoundCompleted(DesktopShortcutPrompt.ShowPrompt);
			if (!ApplicationManager.datas.alreadyUsedAGoldenBall && ApplicationManager.datas.sessionCount > 1 && ++m_sessionShotCount > 3)
			{
				ApplicationManager.datas.AddBalls(1, 1);
				ApplicationManager.datas.selectedBallId = 1;
				UI.OpenPopup<GoldenBallPopup>();
				m_gameManager.UpdateBall();
			}
			else if (!m_worldChange && !newWorldUnlocked && !characterUnlocked)
			{
				if (!isFirstGoldenBall)
				{
					if (!rewardedShown)
					{
						int canWatchInterstitial = ApplicationManager.canWatchInterstitial;
						if (canWatchInterstitial > 0 && m_sessionInterstitialCount >= 4 && (int)(28800 - (ApplicationManager.utcTime - ApplicationManager.datas.lastNoAdSubPopupSeenTime)) <= 0)
						{
							// 结算时不再弹出 VIP / 去广告订阅界面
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
								// 评分弹窗已禁用（「你喜欢 Golf Orbit 吗?」）
								break;
							}
						}
					}
				}
				// isFirstGoldenBall：不再弹出「免费试用无限金球」订阅界面
			}
			m_worldChange = false;
			newWorldUnlocked = false;
			characterUnlocked = false;
			rewardedShown = false;
			m_mainPanel.OnTeeOpened();
			yield return null;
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
			ApplicationManager.datas.coins += coinGain;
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

		public void ShowRewarded(Action<RewardedVideoEvent> adEvent, bool showLoadingScreen = true, bool openLoadingScreen = false)
		{
			if (!ApplicationManager.canWatchRewardedVideo)
			{
				return;
			}
			// Editor / 广告参数 Editor 平台：模拟秒发奖，无需 Loading
			if (showLoadingScreen && !AdsManager.ShouldSimulateRewardedReward())
			{
				ProcessingPopup popup = UI.OpenPopup<ProcessingPopup>();
				popup.message = "观看激励视频获取奖励";
			}
			AdsManager.ShowRewardedVideo(adEvent);
		}

		public void OpenSettingsPanel()
		{
			// 点击设置：播原生插屏（抖音 TTSdk 原生走插屏）
			AdsManager.ShowNative(NativeType.Pause);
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
