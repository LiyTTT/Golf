using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CameraManager))]
public class ScreenShake : MonoBehaviour
{
	public float duration = 2f;

	public float speed = 20f;

	public float magnitude = 2f;

	public AnimationCurve damper = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.9f, 0.33f, -2f, -2f), new Keyframe(1f, 0f, -5.65f, -5.65f));

	public bool testPosition;

	public bool shake;

	public bool testProjection;

	private Vector3 originalPos;

	private Quaternion originalRot;

	private Camera mainCamera;

	private void OnEnable()
	{
		mainCamera = Camera.main;
		originalPos = base.transform.localPosition;
		originalRot = base.transform.localRotation;
	}

	private void Update()
	{
		if (shake)
		{
			shake = false;
			StopAllCoroutines();
			StartCoroutine(ShakePosition(base.transform, originalPos, duration, speed, magnitude, damper));
		}
	}

	public void ShakePosition(float duration, float speed, float magnitude)
	{
		StopAllCoroutines();
		StartCoroutine(ShakePosition(base.transform, originalPos, duration, speed, magnitude, damper));
	}

	public void ShakeRotation(float duration, float speed, float magnitude)
	{
		StopAllCoroutines();
		StartCoroutine(ShakeRotation(base.transform, originalRot, duration, speed, magnitude, damper));
	}

	public void ShakeAnimation(float duration, float speed, float magnitude)
	{
		StopAllCoroutines();
		StartCoroutine(ShakeRotationAnimation(base.transform, originalRot, duration, speed, magnitude, damper));
	}

	private IEnumerator ShakePosition(Transform transform, Vector3 originalPosition, float duration, float speed, float magnitude, AnimationCurve damper = null)
	{
		float elapsed = 0f;
		while (elapsed < duration)
		{
			elapsed += Time.deltaTime;
			float damperedMag = ((damper == null) ? magnitude : (damper.Evaluate(elapsed / duration) * magnitude));
			float x = Mathf.PerlinNoise(Time.time * speed, 0f) * damperedMag - damperedMag / 2f;
			float y = Mathf.PerlinNoise(0f, Time.time * speed) * damperedMag - damperedMag / 2f;
			transform.localPosition = new Vector3(originalPosition.x + x, originalPosition.y + y, originalPosition.z);
			yield return null;
		}
		transform.localPosition = originalPosition;
	}

	private IEnumerator ShakeRotation(Transform transform, Quaternion originalRotation, float duration, float speed, float magnitude, AnimationCurve damper = null)
	{
		Vector3 originalEuler = mainCamera.transform.rotation.eulerAngles;
		float elapsed = 0f;
		while (elapsed < duration)
		{
			originalEuler = mainCamera.transform.rotation.eulerAngles;
			elapsed += Time.deltaTime;
			float damperedMag = ((damper == null) ? magnitude : (damper.Evaluate(elapsed / duration) * magnitude));
			float x = Mathf.PerlinNoise(Time.time * speed, 0f) * damperedMag - damperedMag / 2f;
			float y = Mathf.PerlinNoise(0f, Time.time * speed) * damperedMag - damperedMag / 2f;
			float z = Mathf.PerlinNoise(0.5f, Time.time * speed * 0.5f) * damperedMag - damperedMag / 2f;
			transform.localRotation = Quaternion.Euler(new Vector3(originalEuler.x + x, originalEuler.y + y, originalEuler.z + z));
			yield return null;
		}
		transform.localRotation = Quaternion.Euler(originalEuler);
	}

	private IEnumerator ShakeRotationAnimation(Transform transform, Quaternion originalRotation, float duration, float speed, float magnitude, AnimationCurve damper = null)
	{
		Vector3 originalEuler = mainCamera.transform.rotation.eulerAngles;
		float elapsed = 0f;
		while (elapsed < duration)
		{
			originalEuler = mainCamera.transform.rotation.eulerAngles;
			elapsed += Time.deltaTime;
			float damperedMag = ((damper == null) ? magnitude : (damper.Evaluate(elapsed / duration) * magnitude));
			float x = Mathf.PerlinNoise(Time.time * speed, 0f) * damperedMag - damperedMag / 2f;
			float y = Mathf.PerlinNoise(0f, Time.time * speed) * damperedMag - damperedMag / 2f;
			float z = Mathf.PerlinNoise(0.5f, Time.time * speed * 0.5f) * damperedMag - damperedMag / 2f;
			transform.localRotation = Quaternion.Euler(new Vector3(originalEuler.x + x, originalEuler.y + y, originalEuler.z + z));
			yield return null;
		}
		transform.localRotation = Quaternion.Euler(originalEuler);
	}

	private IEnumerator ShakeCameraProjection(Camera camera, float duration, float speed, float magnitude, AnimationCurve damper = null)
	{
		float elapsed = 0f;
		while (elapsed < duration)
		{
			elapsed += Time.deltaTime;
			float damperedMag = ((damper == null) ? magnitude : (damper.Evaluate(elapsed / duration) * magnitude));
			float x = Mathf.PerlinNoise(Time.time * speed, 0f) * damperedMag - damperedMag / 2f;
			float y = Mathf.PerlinNoise(0f, Time.time * speed) * damperedMag - damperedMag / 2f;
			float frustrumHeight = 2f * camera.nearClipPlane * Mathf.Tan(camera.fieldOfView * 0.5f * ((float)Math.PI / 180f));
			float frustrumWidth = frustrumHeight * camera.aspect;
			Matrix4x4 mat = camera.projectionMatrix;
			mat[0, 2] = 2f * x / frustrumWidth;
			mat[1, 2] = 2f * y / frustrumHeight;
			camera.projectionMatrix = mat;
			yield return null;
		}
		camera.ResetProjectionMatrix();
	}
}
