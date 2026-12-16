using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
	public SettingsManager manager;

	[Header("Toggles")]
	public UIButtonToggle fullscreenToggle;

	public UIButtonToggle vsyncToggle;

	public UIButtonToggle aoToggle;

	public UIButtonToggle bloomToggle;

	public UIButtonToggle motionBlurToggle;

	public UIButtonToggle dofToggle;

	public UIButtonToggle lowerLoudToggle;

	public UIButtonToggle subtitlesToggle;

	public UIButtonToggle voiceActingToggle;

	public UIButtonToggle holdSprintToggle;

	public UIButtonToggle holdCrouchToggle;

	public UIButtonToggle cinematicToggle;

	[Header("Sliders")]
	public Slider masterVolumeSlider;

	public Slider musicVolumeSlider;

	public Slider fxVolumeSlider;

	public Slider vocalVolumeSlider;

	public Slider ambientSlider;

	public Slider fpsSlider;

	public Slider brightnessSlider;

	public Slider fovSlider;

	public Slider sensitivitySlider;

	public Slider qualitySlider;

	public Slider shadowSlider;

	public Slider aaSlider;

	[Header("Text")]
	public Text languageDisplay;

	private void Start()
	{
		LanguageMenuSelector.Bind(base.transform.root);
		if (manager == null && Void.instance != null)
		{
			manager = Void.instance.GetComponentInChildren<SettingsManager>();
		}
		if (manager == null)
		{
			Debug.LogError("ERROR: No Settings Manager found!");
			return;
		}
		if (fpsSlider == null)
		{
			fpsSlider = GetComponentInChildren<Slider>();
		}
		if (fpsSlider != null)
		{
			fpsSlider.maxValue = 7f;
		}
		if (aaSlider != null)
		{
			aaSlider.maxValue = 3f;
		}
		if (voiceActingToggle != null)
		{
			voiceActingToggle.onValueChanged.RemoveListener(SetVoiceActing);
			if (voiceActingToggle.onValueChanged.GetPersistentEventCount() == 0)
			{
				voiceActingToggle.onValueChanged.AddListener(SetVoiceActing);
			}
			UIButtonCore component = voiceActingToggle.GetComponent<UIButtonCore>();
			if (component != null && component.onClick.GetPersistentEventCount() == 0 && (voiceActingToggle.GetComponent<Button>() == null || voiceActingToggle.GetComponent<Button>().onClick.GetPersistentEventCount() == 0))
			{
				component.onClick.AddListener(voiceActingToggle.Toggle);
			}
		}
		InitFromSettings();
	}

	public void Apply()
	{
		manager.ApplyAllSettings();
	}

	public void SetFullscreen(bool enabled)
	{
		manager.settings.fullscreen = enabled;
	}

	public void EnableVSync(bool enabled)
	{
		manager.settings.VSync = enabled;
	}

	public void SetResolution(int index)
	{
		manager.settings.resolutionIndex = index;
	}

	public void FPSLimit(float limit)
	{
		manager.settings.FPS = limit;
	}

	public void SetBrightness(float value)
	{
		manager.settings.brightness = value;
	}

	public void SetFOV(float value)
	{
		manager.settings.fov = value;
	}

	public void SetQuality(float index)
	{
		manager.settings.qualityIndex = index;
	}

	public void SetShadowQuality(float index)
	{
		manager.settings.shadowIndex = index;
	}

	public void SetAntiAliasing(float index)
	{
		manager.settings.aaLevel = index;
	}

	public void SetAO(bool enabled)
	{
		manager.settings.ao = enabled;
	}

	public void SetBloom(bool enabled)
	{
		manager.settings.bloom = enabled;
	}

	public void SetMotionBlur(bool enabled)
	{
		manager.settings.motionBlur = enabled;
	}

	public void SetDOF(bool enabled)
	{
		manager.settings.DOF = enabled;
	}

	public void SetMasterVolume(float value)
	{
		manager.settings.masterVolume = value;
	}

	public void SetMusicVolume(float value)
	{
		manager.settings.musicVolume = value;
	}

	public void SetFXVolume(float value)
	{
		manager.settings.fxVolume = value;
	}

	public void SetVoiceVolume(float value)
	{
		manager.settings.vocalVolume = value;
	}

	public void SetVoiceActing(bool enabled)
	{
		manager.settings.voiceActingDisabled = !enabled;
		manager.SaveSettings();
		if (!enabled && DialogueManager.instance != null)
		{
			DialogueManager.instance.StopVoiceActing();
		}
	}

	public void SetAmbientVolume(float value)
	{
		manager.settings.ambient = value;
	}

	public void EnableLowerLoud(bool enabled)
	{
		manager.settings.lowerLoud = enabled;
	}

	public void SetMouseSensitivity(float value)
	{
		if (sensitivitySlider != null)
		{
			float t = Mathf.InverseLerp(sensitivitySlider.minValue, sensitivitySlider.maxValue, value);
			value = Mathf.Lerp(15f, 150f, t);
		}
		manager.settings.sensitivity = Mathf.Clamp(value, 15f, 150f);
		if (PlayerManager.instance != null && PlayerManager.instance.look != null)
		{
			PlayerManager.instance.look.UpdateSensitivity();
		}
	}

	public void EnableCinematic(bool enabled)
	{
		manager.settings.cinematic = enabled;
	}

	public void InitFromSettings()
	{
		SettingsData settings = manager.settings;
		if (fullscreenToggle != null)
		{
			fullscreenToggle.value = settings.fullscreen;
		}
		if (vsyncToggle != null)
		{
			vsyncToggle.value = settings.VSync;
		}
		if (aoToggle != null)
		{
			aoToggle.value = settings.ao;
		}
		if (bloomToggle != null)
		{
			bloomToggle.value = settings.bloom;
		}
		if (motionBlurToggle != null)
		{
			motionBlurToggle.value = settings.motionBlur;
		}
		if (dofToggle != null)
		{
			dofToggle.value = settings.DOF;
		}
		if (lowerLoudToggle != null)
		{
			lowerLoudToggle.value = settings.lowerLoud;
		}
		if (voiceActingToggle != null)
		{
			voiceActingToggle.SetValueWithoutNotify(!settings.voiceActingDisabled);
		}
		if (cinematicToggle != null)
		{
			cinematicToggle.value = settings.cinematic;
		}
		if (masterVolumeSlider != null)
		{
			masterVolumeSlider.value = settings.masterVolume;
		}
		if (musicVolumeSlider != null)
		{
			musicVolumeSlider.value = settings.musicVolume;
		}
		if (fxVolumeSlider != null)
		{
			fxVolumeSlider.value = settings.fxVolume;
		}
		if (vocalVolumeSlider != null)
		{
			vocalVolumeSlider.value = settings.vocalVolume;
		}
		if (ambientSlider != null)
		{
			ambientSlider.value = settings.ambient;
		}
		if (fpsSlider != null)
		{
			fpsSlider.value = settings.FPS;
		}
		if (brightnessSlider != null)
		{
			brightnessSlider.value = settings.brightness;
		}
		if (fovSlider != null)
		{
			fovSlider.value = settings.fov;
		}
		if (sensitivitySlider != null)
		{
			float t = Mathf.InverseLerp(15f, 150f, settings.sensitivity);
			sensitivitySlider.SetValueWithoutNotify(Mathf.Lerp(sensitivitySlider.minValue, sensitivitySlider.maxValue, t));
		}
		if (qualitySlider != null)
		{
			qualitySlider.value = settings.qualityIndex;
		}
		if (shadowSlider != null)
		{
			shadowSlider.value = settings.shadowIndex;
		}
		if (aaSlider != null)
		{
			aaSlider.value = settings.aaLevel;
		}
		RefreshLanguageDisplay();
	}

	public void RefreshLanguageDisplay()
	{
		if (languageDisplay != null)
		{
			languageDisplay.text = LanguageMenuSelector.DisplayName(SettingsManager.GetSavedLanguageCode());
		}
	}
}
