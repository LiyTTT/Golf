using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
	public sealed class ProcessingPopup : AUIPopup
	{
		[SerializeField]
		private Text m_message;

		[SerializeField]
		private GameObject m_processIndicator;

		public string message
		{
			set
			{
				m_message.text = value;
			}
		}
	}
}
