using System;
using System.Collections.Generic;
using UnityEngine;

public class WaterMesh : MonoBehaviour
{
	public int precision = 60;

	public float startAngle;

	public float angleDiff;

	public float angle = 0.1f;

	public float startRadius;

	public float endRadius = 1000f;

	[SerializeField]
	private MeshFilter m_meshFilter;

	[SerializeField]
	private PolygonCollider2D m_collider;

	[SerializeField]
	private PolygonCollider2D m_floorCollider;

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

	public void Configure(float startAngle, float angle, float endRadius)
	{
		this.startAngle = startAngle;
		this.angle = angle;
		precision = (int)(angle * 40f);
		this.endRadius = endRadius;
		Mesh mesh = new Mesh();
		mesh.name = base.gameObject.name;
		m_meshFilter.sharedMesh = mesh;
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
		List<Vector2> list = new List<Vector2>();
		Vector2[] array4 = new Vector2[8];
		for (int i = 0; i <= precision; i++)
		{
			float num3 = (float)i * angle * ((float)Math.PI / 180f) / (float)precision;
			float num4 = num3 + startAngle * ((float)Math.PI / 180f);
			float num5 = (startAngle + angleDiff / 2f + (float)i * (angle - angleDiff) / (float)precision) * ((float)Math.PI / 180f);
			array[i * 2] = new Vector3(Mathf.Cos(0f - num5), Mathf.Sin(0f - num5), 0f) * startRadius;
			array[i * 2 + 1] = new Vector3(Mathf.Cos(0f - num4), Mathf.Sin(0f - num4), 0f) * endRadius;
			list.Add(new Vector3(Mathf.Cos(0f - num4), Mathf.Sin(0f - num4), 0f) * (endRadius - 0.1f));
			array2[i * 2] = new Vector2(num3 / 2f * endRadius, startRadius);
			array2[i * 2 + 1] = new Vector2(num3 / 2f * endRadius, endRadius);
			if (i < precision)
			{
				int num6 = i * 6;
				array3[num6] = i * 2;
				array3[num6 + 1] = i * 2 + 1;
				array3[num6 + 2] = (i + 1) * 2 + 1;
				array3[num6 + 3] = i * 2;
				array3[num6 + 4] = (i + 1) * 2 + 1;
				array3[num6 + 5] = (i + 1) * 2;
			}
		}
		list.Add(array[precision * 2]);
		list.Add(array[0]);
		array4[0] = new Vector3(Mathf.Cos((0f - startAngle + 0.02f) * ((float)Math.PI / 180f)), Mathf.Sin((0f - startAngle + 0.02f) * ((float)Math.PI / 180f)), 0f) * (endRadius - 0.1f);
		array4[1] = new Vector3(Mathf.Cos((0f - startAngle) * ((float)Math.PI / 180f)), Mathf.Sin((0f - startAngle) * ((float)Math.PI / 180f)), 0f) * (endRadius - 0.1f);
		array4[2] = array[0];
		array4[3] = array[precision * 2];
		array4[4] = new Vector3(Mathf.Cos((0f - (angle + startAngle)) * ((float)Math.PI / 180f)), Mathf.Sin((0f - (angle + startAngle)) * ((float)Math.PI / 180f)), 0f) * (endRadius - 0.1f);
		array4[5] = new Vector3(Mathf.Cos((0f - (angle + startAngle + 0.02f)) * ((float)Math.PI / 180f)), Mathf.Sin((0f - (angle + startAngle + 0.02f)) * ((float)Math.PI / 180f)), 0f) * (endRadius - 0.1f);
		array4[6] = new Vector3(Mathf.Cos((0f - (angle + startAngle)) * ((float)Math.PI / 180f)), Mathf.Sin((0f - (angle + startAngle)) * ((float)Math.PI / 180f)), 0f) * (startRadius - 1f);
		array4[7] = new Vector3(Mathf.Cos((0f - startAngle) * ((float)Math.PI / 180f)), Mathf.Sin((0f - startAngle) * ((float)Math.PI / 180f)), 0f) * (startRadius - 1f);
		if (m_collider != null)
		{
			m_collider.SetPath(0, list.ToArray());
		}
		if (m_floorCollider != null)
		{
			m_floorCollider.SetPath(0, array4);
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
