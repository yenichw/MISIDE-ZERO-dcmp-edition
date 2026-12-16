using System.Collections;
using RootMotion.FinalIK;
using UnityEngine;

public class MitaLook : MonoBehaviour
{
	public LookWeightData lookData;

	public AnimationCurve blendCurve;

	public float blendSpeed = 3f;

	public float bodyBlend = 0.5f;

	public float headBlend = 1f;

	public float eyeBlend = 5f;

	[Header("Target Weights")]
	public float bodyTargetWeight;

	public float headTargetWeight;

	public float eyeTargetWeight;

	private LAIKFunctions lookFunctions;

	private LookAtIK lookAt;

	private float bodyWeight;

	private float headWeight;

	private float eyeWeight;

	private void Awake()
	{
		lookFunctions = GetComponent<LAIKFunctions>();
		lookAt = GetComponentInChildren<LookAtIK>();
		if ((bool)lookData)
		{
			SetProfile(lookData, smooth: false);
		}
	}

	private void LateUpdate()
	{
		if ((bool)lookFunctions)
		{
			float num = Time.deltaTime * blendSpeed;
			float num2 = blendCurve.Evaluate(Time.time);
			bodyWeight = Mathf.Lerp(bodyWeight, bodyTargetWeight, num * num2);
			headWeight = Mathf.Lerp(headWeight, headTargetWeight, num * num2);
			eyeWeight = Mathf.Lerp(eyeWeight, eyeTargetWeight, num * num2);
			lookAt.solver.bodyWeight = bodyWeight;
			lookAt.solver.headWeight = headWeight;
			lookAt.solver.eyesWeight = eyeWeight;
		}
	}

	public void SetProfile(LookWeightData profile, bool smooth = true)
	{
		lookData = profile;
		if ((bool)lookData)
		{
			bodyTargetWeight = lookData.bodyWeight;
			headTargetWeight = lookData.headWeight;
			eyeTargetWeight = lookData.eyeWeight;
			lookAt.solver.clampWeight = profile.bodyClamp;
			lookAt.solver.clampWeightHead = profile.headClamp;
			lookAt.solver.clampWeightEyes = profile.eyeClamp;
			if (!smooth)
			{
				bodyWeight = profile.bodyWeight;
				headWeight = profile.headWeight;
				eyeWeight = profile.eyeWeight;
				lookAt.solver.clampWeight = profile.bodyClamp;
				lookAt.solver.clampWeightHead = profile.headClamp;
				lookAt.solver.clampWeightEyes = profile.eyeClamp;
			}
		}
	}

	public void SetDefaultWeight(bool smooth = true)
	{
		if ((bool)lookData)
		{
			bodyTargetWeight = lookData.bodyWeight;
			headTargetWeight = lookData.headWeight;
			eyeTargetWeight = lookData.eyeWeight;
			if (!smooth)
			{
				bodyWeight = lookData.bodyWeight;
				headWeight = lookData.headWeight;
				eyeWeight = lookData.eyeWeight;
			}
		}
	}

	public void SetWeights(float body, float head, float eyes)
	{
		bodyTargetWeight = body;
		headTargetWeight = head;
		eyeTargetWeight = eyes;
	}

	public void SetWeightsForTime(float body, float head, float eyes, float time)
	{
		StartCoroutine(WeightRoutine(body, head, eyes, time));
	}

	private IEnumerator WeightRoutine(float body, float head, float eyes, float time)
	{
		bodyTargetWeight = body;
		headTargetWeight = head;
		eyeTargetWeight = eyes;
		yield return new WaitForSeconds(time);
		SetDefaultWeight();
	}

	public void SetBlends(float main = 3f, float body = 0.5f, float head = 1f, float eyes = 5f)
	{
		blendSpeed = main;
		bodyBlend = body;
		headBlend = head;
		eyeBlend = eyes;
	}
}
