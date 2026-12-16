using UnityEngine;

public class AIChase : MonoBehaviour, IMovement
{
	private bool active;

	public void ToggleMovement(bool enabled)
	{
		active = enabled;
	}
}
