using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class JustFuckingPlayTheAnimation : MonoBehaviour
{
	public Animator animator;

	public AnimatorOverrideController baseOverride;

	public string defaultState = "Idle";

	private AnimatorOverrideController runtimeOverride;

	private void Awake()
	{
		if (!animator)
		{
			animator = GetComponent<Animator>();
		}
		if (baseOverride == null)
		{
			Debug.LogError("Base AnimatorOverrideController is not assigned! Create one with a 'PLAY' state.");
		}
		runtimeOverride = new AnimatorOverrideController(baseOverride);
		animator.runtimeAnimatorController = runtimeOverride;
	}

	public void Play(AnimationClip clip)
	{
		if (clip == null)
		{
			Debug.LogWarning("No clip passed to JustFuckingPlayTheAnimation.");
			return;
		}
		runtimeOverride["PLAY"] = clip;
		animator.Play("PLAY", 1, 0f);
	}

	public void PlayWithReset(AnimationClip clip)
	{
		StopAllCoroutines();
		Play(clip);
		StartCoroutine(ResetAfter(clip.length, defaultState));
	}

	private IEnumerator ResetAfter(float seconds, string resetState)
	{
		yield return new WaitForSeconds(seconds);
		animator.Play(resetState);
	}
}
