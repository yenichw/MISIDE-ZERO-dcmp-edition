using UnityEngine;

public class KiriFootstep : MonoBehaviour
{
	[Header("References")]
	public kiriMove move;

	public kiriState State;

	public StepProfile currentProfile;

	public AudioSource stepSource;

	public Transform rayOrigin;

	public LayerMask groundMask;

	private float timer;

	[Header("Variables")]
	public string characterName = "Kiri";

	private string pace;

	private string state;

	[SerializeField]
	private string surface = "Wood";

	private void Update()
	{
		UpdateProfile();
		timer += Time.deltaTime;
		if (currentProfile != null && timer >= currentProfile.stepInterval && (move.h != 0f || move.v != 0f))
		{
			PlayFootstep();
			timer = 0f;
		}
	}

	private void UpdateProfile()
	{
		if (move.isSprint)
		{
			pace = "Run";
		}
		else if (move.isCrouch)
		{
			pace = "Crouch";
		}
		else
		{
			pace = "Walk";
		}
		state = $"{State.currentState}";
		surface = DetectSurfaceMaterial();
		string text = characterName + "_" + state + "_" + pace + "_" + surface;
		currentProfile = Resources.Load<StepProfile>("StepProfiles/" + characterName + "/" + surface + "/" + text);
	}

	private void PlayFootstep()
	{
		if (currentProfile != null && currentProfile.footstepClips.Length != 0)
		{
			AudioClip clip = currentProfile.footstepClips[Random.Range(0, currentProfile.footstepClips.Length)];
			stepSource.pitch = Random.Range(currentProfile.pitchMin, currentProfile.pitchMax);
			stepSource.volume = currentProfile.volume;
			stepSource.PlayOneShot(clip);
		}
		Debug.Log("Returned: " + currentProfile);
	}

	private string DetectSurfaceMaterial()
	{
		if (Physics.Raycast(rayOrigin.position, Vector3.down, out var hitInfo, 2f, groundMask))
		{
			return hitInfo.collider.tag;
		}
		return "Wood";
	}
}
