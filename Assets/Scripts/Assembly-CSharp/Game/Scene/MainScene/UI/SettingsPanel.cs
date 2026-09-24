using Game.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scene.MainScene.UI
{
	public class SettingsPanel : AUIPanel
	{
		[SerializeField]
		private GameManager m_gameManager;

		[SerializeField]
		private UISettingsButton m_enableSoundButton;

		[SerializeField]
		private UISettingsButton m_enableVibrationButton;

		[SerializeField]
		private PushButton m_restorePurchaseButton;

		[SerializeField]
		private PushButton m_vipSubscriptionButton;

		[SerializeField]
		private PushButton m_termsOfUsesButton;

		[SerializeField]
		private PushButton m_subscriptionTermsButton;

		[SerializeField]
		private Toggle[] m_daytimeToggles;

		[SerializeField]
		private GameObject m_themePickerDeactivator;

		private void Start()
		{
			HideExtraSettingsControls();
			m_enableSoundButton.GetComponent<PushButton>().onClick += OnEnableSoundClick;
			m_enableSoundButton.SetState(ApplicationManager.datas.isSoundActive);
		}

		private void OnEnable()
		{
			HideExtraSettingsControls();
		}

		private void HideExtraSettingsControls()
		{
			SetInactive(m_enableVibrationButton != null ? m_enableVibrationButton.gameObject : null);
			SetInactive(m_restorePurchaseButton != null ? m_restorePurchaseButton.gameObject : null);
			SetInactive(m_vipSubscriptionButton != null ? m_vipSubscriptionButton.gameObject : null);
			SetInactive(m_termsOfUsesButton != null ? m_termsOfUsesButton.gameObject : null);
			SetInactive(m_subscriptionTermsButton != null ? m_subscriptionTermsButton.gameObject : null);

			if (m_themePickerDeactivator != null && m_themePickerDeactivator.transform.parent != null)
			{
				m_themePickerDeactivator.transform.parent.gameObject.SetActive(false);
			}
			else if (m_daytimeToggles != null)
			{
				for (int i = 0; i < m_daytimeToggles.Length; i++)
				{
					if (m_daytimeToggles[i] != null)
					{
						m_daytimeToggles[i].gameObject.SetActive(false);
					}
				}
			}
		}

		private static void SetInactive(GameObject go)
		{
			if (go != null)
			{
				go.SetActive(false);
			}
		}

		protected override void OnDisable()
		{
			ApplicationManager.SaveGameDatas();
			base.OnDisable();
		}

		protected override void OnDestroy()
		{
			if (m_enableSoundButton != null)
			{
				m_enableSoundButton.GetComponent<PushButton>().onClick -= OnEnableSoundClick;
			}
			base.OnDestroy();
		}

		private void OnEnableSoundClick()
		{
			ApplicationManager.datas.isSoundActive = !ApplicationManager.datas.isSoundActive;
			m_enableSoundButton.SetState(ApplicationManager.datas.isSoundActive);
		}
	}
}
