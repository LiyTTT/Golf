using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class GiftWheelCard : MonoBehaviour
{
	[SerializeField]
	private Image m_giftImage;

	[FormerlySerializedAs("m_giftText")]
	public Text giftText;

	public void Init(Sprite sprite, int amount, float angle, Color imageColor)
	{
		m_giftImage.sprite = sprite;
		giftText.text = "x" + amount;
		base.transform.Rotate(new Vector3(0f, 0f, angle));
	}
}
