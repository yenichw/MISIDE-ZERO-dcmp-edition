using UnityEngine;
using UnityEngine.Events;

public class KeyScript : MonoBehaviour
{
	public KeyCode key;

	public UnityEvent keyEvent;

	public bool destroyAfter = true;

	private void Update()
	{
		if (Input.GetKeyDown(key))
		{
			keyEvent?.Invoke();
			if (destroyAfter)
			{
				Object.Destroy(this);
			}
		}
	}
}
