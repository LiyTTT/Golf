using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Event/Collision Event Dispatch")]
public class CollisionEventDispatch : MonoBehaviour
{
	[SerializeField]
	private List<GameObject> listeners;

	public void OnCollisionEnter(Collision collision)
	{
		foreach (GameObject listener in listeners)
		{
			listener.SendMessageUpwards("OnCollisionEnter", collision, SendMessageOptions.DontRequireReceiver);
		}
	}

	public void OnCollisionStay(Collision collision)
	{
		foreach (GameObject listener in listeners)
		{
			listener.SendMessageUpwards("OnCollisionStay", collision, SendMessageOptions.DontRequireReceiver);
		}
	}

	public void OnCollisionExit(Collision collision)
	{
		foreach (GameObject listener in listeners)
		{
			listener.SendMessageUpwards("OnCollisionExit", collision, SendMessageOptions.DontRequireReceiver);
		}
	}

	public void OnTriggerEnter(Collider other)
	{
		foreach (GameObject listener in listeners)
		{
			listener.SendMessageUpwards("OnTriggerEnter", other, SendMessageOptions.DontRequireReceiver);
		}
	}

	public void OnTriggerStay(Collider other)
	{
		foreach (GameObject listener in listeners)
		{
			listener.SendMessageUpwards("OnTriggerStay", other, SendMessageOptions.DontRequireReceiver);
		}
	}

	public void OnTriggerExit(Collider other)
	{
		foreach (GameObject listener in listeners)
		{
			listener.SendMessageUpwards("OnTriggerExit", other, SendMessageOptions.DontRequireReceiver);
		}
	}

	public void OnCollisionEnter2D(Collision2D collision)
	{
		foreach (GameObject listener in listeners)
		{
			listener.SendMessageUpwards("OnCollisionEnter2D", collision, SendMessageOptions.DontRequireReceiver);
		}
	}

	public void OnCollisionStay2D(Collision2D collision)
	{
		foreach (GameObject listener in listeners)
		{
			listener.SendMessageUpwards("OnCollisionStay2D", collision, SendMessageOptions.DontRequireReceiver);
		}
	}

	public void OnCollisionExit2D(Collision2D collision)
	{
		foreach (GameObject listener in listeners)
		{
			listener.SendMessageUpwards("OnCollisionExit2D", collision, SendMessageOptions.DontRequireReceiver);
		}
	}

	public void OnTriggerEnter2D(Collider2D other)
	{
		foreach (GameObject listener in listeners)
		{
			listener.SendMessageUpwards("OnTriggerEnter2D", other, SendMessageOptions.DontRequireReceiver);
		}
	}

	public void OnTriggerStay2D(Collider2D other)
	{
		foreach (GameObject listener in listeners)
		{
			listener.SendMessageUpwards("OnTriggerStay2D", other, SendMessageOptions.DontRequireReceiver);
		}
	}

	public void OnTriggerExit2D(Collider2D other)
	{
		foreach (GameObject listener in listeners)
		{
			listener.SendMessageUpwards("OnTriggerExit2D", other, SendMessageOptions.DontRequireReceiver);
		}
	}
}
