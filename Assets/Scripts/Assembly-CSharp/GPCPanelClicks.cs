using UnityEngine;

internal class GPCPanelClicks : MonoBehaviour
{
	public delegate void AdClickBehaviour();

	public delegate void VoidClickBehaviour();

	private AdClickBehaviour adClickBehaviour;

	private VoidClickBehaviour voidClickBehaviour;

	public void SetOnAdClickListener(AdClickBehaviour listener)
	{
		adClickBehaviour = listener;
	}

	public void SetOnVoidClickListener(VoidClickBehaviour listener)
	{
		voidClickBehaviour = listener;
	}

	public void OnAdClick()
	{
		if (adClickBehaviour != null)
		{
			adClickBehaviour();
		}
		Object.Destroy(base.gameObject);
	}

	public void OnVoidClick()
	{
		if (voidClickBehaviour != null)
		{
			voidClickBehaviour();
		}
		Object.Destroy(base.gameObject);
	}
}
