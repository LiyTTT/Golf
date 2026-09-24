using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(RectTransform))]
internal class GPCOrientation : MonoBehaviour
{
	private UnityAction onOrientationChange;

	private ScreenOrientation orientation;

	public void Init(UnityAction changeListener)
	{
		orientation = Screen.orientation;
		onOrientationChange = changeListener;
	}

	private void OnRectTransformDimensionsChange()
	{
		ScreenOrientation screenOrientation = Screen.orientation;
		if (screenOrientation != ScreenOrientation.Unknown)
		{
			GPCLogs.Log(string.Concat("GPCOrientation : Orientation changed from ", screenOrientation, " to ", orientation), GPCLogs.LogLevel.SOME_EVENTS);
			orientation = screenOrientation;
			if (onOrientationChange != null)
			{
				onOrientationChange();
			}
		}
	}
}
