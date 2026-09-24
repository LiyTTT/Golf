using System.Collections.Generic;
using UnityEngine;

public class WorldElement : MonoBehaviour
{
	public enum WorldElementType
	{
		Fair = 0,
		Bunker = 1,
		Water = 2,
		Obstacle = 3,
		Green = 4,
		Hole = 5,
		Bird = 6
	}

	private static List<WorldElement> deactivatedElements = new List<WorldElement>();

	[SerializeField]
	private GameObject m_destructionFxPrefab;

	[SerializeField]
	private WorldElementType m_worldElementType;

	public WorldElementType worldElementType
	{
		get
		{
			return m_worldElementType;
		}
	}

	public bool isDestroyed { get; private set; }

	private void Start()
	{
		isDestroyed = false;
	}

	public float GetStartAngle()
	{
		switch (m_worldElementType)
		{
		case WorldElementType.Fair:
		case WorldElementType.Bunker:
		case WorldElementType.Green:
			return 0f - GetComponent<GreenMesh>().startAngle - 90f;
		case WorldElementType.Water:
			return 0f - GetComponent<WaterMesh>().startAngle - 90f;
		default:
			return 0f;
		}
	}

	public float GetEndAngle()
	{
		switch (m_worldElementType)
		{
		case WorldElementType.Fair:
		case WorldElementType.Bunker:
		case WorldElementType.Green:
			return 0f - GetComponent<GreenMesh>().startAngle - 90f - GetComponent<GreenMesh>().angle;
		case WorldElementType.Water:
			return 0f - GetComponent<WaterMesh>().startAngle - 90f - GetComponent<WaterMesh>().angle;
		default:
			return 0f;
		}
	}

	public float GetHeightAtAngle(float angle)
	{
		WorldElementType worldElementType = m_worldElementType;
		if (worldElementType == WorldElementType.Fair || worldElementType == WorldElementType.Bunker || worldElementType == WorldElementType.Green)
		{
			return GetComponent<GreenMesh>().GetHeight(-90f - angle);
		}
		return 0f;
	}

	public void Deactivate(Vector2 ballSpeed)
	{
		isDestroyed = true;
		if (m_destructionFxPrefab != null)
		{
			GameObject gameObject = Object.Instantiate(m_destructionFxPrefab, base.transform.position, base.transform.rotation);
			gameObject.transform.position += new Vector3(0f, 0f, 0.5f);
			if (Vector2.Dot(ballSpeed, base.transform.right) < 0f)
			{
				gameObject.transform.localScale = new Vector3(-1f, 1f, 1f);
			}
		}
		base.gameObject.SetActive(false);
		deactivatedElements.Add(this);
	}

	public void Reactivate()
	{
		base.gameObject.SetActive(true);
		isDestroyed = false;
	}

	public static void ReactivateALL()
	{
		for (int i = 0; i < deactivatedElements.Count; i++)
		{
			if (deactivatedElements[i] != null)
			{
				deactivatedElements[i].Reactivate();
			}
		}
		deactivatedElements.Clear();
	}
}
