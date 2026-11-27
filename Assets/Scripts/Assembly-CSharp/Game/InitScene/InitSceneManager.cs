using System;
using System.Collections;
using Game.Scene;
using Game.UI;
using LBT.AdFrame;
using UnityEngine;

namespace Game.InitScene
{
	public sealed class InitSceneManager : ASceneManager
	{
		[SerializeField]
		private Scene m_sceneToLoadAfterInit;

		[SerializeField]
		private GDPRPanel m_gdprPanel;

		[SerializeField]
		private GreenPandaRemoteData m_gdgRemoteDatas;

		protected override void Awake()
		{
			base.Awake();
			// The account service may need the platform SDK before the game data loads.
			_ = AdMgr.Instance;
#if UNITY_WEBGL && WEB_TIKTOK && !UNITY_EDITOR
			if (AdMgr.CurSdk is TikTokSdk sdk)
			{
				Game.Net.MiniGameTrackMgr.Init(sdk);
			}
#endif
			GameDatas.onLoadComplete += OnGameDatasLoaded;
			GreenPandaRemoteData gdgRemoteDatas = m_gdgRemoteDatas;
			gdgRemoteDatas.onDataLoaded = (Action)Delegate.Combine(gdgRemoteDatas.onDataLoaded, new Action(OnGPGDatasLoaded));
		}

		private void OnDestroy()
		{
			GameDatas.onLoadComplete -= OnGameDatasLoaded;
			if (m_gdgRemoteDatas == null)
			{
				return;
			}
			GreenPandaRemoteData gdgRemoteDatas = m_gdgRemoteDatas;
			gdgRemoteDatas.onDataLoaded = (Action)Delegate.Remove(gdgRemoteDatas.onDataLoaded, new Action(OnGPGDatasLoaded));
		}

		private void OnGPGDatasLoaded()
		{
			LoadingScreen.Show(string.Empty);
			StartCoroutine(LoadSceneAfterDelay(1f));
		}

		private void OnGameDatasLoaded()
		{
			if (m_gdprPanel != null)
			{
				m_gdprPanel.gameObject.SetActive(false);
			}
			ApplicationManager.datas.haveGDPRConsent = true;
			m_gdgRemoteDatas.RetrieveData();
		}

		public void OnGDPRAccepted()
		{
			m_gdprPanel.gameObject.SetActive(false);
			ApplicationManager.datas.haveGDPRConsent = true;
			m_gdgRemoteDatas.RetrieveData();
		}

		private IEnumerator LoadSceneAfterDelay(float delay)
		{
			yield return StartCoroutine(ApplicationManager.ContinueLoading());
			yield return new WaitForSeconds(delay);
			if (ApplicationManager.config.game.testOldUI)
			{
				m_sceneToLoadAfterInit = Scene.MainSceneOldUI;
			}
			else
			{
				m_sceneToLoadAfterInit = Scene.MainScene;
			}
			ApplicationManager.LoadScene(m_sceneToLoadAfterInit);
		}

		protected override void Start()
		{
			base.Start();
			ApplicationManager.datas.LoadDatas();
		}
	}
}
