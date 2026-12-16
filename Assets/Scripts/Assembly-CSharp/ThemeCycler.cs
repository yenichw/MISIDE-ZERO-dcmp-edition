using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ThemeCycler : MonoBehaviour
{
	public UIManager uiManager;

	public List<UICycle> themeOptions;

	public bool affectsCharacterTheme;

	public AudioSource musicSource;

	public AudioFader fade;

	public Text text;

	private int currentIndex;

	private void Start()
	{
		if (uiManager == null)
		{
			uiManager = Object.FindObjectOfType<UIManager>();
		}
		if (uiManager == null)
		{
			Debug.LogError("ERROR: No UI Manager found in this scene!");
		}
		if (musicSource == null)
		{
			musicSource = Object.FindFirstObjectByType<AudioSource>();
		}
		if (musicSource == null)
		{
			Debug.LogError("ERROR: No sound source for music found in this scene!");
		}
		if (fade == null)
		{
			fade = Object.FindObjectOfType<AudioFader>();
		}
	}

	public void CycleNextTheme()
	{
		if (themeOptions != null && themeOptions.Count != 0 && !(uiManager == null))
		{
			currentIndex = (currentIndex + 1) % themeOptions.Count;
			ApplyThemeFromCycle(currentIndex);
		}
	}

	public void CyclePreviousTheme()
	{
		if (themeOptions != null && themeOptions.Count != 0 && !(uiManager == null))
		{
			currentIndex = (currentIndex - 1 + themeOptions.Count) % themeOptions.Count;
			ApplyThemeFromCycle(currentIndex);
		}
	}

	private void ApplyThemeFromCycle(int index)
	{
		UICycle selected = themeOptions[index];
		if (affectsCharacterTheme)
		{
			uiManager.ApplyThemes(uiManager.ambientTheme, selected.theme);
		}
		else
		{
			uiManager.ApplyThemes(selected.theme, uiManager.characterTheme);
		}
		if (musicSource != null && selected.music != null)
		{
			if (fade != null)
			{
				StartCoroutine(Transition());
			}
			else
			{
				musicSource.clip = selected.music;
				musicSource.Play();
			}
		}
		if (text != null)
		{
			text.text = selected.theme.characterName;
		}
		IEnumerator Transition()
		{
			fade.FadeOut();
			yield return new WaitUntil(() => musicSource.volume <= 0.01f);
			musicSource.clip = selected.music;
			musicSource.Play();
			fade.FadeIn(1f);
		}
	}
}
