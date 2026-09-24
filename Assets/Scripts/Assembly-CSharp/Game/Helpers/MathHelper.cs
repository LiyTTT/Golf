namespace Game.Helpers
{
	public static class MathHelper
	{
		public static float MapBetween(float value, float valueMin, float valueMax, float resultMin, float resultMax)
		{
			return (resultMax - resultMin) / (valueMax - valueMin) * (value - valueMax) + resultMax;
		}
	}
}
