using UnityEngine;

[ExecuteInEditMode]
public class ScreenshotTaker : MonoBehaviour
{
	private int screenshot;

	public bool overrideExisting;

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.P))
		{
			TakeScreen();
			Debug.Break();
		}
	}

	public void TakeScreen()
	{
		ScreenCapture.CaptureScreenshot("screenshot_" + screenshot++ + ".png");
	}
}
