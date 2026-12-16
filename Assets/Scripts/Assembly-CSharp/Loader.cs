using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Loader : MonoBehaviour
{
	public static Loader instance;

	public Transitioner trans;

	public UIManager ui;

	public string effect = "fade";

	[Header("Scene Names")]
	public string loadingSceneName = "Loading Scene";

	public string targetSceneName;

	public string transitionEffect = "fade";

	public void LoadScene(string name)
	{
		targetSceneName = name;
		StartCoroutine(LoadRoutine());
	}

	public IEnumerator LoadRoutine()
	{
		transitionEffect = effect;
		yield return new WaitForSeconds(1f);
		yield return trans.FadeOut();
		SceneManager.LoadScene(loadingSceneName);
	}

	private void OnEnable()
	{
		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	private void OnDisable()
	{
		SceneManager.sceneLoaded -= OnSceneLoaded;
	}

	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		ui.FindThemeableElements(apply: true);
		if (trans.fadePanel.color != Color.clear)
		{
			StartCoroutine(InRoutine());
		}
	}

	private IEnumerator InRoutine()
	{
		yield return new WaitForSeconds(0.5f);
		trans.PlayInEffect(transitionEffect);
		ui.ApplyThemes(ui.ambientTheme, ui.characterTheme);
		yield return null;
	}
}
