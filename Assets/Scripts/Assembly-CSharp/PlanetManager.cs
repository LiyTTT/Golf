using System;
using System.Collections;
using System.Collections.Generic;
using Game;
using UnityEngine;

public class PlanetManager : MonoBehaviour
{
	private enum ObstacleType
	{
		None = -1,
		Bunker = 0,
		Hill = 1,
		Water = 2,
		Houses = 3,
		Rocks = 4,
		PineTree = 5,
		Tree = 6,
		Boat = 7
	}

	[Serializable]
	private class Paralax
	{
		public Transform transform;

		public float speed;
	}

	[SerializeField]
	private GameConfig m_config;

	[SerializeField]
	private float m_startDist = 30f;

	[SerializeField]
	private float m_firstGreenOffset = 30f;

	[SerializeField]
	private float m_greenPercentage = 0.2f;

	[SerializeField]
	private float m_greenLenght = 5f;

	[SerializeField]
	private float m_bunkerLenght = 5f;

	[SerializeField]
	private float m_hillLenght = 5f;

	[SerializeField]
	private float m_waterLenght = 5f;

	[SerializeField]
	private float m_minDistBeweenElements = 5f;

	[SerializeField]
	private PlanetMesh m_planet;

	[SerializeField]
	private GreenMesh m_greenPrefab;

	[SerializeField]
	private Transform m_greenParent;

	[SerializeField]
	private WaterMesh m_waterPrefab;

	[SerializeField]
	private Transform m_waterParent;

	[SerializeField]
	private GreenMesh m_bunkerPrefab;

	[SerializeField]
	private Transform m_bunkerParent;

	[SerializeField]
	private GreenMesh m_hillPrefab;

	[SerializeField]
	private GreenMesh m_greenBorderPrefab;

	[SerializeField]
	private Transform m_hillParent;

	[Header("Obstacles")]
	[SerializeField]
	private Transform m_obstaclesParent;

	[SerializeField]
	private GameObject m_treePrefab;

	[SerializeField]
	private GameObject m_pineTreePrefab;

	[SerializeField]
	private GameObject m_boatPrefab;

	[SerializeField]
	private GameObject[] m_rocksPrefabs;

	[SerializeField]
	private GameObject[] m_housesPrefabs;

	[SerializeField]
	private bool easyPlanet;

	[Header("Decorations")]
	[SerializeField]
	private float m_minDist = 1f;

	[SerializeField]
	private float m_maxDist = 2f;

	[SerializeField]
	private float m_innerGrassDist;

	[SerializeField]
	private float m_innerGrassDist2;

	[SerializeField]
	private float m_outerGrassDist;

	[SerializeField]
	private float m_topGrassDist;

	[SerializeField]
	private float m_cloudDist1;

	[SerializeField]
	private float m_cloudDist2;

	[SerializeField]
	private float m_birdsHeight;

	[SerializeField]
	private Transform m_decorationParent;

	[SerializeField]
	private Transform m_cloudsParent;

	[SerializeField]
	private Transform m_birdsParent;

	[SerializeField]
	private GameObject m_innerGrassPrefab;

	[SerializeField]
	private GameObject[] m_outerGrassPrefabs;

	[SerializeField]
	private GameObject[] m_topGrassPrefabs;

	[SerializeField]
	private GameObject m_CloudPrefab1;

	[SerializeField]
	private GameObject m_CloudPrefab2;

	[SerializeField]
	private GameObject[] m_birdsPrefabs;

	[SerializeField]
	private float m_cloudsRotationSpeed = 0.1f;

	[SerializeField]
	private float m_birdsRotationSpeed = 0.1f;

	[SerializeField]
	private List<WorldElement> m_worldElements = new List<WorldElement>();

	[SerializeField]
	private Material m_seaSparklesMaterial;

	[SerializeField]
	private GameObject m_greenColliderParent;

	[SerializeField]
	private GameObject m_hillColliderParent;

	[SerializeField]
	private Collider2D m_planetCollider;

	[SerializeField]
	private Collider2D m_hillCollider;

	private Collider2D[] m_greenColliders;

	private Collider2D[] m_hillColliders;

	[SerializeField]
	private Paralax[] m_paralax;

	public float endRadius
	{
		get
		{
			return m_planet.endRadius;
		}
	}

	public Transform decorationParent
	{
		get
		{
			return m_decorationParent;
		}
	}

	private void Start()
	{
		m_hillColliders = m_hillColliderParent.GetComponentsInChildren<Collider2D>();
		m_greenColliders = m_greenColliderParent.GetComponentsInChildren<Collider2D>();
	}

	private void Update()
	{
		m_cloudsParent.Rotate(0f, 0f, m_cloudsRotationSpeed * Time.deltaTime);
		m_birdsParent.Rotate(0f, 0f, m_birdsRotationSpeed * Time.deltaTime);
		if (m_seaSparklesMaterial != null)
		{
			m_seaSparklesMaterial.mainTextureOffset += Vector2.up * Time.deltaTime * 0.1f;
		}
	}

	public void UpdateParalax(float angle)
	{
		for (int i = 0; i < m_paralax.Length; i++)
		{
			m_paralax[i].transform.eulerAngles = new Vector3(0f, 0f, angle * m_paralax[i].speed);
		}
	}

	public IEnumerator EnableColliders(PhysicsMaterial2D m_bounceMaterial, PhysicsMaterial2D m_greenMaterial)
	{
		m_planetCollider.sharedMaterial = m_bounceMaterial;
		m_hillCollider.sharedMaterial = m_bounceMaterial;
		int collidersPerFrame = m_greenColliders.Length / 30;
		int i = 0;
		while (i < m_greenColliders.Length)
		{
			m_greenColliders[i].sharedMaterial = m_greenMaterial;
			i++;
			if (i % collidersPerFrame == collidersPerFrame - 1)
			{
				yield return null;
			}
		}
		collidersPerFrame = m_hillColliders.Length / 30;
		i = 0;
		while (i < m_hillColliders.Length)
		{
			m_hillColliders[i].sharedMaterial = m_bounceMaterial;
			i++;
			if (i % collidersPerFrame == collidersPerFrame - 1)
			{
				yield return null;
			}
		}
		yield return false;
	}

	public void PlaceDecorations()
	{
		if (m_worldElements == null || m_worldElements.Count == 0)
		{
			Debug.LogWarning("PlanetManager.PlaceDecorations skipped: no world elements");
			return;
		}
		float num = m_planet.endRadius * 2f * (float)Math.PI;
		float num2 = UnityEngine.Random.Range(m_minDist, m_maxDist);
		int num3 = 0;
		float startAngle = m_worldElements[num3].GetStartAngle();
		float endAngle = m_worldElements[num3].GetEndAngle();
		while (num2 < num)
		{
			num2 += UnityEngine.Random.Range(m_minDist, m_maxDist);
			float num4 = (0f - num2) / num * 360f;
			bool flag = true;
			float num5 = 0f;
			if (num4 < endAngle && num3 < m_worldElements.Count - 1)
			{
				num3++;
				startAngle = m_worldElements[num3].GetStartAngle();
				endAngle = m_worldElements[num3].GetEndAngle();
			}
			if (num4 < startAngle && num4 > endAngle)
			{
				if (m_worldElements[num3].worldElementType != WorldElement.WorldElementType.Fair && m_worldElements[num3].worldElementType != WorldElement.WorldElementType.Green)
				{
					flag = false;
				}
				else
				{
					num5 = m_worldElements[num3].GetHeightAtAngle(num4);
				}
			}
			if (flag)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(m_innerGrassPrefab);
				gameObject.transform.parent = m_decorationParent;
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localEulerAngles = new Vector3(0f, 0f, num4);
				gameObject.transform.GetChild(0).localPosition = new Vector3(0f, m_planet.endRadius + m_innerGrassDist + num5 + UnityEngine.Random.Range(-0.1f, 1f), -0.1f);
			}
		}
		num2 = UnityEngine.Random.Range(m_minDist, m_maxDist);
		while (num2 < num)
		{
			num2 += UnityEngine.Random.Range(m_minDist, m_maxDist);
			float z = (0f - num2) / num * 360f;
			GameObject gameObject2 = UnityEngine.Object.Instantiate(m_innerGrassPrefab);
			gameObject2.transform.parent = m_decorationParent;
			gameObject2.transform.localPosition = Vector3.zero;
			gameObject2.transform.localEulerAngles = new Vector3(0f, 0f, z);
			gameObject2.transform.GetChild(0).localPosition = new Vector3(0f, m_planet.endRadius + m_innerGrassDist2 + UnityEngine.Random.Range(-1f, 1f), -0.1f);
		}
		num2 = 0f;
		while (num2 < num)
		{
			num2 += UnityEngine.Random.Range(5f, 20f);
			float z2 = (0f - num2) / num * 360f;
			GameObject gameObject3 = UnityEngine.Object.Instantiate(m_CloudPrefab1);
			gameObject3.transform.parent = m_cloudsParent;
			gameObject3.transform.localPosition = Vector3.zero;
			gameObject3.transform.localEulerAngles = new Vector3(0f, 0f, z2);
			gameObject3.transform.GetChild(0).localPosition = new Vector3(0f, m_planet.endRadius + m_cloudDist1 + UnityEngine.Random.Range(-1f, 1f), -0.1f);
			gameObject3.transform.GetChild(0).localScale = Vector3.one * UnityEngine.Random.Range(1f, 2f);
		}
		num2 = 0f;
		while (num2 < num)
		{
			num2 += UnityEngine.Random.Range(50f, 100f);
			float z3 = (0f - num2) / num * 360f;
			GameObject gameObject4 = UnityEngine.Object.Instantiate(m_CloudPrefab2);
			gameObject4.transform.parent = m_cloudsParent;
			gameObject4.transform.localPosition = Vector3.zero;
			gameObject4.transform.localEulerAngles = new Vector3(0f, 0f, z3);
			gameObject4.transform.GetChild(0).localPosition = new Vector3(0f, m_planet.endRadius + m_cloudDist2 + UnityEngine.Random.Range(-1f, 1f), -0.1f);
			gameObject4.transform.GetChild(0).localScale = Vector3.one * UnityEngine.Random.Range(1f, 2f);
		}
		num3 = 0;
		startAngle = m_worldElements[num3].GetStartAngle();
		endAngle = m_worldElements[num3].GetEndAngle();
		num2 = UnityEngine.Random.Range(m_minDist, m_maxDist);
		while (num2 < num - 8f)
		{
			num2 += UnityEngine.Random.Range(m_minDist, m_maxDist);
			float num6 = (0f - num2) / num * 360f;
			bool flag2 = true;
			float num7 = 0f;
			if (num6 < endAngle && num3 < m_worldElements.Count - 1)
			{
				num3++;
				startAngle = m_worldElements[num3].GetStartAngle();
				endAngle = m_worldElements[num3].GetEndAngle();
			}
			if (num6 < startAngle && num6 > endAngle)
			{
				if (m_worldElements[num3].worldElementType != WorldElement.WorldElementType.Fair)
				{
					flag2 = false;
				}
				else
				{
					num7 = m_worldElements[num3].GetHeightAtAngle(num6);
				}
			}
			if (flag2 && m_outerGrassPrefabs != null && m_outerGrassPrefabs.Length > 0)
			{
				GameObject gameObject5 = UnityEngine.Object.Instantiate(m_outerGrassPrefabs[UnityEngine.Random.Range(0, m_outerGrassPrefabs.Length)]);
				gameObject5.transform.parent = m_decorationParent;
				gameObject5.transform.localPosition = Vector3.zero;
				gameObject5.transform.localEulerAngles = new Vector3(0f, 0f, num6);
				gameObject5.transform.GetChild(0).localPosition = new Vector3(0f, m_planet.endRadius + m_outerGrassDist + num7, -0.1f);
			}
		}
		num3 = 0;
		startAngle = m_worldElements[num3].GetStartAngle();
		endAngle = m_worldElements[num3].GetEndAngle();
		num2 = UnityEngine.Random.Range(m_minDist, m_maxDist);
		while (num2 < num - 8f)
		{
			num2 += UnityEngine.Random.Range(m_minDist, m_maxDist);
			float num8 = (0f - num2) / num * 360f;
			bool flag3 = true;
			float num9 = 0f;
			if (num8 < endAngle && num3 < m_worldElements.Count - 1)
			{
				num3++;
				startAngle = m_worldElements[num3].GetStartAngle();
				endAngle = m_worldElements[num3].GetEndAngle();
			}
			if (num8 < startAngle && num8 > endAngle)
			{
				if (m_worldElements[num3].worldElementType != WorldElement.WorldElementType.Fair)
				{
					flag3 = false;
				}
				else
				{
					num9 = m_worldElements[num3].GetHeightAtAngle(num8);
				}
			}
			if (flag3 && m_topGrassPrefabs != null && m_topGrassPrefabs.Length > 0)
			{
				GameObject gameObject6 = UnityEngine.Object.Instantiate(m_topGrassPrefabs[UnityEngine.Random.Range(0, m_topGrassPrefabs.Length)]);
				gameObject6.transform.parent = m_decorationParent;
				gameObject6.transform.localPosition = Vector3.zero;
				gameObject6.transform.localEulerAngles = new Vector3(0f, 0f, num8);
				gameObject6.transform.GetChild(0).localPosition = new Vector3(0f, m_planet.endRadius + m_topGrassDist + num9, -0.1f);
			}
		}
		num2 = 0f;
		while (num2 < num && m_birdsPrefabs != null && m_birdsPrefabs.Length > 0)
		{
			num2 += UnityEngine.Random.Range(40f, 50f);
			float z4 = (0f - num2) / num * 360f;
			GameObject gameObject7 = UnityEngine.Object.Instantiate(m_birdsPrefabs[UnityEngine.Random.Range(0, m_birdsPrefabs.Length)]);
			gameObject7.transform.parent = m_birdsParent;
			gameObject7.transform.localPosition = Vector3.zero;
			gameObject7.transform.localEulerAngles = new Vector3(0f, 0f, z4);
			gameObject7.transform.GetChild(0).localPosition = new Vector3(0f, m_planet.endRadius + m_birdsHeight + UnityEngine.Random.Range(-5f, 5f), 0f);
			gameObject7.transform.GetChild(0).localScale *= UnityEngine.Random.Range(0.9f, 1.1f);
		}
	}
}
