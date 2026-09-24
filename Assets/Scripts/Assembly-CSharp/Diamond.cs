using System;
using DG.Tweening;
using UnityEngine;

public class Diamond : MonoBehaviour
{
	private int m_index;

	private int m_diamondTotal = 1;

	private Vector2 m_target;

	public Action AddDiamond;

	public void Initialize(int index, int totalDiamond, Vector2 target, Action callback)
	{
		m_index = index;
		m_diamondTotal = totalDiamond;
		m_target = target;
		AddDiamond = (Action)Delegate.Combine(AddDiamond, callback);
		base.transform.rotation = Quaternion.Euler(0f, 0f, 360f / (float)m_diamondTotal * (float)m_index);
	}

	private void OnEnable()
	{
		Sequence sequence = DOTween.Sequence();
		sequence.Append(base.transform.DOLocalMove(base.transform.right * 1.2f, 0.5f).SetEase(Ease.OutCubic));
		sequence.AppendInterval(0.5f / (float)m_diamondTotal * (float)m_index);
		sequence.Append(base.transform.DOMove(m_target, 0.5f).SetEase(Ease.InCubic));
		sequence.Insert(0f, base.transform.DORotate(Vector3.forward * 700f, 1f + 0.5f / (float)m_diamondTotal * (float)m_index, RotateMode.LocalAxisAdd).SetEase(Ease.OutCubic));
		sequence.OnComplete(Explode);
	}

	private void Explode()
	{
		if (AddDiamond != null)
		{
			AddDiamond();
		}
		AddDiamond = null;
		base.gameObject.SetActive(false);
	}

	private void Update()
	{
	}
}
