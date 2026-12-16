using UnityEngine;

[CreateAssetMenu(menuName = "MiSide/FollowProfile")]
public class FollowProfile : ScriptableObject
{
	public float farDistance = 1.25f;

	public float farTime = 1.6f;

	public float closeDistance = 0.25f;

	public float closeTime = 4f;
}
