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
			ShopCard.onBuyProduct = (Action<GameAssets.IAPAsset.Id>)Delegate.Combine(ShopCard.onBuyProduct, new Action<GameAssets.IAPAsset.Id>(OnBuyIAP));
			ShopCardHC.onBuyProduct = (Action<GameAssets.ShopItemAsset.Id>)Delegate.Combine(ShopCardHC.onBuyProduct, new Action<GameAssets.ShopItemAsset.Id>(OnBuyHCProduct));
			StartCoroutine(TextInit());
		}

		private void OnEnable()
		{
			UpdateDiamonds();
			UpdateCoins();
			m_canvasGroup.DOFade(1f, 0.2f);
		}

		protected override void OnDestroy()
		{
			ShopCard.onBuyProduct = (Action<GameAssets.IAPAsset.Id>)Delegate.Remove(ShopCard.onBuyProduct, new Action<GameAssets.IAPAsset.Id>(OnBuyIAP));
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
			UIManager.sceneManager.ClaimDiamondsByRewarded();
		}

		private void OnDiamondsRewarded()
		{
			ApplicationManager.datas.diamonds += 500;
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
			ApplicationManager.datas.coins += 3000;
			UpdateDiamonds();
			UpdateCoins();
			UIManager.sceneManager.UpdateCurrencies();
			m_coinParticles.Play();
			m_coinExplosionParticles.Play();
			UISounds.PlayCoinGainSound();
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
