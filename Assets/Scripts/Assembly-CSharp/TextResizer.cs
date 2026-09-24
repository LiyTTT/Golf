using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class TextResizer
{
	public Text[] texts;

	public int bigSize;

	public int smallSize;

	public void Resize()
	{
		float num = (float)Screen.width / (float)Screen.height;
		for (int i = 0; i < texts.Length; i++)
		{
			texts[i].fontSize = ((!(num < 1.5f)) ? bigSize : smallSize);
		}
	}
}
