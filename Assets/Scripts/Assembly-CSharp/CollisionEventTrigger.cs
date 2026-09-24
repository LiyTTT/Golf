using System;
using UnityEngine;
using UnityEngine.Events;

[AddComponentMenu("Event/Collision Event Trigger")]
public class CollisionEventTrigger : MonoBehaviour
{
	[Serializable]
	public class CollisionEvent : UnityEvent<Collision>
	{
	}

	[Serializable]
	public class CollisionEvent2D : UnityEvent<Collision2D>
	{
	}

	[Serializable]
	public class ColliderEvent : UnityEvent<Collider>
	{
	}

	[Serializable]
	public class ColliderEvent2D : UnityEvent<Collider2D>
	{
	}

	[SerializeField]
	private CollisionEvent onCollisionEnter;

	[SerializeField]
	private CollisionEvent onCollisionStay;

	[SerializeField]
	private CollisionEvent onCollisionExit;

	[SerializeField]
	private ColliderEvent onTriggerEnter;

	[SerializeField]
	private ColliderEvent onTriggerStay;

	[SerializeField]
	private ColliderEvent onTriggerExit;

	[SerializeField]
	private CollisionEvent2D onCollisionEnter2D;

	[SerializeField]
	private CollisionEvent2D onCollisionStay2D;

	[SerializeField]
	private CollisionEvent2D onCollisionExit2D;

	[SerializeField]
	private ColliderEvent2D onTriggerEnter2D;

	[SerializeField]
	private ColliderEvent2D onTriggerStay2D;

	[SerializeField]
	private ColliderEvent2D onTriggerExit2D;

	[SerializeField]
	[HideInInspector]
	private int showedEventsMask;

	public void OnCollisionEnter(Collision collision)
	{
		onCollisionEnter.Invoke(collision);
	}

	public void OnCollisionStay(Collision collision)
	{
		onCollisionStay.Invoke(collision);
	}

	public void OnCollisionExit(Collision collision)
	{
		onCollisionExit.Invoke(collision);
	}

	public void OnTriggerEnter(Collider other)
	{
		onTriggerEnter.Invoke(other);
	}

	public void OnTriggerStay(Collider other)
	{
		onTriggerStay.Invoke(other);
	}

	public void OnTriggerExit(Collider other)
	{
		onTriggerExit.Invoke(other);
	}

	public void OnCollisionEnter2D(Collision2D collision)
	{
		onCollisionEnter2D.Invoke(collision);
	}

	public void OnCollisionStay2D(Collision2D collision)
	{
		onCollisionStay2D.Invoke(collision);
	}

	public void OnCollisionExit2D(Collision2D collision)
	{
		onCollisionExit2D.Invoke(collision);
	}

	public void OnTriggerEnter2D(Collider2D other)
	{
		onTriggerEnter2D.Invoke(other);
	}

	public void OnTriggerStay2D(Collider2D other)
	{
		onTriggerStay2D.Invoke(other);
	}

	public void OnTriggerExit2D(Collider2D other)
	{
		onTriggerExit2D.Invoke(other);
	}
}
