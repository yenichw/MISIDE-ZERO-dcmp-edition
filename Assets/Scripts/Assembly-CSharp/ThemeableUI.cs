using Coffee.UIEffects;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ThemeableUI : MonoBehaviour, IThemeableUI
{
	[Header("References")]
	public Image image;

	public TMP_Text TMP;

	public UIGradient gradient;

	public UIShadow shadow;

	public Text text;

	[Header("Types")]
	public bool useCharacterTheme;

	public bool useSecondaryGradient;

	public bool useSecondaryColor;

	public bool useAlpha;

	public bool isOutline;

	public bool useTextColor;

	public bool childComponents = true;

	private void Awake()
	{
		if (childComponents)
		{
			image = GetComponentInChildren<Image>();
			TMP = GetComponentInChildren<TMP_Text>();
			gradient = GetComponentInChildren<UIGradient>();
			shadow = GetComponentInChildren<UIShadow>();
		}
		else
		{
			image = GetComponent<Image>();
			TMP = GetComponent<TMP_Text>();
			gradient = GetComponent<UIGradient>();
			shadow = GetComponent<UIShadow>();
		}
	}

	public void ApplyTheme(UIThemeData theme)
	{
		if (text != null && gradient == null)
		{
			text.color = theme.textColor;
		}
		else if (text != null)
		{
			text.color = theme.backingColor;
		}
		if (shadow != null)
		{
			shadow.effectColor = theme.tertiaryColor;
		}
		if (image != null)
		{
			if (!useCharacterTheme && useAlpha && gradient == null)
			{
				image.color = theme.mainColorAlpha;
			}
			else if (useAlpha && useSecondaryColor)
			{
				image.color = theme.secondaryColorAlpha;
			}
			else if (useSecondaryColor && gradient == null)
			{
				image.color = theme.secondaryColor;
			}
			else if (gradient != null)
			{
				image.color = theme.backingColor2;
			}
			else if (isOutline)
			{
				image.color = theme.tertiaryColor;
			}
			else if (useTextColor)
			{
				image.color = theme.textColor;
			}
			else if (useAlpha)
			{
				image.color = theme.mainColorAlpha;
			}
			else
			{
				image.color = theme.mainColor;
			}
		}
		if (TMP != null)
		{
			TMP.color = theme.backingColor;
			if (TMP.enableVertexGradient)
			{
				TMP.colorGradientPreset = theme.tmpGradient;
			}
			if (TMP.outlineWidth != 0f)
			{
				TMP.outlineColor = theme.tertiaryColor;
			}
		}
		if (gradient != null)
		{
			gradient.color1 = theme.primaryGradientColor;
			gradient.color2 = theme.secondaryGradientColor;
			if (useSecondaryGradient)
			{
				gradient.color1 = theme.tertiaryGradientColor;
				gradient.color2 = theme.quaterniaryGradientColor;
			}
		}
		UIButtonCore component = GetComponent<UIButtonCore>();
		if (component != null)
		{
			component.RefreshCache();
		}
	}
}
