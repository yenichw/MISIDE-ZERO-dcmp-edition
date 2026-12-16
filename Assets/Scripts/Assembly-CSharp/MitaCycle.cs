using System.Collections;
using System.Collections.Generic;
using Colorful;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class MitaCycle : MonoBehaviour
{
	public UIManager uiManager;

	public UIThemeData alternate;

	public UIThemeData regular;

	public List<MitaCycler> themeOptions;

	public bool affectsCharacterTheme = true;

	public AudioSource musicSource;

	public AudioFader fade;

	public Animator anim;

	public Text nameText;

	public Text start;

	public Text number;

	public Glitch glitch;

	public List<AudioClip> eggTracks = new List<AudioClip>();

	[Range(0f, 1f)]
	public float eggChance = 0.04f;

	public bool eggTracksBool = true;

	public UIButtonCore button;

	private int currentIndex;

	private AudioClip nextAudio;

	private bool useAlternate;

	private GameObject lastMita;

	private void OnEnable()
	{
		LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
		DialogueTestLanguage.TextLanguageChanged += RefreshText;
	}

	private void OnDisable()
	{
		LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
		DialogueTestLanguage.TextLanguageChanged -= RefreshText;
	}

	private void OnLocaleChanged(Locale locale)
	{
		RefreshText();
	}

	private void Start()
	{
		if (uiManager == null)
		{
			uiManager = Void.instance.ui;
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
			fade = musicSource.GetComponent<AudioFader>();
		}
		if (button == null)
		{
			Debug.LogWarning("WARNING: Assign the start button in the inspector if you want to disable it.");
		}
		useAlternate = Void.instance.alternate;
		CheckAlt();
		ApplyThemeFromCycle(0);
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
		MitaCycler mitaCycler = themeOptions[index];
		AudioClip audioClip = mitaCycler.music;
		if (eggTracksBool && eggTracks != null && eggTracks.Count > 0 && mitaCycler.currentMita.name != "OG_INTRO" && Random.value <= eggChance)
		{
			audioClip = eggTracks[Random.Range(0, eggTracks.Count)];
		}
		if (musicSource != null && audioClip != null)
		{
			if (fade != null)
			{
				nextAudio = audioClip;
				StartCoroutine(Transition());
			}
			else
			{
				musicSource.clip = audioClip;
				musicSource.Play();
			}
		}
		if (lastMita != null)
		{
			lastMita.SetActive(value: false);
		}
		if (mitaCycler.currentMita != null)
		{
			mitaCycler.currentMita.SetActive(value: true);
			lastMita = mitaCycler.currentMita;
			Animator component = mitaCycler.currentMita.GetComponent<Animator>();
			if (component != null)
			{
				component.SetTrigger("Cycle");
			}
		}
		RefreshText();
		if (button != null)
		{
			if (mitaCycler.incomplete)
			{
				button.DisableButton();
			}
			else
			{
				button.EnableButton();
			}
		}
		if (affectsCharacterTheme)
		{
			uiManager.ApplyThemes(uiManager.ambientTheme, mitaCycler.theme);
		}
		else
		{
			uiManager.ApplyThemes(mitaCycler.theme, uiManager.characterTheme);
		}
	}

	private void RefreshText()
	{
		if (themeOptions == null || currentIndex < 0 || currentIndex >= themeOptions.Count)
		{
			return;
		}
		MitaCycler mitaCycler = themeOptions[currentIndex];
		if (mitaCycler.name != null)
		{
			string text = mitaCycler.name.GetText();
			if (nameText != null)
			{
				nameText.text = text;
			}
			if (start != null)
			{
				start.text = text + "?";
			}
		}
		if (number != null && mitaCycler.number != null)
		{
			number.text = mitaCycler.number.GetText();
		}
	}

	private void CheckAlt()
	{
		if (useAlternate)
		{
			uiManager.ambientTheme = alternate;
			glitch.RandomEvery = new Vector2(20f, 40f);
			glitch.RandomDuration = new Vector2(0.5f, 2f);
			glitch.Mode = Glitch.GlitchingMode.Complete;
			glitch.SettingsTearing.Intensity = 0.25f;
			glitch.SettingsTearing.MaxDisplacement = 0.05f;
			glitch.SettingsTearing.AllowFlipping = true;
		}
		else
		{
			uiManager.ambientTheme = regular;
			themeOptions.Remove(themeOptions[themeOptions.Count - 1]);
			glitch.RandomEvery = new Vector2(30f, 60f);
			glitch.RandomDuration = new Vector2(0.25f, 1f);
			glitch.Mode = Glitch.GlitchingMode.Tearing;
			glitch.SettingsTearing.Intensity = 0.1f;
			glitch.SettingsTearing.MaxDisplacement = 0.025f;
			glitch.SettingsTearing.AllowFlipping = false;
		}
	}

	private IEnumerator Transition()
	{
		fade.FadeOut();
		yield return new WaitUntil(() => musicSource.volume <= 0.01f);
		musicSource.clip = nextAudio;
		musicSource.Play();
		fade.FadeIn(1f);
	}
}
