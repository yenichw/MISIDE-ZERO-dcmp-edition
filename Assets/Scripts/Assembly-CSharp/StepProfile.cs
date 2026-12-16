using UnityEngine;

[CreateAssetMenu(menuName = "Audio/StepProfile")]
public class StepProfile : ScriptableObject
{
	public float stepInterval = 0.4f;

	public float volume = 1f;

	public float pitchMin = 0.95f;

	public float pitchMax = 1.05f;

	public AudioClip[] footstepClips;
}
