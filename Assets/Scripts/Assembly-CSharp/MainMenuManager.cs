using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
	public MitaCycler cycler;

	public string sceneName = "Version 0.5 ALPHA";

	public GameObject vsyncUIElement;

	public GameObject resElement;

	public GameObject keybindsGuide;

	public GameObject fullScreen;

	public GameObject aoButton;

	private void Start()
	{
		vsyncUIElement.SetActive(value: true);
		resElement.SetActive(value: true);
		keybindsGuide.SetActive(value: true);
		fullScreen.SetActive(value: true);
		aoButton.SetActive(value: true);
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
	}

	public void GameStart()
	{
		Loader loader = ((Void.instance != null) ? Void.instance.load : null);
		if (loader == null)
		{
			loader = Object.FindObjectOfType<Loader>(includeInactive: true);
		}
		if (loader == null)
		{
			Debug.LogError("[MainMenuManager] Cannot start game: no Loader is available.", this);
		}
		else if (string.IsNullOrWhiteSpace(sceneName) || !Application.CanStreamedLevelBeLoaded(sceneName))
		{
			Debug.LogError("[MainMenuManager] Cannot start game: scene is not in Build Settings: " + sceneName, this);
		}
		else
		{
			loader.LoadScene(sceneName);
		}
	}

	public void OpenLink(string url)
	{
		if (!string.IsNullOrEmpty(url))
		{
			Application.OpenURL(url);
		}
		else
		{
			Debug.LogWarning("No URL set on " + base.gameObject.name + "!");
		}
	}

	public void CloseGame()
	{
		Application.Quit();
	}
}
