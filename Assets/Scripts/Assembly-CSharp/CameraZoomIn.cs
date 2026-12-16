using System.Collections;
using UnityEngine;

public class CameraZoomIn : MonoBehaviour
{
	public float startSize = 0.2f;

	public float endSize = 1f;

	public float duration = 1f;

	private Camera cam;

	private void Start()
	{
		cam = GetComponent<Camera>();
		cam.orthographicSize = startSize;
		StartCoroutine(ZoomEaseOut());
	}

	private IEnumerator ZoomEaseOut()
	{
		float elapsed = 0f;
		while (elapsed < duration)
		{
			elapsed += Time.deltaTime;
			float num = elapsed / duration;
			float t = 1f - Mathf.Pow(1f - num, 3f);
			cam.orthographicSize = Mathf.Lerp(startSize, endSize, t);
			yield return null;
		}
		cam.orthographicSize = endSize;
	}
}
