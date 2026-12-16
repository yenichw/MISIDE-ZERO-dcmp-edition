using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Transitioner : MonoBehaviour
{
	public static Transitioner instance;

	public LoadingScreen loadingScreen;

	public Image fadePanel;

	public void OnLoadScreen()
	{
		loadingScreen = Object.FindObjectOfType<LoadingScreen>();
	}

	public void PlayInEffect(string name)
	{
		if (name == "fade")
		{
			Fade(fadeIn: true);
		}
	}

	public void PlayOutEffect(string name)
	{
		if (name == "fade")
		{
			Fade(fadeIn: false);
		}
	}

	public void Fade(bool fadeIn)
	{
		Debug.Log($"[TRANSITIONER] Fade({fadeIn}) called on '{name}' (scene '{gameObject.scene.name}')");
		if (fadeIn)
		{
			StartCoroutine(FadeIn());
		}
		else
		{
			StartCoroutine(FadeOut());
		}
	}

	public IEnumerator FadeOut(float duration = 0.75f)
	{
		float t = 0f;
		Color color = fadePanel.color;
		while (t < duration)
		{
			fadePanel.color = new Color(color.r, color.g, color.b, Mathf.Lerp(0f, 1f, t / duration));
			t += Time.unscaledDeltaTime;
			yield return null;
		}
		fadePanel.color = new Color(color.r, color.g, color.b, 1f);
	}

	public IEnumerator FadeIn(float duration = 0.75f)
	{
		Debug.Log("Playing Fadein");
		float t = 0f;
		Color color = fadePanel.color;
		while (t < duration)
		{
			fadePanel.color = new Color(color.r, color.g, color.b, Mathf.Lerp(1f, 0f, t / duration));
			t += Time.unscaledDeltaTime;
			yield return null;
		}
		fadePanel.color = new Color(color.r, color.g, color.b, 0f);
	}
}
