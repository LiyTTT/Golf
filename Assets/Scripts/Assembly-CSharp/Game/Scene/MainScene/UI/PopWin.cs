using System;
using AdsManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scene.MainScene.UI
{
	/// <summary>
	/// Reward popup for coins or gems. freeGet grants the reward after the ad.
	/// </summary>
	public class PopWin : MonoBehaviour
	{
		public enum RewardType
		{
			Coins,
			Diamonds
		}

		[SerializeField]
		private GameObject m_jinbi;

		[SerializeField]
		private GameObject m_zuanshi;

		[SerializeField]
		private Text m_title;

		[SerializeField]
		private Text m_getText;

		[SerializeField]
		private Button m_freeGet;

		private RewardType m_rewardType;

		private Action m_onRewarded;

		private bool m_watching;
		private bool m_granted;
		private int m_requestId;
		private string m_placement = "default";
		private static PopWin s_open;
		public static bool IsOpen => s_open != null && s_open.gameObject.activeInHierarchy;
		private void OnEnable() { s_open = this; }
		private void OnDisable() { m_requestId++; if (s_open == this) s_open = null; }

		private void Awake()
		{
			BindRefs();
			if (m_freeGet != null)
			{
				m_freeGet.onClick.AddListener(OnFreeGetClick);
			}
		}

		private void OnDestroy()
		{
			if (m_freeGet != null)
			{
				m_freeGet.onClick.RemoveListener(OnFreeGetClick);
			}
		}

		private void BindRefs()
		{
			Transform bg = transform.Find("bg");
			if (bg == null)
			{
				bg = transform;
			}
			if (m_jinbi == null)
			{
				Transform t = bg.Find("tag/jinbi");
				if (t != null)
				{
					m_jinbi = t.gameObject;
				}
			}
			if (m_zuanshi == null)
			{
				Transform t = bg.Find("tag/zuanshi");
				if (t != null)
				{
					m_zuanshi = t.gameObject;
				}
			}
			if (m_title == null)
			{
				Transform t = bg.Find("titleBG/title");
				if (t != null)
				{
					m_title = t.GetComponent<Text>();
				}
			}
			if (m_getText == null)
			{
				Transform t = bg.Find("getText");
				if (t != null)
				{
					m_getText = t.GetComponent<Text>();
				}
			}
			if (m_freeGet == null)
			{
				Transform t = bg.Find("freeGet");
				if (t != null)
				{
					m_freeGet = t.GetComponent<Button>();
				}
			}
		}

		public void Show(RewardType type, string title, string content, Action onRewarded, string placement = "default")
		{
			BindRefs();
			m_rewardType = type;
			m_onRewarded = onRewarded;
			m_watching = false;
			m_granted = false;
			m_requestId++;
			m_placement = placement;
			if (m_jinbi != null)
			{
				m_jinbi.SetActive(type == RewardType.Coins);
			}
			if (m_zuanshi != null)
			{
				m_zuanshi.SetActive(type == RewardType.Diamonds);
			}
			if (m_title != null)
			{
				m_title.text = title;
			}
			if (m_getText != null)
			{
				m_getText.text = content;
			}
			if (m_freeGet != null)
			{
				m_freeGet.interactable = true;
			}
			gameObject.SetActive(true);
			TikTokAnalytics.EntryVisible(m_freeGet, m_freeGet != null && m_freeGet.gameObject.activeInHierarchy, placement, "claim_confirm");
		}

		public void Hide()
		{
			gameObject.SetActive(false);
		}

		private void OnFreeGetClick()
		{
			TikTokAnalytics.Track("rewarded_entry_click", new {placement=m_placement, entry_id="claim_confirm"});
			if (m_watching)
			{
				return;
			}
			MainSceneManager sceneManager = ApplicationManager.currentSceneManager as MainSceneManager;
			if (sceneManager == null)
			{
				Debug.LogWarning("[PopWin] MainSceneManager not found");
				return;
			}
			if (!ApplicationManager.canWatchRewardedVideo || !Game.Scene.MainScene.MainSceneManager.CanStartRewardPlacement(m_placement))
			{
				Debug.LogWarning("[PopWin] rewarded video unavailable");
				return;
			}
			m_watching = true;
			int requestId = ++m_requestId;
			Action grant = m_onRewarded;
			if (m_freeGet != null)
			{
				m_freeGet.interactable = false;
			}
			sceneManager.ShowRewarded(delegate(RewardedVideoEvent adEvent)
			{
				if (!isActiveAndEnabled || requestId != m_requestId || m_granted) return;
				switch (adEvent)
				{
				case RewardedVideoEvent.Rewarded:
					m_granted = true;
					if (grant != null)
					{
						grant();
					}
					ApplicationManager.SaveGameDatas();
					sceneManager.UpdateCurrencies();
					Hide();
					break;
				case RewardedVideoEvent.Closed:
				case RewardedVideoEvent.Failed:
					m_watching = false;
					if (m_freeGet != null)
					{
						m_freeGet.interactable = true;
					}
					break;
				}
			}, false, placement: m_placement);
		}
	}
}
