using UnityEngine;

namespace Game.Helpers
{
	public static class ColorHelper
	{
		public static float GetBrightness(Color color)
		{
			return Mathf.Sqrt(color.r * color.r * 0.241f + color.g * color.g * 0.691f + color.b * color.b * 0.068f);
		}

		public static float GetBrightness(Color32 color)
		{
			return Mathf.Sqrt((float)(color.r * color.r) * 0.241f + (float)(color.g * color.g) * 0.691f + (float)(color.b * color.b) * 0.068f) / 255f;
		}

		public static Color GetDominantColor(Texture2D texture)
		{
			int width = texture.width;
			int height = texture.height;
			int num = width * height;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			for (int i = 0; i < width; i++)
			{
				for (int j = 0; j < height; j++)
				{
					Color pixel = texture.GetPixel(i, j);
					num2 += pixel.r;
					num3 += pixel.g;
					num4 += pixel.b;
				}
			}
			return new Color(num2 / (float)num, num3 / (float)num, num4 / (float)num);
		}

		public static Color GetComplementaryColor(Color color)
		{
			return new Color(1f - color.r, 1f - color.g, 1f - color.b);
		}

		public static Color32 GetComplementaryColor(Color32 color)
		{
			return new Color(255 - color.r, 255 - color.g, 255 - color.b);
		}
	}
}
