using System;
using System.Collections;
using DG.Tweening;
using Game.UI;
using I2.Loc;
using PurchasingManagement;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Game.Scene.MainScene.UI
{
	public sealed class ShopPanel : AUIPanel
	{
		[SerializeField]
		private CanvasGroup m_canvasGroup;

		[SerializeField]
		private Text m_diamondText;

		[SerializeField]
		private Text m_coinText;

		[SerializeField]
		private PushButton m_rewardedCoinsButton;

		[SerializeField]
		private PushButton m_rewardedDiamondsButton;

		[SerializeField]
		private Text m_rewardedCoinsAmount;

		[SerializeField]
		private Text m_rewardedDiamondsAmount;

		[SerializeField]
		private ParticleSystem m_coinParticles;

		[SerializeField]
		private ParticleSystem m_coinExplosionParticles;

		[SerializeField]
		private ParticleSystem m_gemParticles;

		[SerializeField]
		private ParticleSystem m_explosionParticles;

		[FormerlySerializedAs("m_productTexts")]
		[SerializeField]
		private TextResizer[] m_textToResize;

		private new MainSceneUIManager UIManager
		{
			get
			{
				return base.UIManager as MainSceneUIManager;
			}
		}

		private GameAssets.IAPAsset pendingIAPProduct { get; set; }

		protected override void Awake()
		{
			m_canvasGroup.alpha = 0f;
			base.Awake();
		}

		private void Start()
		{
			if (m_rewardedCoinsButton != null && m_rewardedDiamondsButton != null)
			{
				m_rewardedCoinsAmount.text = MainSceneManager.RewardedCoinAmount.ToString("N0", ApplicationManager.currentCulture);
				m_rewardedDiamondsAmount.text = MainSceneManager.RewardedDiamondAmount.ToString("N0", ApplicationManager.currentCulture);
				m_rewardedCoinsButton.onClick += UIManager.sceneManager.ClaimCoinsByRewarded;
				m_rewardedDiamondsButton.onClick += UIManager.sceneManager.ClaimDiamondsByRewarded;
				return;
			}
			ShopCard.onBuyProduct = (Action<GameAssets.IAPAsset.Id>)Delegate.Combine(ShopCard.onBuyProduct, new Action<GameAssets.IAPAsset.Id>(OnBuyIAP));
			ShopCardHC.onBuyProduct = (Action<GameAssets.ShopItemAsset.Id>)Delegate.Combine(ShopCardHC.onBuyProduct, new Action<GameAssets.ShopItemAsset.Id>(OnBuyHCProduct));
			StartCoroutine(TextInit());
		}

		private void OnEnable()
		{
			RefreshCurrencies();
			m_canvasGroup.DOFade(1f, 0.2f);
		}

		protected override void OnDestroy()
		{
			ShopCard.onBuyProduct = (Action<GameAssets.IAPAsset.Id>)Delegate.Remove(ShopCard.onBuyProduct, new Action<GameAssets.IAPAsset.Id>(OnBuyIAP));
			ShopCardHC.onBuyProduct = (Action<GameAssets.ShopItemAsset.Id>)Delegate.Remove(ShopCardHC.onBuyProduct, new Action<GameAssets.ShopItemAsset.Id>(OnBuyHCProduct));
			if (m_rewardedCoinsButton != null && m_rewardedDiamondsButton != null)
			{
				m_rewardedCoinsButton.onClick -= UIManager.sceneManager.ClaimCoinsByRewarded;
				m_rewardedDiamondsButton.onClick -= UIManager.sceneManager.ClaimDiamondsByRewarded;
			}
			base.OnDestroy();
		}

		private IEnumerator TextInit()
		{
			yield return new WaitForEndOfFrame();
			for (int i = 0; i < m_textToResize.Length; i++)
			{
				m_textToResize[i].Resize();
			}
		}

		protected override void OnBackButtonPressed()
		{
			UIManager.sceneManager.UpdateCurrencies();
			Tweener tweener = m_canvasGroup.DOFade(0f, 0.2f);
			tweener.onComplete = (TweenCallback)Delegate.Combine(tweener.onComplete, new TweenCallback(base.OnBackButtonPressed));
		}

		private void OnBuyIAP(GameAssets.IAPAsset.Id IAPProductId)
		{
			// Grant the item through the rewarded HUD.
			int diamondsBefore = ApplicationManager.datas.diamonds;
			UIManager.sceneManager.ShowRewardedClaim(
				GetIapTitle(IAPProductId),
				GetIapContent(IAPProductId),
				delegate
				{
					GrantIapReward(IAPProductId);
					UpdateDiamonds();
					UpdateCoins();
					if (ApplicationManager.datas.diamonds > diamondsBefore)
					{
						m_gemParticles.Play();
						m_explosionParticles.Play();
						UISounds.PlayCoinGainSound();
					}
					UIManager.sceneManager.UpdateBall();
					UIManager.sceneManager.UpdateGolfer();
				},
				"Reward claimed.");
		}

		private static string GetIapTitle(GameAssets.IAPAsset.Id productId)
		{
			switch (productId)
			{
			case GameAssets.IAPAsset.Id.WeeklyVIP:
			case GameAssets.IAPAsset.Id.MonthlyVIP:
			case GameAssets.IAPAsset.Id.yearlyVIP:
				return "Try VIP";
			default:
				return "Get Gems";
			}
		}

		private static string GetIapContent(GameAssets.IAPAsset.Id productId)
		{
			switch (productId)
			{
			case GameAssets.IAPAsset.Id.HandfullOfGems:
				return $"Watch an ad to get {ApplicationManager.config.game.iap.handfullOfGemsAmount.ToString("N0", ApplicationManager.currentCulture)} gems.";
			case GameAssets.IAPAsset.Id.BagOfGems:
				return $"Watch an ad to get {ApplicationManager.config.game.iap.pileOfGems.ToString("N0", ApplicationManager.currentCulture)} gems.";
			case GameAssets.IAPAsset.Id.CupOfGems:
				return $"Watch an ad to get {ApplicationManager.config.game.iap.cupOfGemsAmount.ToString("N0", ApplicationManager.currentCulture)} gems.";
			case GameAssets.IAPAsset.Id.ChestOfGems:
				return $"Watch an ad to get {ApplicationManager.config.game.iap.chestOfGemsAmount.ToString("N0", ApplicationManager.currentCulture)} gems.";
			case GameAssets.IAPAsset.Id.WeeklyVIP:
			case GameAssets.IAPAsset.Id.MonthlyVIP:
			case GameAssets.IAPAsset.Id.yearlyVIP:
				return "Watch an ad to unlock all VIP perks.";
			default:
				return "Watch an ad to claim your reward.";
			}
		}

		private static void GrantIapReward(GameAssets.IAPAsset.Id productId)
		{
			switch (productId)
			{
			case GameAssets.IAPAsset.Id.HandfullOfGems:
				ApplicationManager.datas.diamonds += ApplicationManager.config.game.iap.handfullOfGemsAmount;
				break;
			case GameAssets.IAPAsset.Id.BagOfGems:
				ApplicationManager.datas.diamonds += ApplicationManager.config.game.iap.pileOfGems;
				break;
			case GameAssets.IAPAsset.Id.CupOfGems:
				ApplicationManager.datas.diamonds += ApplicationManager.config.game.iap.cupOfGemsAmount;
				break;
			case GameAssets.IAPAsset.Id.ChestOfGems:
				ApplicationManager.datas.diamonds += ApplicationManager.config.game.iap.chestOfGemsAmount;
				break;
			case GameAssets.IAPAsset.Id.WeeklyVIP:
			case GameAssets.IAPAsset.Id.MonthlyVIP:
			case GameAssets.IAPAsset.Id.yearlyVIP:
				ApplicationManager.GrantVipFromRewarded();
				break;
			}
		}

		private void OnDiamondsRewarded()
		{
			UpdateDiamonds();
			m_gemParticles.Play();
			m_explosionParticles.Play();
			UIManager.sceneManager.UpdateCurrencies();
			UISounds.PlayCoinGainSound();
		}

		private void BuyIAP()
		{
			UIManager.sceneManager.ClaimDiamondsByRewarded();
		}

		private void OnIAPPurchaseComplete(PurchaseEvent IAPEvent)
		{
			UIManager.CloseActivePopup(true);
			if (IAPEvent.type == PurchaseEvent.Status.Fail)
			{
				return;
			}
			UpdateDiamonds();
			m_gemParticles.Play();
			m_explosionParticles.Play();
			UIManager.sceneManager.UpdateCurrencies();
			UISounds.PlayCoinGainSound();
		}

		private void OnPurchaseCompletePopupClosed()
		{
		}

		private void OnRestorePurchaseButtonPressed()
		{
			UIManager.CloseActivePopup(true);
		}

		private void OnRestorePurchaseDone(bool result)
		{
			UIManager.CloseActivePopup(true);
		}

		private void OnBuyHCProduct(GameAssets.ShopItemAsset.Id id)
		{
			UIManager.sceneManager.ClaimCoinsByRewarded();
		}

		private void OnCoinsRewarded()
		{
			ApplicationManager.datas.coins += MainSceneManager.RewardedCoinAmount;
			UpdateDiamonds();
			UpdateCoins();
			UIManager.sceneManager.UpdateCurrencies();
			m_coinParticles.Play();
			m_coinExplosionParticles.Play();
			UISounds.PlayCoinGainSound();
		}

		public void RefreshCurrencies()
		{
			UpdateDiamonds();
			UpdateCoins();
			if (m_rewardedCoinsAmount != null) m_rewardedCoinsAmount.text = MainSceneManager.RewardedCoinAmount.ToString("N0", ApplicationManager.currentCulture);
			if (m_rewardedDiamondsAmount != null) m_rewardedDiamondsAmount.text = MainSceneManager.RewardedDiamondAmount.ToString("N0", ApplicationManager.currentCulture);
			if (TikTokRuntimeConfig.IsActive) {
				if (m_rewardedCoinsButton != null) m_rewardedCoinsButton.isInteractable = EconomyRules.CanClaimRewardedCoins;
				if (m_rewardedDiamondsButton != null) m_rewardedDiamondsButton.isInteractable = EconomyRules.CanClaimRewardedDiamonds;
			}
		}

		private void UpdateDiamonds()
		{
			m_diamondText.text = ApplicationManager.datas.diamonds.ToString("n0", ApplicationManager.currentCulture);
		}

		private void UpdateCoins()
		{
			m_coinText.text = ApplicationManager.datas.coins.ToString("n0", ApplicationManager.currentCulture);
		}
	}
}
