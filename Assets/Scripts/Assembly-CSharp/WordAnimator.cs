using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class WordAnimator : MonoBehaviour
{
	[SerializeField]
	private Text m_letterPrefab;

	[SerializeField]
	private int fontSize;

	private Sequence m_sequence;

	private void Awake()
	{
		for (int i = 0; i < base.transform.childCount; i++)
		{
			Object.Destroy(base.transform.GetChild(i).gameObject);
		}
	}

	public void AnimateWordsSequence(string[] words, Color wordColor, float timeBetweenLetters, float tweenDuration, out Sequence anim)
	{
		anim = DOTween.Sequence();
		float num = 0f;
		Text[] array = new Text[words.Length];
		for (int i = 0; i < words.Length; i++)
		{
			array[i] = Object.Instantiate(m_letterPrefab, base.transform);
			array[i].text = words[i];
			array[i].rectTransform.localScale = Vector3.right + Vector3.forward;
			array[i].color = wordColor;
			anim.Insert(num, array[i].rectTransform.DOScaleY(1f, tweenDuration).SetEase(Ease.OutElastic));
			num += timeBetweenLetters;
		}
	}

	public void AnimateWords(string[] words, Gradient color, float timeBetweenLetters, float tweenDuration)
	{
		Sequence s = DOTween.Sequence();
		float num = 0f;
		Text[] array = new Text[words.Length];
		for (int i = 0; i < words.Length; i++)
		{
			array[i] = Object.Instantiate(m_letterPrefab, base.transform);
			array[i].text = words[i];
			array[i].rectTransform.localScale = Vector3.right + Vector3.forward;
			array[i].color = color.Evaluate((float)i / (float)(words.Length - 1));
			s.Insert(num, array[i].rectTransform.DOScaleY(1f, tweenDuration).SetEase(Ease.OutElastic));
			num += timeBetweenLetters;
		}
	}

	private void OnDisable()
	{
		for (int i = 0; i < base.transform.childCount; i++)
		{
			Object.Destroy(base.transform.GetChild(i).gameObject);
		}
	}
}
