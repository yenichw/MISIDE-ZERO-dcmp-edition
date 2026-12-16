using UnityEngine;

public class StepTrigger : MonoBehaviour
{
	public FootstepManager footstepManager;

	[SerializeField]
	private StepProfile profile;

	public LayerMask groundLayer;

	public AudioSource stepAudioSource;

	public Animator anim;

	[SerializeField]
	private float stepCooldown = 0.25f;

	private float lastStepTime;

	private void Awake()
	{
		if (anim == null)
		{
			anim = GetComponent<Animator>();
		}
	}

	public void TriggerFootstep()
	{
		if (!(Time.time - lastStepTime < stepCooldown) && !(anim.GetFloat("Speed") <= 0.25f))
		{
			profile = footstepManager.GetProfile(DetectSurfaceMaterial());
			if (profile != null && profile.footstepClips.Length != 0)
			{
				lastStepTime = Time.time;
				PlayFootstep();
			}
		}
	}

	public void ForceFootstep()
	{
		profile = footstepManager.GetProfile(DetectSurfaceMaterial());
		if (profile != null && profile.footstepClips.Length != 0)
		{
			PlayFootstep();
		}
	}

	private void PlayFootstep()
	{
		AudioClip clip = profile.footstepClips[Random.Range(0, profile.footstepClips.Length)];
		stepAudioSource.pitch = Random.Range(profile.pitchMin, profile.pitchMax);
		stepAudioSource.volume = profile.volume;
		stepAudioSource.PlayOneShot(clip);
	}

	private string DetectSurfaceMaterial()
	{
		if (Physics.Raycast(base.transform.position + new Vector3(0f, 0.5f, 0f), Vector3.down, out var hitInfo, 2f, groundLayer))
		{
			return hitInfo.collider.tag;
		}
		Debug.Log("Trigger: Returning Fallback");
		return "Wood";
	}
}
