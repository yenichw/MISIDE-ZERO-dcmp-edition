using System;
using UnityEngine;

[Serializable]
public class LookBehavior
{
	public string id;

	public string emotion;

	public float duration;

	public bool useOffset;

	public Vector3 offset;

	public bool useWeights;

	[Range(0f, 1f)]
	public float bodyWeight;

	[Range(0f, 1f)]
	public float headWeight;

	[Range(0f, 1f)]
	public float eyeWeight;

	public void Play(LAIKFunctions laik, MitaLook look)
	{
		if (useOffset)
		{
			Vector3 position = new Vector3(offset.x, offset.y + 1f, 1f + offset.z);
			Vector3 target = laik.transform.TransformPoint(position);
			if ((bool)laik)
			{
				laik.PosForTime(target, duration);
			}
		}
		if ((bool)look && useWeights)
		{
			look.SetWeightsForTime(bodyWeight, headWeight, eyeWeight, duration);
		}
	}
}
