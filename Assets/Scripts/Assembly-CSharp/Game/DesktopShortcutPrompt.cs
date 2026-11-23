using System;
using LBT.AdFrame;
using UnityEngine;

namespace Game
{
	/// <summary>
	/// 每 3~6 轮游戏弹出一次「添加桌面」HUD；弹出后重置轮数统计。
	/// </summary>
	public static class DesktopShortcutPrompt
	{
		private const string RoundsKey = "go_desktop_prompt_rounds";

		private const string ThresholdKey = "go_desktop_prompt_threshold";

		/// <summary>
		/// 完成一轮后调用。若达到阈值则重置统计并执行 onShouldShow。
		/// </summary>
		public static void OnRoundCompleted(Action onShouldShow)
		{
			int rounds = PlayerPrefs.GetInt(RoundsKey, 0) + 1;
			int threshold = PlayerPrefs.GetInt(ThresholdKey, 0);
			if (threshold < 3 || threshold > 6)
			{
				threshold = UnityEngine.Random.Range(3, 7);
			}

			Debug.Log($"[DesktopShortcutPrompt] rounds={rounds}/{threshold}");

			if (rounds < threshold)
			{
				PlayerPrefs.SetInt(RoundsKey, rounds);
				PlayerPrefs.SetInt(ThresholdKey, threshold);
				PlayerPrefs.Save();
				return;
			}

			// 达到阈值：先刷新统计，再弹窗
			PlayerPrefs.SetInt(RoundsKey, 0);
			PlayerPrefs.SetInt(ThresholdKey, UnityEngine.Random.Range(3, 7));
			PlayerPrefs.Save();

			if (onShouldShow != null)
			{
				onShouldShow();
			}
		}

		/// <summary>
		/// 展示添加桌面 HUD，同时播原生插屏；确认则调用 SDK AddShortcut。
		/// </summary>
		public static void ShowPrompt()
		{
			void ShowHudAndAd()
			{
				// 弹窗出现时播插屏（原生）
				AdsManager.ShowNative(NativeType.Other);

				HUDMessage message = new HUDMessage("添加桌面", "添加桌面后能方便快速游玩此游戏并能防止游戏进度丢失")
				{
					BtnShow = true,
					MiddleBtnShow = false,
					CloseBtnEnable = false,
					CloseEnable = true,
					ConfirmText = "添加桌面",
					CancelText = "取消",
					ConfirmVideo = false,
					Scale = Scale.Middle,
					CloseOnConfirm = true,
					CloseOnCancel = true,
					ConfirmAction = delegate
					{
						if (AdMgr.Instance != null)
						{
							AdMgr.Instance.AddShortcut();
						}
					},
					CancelAction = null
				};
				HUDMgr.ShowHUD(message);
			}

			if (AdMgr.Instance == null || AdMgr.CurSdk == null)
			{
				ShowHudAndAd();
				return;
			}

			AdMgr.Instance.CheckShortcut(delegate(bool alreadyAdded)
			{
				if (alreadyAdded)
				{
					Debug.Log("[DesktopShortcutPrompt] 已添加桌面，跳过弹窗");
					return;
				}
				ShowHudAndAd();
			});
		}
	}
}
