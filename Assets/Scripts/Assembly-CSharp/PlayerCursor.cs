using UnityEngine;
using UnityEngine.UI;

public class PlayerCursor : MonoBehaviour
{
	public UIGroupController cursor;

	public Image filledCursor;

	public float fadeTime = 1f;

	public void Fill()
	{
		Color color = filledCursor.color;
		color.a = Mathf.Lerp(color.a, 1f, Time.deltaTime * fadeTime);
		filledCursor.color = color;
	}

	public void Fade()
	{
		Color color = filledCursor.color;
		color.a = Mathf.Lerp(color.a, 0f, Time.deltaTime * fadeTime);
		filledCursor.color = color;
	}

	public void Toggle(bool enabled)
	{
		if (enabled)
		{
			cursor.ShowGroup();
		}
		else
		{
			cursor.HideGroup();
		}
	}
}
