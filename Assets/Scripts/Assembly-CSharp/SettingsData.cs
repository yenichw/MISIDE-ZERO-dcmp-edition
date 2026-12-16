using System;
using UnityEngine;

[Serializable]
public class SettingsData
{
	[Header("Display")]
	public bool fullscreen;

	public bool VSync;

	public int resolutionIndex;

	public float FPS;

	public float brightness;

	public float fov;

	[Header("Graphics")]
	public float qualityIndex;

	public float shadowIndex;

	public float aaLevel;

	public bool ao;

	public bool bloom;

	public bool motionBlur;

	public bool DOF;

	[Header("Audio")]
	public float masterVolume;

	public float musicVolume;

	public float fxVolume;

	public float vocalVolume;

	public bool voiceActingDisabled;

	public float ambient;

	public bool lowerLoud;

	public bool subtitles;

	[Header("Controls")]
	public float sensitivity;

	public bool holdSprint;

	public bool holdCrouch;

	public bool cinematic;

	[Header("Language")]
	public string language;
}
