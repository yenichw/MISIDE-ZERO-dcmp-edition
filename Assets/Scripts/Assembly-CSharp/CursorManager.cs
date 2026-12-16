using UnityEngine;

public class CursorManager : MonoBehaviour
{
	public Texture2D customCursor;

	public Vector2 hotspot = Vector2.zero;

	public CursorMode cursorMode;

	private void Start()
	{
		Cursor.SetCursor(customCursor, hotspot, cursorMode);
	}

	public void ToggleCursor(bool enabled)
	{
		if (enabled)
		{
			Cursor.lockState = CursorLockMode.Locked;
		}
		else
		{
			Cursor.lockState = CursorLockMode.None;
		}
	}

	public void SwitchCursor(Texture2D newCursor)
	{
		customCursor = newCursor;
		Cursor.SetCursor(customCursor, hotspot, cursorMode);
	}
}
