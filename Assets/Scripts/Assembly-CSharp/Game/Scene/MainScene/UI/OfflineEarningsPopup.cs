using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scene.MainScene.UI
{
	public class OfflineEarningsPopup : DailyVipPopup
	{
		[SerializeField]
		private Text m_gainText;

		private int m_coinGain;

		private float m_panelContainerBaseYPosition;

		protected override void Start()
		{
			base.Start();
			m_coinGain = 150000;
			m_gainText.text = m_coinGain.ToString("n0", ApplicationManager.currentCulture);
			m_panelContainerBaseYPosition = m_panel.localPosition.y;
			m_panel.localPosition = new Vector3(m_panel.localPosition.x, m_panelContainerScreenYDelta, 0f);
			m_panel.DOLocalMoveY(m_panelContainerBaseYPosition, 0.5f).SetEase(Ease.OutBack, 1f);
		}

		protected override void OnCloseClick()
		{
			ApplicationManager.datas.coins += m_coinGain;
			base.UIManager.sceneManager.UpdateCurrencies();
			for (int i = 0; i < m_particles.Length; i++)
			{
				m_particles[i].Play();
			}
			Tweener tweener = m_panel.DOLocalMoveY(m_panelContainerScreenYDelta * 1f, 0.5f).SetEase(Ease.InBack).SetDelay(0.7f);
			tweener.onComplete = (TweenCallback)Delegate.Combine(tweener.onComplete, new TweenCallback(Close));
			m_background.DOFade(0f, 0.5f).SetDelay(0.7f).SetEase(Ease.InQuint);
		}
	}
}
