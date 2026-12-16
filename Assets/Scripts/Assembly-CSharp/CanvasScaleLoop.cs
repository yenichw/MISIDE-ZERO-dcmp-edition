using System;
using System.Collections;
using UnityEngine;

public class CanvasScaleLoop : MonoBehaviour
{
	[Header("Scale Settings")]
	public Vector3 minScale = new Vector3(0.9f, 0.9f, 0.9f);

	public Vector3 maxScale = new Vector3(1.1f, 1.1f, 1.1f);

	public float scaleDuration = 0.5f;

	public bool enableScalePulse = true;

	[Header("Shake Settings")]
	public bool enableShake;

	public float shakeAmount = 5f;

	public float shakeSpeed = 1f;

	private Vector3 originalPosition;

	private float pulsePhaseOffset;

	private float shakePhaseOffset;

	private void Start()
	{
		originalPosition = base.transform.localPosition;
		pulsePhaseOffset = UnityEngine.Random.Range(0f, 1f);
		shakePhaseOffset = UnityEngine.Random.Range(0f, MathF.PI * 2f);
		StartCoroutine(PulseCoroutine());
	}

	private IEnumerator PulseCoroutine()
	{
		while (true)
		{
			if (enableScalePulse)
			{
				float elapsed = pulsePhaseOffset * scaleDuration;
				while (elapsed < scaleDuration)
				{
					elapsed += Time.deltaTime;
					float t = Mathf.SmoothStep(0f, 1f, elapsed / scaleDuration);
					base.transform.localScale = Vector3.Lerp(minScale, maxScale, t);
					if (enableShake)
					{
						ApplyShake();
					}
					yield return null;
				}
				elapsed = 0f;
				while (elapsed < scaleDuration)
				{
					elapsed += Time.deltaTime;
					float t2 = Mathf.SmoothStep(0f, 1f, elapsed / scaleDuration);
					base.transform.localScale = Vector3.Lerp(maxScale, minScale, t2);
					if (enableShake)
					{
						ApplyShake();
					}
					yield return null;
				}
			}
			else
			{
				if (enableShake)
				{
					ApplyShake();
				}
				yield return null;
			}
			pulsePhaseOffset = UnityEngine.Random.Range(0f, 1f);
		}
	}

	private void ApplyShake()
	{
		float x = Mathf.Sin(Time.time * shakeSpeed + shakePhaseOffset) * shakeAmount;
		float y = Mathf.Cos(Time.time * shakeSpeed + shakePhaseOffset) * shakeAmount;
		base.transform.localPosition = originalPosition + new Vector3(x, y, 0f);
	}
}
