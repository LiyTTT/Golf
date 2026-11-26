using Game.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Game.Scene.MainScene.UI
{
	public class SettingsPanel : AUIPanel
	{
		private static readonly DaytimeMaterial.DayTime[] ThemeChoices =
		{
			DaytimeMaterial.DayTime.Day,
			DaytimeMaterial.DayTime.Night,
			DaytimeMaterial.DayTime.SunSet
		};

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

		private PushButton m_vibrationButton;
		private UnityAction<bool>[] m_themeListeners;
		private bool m_initialized;

		private void Start()
		{
			m_enableSoundButton.GetComponent<PushButton>().onClick += OnEnableSoundClick;
			if (m_enableVibrationButton != null)
			{
				m_vibrationButton = m_enableVibrationButton.GetComponent<PushButton>();
				m_vibrationButton.onClick += OnEnableVibrationClick;
			}
			BindThemeToggles();
			m_initialized = true;
			RefreshSettingsControls();
		}

		private void OnEnable()
		{
			SetInactive(m_restorePurchaseButton != null ? m_restorePurchaseButton.gameObject : null);
			SetInactive(m_vipSubscriptionButton != null ? m_vipSubscriptionButton.gameObject : null);
			SetInactive(m_termsOfUsesButton != null ? m_termsOfUsesButton.gameObject : null);
			SetInactive(m_subscriptionTermsButton != null ? m_subscriptionTermsButton.gameObject : null);
			if (m_initialized)
			{
				RefreshSettingsControls();
			}
		}

		private void BindThemeToggles()
		{
			if (m_daytimeToggles == null)
			{
				return;
			}
			int count = Mathf.Min(m_daytimeToggles.Length, ThemeChoices.Length);
			m_themeListeners = new UnityAction<bool>[count];
			for (int i = 0; i < count; i++)
			{
				Toggle toggle = m_daytimeToggles[i];
				if (toggle == null)
				{
					continue;
				}
				DaytimeMaterial.DayTime theme = ThemeChoices[i];
				UnityAction<bool> listener = isOn => OnThemeChanged(isOn, theme);
				m_themeListeners[i] = listener;
				toggle.onValueChanged.AddListener(listener);
			}
		}

		private void RefreshSettingsControls()
		{
			m_enableSoundButton.SetState(ApplicationManager.datas.isSoundActive);
			if (m_enableVibrationButton != null)
			{
				m_enableVibrationButton.gameObject.SetActive(HapticFeedback.IsSupported);
				if (HapticFeedback.IsSupported)
				{
					m_enableVibrationButton.SetState(ApplicationManager.datas.isVibrationActive);
				}
			}

			bool showThemes = m_gameManager != null && m_gameManager.CanChangeDayTime;
			if (m_themePickerDeactivator != null && m_themePickerDeactivator.transform.parent != null)
			{
				m_themePickerDeactivator.transform.parent.gameObject.SetActive(showThemes);
			}
			if (m_daytimeToggles == null)
			{
				return;
			}
			for (int i = 0; i < m_daytimeToggles.Length; i++)
			{
				Toggle toggle = m_daytimeToggles[i];
				if (toggle != null)
				{
					toggle.gameObject.SetActive(showThemes && i < ThemeChoices.Length);
				}
			}
			if (showThemes)
			{
				int index = System.Array.IndexOf(ThemeChoices, m_gameManager.CurrentDayTime);
				if (index >= 0 && index < m_daytimeToggles.Length && m_daytimeToggles[index] != null)
				{
					m_daytimeToggles[index].SetIsOnWithoutNotify(true);
				}
			}
		}

		private void OnThemeChanged(bool isOn, DaytimeMaterial.DayTime theme)
		{
			if (isOn && m_gameManager != null)
			{
				m_gameManager.ChangeDayTime(theme);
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
			if (m_vibrationButton != null)
			{
				m_vibrationButton.onClick -= OnEnableVibrationClick;
			}
			if (m_themeListeners != null)
			{
				for (int i = 0; i < m_themeListeners.Length; i++)
				{
					if (m_themeListeners[i] != null && m_daytimeToggles[i] != null)
					{
						m_daytimeToggles[i].onValueChanged.RemoveListener(m_themeListeners[i]);
					}
				}
			}
			base.OnDestroy();
		}

		private void OnEnableSoundClick()
		{
			ApplicationManager.datas.isSoundActive = !ApplicationManager.datas.isSoundActive;
			m_enableSoundButton.SetState(ApplicationManager.datas.isSoundActive);
		}

		private void OnEnableVibrationClick()
		{
			bool enabled = !ApplicationManager.datas.isVibrationActive;
			ApplicationManager.datas.isVibrationActive = enabled;
			m_enableVibrationButton.SetState(enabled);
			if (enabled)
			{
				HapticFeedback.DoHaptic(HapticFeedback.HapticForce.Light);
			}
		}
	}
}
