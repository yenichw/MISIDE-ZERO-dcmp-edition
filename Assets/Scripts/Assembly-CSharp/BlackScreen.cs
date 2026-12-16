using UnityEngine;
using UnityEngine.UI;

public class BlackScreen : MonoBehaviour
{
	[SerializeField]
	private Image screen;

	private void Start()
	{
		if (!screen)
		{
			screen = GetComponent<Image>();
		}
	}

	public void Darkness(bool toggle)
	{
		screen.enabled = toggle;
	}

	public void KillGame()
	{
		Application.Quit();
	}
}
