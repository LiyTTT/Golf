using UnityEngine;
using UnityEngine.EventSystems;

public class EasyHyperText : MonoBehaviour
{
	private enum HyperTextMode
	{
		UI = 0,
		GameObject = 1
	}

	[SerializeField]
	private HyperTextMode Mode;

	[SerializeField]
	private string hyperlinkString = "http://www.google.com";

	private void Start()
	{
		if (Mode == HyperTextMode.UI)
		{
			if (GetComponent<EventTrigger>() == null)
			{
				Debug.LogWarning("An Event Trigger Is Required For 'HyperText' Script To Run!\nAn Event Trigger Has Been Added For You.");
				base.gameObject.AddComponent<EventTrigger>();
			}
			EventTrigger component = GetComponent<EventTrigger>();
			EventTrigger.Entry entry = new EventTrigger.Entry();
			entry.eventID = EventTriggerType.PointerClick;
			entry.callback.AddListener((BaseEventData data) =>
			{
				OnPointerClickDelegate((PointerEventData)data);
			});
			component.triggers.Add(entry);
		}
		else if (GetComponent<Collider>() == null)
		{
			base.gameObject.AddComponent<MeshCollider>();
		}
	}

	private void OnMouseDown()
	{
		if (Mode == HyperTextMode.GameObject)
		{
			Hyperlink(hyperlinkString);
		}
	}

	private void OnPointerClickDelegate(PointerEventData data)
	{
		Hyperlink(hyperlinkString);
	}

	private void Hyperlink(string link)
	{
		Application.OpenURL(link);
	}
}
