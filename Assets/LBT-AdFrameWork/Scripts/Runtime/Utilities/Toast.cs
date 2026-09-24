using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum ToastPos {
	CENTER = 0,
	TOP = 1,
	TOP_LEFT = 2,
	LEFT = 3,
	BOTTOM_LEFT = 4,
	BOTTOM = 5,
	BOTTOM_RIGHT = 6,
	RIGHT = 7,
	TOP_RIGHT = 8,
};

public enum ToastLength {
	LENGTH_SHORT = 2,
	LENGTH_LONG = 3,
}

public class Toast : MonoBehaviour {
	public Image toastBg;
	public Text toastText;

	public static void debugToast(string str) {
		ShowToast(str, ToastLength.LENGTH_LONG);
	}

	public static void ShowToast(string str, ToastLength length = ToastLength.LENGTH_LONG) {
		ToastObj t = new ToastObj();
		t.text = str;
		t.pos = ToastPos.CENTER;
		t.length = length;
		MakeToast(t);
	}
	public static void MakeToast(ToastObj toastObj) {
		GameObject toastPrefab = Resources.Load<GameObject>("Utilities/Toast");
		if (toastPrefab == null) {
			Debug.LogError("没有获取到 Toast 预制体");
			return;
		}
		GameObject toastInstance = Instantiate(toastPrefab);
		Toast toastScript = toastInstance.GetComponent<Toast>();
		if (toastScript != null) {
			toastScript.Show(toastObj);
		}
		else {
			Debug.LogError("Toast 预制体上没有找到 Toast 脚本");
		}
	}

	public void Show(ToastObj toastObj) {
		RectTransform _rectTransform = transform as RectTransform;
		float width = _rectTransform.rect.width;
		float height = _rectTransform.rect.height;

		RectTransform bgRect = toastBg.GetComponent<RectTransform>();
		switch (toastObj.length) {
			case ToastLength.LENGTH_SHORT:
				bgRect.sizeDelta = new Vector2(width / 2, 60);
				break;
			case ToastLength.LENGTH_LONG:
				bgRect.sizeDelta = new Vector2(width, 60);
				break;
		}
		toastText.text = toastObj.text;

		Vector3 position = Vector3.zero;
		switch (toastObj.pos) {
			case ToastPos.CENTER:
				position = new Vector3(0, 0, 0);
				break;
			case ToastPos.TOP:
				position = new Vector3(0, (height / 5) * 2, 0);
				break;
			case ToastPos.TOP_LEFT:
				position = new Vector3((width / 5), (height / 5) * 2, 0);
				break;
			case ToastPos.LEFT:
				position = new Vector3((width / 5), 0, 0);
				break;
			case ToastPos.BOTTOM_LEFT:
				position = new Vector3((width / 5), -(height / 5) * 2, 0);
				break;
			case ToastPos.BOTTOM:
				position = new Vector3(0, -(height / 5) * 2, 0);
				break;
			case ToastPos.BOTTOM_RIGHT:
				position = new Vector3(-(width / 5), -(height / 5) * 2, 0);
				break;
			case ToastPos.RIGHT:
				position = new Vector3(-(width / 5), 0, 0);
				break;
			case ToastPos.TOP_RIGHT:
				position = new Vector3(-(width / 5), (height / 5) * 2, 0);
				break;
			default:
				position = new Vector3(0, -(height / 5) * 2, 0);
				break;
		}
		bgRect.anchoredPosition = position;
		_rectTransform.anchoredPosition = position;
		StartCoroutine(FadeOutAndDestroy(toastObj.duration, _rectTransform));
	}

	private IEnumerator FadeOutAndDestroy(float duration, RectTransform bgNode) {
		CanvasGroup canvasGroup = bgNode.gameObject.AddComponent<CanvasGroup>();
		Vector3 startPosition = bgNode.anchoredPosition;
		Vector3 midPosition = new Vector3(startPosition.x, startPosition.y + 100, startPosition.z);
		Vector3 endPosition = new Vector3(startPosition.x, startPosition.y + 200, startPosition.z);

		float fadeDuration = 0.3f;
		float moveDuration = duration;

		float elapsedTime = 0f;
		while (elapsedTime < moveDuration) {
			bgNode.anchoredPosition = Vector3.Lerp(startPosition, midPosition, elapsedTime / moveDuration);
			elapsedTime += Time.deltaTime;
			yield return null;
		}
		bgNode.anchoredPosition = midPosition;

		elapsedTime = 0f;
		while (elapsedTime < fadeDuration) {
			canvasGroup.alpha = Mathf.Lerp(1, 0, elapsedTime / fadeDuration);
			bgNode.anchoredPosition = Vector3.Lerp(midPosition, endPosition, elapsedTime / fadeDuration);
			elapsedTime += Time.deltaTime;
			yield return null;
		}
		canvasGroup.alpha = 0;
		bgNode.anchoredPosition = endPosition;
		Destroy(transform.gameObject);
	}
}

[System.Serializable]
public class ToastObj {
	public string text = "";
	public float duration = 2;
	public ToastPos pos = ToastPos.BOTTOM;
	public ToastLength length = ToastLength.LENGTH_SHORT;
	public ToastObj() {
		text = "";
		duration = 2;
		pos = ToastPos.BOTTOM;
		length = ToastLength.LENGTH_SHORT;
	}
	public ToastObj(string text, float duration = 2, ToastPos pos = ToastPos.BOTTOM, ToastLength length = ToastLength.LENGTH_SHORT) {
		this.text = text;
		this.duration = duration;
		this.pos = pos;
		this.length = length;
	}
	public ToastObj(string text, ToastPos pos = ToastPos.BOTTOM, ToastLength length = ToastLength.LENGTH_SHORT) {
		this.text = text;
		this.duration = 2;
		this.pos = pos;
		this.length = length;
	}
	public ToastObj(string text, float duration = 2, ToastLength length = ToastLength.LENGTH_SHORT) {
		this.text = text;
		this.duration = duration;
		this.pos = ToastPos.BOTTOM;
		this.length = length;
	}
	public ToastObj(string text, ToastLength length = ToastLength.LENGTH_SHORT) {
		this.text = text;
		this.duration = 2;
		this.pos = ToastPos.BOTTOM;
		this.length = length;
	}
}