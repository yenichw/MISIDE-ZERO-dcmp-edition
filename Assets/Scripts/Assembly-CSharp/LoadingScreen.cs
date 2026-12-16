using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingScreen : MonoBehaviour
{
	public Transitioner trans;

	public Loader loader;

	public Image progressBar;

	public GameObject icon;

	public float spinSpeed;

	public float minDisplayTime;

	private RectTransform spin;

	private Image circle;

	public AudioFader fade;

	private AsyncOperation async;

	private void Start()
	{
		Cursor.visible = false;
		if (icon != null)
		{
			spin = icon.GetComponent<RectTransform>();
			circle = icon.GetComponent<Image>();
		}
		trans = UnityEngine.Object.FindObjectOfType<Transitioner>();
		loader = UnityEngine.Object.FindObjectOfType<Loader>();
		if (trans != null)
		{
			trans.OnLoadScreen();
		}
		if (loader != null && !string.IsNullOrEmpty(loader.targetSceneName))
		{
			string targetSceneName = loader.targetSceneName;
			string transitionEffect = loader.transitionEffect;
			Debug.Log("[LOADING SCREEN] The scene after this one will be " + targetSceneName + " with the following effect: " + transitionEffect);
			LoadSceneWithEffect(targetSceneName, transitionEffect);
		}
		else
		{
			Debug.LogError("[LOADING SCREEN] WHERE IS MY LOADER, KOJO?!");
		}
	}

	private void Update()
	{
		if (icon != null && MathF.Abs(spinSpeed) > 0f)
		{
			spin.Rotate(0f, 0f, spinSpeed * Time.unscaledDeltaTime);
		}
	}

	public void LoadScene(string sceneName)
	{
		StartCoroutine(LoadSceneRoutine(sceneName));
	}

	public void LoadSceneWithEffect(string sceneName, string effect = "fade")
	{
		StartCoroutine(LoadSceneWithTransition(sceneName, effect));
	}

	private IEnumerator LoadSceneRoutine(string sceneName)
	{
		Debug.Log("[LOADING SCREEN] Attempting to load scene: '" + sceneName + "'");
		if (string.IsNullOrEmpty(sceneName))
		{
			Debug.LogError("[LOADING SCREEN] What scene do I load? I'm not finding a name!");
			yield break;
		}
		float timer = 0f;
		async = SceneManager.LoadSceneAsync(sceneName);
		async.allowSceneActivation = false;
		while (async.progress < 0.9f || timer < minDisplayTime)
		{
			progressBar.fillAmount = Mathf.Clamp01(async.progress / 0.9f);
			timer += Time.unscaledDeltaTime;
			yield return null;
		}
		float fadeTime = 0.5f;
		float elapsed = 0f;
		Color originalColor = circle.color;
		while (elapsed < fadeTime)
		{
			float t = elapsed / fadeTime;
			circle.color = new Color(originalColor.r, originalColor.g, originalColor.b, Mathf.Lerp(originalColor.a, 0f, t));
			elapsed += Time.unscaledDeltaTime;
			yield return null;
		}
		circle.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0f);
		fade.FadeOut();
	}

	private IEnumerator LoadSceneWithTransition(string sceneName, string effect)
	{
		yield return StartCoroutine(LoadSceneRoutine(sceneName));
		yield return new WaitForSeconds(1f);
		yield return trans.FadeOut();
		async.allowSceneActivation = true;
	}
}
