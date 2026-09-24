using System.Collections;
using System.Collections.Generic;
using LBT.AdFrame;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class TitleText : MonoBehaviour {
	public bool animate = true;
	[SerializeField] private Text text;
	[SerializeField] private float minScale = 1.0f;
	[SerializeField] private float maxScale = 1.2f;
	[SerializeField] private float duration = 1.0f;

	private Vector3 baseScale;
	private float elapsedTime;

	void Start() {
		if (text != null) text.text = AdMgr.GetStaticAdParam().projectName;
		baseScale = transform.localScale;
	}

	void Update() {
		if (!animate) return;
		if (duration <= 0f) return;

		elapsedTime += Time.deltaTime;
		float t = (Mathf.Sin(elapsedTime * Mathf.PI * 2f / duration) + 1f) * 0.5f;
		float scale = Mathf.Lerp(minScale, maxScale, t);
		transform.localScale = baseScale * scale;
	}

	void OnValidate() {
		text = GetComponent<Text>();
		if (text == null) text = GetComponentInChildren<Text>();
		if (text != null) text.text = AdMgr.GetStaticAdParam().projectName;
	}
}
