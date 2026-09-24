using UnityEngine;

public class DebugElements : MonoBehaviour
{
	[SerializeField]
	private GameObject[] m_debugObjectsToDeactivate;

	[SerializeField]
	private GameObject[] m_captureObjectsToDeactivate;

	private void Start()
	{
		for (int i = 0; i < m_captureObjectsToDeactivate.Length; i++)
		{
			m_captureObjectsToDeactivate[i].SetActive(false);
		}
		for (int j = 0; j < m_debugObjectsToDeactivate.Length; j++)
		{
			m_debugObjectsToDeactivate[j].SetActive(false);
		}
	}

	private void Update()
	{
	}
}
