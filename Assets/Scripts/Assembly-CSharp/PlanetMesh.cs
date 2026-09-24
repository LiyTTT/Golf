using System;
using UnityEngine;

public class PlanetMesh : MonoBehaviour
{
	public int precision = 60;

	public float startAngle;

	public float angle = 0.1f;

	public float startRadius;

	public float endRadius = 1000f;

	[SerializeField]
	private MeshFilter m_meshFilter;

	private void Reset()
	{
		Mesh mesh = new Mesh();
		mesh.name = base.gameObject.name;
		m_meshFilter.sharedMesh = mesh;
	}

	private void OnValidate()
	{
#if UNITY_EDITOR
		if (UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode)
		{
			return;
		}
#endif
		GenerateMesh();
	}

	private void Start()
	{
		GenerateMesh();
	}

	public void GenerateMesh()
	{
		if (m_meshFilter == null)
		{
			return;
		}
		int num = (precision + 1) * 2;
		int num2 = precision * 6;
		Vector3[] array = new Vector3[num];
		Vector2[] array2 = new Vector2[num];
		int[] array3 = new int[num2];
		Vector2[] array4 = new Vector2[precision + 3];
		for (int i = 0; i <= precision; i++)
		{
			float num3 = (float)i * angle * ((float)Math.PI / 180f) / (float)precision;
			float num4 = num3 + startAngle * ((float)Math.PI / 180f);
			array[i * 2] = new Vector3(Mathf.Cos(0f - num4), Mathf.Sin(0f - num4), 0f) * startRadius;
			array[i * 2 + 1] = new Vector3(Mathf.Cos(0f - num4), Mathf.Sin(0f - num4), 0f) * endRadius;
			array4[i] = array[i * 2 + 1];
			array2[i * 2] = new Vector2((float)i / (float)precision, 0f);
			array2[i * 2 + 1] = new Vector2((float)i / (float)precision, 1f);
			if (i < precision)
			{
				int num5 = i * 6;
				array3[num5] = i * 2;
				array3[num5 + 1] = i * 2 + 1;
				array3[num5 + 2] = (i + 1) * 2 + 1;
				array3[num5 + 3] = i * 2;
				array3[num5 + 4] = (i + 1) * 2 + 1;
				array3[num5 + 5] = (i + 1) * 2;
			}
		}
		Mesh mesh = m_meshFilter.sharedMesh;
		if (mesh == null)
		{
			mesh = new Mesh();
			mesh.name = base.gameObject.name;
			m_meshFilter.sharedMesh = mesh;
		}
		mesh.Clear();
		mesh.vertices = array;
		mesh.triangles = array3;
		mesh.uv = array2;
		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
	}
}
