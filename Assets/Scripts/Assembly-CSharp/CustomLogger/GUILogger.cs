using System.Collections.Generic;
using UnityEngine;

namespace CustomLogger
{
	[AddComponentMenu("Monitoring/GUI Logger")]
	[DefaultExecutionOrder(100)]
	public class GUILogger : MonoBehaviour
	{
		public enum Anchor
		{
			Top = 0,
			Bottom = 1
		}

		[SerializeField]
		private Anchor m_anchor;

		[SerializeField]
		private int m_historyLimit = 100;

		private Queue<string> m_logMessages = new Queue<string>();

		private bool m_expanded;

		private Vector2 m_scrollPosition = default(Vector2);

		private string m_lastMessage = string.Empty;

		private float m_height;

		private void OnEnable()
		{
			Application.logMessageReceived += HandleLogs;
		}

		private void OnDisable()
		{
			Application.logMessageReceived -= HandleLogs;
		}

		private void HandleLogs(string message, string trace, LogType type)
		{
			string text = "[" + type.ToString() + "] " + message;
			m_logMessages.Enqueue(text);
			if (m_logMessages.Count > m_historyLimit)
			{
				m_logMessages.Dequeue();
			}
			m_lastMessage = text;
		}
	}
}
