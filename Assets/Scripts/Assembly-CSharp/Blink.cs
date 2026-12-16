using System;
using UnityEngine;

public class Blink : MonoBehaviour
{
	[Header("Mesh")]
	public SkinnedMeshRenderer Head;

	public int blinkShapeIndex;

	[Header("Variables")]
	public float blinkSpeed;

	public float blinkInterval;

	private float nextBlinkTime;

	private float blinkAmount;

	private bool isBlinking;

	private void Start()
	{
		ScheduleNextBlink();
	}

	private void LateUpdate()
	{
		if (Time.time >= nextBlinkTime && !isBlinking)
		{
			isBlinking = true;
		}
		if (isBlinking)
		{
			blinkAmount += Time.deltaTime * blinkSpeed;
			float num = Mathf.Sin(blinkAmount * MathF.PI) * 100f;
			if (num < 0f)
			{
				num = 0f;
			}
			Head.SetBlendShapeWeight(blinkShapeIndex, num);
			if (blinkAmount >= 1f)
			{
				blinkAmount = 0f;
				isBlinking = false;
				Head.SetBlendShapeWeight(blinkShapeIndex, 0f);
				ScheduleNextBlink();
			}
		}
	}

	private void ScheduleNextBlink()
	{
		nextBlinkTime = Time.time + UnityEngine.Random.Range(blinkInterval * 0.75f, blinkInterval * 1.25f);
	}
}
