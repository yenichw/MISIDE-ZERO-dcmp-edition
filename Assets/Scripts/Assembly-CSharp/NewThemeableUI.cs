using Coffee.UIEffects;
using UnityEngine;
using UnityEngine.UI;

public class NewThemeableUI : MonoBehaviour, NewIThemeableUI
{
	[Header("References")]
	public Image image;

	public UIGradient gradient;

	public UIShadow shadow;

	public Text legacyText;

	[Header("Theme Indexes")]
	public int imageColorIndex = -1;

	public int textColorIndex = -1;

	public int shadowColorIndex = -1;

	public int gradientTopColorIndex = -1;

	public int gradientBottomColorIndex = -1;

	public int tmpGradientIndex = -1;

	public int tmpMaterialIndex = -1;

	[Header("Options")]
	public bool useCharacterTheme;

	public bool useAlpha;

	private void Start()
	{
	}

	public void ApplyTheme(NewUIThemeData theme)
	{
		if (image != null && imageColorIndex >= 0)
		{
			image.color = GetColor(imageColorIndex);
		}
		if (legacyText != null && textColorIndex >= 0)
		{
			legacyText.color = GetColor(textColorIndex);
		}
		if (shadow != null && shadowColorIndex >= 0)
		{
			shadow.effectColor = GetColor(shadowColorIndex);
		}
		if (gradient != null)
		{
			gradient.color1 = GetColor(gradientTopColorIndex);
			gradient.color2 = GetColor(gradientBottomColorIndex);
		}
		Color GetColor(int index)
		{
			if (index < 0 || index >= theme.themeColors.Count)
			{
				return Color.white;
			}
			return theme.themeColors[index];
		}
	}
}
