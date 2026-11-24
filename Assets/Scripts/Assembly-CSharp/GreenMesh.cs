using System;
using System.Collections.Generic;
using UnityEngine;

public class GreenMesh : MonoBehaviour
{
	[Min(3f)]
	public int precision = 60;

	public float startAngle;

	public float angleDiff;

	[Min(0.1f)]
	public float angle = 0.1f;

	public float startRadius;

	public float endRadius = 1000f;

	public float holeRadius = 0.2f;

	[Range(0f, 1f)]
	public float holePos = 0.1f;

	[SerializeField]
	private MeshFilter m_meshFilter;

	[SerializeField]
	private PolygonCollider2D m_collider;

	[SerializeField]
	private AnimationCurve m_wave;

	[SerializeField]
	private Transform m_hole;

	public Transform HoleTransform => m_hole;

	public void Configure(float startAngle, float angle, float endRadius, float amplitude, int waveCount, int holeWavePosition, bool haveStart = false)
	{
		this.startAngle = startAngle;
		this.angle = angle;
		precision = (int)(angle * 100f);
		this.endRadius = endRadius;
		Mesh mesh = new Mesh();
		mesh.name = base.gameObject.name;
		m_meshFilter.sharedMesh = mesh;
		float num = 0.2f;
		if (haveStart)
		{
			m_wave.MoveKey(0, new Keyframe(0f, amplitude));
			m_wave.MoveKey(1, new Keyframe(1f, amplitude));
		}
		for (int i = 0; i < waveCount; i++)
		{
			num = UnityEngine.Random.Range(0.4f, 0.5f) * amplitude;
			float time = 0.028f + ((float)(i * 2) + UnityEngine.Random.Range(0.4f, 0.6f)) / (float)(waveCount * 2);
			m_wave.AddKey(new Keyframe(time, num));
			if (i == holeWavePosition)
			{
				holePos = time;
			}
			if (i < waveCount - 1)
			{
				num = UnityEngine.Random.Range(num, amplitude) * 1.1f;
				m_wave.AddKey(new Keyframe(0.028f + ((float)(i * 2) + UnityEngine.Random.Range(1.4f, 1.6f)) / (float)(waveCount * 2), num));
			}
		}
		PlaceHole();
		GenerateMesh();
	}

	public void ConfigureBorder(float startAngle, float endRadius, float angle, float amplitude, bool right)
	{
		this.startAngle = startAngle;
		this.endRadius = endRadius;
		this.angle = angle;
		if (right)
		{
			m_wave.MoveKey(0, new Keyframe(0f, amplitude));
			m_wave.MoveKey(1, new Keyframe(1f, 0f));
		}
		else
		{
			m_wave.MoveKey(0, new Keyframe(0f, 0f));
			m_wave.MoveKey(1, new Keyframe(1f, amplitude));
		}
		Mesh mesh = new Mesh();
		mesh.name = base.gameObject.name;
		m_meshFilter.sharedMesh = mesh;
		GenerateMesh();
	}

	private void Reset()
	{
		Mesh mesh = new Mesh();
		mesh.name = base.gameObject.name;
		m_meshFilter.sharedMesh = mesh;
	}

	private void OnValidate()
	{
#if UNITY_EDITOR
		// Avoid SendMessage during Awake/OnValidate/playmode transitions (Unity 2021+).
		if (UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode)
		{
			return;
		}
#endif
		PlaceHole();
		GenerateMesh();
	}

	private void Start()
	{
		PlaceHole();
		GenerateMesh();
	}

	private void PlaceHole()
	{
		if (m_hole != null)
		{
			float num = (holePos * angle + startAngle) * ((float)Math.PI / 180f);
			float num2 = endRadius + m_wave.Evaluate(holePos) - 0.1f;
			m_hole.transform.localPosition = new Vector3(Mathf.Cos(0f - num) * num2, Mathf.Sin(0f - num) * num2, -0.01f);
			m_hole.localRotation = Quaternion.Euler(0f, 0f, (0f - angle) * holePos - startAngle - 90f);
		}
	}

	public float GetHeight(float angle)
	{
		float time = (angle - startAngle) / this.angle;
		return m_wave.Evaluate(time);
	}

	public Vector2 GetLimits(out float angle, out float width)
	{
		Vector2 vector = new Vector3(Mathf.Cos((0f - startAngle) * ((float)Math.PI / 180f)) * endRadius, Mathf.Sin((0f - startAngle) * ((float)Math.PI / 180f)) * endRadius);
		Vector2 vector2 = new Vector3(Mathf.Cos((0f - (startAngle + this.angle)) * ((float)Math.PI / 180f)) * endRadius, Mathf.Sin((0f - (startAngle + this.angle)) * ((float)Math.PI / 180f)) * endRadius);
		angle = 0f - startAngle - 90f - this.angle / 2f;
		width = Vector2.Distance(vector2, vector);
		return base.transform.TransformPoint((vector2 + vector) / 2f);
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
		bool flag = true;
		for (int i = 0; i <= precision; i++)
		{
			float num3 = (float)i / (float)precision;
			float num4 = num3 * angle * ((float)Math.PI / 180f);
			float num5 = num4 + startAngle * ((float)Math.PI / 180f);
			float num6 = (startAngle + angleDiff / 2f + (float)i * (angle - angleDiff) / (float)precision) * ((float)Math.PI / 180f);
			array[i * 2] = new Vector3(Mathf.Cos(0f - num6), Mathf.Sin(0f - num6), 0f) * startRadius;
			array[i * 2 + 1] = new Vector3(Mathf.Cos(0f - num5), Mathf.Sin(0f - num5), 0f) * (endRadius + m_wave.Evaluate(num3));
			if (m_hole != null)
			{
				if (Vector3.Distance(array[i * 2 + 1], m_hole.transform.localPosition) < holeRadius / 2f)
				{
					if (flag)
					{
						flag = false;
						list.Add(m_hole.transform.localPosition - m_hole.transform.right * holeRadius / 2f);
						list.Add(m_hole.transform.localPosition - m_hole.transform.right * holeRadius / 2f - m_hole.transform.up * 0.4f);
					}
				}
				else
				{
					if (!flag)
					{
						flag = true;
						list.Add(m_hole.transform.localPosition + m_hole.transform.right * holeRadius / 2f - m_hole.transform.up * 0.4f);
						list.Add(m_hole.transform.localPosition + m_hole.transform.right * holeRadius / 2f);
					}
					list.Add(new Vector3(Mathf.Cos(0f - num5), Mathf.Sin(0f - num5), 0f) * (endRadius - 0.1f + m_wave.Evaluate(num3)));
				}
			}
			else
			{
				list.Add(new Vector3(Mathf.Cos(0f - num5), Mathf.Sin(0f - num5), 0f) * (endRadius - 0.1f + m_wave.Evaluate(num3)));
			}
			array2[i * 2] = new Vector2(num4 / 2f * endRadius, startRadius);
			array2[i * 2 + 1] = new Vector2(num4 / 2f * endRadius, endRadius);
			if (i < precision)
			{
				int num7 = i * 6;
				array3[num7] = i * 2;
				array3[num7 + 1] = i * 2 + 1;
				array3[num7 + 2] = (i + 1) * 2 + 1;
				array3[num7 + 3] = i * 2;
				array3[num7 + 4] = (i + 1) * 2 + 1;
				array3[num7 + 5] = (i + 1) * 2;
			}
		}
		list.Add(array[precision * 2]);
		list.Add(array[0]);
		if (m_collider != null)
		{
			m_collider.SetPath(0, list.ToArray());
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

	public float GetHoleAngle(Vector3 planetCenter)
	{
		Vector2 to = m_hole.transform.position - planetCenter;
		return Vector2.SignedAngle(Vector2.up, to);
	}
}
