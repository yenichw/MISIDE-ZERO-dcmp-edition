using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "MiSide/Lighting Theme")]
public class LightingThemeData : ScriptableObject
{
	public string themeName;

	[Header("Global")]
	public Color ambientLight;

	public Color fogColor;

	public Color outlineColor;

	[Header("Light Groups")]
	public List<Color> lightColors;

	[Header("Emissives")]
	public List<Color> emissiveColors;

	[Header("Particles")]
	public Color particleColor;
}
