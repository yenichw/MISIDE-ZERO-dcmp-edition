using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimLife : MonoBehaviour, ILife
{
	public AnimatorFunctions animFunctions;

	public string triggerName = "RandomBehavior";

	public List<AnimBehaviors> anims;

	public AudioSource audioSource;

	[SerializeField]
	private float delay = 0.5f;

	private MitaLifeManager manager;

	private void Awake()
	{
		manager = GetComponentInParent<MitaLifeManager>();
	}

	public void PlayRandom()
	{
		if (anims.Count == 0 || string.IsNullOrEmpty(triggerName) || !animFunctions)
		{
			manager.OnRandomEnd();
			manager.PlayRandom();
			return;
		}
		int index = Random.Range(0, anims.Count);
		AnimBehaviors animBehaviors = anims[index];
		animFunctions.PlayClip(animBehaviors.clip, "RandomBehavior", triggerName);
		if ((bool)audioSource && (bool)animBehaviors.audio)
		{
			audioSource.PlayOneShot(animBehaviors.audio);
		}
		float waitTime = animBehaviors.clip.length + delay;
		StartCoroutine(AnimEndRoutine(waitTime));
		manager.AnimToggle(enable: false, animBehaviors.useShapeKeys);
	}

	public void PlayAnim(AnimationClip clip)
	{
		if ((bool)animFunctions && (bool)clip)
		{
			animFunctions.PlayClip(clip, "DialogueAnim", "DialogueAnim");
		}
	}

	private IEnumerator AnimEndRoutine(float waitTime)
	{
		yield return new WaitForSeconds(waitTime);
		manager.OnRandomEnd();
		manager.AnimToggle(enable: true);
	}
}
