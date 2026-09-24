using System;
using UnityEngine;

namespace Game.Helpers
{
	public static class GeometryHelper
	{
		private static Vector2 m_rotateVectorBuffer = default(Vector2);

		public static Vector2 Rotate(Vector2 v, float theta)
		{
			float f = theta * ((float)Math.PI / 180f);
			float num = Mathf.Sin(f);
			float num2 = Mathf.Cos(f);
			float x = v.x;
			float y = v.y;
			m_rotateVectorBuffer.x = num2 * x - num * y;
			m_rotateVectorBuffer.y = num * x + num2 * y;
			return m_rotateVectorBuffer;
		}
	}
}
