using UnityEngine;

namespace Monitoring
{
	[AddComponentMenu("Monitoring/Fps Counter")]
	public class FpsCounter : MonoBehaviour
	{
		public enum Anchor
		{
			TopLeft = 0,
			TopCenter = 1,
			TopRight = 2,
			BottomLeft = 3,
			BottomRight = 4
		}

		private int m_fps;

		private int m_fpsCounter;

		private float m_timer;

		[SerializeField]
		private Anchor m_anchor;

		private int m_boxHeight = 30;

		private int m_boxWidth = 85;

		private void Awake()
		{
			base.enabled = false;
		}

		private void Update()
		{
			m_fpsCounter++;
			m_timer += Time.deltaTime;
			if (m_timer >= 1f)
			{
				m_timer = 0f;
				m_fps = m_fpsCounter;
				m_fpsCounter = 0;
			}
		}

		private void OnGUI()
		{
			Rect position;
			switch (m_anchor)
			{
			case Anchor.BottomLeft:
				position = new Rect(0f, Screen.height - m_boxHeight, m_boxWidth, m_boxHeight);
				break;
			case Anchor.BottomRight:
				position = new Rect(Screen.width - m_boxWidth, Screen.height - m_boxHeight, m_boxWidth, m_boxHeight);
				break;
			case Anchor.TopLeft:
				position = new Rect(0f, 0f, m_boxWidth, m_boxHeight);
				break;
			case Anchor.TopCenter:
				position = new Rect((float)(Screen.width / 2) - (float)m_boxWidth / 2f, 0f, m_boxWidth, m_boxHeight);
				break;
			case Anchor.TopRight:
				position = new Rect(Screen.width - m_boxWidth, 0f, m_boxHeight, m_boxHeight);
				break;
			default:
				position = default(Rect);
				break;
			}
			GUI.skin.label.fontSize = 18;
			GUI.skin.label.alignment = TextAnchor.MiddleCenter;
			GUI.Box(position, string.Empty);
			GUI.Label(position, "FPS: " + m_fps);
		}
	}
}
