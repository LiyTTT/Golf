using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game
{
	/// <summary>
	/// 统一使用 LBT 喜脉体，修复中文缺字（原 Mexe/Arial/Lato 无中文）。
	/// </summary>
	public static class ChineseFontBootstrap
	{
		private static Font s_font;

		private static bool s_hooked;

		public static Font Font
		{
			get
			{
				if (s_font == null)
				{
					s_font = Resources.Load<Font>("Fonts/XiMaiTi");
					if (s_font == null)
					{
						s_font = Resources.Load<Font>("Fonts/喜脉体");
					}
				}
				return s_font;
			}
		}

		public static void EnsureHooked()
		{
			if (s_hooked)
			{
				return;
			}
			s_hooked = true;
			SceneManager.sceneLoaded += OnSceneLoaded;
			ApplyToAllTexts();
		}

		private static void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode)
		{
			ApplyToAllTexts();
		}

		public static void ApplyToAllTexts()
		{
			Font font = Font;
			if (font == null)
			{
				Debug.LogWarning("[ChineseFontBootstrap] 未找到 Resources/Fonts/XiMaiTi");
				return;
			}
			Text[] texts = Object.FindObjectsOfType<Text>(true);
			for (int i = 0; i < texts.Length; i++)
			{
				Text text = texts[i];
				if (text == null)
				{
					continue;
				}
				text.font = font;
				// 喜脉体行高约 1.28×字号，原 Mexe 紧框 + Truncate 会整行裁没（升级按钮标题等）
				if (text.verticalOverflow == VerticalWrapMode.Truncate)
				{
					text.verticalOverflow = VerticalWrapMode.Overflow;
				}
			}
		}
	}
}
