using UnityEngine;

[CreateAssetMenu(menuName = "MiSide/LookData")]
public class LookWeightData : ScriptableObject
{
	public float bodyWeight;

	public float headWeight;

	public float eyeWeight;

	public float bodyClamp;

	public float headClamp;

	public float eyeClamp;

	public float clampSmooth;
}
