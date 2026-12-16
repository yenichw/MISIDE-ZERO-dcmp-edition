using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookLife : MonoBehaviour, ILife
{
	public LAIKFunctions laik;

	public MitaLook look;

	[Tooltip("The different look behaviors this Mita can perform.")]
	public List<LookBehavior> lookBehaviors;

	private MitaLifeManager manager;

	private Expressions expressions;

	private void Start()
	{
		manager = GetComponentInParent<MitaLifeManager>();
		expressions = GetComponentInParent<Expressions>();
		look = laik.GetComponentInChildren<MitaLook>();
	}

	public void PlayRandom()
	{
		if (lookBehaviors.Count != 0)
		{
			int index = Random.Range(0, lookBehaviors.Count);
			LookBehavior lookBehavior = lookBehaviors[index];
			lookBehavior.Play(laik, look);
			StartCoroutine(TimeRoutine(lookBehavior.duration));
			expressions.PlayExpressionForSeconds(lookBehavior.emotion, lookBehavior.duration);
		}
	}

	public void PlayLook(LookBehavior lookBehavior)
	{
		lookBehavior.Play(laik, look);
	}

	private IEnumerator TimeRoutine(float duration)
	{
		float t = 0f;
		while (t <= duration)
		{
			t += Time.deltaTime;
			yield return null;
		}
		manager.OnRandomEnd();
	}

	public IEnumerator StareRoutine(float bodyWeight, float headWeight, AnimationCurve stareCurve)
	{
		float t = 0f;
		while (true)
		{
			t += Time.deltaTime;
			look.SetWeights(bodyWeight, headWeight, stareCurve.Evaluate(t));
			yield return null;
		}
	}
}
