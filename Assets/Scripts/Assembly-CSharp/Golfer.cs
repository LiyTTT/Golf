using System;
using DG.Tweening;
using UnityEngine;

public class Golfer : MonoBehaviour
{
	[SerializeField]
	private Animator m_animator;

	public static Action onShoot;

	public static Action onStartWoosh;

	public Action onPreparePerfectClub;

	public Action onPreparePerfectBall;

	public GameObject club;

	public void Shoot()
	{
		if (onShoot != null)
		{
			onShoot();
		}
	}

	public void Woosh()
	{
		if (onStartWoosh != null)
		{
			onStartWoosh();
		}
	}

	public void PlayShootAnimation()
	{
		m_animator.SetTrigger("Shoot");
	}

	public void PlayPerfectShootAnimation()
	{
		m_animator.SetTrigger("PerfectShoot");
	}

	public void PreparePefectShotClub()
	{
		if (onPreparePerfectClub != null)
		{
			onPreparePerfectClub();
		}
	}

	public void PreparePefectShotBall()
	{
		if (onPreparePerfectBall != null)
		{
			onPreparePerfectBall();
		}
	}

	public float GetPerfectShotSpeed()
	{
		return m_animator.GetFloat("PerfectShotSpeed");
	}

	public void SetPerfectShotSpeed(float speed)
	{
		m_animator.SetFloat("PerfectShotSpeed", speed);
	}

	internal void PlayPuttAnimation()
	{
		m_animator.SetTrigger("PuttShoot");
	}

	public void FadeIn()
	{
		SpriteRenderer[] componentsInChildren = GetComponentsInChildren<SpriteRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].color = new Color(1f, 1f, 1f, 0f);
			componentsInChildren[i].DOFade(1f, 1f);
		}
	}
}
