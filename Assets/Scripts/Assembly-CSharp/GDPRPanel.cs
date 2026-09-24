using Game.InitScene;
using Game.UI;
using UnityEngine;

public class GDPRPanel : MonoBehaviour
{
	[SerializeField]
	private InitSceneManager m_initSceneManager;

	[SerializeField]
	private PushButton m_acceptButton;

	private void Start()
	{
		m_acceptButton.onClick += OnAcceptButtonPressed;
	}

	protected void OnDestroy()
	{
		m_acceptButton.onClick -= OnAcceptButtonPressed;
	}

	private void OnAcceptButtonPressed()
	{
		m_initSceneManager.OnGDPRAccepted();
	}
}
