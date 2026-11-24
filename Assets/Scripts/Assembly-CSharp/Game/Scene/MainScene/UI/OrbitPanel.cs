using DG.Tweening;
using Game.UI;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scene.MainScene.UI
{
	public class OrbitPanel : AUIPanel
	{
		[SerializeField]
		private RectTransform m_panelContainer;

		[SerializeField]
		private RectTransform m_sunBurst;

		[SerializeField]
		private Image m_nextWorldImage;

		[SerializeField]
		private PushButton m_nextWorldButton;

		[SerializeField]
		private PushButton m_currentWorldButton;

		[SerializeField]
		private Text m_portraitDestinationName;

		private bool m_isClosing;

		private new MainSceneUIManager UIManager
		{
			get
			{
				return base.UIManager as MainSceneUIManager;
			}
		}

		protected override void Awake()
		{
			base.Awake();
		}

		private void Start()
		{
			m_nextWorldButton.onClick += OnGoClick;
			m_currentWorldButton.onClick += OnStayClick;
		}

		protected override void OnDestroy()
		{
			m_nextWorldButton.onClick -= OnGoClick;
			m_currentWorldButton.onClick -= OnStayClick;
			base.OnDestroy();
		}

		private void OnEnable()
		{
			m_isClosing = false;
			bool portrait = m_portraitDestinationName != null;
			int currentWorldId = ApplicationManager.datas.selectedWorldId;
			int nextWorldId = currentWorldId + 1;
			bool hasNextWorld = nextWorldId < ApplicationManager.assets.planets.Length;
			m_nextWorldButton.isInteractable = hasNextWorld && !portrait;
			m_currentWorldButton.isInteractable = !portrait;
			float duration = portrait ? 0.4f : 1.5f;
			m_panelContainer.localScale = Vector3.zero;
			m_panelContainer.localRotation = Quaternion.identity;
			Tweener opening = m_panelContainer.DOScale(Vector3.one, duration).SetEase(portrait ? Ease.OutBack : Ease.InQuad);
			if (!portrait)
			{
				m_panelContainer.DORotate(Vector3.forward * 1440f, duration, RotateMode.LocalAxisAdd).SetEase(Ease.Linear);
			}
			opening.OnComplete(() =>
			{
				m_nextWorldButton.isInteractable = hasNextWorld;
				m_currentWorldButton.isInteractable = true;
				UISounds.PlayCongratulationSound();
			});
			m_sunBurst.localScale = Vector3.zero;
			m_sunBurst.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack, 3f).SetDelay(duration);
			m_sunBurst.DORotate(Vector3.forward * -360f, 20f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear).SetLoops(-1);
			if (portrait)
			{
				var destination = ApplicationManager.assets.planets[hasNextWorld ? nextWorldId : currentWorldId];
				m_nextWorldImage.sprite = destination.shopPreview != null ? destination.shopPreview : destination.orbitButtonSprite;
				m_portraitDestinationName.text = LocalizationManager.GetTermTranslation(destination.name);
				m_nextWorldButton.gameObject.SetActive(hasNextWorld);
			}
			else if (hasNextWorld)
			{
				m_nextWorldImage.sprite = ApplicationManager.assets.planets[nextWorldId].orbitButtonSprite;
				if (ApplicationManager.config.game.testOldUI)
				{
					m_nextWorldButton.text = "Go to the " + LocalizationManager.GetTermTranslation(ApplicationManager.assets.planets[nextWorldId].name);
					m_currentWorldButton.text = "Stay on " + LocalizationManager.GetTermTranslation(ApplicationManager.assets.planets[currentWorldId].name);
				}
			}
		}

		protected override void OnDisable()
		{
			m_panelContainer.DOKill();
			m_sunBurst.DOKill();
			m_sunBurst.localRotation = Quaternion.identity;
			base.OnDisable();
		}

		private void OnStayClick()
		{
			CloseAnimation(UIManager.sceneManager.OnWorldStay);
		}

		private void OnGoClick()
		{
			CloseAnimation(UIManager.sceneManager.OnNextWorld);
		}

		private void CloseAnimation(TweenCallback onCloseEvent)
		{
			if (m_isClosing)
			{
				return;
			}
			m_isClosing = true;
			m_nextWorldButton.isInteractable = false;
			m_currentWorldButton.isInteractable = false;
			m_panelContainer.DOKill();
			m_sunBurst.DOKill();
			m_panelContainer.DOScale(Vector3.zero, 0.2f).SetEase(Ease.InSine).onComplete = onCloseEvent;
			m_sunBurst.DOScale(Vector3.zero, 0.2f).SetEase(Ease.InSine);
		}

		public override bool OnBackAction()
		{
			return false;
		}
	}
}
