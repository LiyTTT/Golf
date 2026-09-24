using System;
using UnityEngine;

namespace PurchasingManagement
{
	[Serializable]
	[CreateAssetMenu(fileName = "UnityPurchasingSettings", menuName = "Assets/UnityPurchasing/Settings", order = 0)]
	public class UnityPurchasingSettings : ScriptableObject
	{
		[SerializeField]
		private string m_androidProductName = string.Empty;

		[SerializeField]
		private string m_iosProductName = string.Empty;

		[SerializeField]
		private bool m_debugMode = true;

		public string androidProductName
		{
			get
			{
				return m_androidProductName;
			}
		}

		public string iosProductName
		{
			get
			{
				return m_iosProductName;
			}
		}

		public bool debug
		{
			get
			{
				return m_debugMode;
			}
		}
	}
}
