using UnityEngine;

public class CameraShake : MonoBehaviour
{
	[Header("Shake Settings")]
	public float shakeIntensity = 1f;

	public float shakeSpeed = 10f;

	private Quaternion originalRotation;

	private void Start()
	{
		originalRotation = base.transform.localRotation;
	}

	private void Update()
	{
		float x = (Mathf.PerlinNoise(Time.time * shakeSpeed, 0f) - 0.5f) * 2f * shakeIntensity;
		float y = (Mathf.PerlinNoise(0f, Time.time * shakeSpeed) - 0.5f) * 2f * shakeIntensity;
		float z = (Mathf.PerlinNoise(Time.time * shakeSpeed, Time.time * shakeSpeed) - 0.5f) * 2f * shakeIntensity;
		base.transform.localRotation = originalRotation * Quaternion.Euler(x, y, z);
	}
}
