using TMPro;
using UnityEngine;

[CreateAssetMenu(menuName = "MiSide/UI Theme")]
public class UIThemeData : ScriptableObject
{
	public string characterName;

	[Header("Colors")]
	public Color mainColor;

	public Color mainColorAlpha;

	public Color secondaryColor;

	public Color secondaryColorAlpha;

	public Color tertiaryColor;

	public Color textColor;

	public Color highlight;

	public Color highlight2;

	[Header("Gradient")]
	public Color primaryGradientColor;

	public Color secondaryGradientColor;

	public Color tertiaryGradientColor;

	public Color quaterniaryGradientColor;

	[Header("Base")]
	public Color backingColor;

	public Color backingColor2;

	[Header("TextMeshPro")]
	public TMP_ColorGradient tmpGradient;

	public Material material;
}
