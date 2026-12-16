using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering.PostProcessing;

public class SettingsManager : MonoBehaviour
{
	private static readonly int[] MobileFrameRates = new int[3] { 30, 60, 120 };

	private static readonly int[] DesktopFrameRates = new int[7] { 30, 60, 90, 120, 144, 240, -1 };

	public const float MinimumSensitivity = 15f;

	public const float MaximumSensitivity = 150f;

	public const float DefaultSensitivity = 30f;

	public List<ResolutionOption> supportedResolutions = new List<ResolutionOption>
	{
		new ResolutionOption(3840, 2160),
		new ResolutionOption(3440, 1440),
		new ResolutionOption(2560, 1440),
		new ResolutionOption(1920, 1080),
		new ResolutionOption(1680, 1050),
		new ResolutionOption(1600, 900),
		new ResolutionOption(1280, 720),
		new ResolutionOption(800, 600)
	};

	public static SettingsManager Instance;

	public SettingsData settings;

	[HideInInspector]
	public bool bob;

	[HideInInspector]
	public float fov;

	private static int nativeWidth = -1;

	private static int nativeHeight = -1;

	private ColorGrading colorGrading;

	public PostProcessVolume volume;

	private AmbientOcclusion ao;

	private Bloom bloom;

	private MotionBlur motionBlur;

	private DepthOfField dof;

	public AudioMixer mixer;

	[HideInInspector]
	public bool lowerLoud;

	public static bool VoiceActingEnabled
	{
		get
		{
			if (!(Instance == null) && Instance.settings != null)
			{
				return !Instance.settings.voiceActingDisabled;
			}
			return true;
		}
	}

	private static float LoadSensitivity(float value)
	{
		if (value >= 0f && value <= 4f)
		{
			return Mathf.Lerp(15f, 150f, value / 4f);
		}
		if (!(value >= 15f) || !(value <= 150f))
		{
			return 30f;
		}
		return value;
	}

	public static int GetFrameRateLimit(float value, bool mobile)
	{
		int[] array = (mobile ? MobileFrameRates : DesktopFrameRates);
		int num = Mathf.Clamp(Mathf.RoundToInt(value) - 1, 0, array.Length - 1);
		return array[num];
	}

	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
		}
	}

	private void OnDestroy()
	{
		if (Instance == this)
		{
			Instance = null;
		}
	}

	public void Start()
	{
		LoadSettings();
		DialogueTestLanguage.ApplySavedTextOverrideToUnityLocale(GetSavedLanguageCode());
		if (volume != null && volume.profile != null)
		{
			PostProcessProfile profile = volume.profile;
			profile.TryGetSettings<AmbientOcclusion>(out ao);
			profile.TryGetSettings<Bloom>(out bloom);
			profile.TryGetSettings<MotionBlur>(out motionBlur);
			profile.TryGetSettings<DepthOfField>(out dof);
			profile.TryGetSettings<ColorGrading>(out colorGrading);
			if (!Application.isMobilePlatform)
			{
				ConfigureDesktopPostProcessing(profile);
			}
		}
		else
		{
			Debug.LogError("Could not find a PostProcess Volume or Profile.");
		}
		ApplyAllSettings();
	}

	private void ConfigureDesktopPostProcessing(PostProcessProfile profile)
	{
		if (profile.TryGetSettings<AutoExposure>(out var outSetting) && outSetting.minLuminance.value == 0f && outSetting.maxLuminance.value == 0f && outSetting.keyValue.value == 1f)
		{
			outSetting.enabled.Override(x: false);
		}
		if (ao != null && ao.mode.value == AmbientOcclusionMode.MultiScaleVolumetricObscurance && !HasMultiScaleAmbientOcclusionKernels())
		{
			ao.mode.Override(AmbientOcclusionMode.ScalableAmbientObscurance);
		}
	}

	private static bool HasMultiScaleAmbientOcclusionKernels()
	{
		if (!SystemInfo.supportsComputeShaders)
		{
			return false;
		}
		PostProcessResources[] array = Resources.FindObjectsOfTypeAll<PostProcessResources>();
		for (int i = 0; i < array.Length; i++)
		{
			PostProcessResources.ComputeShaders computeShaders = array[i].computeShaders;
			if (computeShaders != null && HasKernel(computeShaders.multiScaleAODownsample1, "MultiScaleVODownsample1") && HasKernel(computeShaders.multiScaleAODownsample2, "MultiScaleVODownsample2") && HasKernel(computeShaders.multiScaleAORender, "MultiScaleVORender_interleaved") && HasKernel(computeShaders.multiScaleAOUpsample, "MultiScaleVOUpSample"))
			{
				return true;
			}
		}
		return false;
	}

	private static bool HasKernel(ComputeShader shader, string kernel)
	{
		if (shader != null)
		{
			return shader.HasKernel(kernel);
		}
		return false;
	}

	public void ApplyAllSettings()
	{
		bool flag = Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer;
		Camera camera = ((PlayerManager.instance != null) ? PlayerManager.instance.playerCam : null);
		MobileBloom mobileBloom = ((camera != null) ? camera.GetComponent<MobileBloom>() : null);
		MobileMotionBlur mobileMotionBlur = ((camera != null) ? camera.GetComponent<MobileMotionBlur>() : null);
		bool flag2 = flag && mobileBloom != null && mobileBloom.IsSupported;
		if (flag)
		{
			Screen.fullScreen = true;
			if (nativeWidth == -1)
			{
				nativeWidth = Screen.currentResolution.width;
				nativeHeight = Screen.currentResolution.height;
			}
			int width = Mathf.RoundToInt((float)nativeWidth * 0.75f);
			int height = Mathf.RoundToInt((float)nativeHeight * 0.75f);
			Screen.SetResolution(width, height, fullscreen: true);
		}
		else
		{
			bool flag3 = Screen.fullScreen != settings.fullscreen;
			if (settings.resolutionIndex >= 0 && settings.resolutionIndex < supportedResolutions.Count)
			{
				ResolutionOption resolutionOption = supportedResolutions[settings.resolutionIndex];
				if (flag3 || Screen.width != resolutionOption.width || Screen.height != resolutionOption.height)
				{
					Screen.SetResolution(resolutionOption.width, resolutionOption.height, settings.fullscreen);
				}
			}
			else if (flag3)
			{
				Screen.fullScreen = settings.fullscreen;
			}
		}
		QualitySettings.SetQualityLevel(Mathf.RoundToInt(settings.qualityIndex));
		QualitySettings.vSyncCount = ((!flag) ? (settings.VSync ? 1 : 0) : 0);
		Application.targetFrameRate = GetFrameRateLimit(settings.FPS, flag);
		fov = settings.fov;
		if (PlayerManager.instance?.playerCam != null)
		{
			PlayerManager.instance.playerCam.fieldOfView = settings.fov;
		}
		if (colorGrading != null)
		{
			colorGrading.brightness.value = settings.brightness;
		}
		settings.shadowIndex = Mathf.Clamp(settings.shadowIndex, 0f, 2f);
		QualitySettings.shadowResolution = (ShadowResolution)settings.shadowIndex;
		QualitySettings.shadows = (ShadowQuality)settings.shadowIndex;
		int[] obj = new int[4] { 0, 2, 4, 8 };
		int value = Mathf.Clamp(Mathf.RoundToInt(settings.aaLevel), 0, 3);
		value = ((!flag) ? Mathf.Clamp(value, 0, 3) : Mathf.Clamp(value, 0, 2));
		QualitySettings.antiAliasing = obj[value];
		if (ao != null)
		{
			ao.enabled.value = settings.ao;
		}
		if (bloom != null)
		{
			bloom.enabled.value = settings.bloom && !flag2;
			if (flag)
			{
				bloom.fastMode.value = true;
			}
		}
		if (motionBlur != null)
		{
			motionBlur.enabled.value = !flag && settings.motionBlur;
		}
		if (dof != null)
		{
			if (!flag)
			{
				dof.active = true;
			}
			dof.enabled.value = settings.DOF;
		}
		if (camera != null)
		{
			if (mobileMotionBlur != null)
			{
				mobileMotionBlur.enabled = flag && settings.motionBlur;
			}
			if (mobileBloom != null)
			{
				mobileBloom.enabled = flag2 && settings.bloom;
			}
		}
		mixer.SetFloat("Master", Mathf.Log10(Mathf.Max(0.0001f, settings.masterVolume)) * 20f);
		mixer.SetFloat("Music", Mathf.Log10(Mathf.Max(0.0001f, settings.musicVolume)) * 20f);
		mixer.SetFloat("SFX", Mathf.Log10(Mathf.Max(0.0001f, settings.fxVolume)) * 20f);
		mixer.SetFloat("Vocals", Mathf.Log10(Mathf.Max(0.0001f, settings.vocalVolume)) * 20f);
		mixer.SetFloat("Ambience", Mathf.Log10(Mathf.Max(0.0001f, settings.ambient)) * 20f);
		lowerLoud = settings.lowerLoud;
		if (settings.voiceActingDisabled && DialogueManager.instance != null)
		{
			DialogueManager.instance.StopVoiceActing();
		}
		if (PlayerManager.instance?.look != null)
		{
			PlayerManager.instance.look.UpdateSensitivity();
		}
		SaveSettings();
	}

	public void SaveSettings()
	{
		string value = JsonUtility.ToJson(settings);
		PlayerPrefs.SetString("SettingsData", value);
		PlayerPrefs.Save();
	}

	[ContextMenu("LoadSettings")]
	public void LoadSettings()
	{
		if (PlayerPrefs.HasKey("SettingsData"))
		{
			string json = PlayerPrefs.GetString("SettingsData");
			settings = JsonUtility.FromJson<SettingsData>(json) ?? settings;
		}
		settings.sensitivity = LoadSensitivity(settings.sensitivity);
	}

	public static string GetSavedLanguageCode()
	{
		string text = PlayerPrefs.GetString("SettingsData", string.Empty);
		if (string.IsNullOrWhiteSpace(text))
		{
			return "en";
		}
		SettingsData settingsData = JsonUtility.FromJson<SettingsData>(text);
		string text2 = ((settingsData != null) ? settingsData.language : string.Empty);
		if (string.IsNullOrWhiteSpace(text2))
		{
			return "en";
		}
		return text2.Trim().ToLowerInvariant() switch
		{
			"english" => "en", 
			"russian" => "ru", 
			"japanese" => "ja", 
			"spanish" => "es", 
			"polish" => "pl", 
			"dutch" => "nl", 
			"filipino" => "fil", 
			"portuguese" => "pt-pt", 
			_ => DialogueTestLanguage.NormalizeLanguageCode(text2), 
		};
	}
}
