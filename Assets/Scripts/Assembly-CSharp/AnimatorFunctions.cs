using UnityEngine;

[RequireComponent(typeof(Animator))]
public class AnimatorFunctions : MonoBehaviour
{
	public Animator animator;

	public AnimatorOverrideController baseOverride;

	private AnimatorOverrideController runtimeOverride;

	private bool stayTheFuckInPlace;

	private void Awake()
	{
		if (!animator)
		{
			animator = GetComponent<Animator>();
		}
		runtimeOverride = new AnimatorOverrideController();
		runtimeOverride.runtimeAnimatorController = baseOverride.runtimeAnimatorController;
		animator.runtimeAnimatorController = runtimeOverride;
	}

	private void Update()
	{
		if (stayTheFuckInPlace)
		{
			base.gameObject.transform.localPosition = Vector3.zero;
		}
		base.gameObject.transform.localEulerAngles = Vector3.zero;
	}

	public void StayTheFuckInPlace(bool enable)
	{
		stayTheFuckInPlace = enable;
	}

	public void PlayClip(AnimationClip clip, string originalClipName, string triggerParam)
	{
		if (!(animator == null) && !(clip == null))
		{
			runtimeOverride[originalClipName] = clip;
			animator.SetTrigger(triggerParam);
		}
	}

	public void EnableLayer(int index)
	{
		animator.SetLayerWeight(index, 1f);
	}

	public void DisableLayer(int index)
	{
		animator.SetLayerWeight(index, 0f);
	}

	public void SetBool(string name, bool value)
	{
		animator.SetBool(name, value);
	}

	public void SetTrigger(string triggerParam)
	{
		animator.SetTrigger(triggerParam);
	}
}
