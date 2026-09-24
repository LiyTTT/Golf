using UnityEngine;

public class AnimIntro : MonoBehaviour
{
	public void OnanimationEnd()
	{
		Object.Destroy(base.gameObject);
	}
}
