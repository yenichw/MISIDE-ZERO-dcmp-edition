using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LightingManager : MonoBehaviour
{
	public static LightingManager instance;

	public LightingThemeData currentTheme;

	public WorldOutline outline;

	private List<ILighting> lightObjects;

	private Coroutine ambientRoutine;

	private void Awake()
	{
		instance = this;
		if (outline == null && PlayerManager.instance != null && PlayerManager.instance.playerCam != null)
		{
			outline = PlayerManager.instance.playerCam.GetComponent<WorldOutline>();
		}
	}

	private void Start()
	{
		if ((bool)currentTheme)
		{
			ApplyTheme(currentTheme);
		}
	}

	[ContextMenu("ApplyLighting")]
	public void ApplyTheme(LightingThemeData theme, bool lerp = false, float lerpTime = 1f)
	{
		if (theme == null)
		{
			return;
		}
		currentTheme = theme;
		if (ambientRoutine != null)
		{
			StopCoroutine(ambientRoutine);
		}
		ambientRoutine = null;
		if (outline != null && outline.isActiveAndEnabled)
		{
			outline.SetOutlineColor(theme.outlineColor, lerp, lerpTime);
		}
		if (lerp && lerpTime > 0f && base.isActiveAndEnabled)
		{
			ambientRoutine = StartCoroutine(LerpAmbient(theme, lerpTime));
		}
		else
		{
			RenderSettings.ambientLight = theme.ambientLight;
			RenderSettings.fogColor = theme.fogColor;
		}
		lightObjects = Object.FindObjectsOfType<MonoBehaviour>().OfType<ILighting>().ToList();
		foreach (ILighting lightObject in lightObjects)
		{
			LightingObjectType objectType = lightObject.GetObjectType();
			int themeIndex = lightObject.GetThemeIndex();
			switch (objectType)
			{
			case LightingObjectType.Light:
			{
				List<Color> lightColors = theme.lightColors;
				if (themeIndex >= 0 && themeIndex < lightColors.Count)
				{
					lightObject.ApplyColor(lightColors[themeIndex], lerp, lerpTime);
				}
				break;
			}
			case LightingObjectType.Emissive:
			{
				List<Color> emissiveColors = theme.emissiveColors;
				if (themeIndex >= 0 && themeIndex < emissiveColors.Count)
				{
					lightObject.ApplyColor(emissiveColors[themeIndex], lerp, lerpTime);
				}
				break;
			}
			case LightingObjectType.Particle:
				lightObject.ApplyColor(theme.particleColor, lerp, lerpTime);
				break;
			}
		}
	}

	private IEnumerator LerpAmbient(LightingThemeData theme, float lerpTime)
	{
		float t = 0f;
		Color startAmbient = RenderSettings.ambientLight;
		Color startFog = RenderSettings.fogColor;
		Camera mainCamera = Camera.main;
		Color startBackground = ((mainCamera != null) ? mainCamera.backgroundColor : startAmbient);
		while (t < lerpTime)
		{
			t += Time.deltaTime;
			float t2 = t / lerpTime;
			RenderSettings.ambientLight = Color.Lerp(startAmbient, theme.ambientLight, t2);
			RenderSettings.fogColor = Color.Lerp(startFog, theme.fogColor, t2);
			if (mainCamera != null)
			{
				mainCamera.backgroundColor = Color.Lerp(startBackground, theme.ambientLight, t2);
			}
			yield return null;
		}
		RenderSettings.ambientLight = theme.ambientLight;
		RenderSettings.fogColor = theme.fogColor;
		if (mainCamera != null)
		{
			mainCamera.backgroundColor = theme.ambientLight;
		}
		ambientRoutine = null;
	}

	private void OnDisable()
	{
		if (ambientRoutine != null)
		{
			StopCoroutine(ambientRoutine);
		}
		ambientRoutine = null;
	}

	private void OnDestroy()
	{
		if (instance == this)
		{
			instance = null;
		}
	}
}
