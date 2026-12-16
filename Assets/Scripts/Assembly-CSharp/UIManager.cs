using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UIManager : MonoBehaviour
{
	public UIThemeData ambientTheme;

	public UIThemeData characterTheme;

	private List<IThemeableUI> themeableElements;

	private List<NewIThemeableUI> newThemeableElements;

	private void Awake()
	{
		themeableElements = Object.FindObjectsOfType<MonoBehaviour>().OfType<IThemeableUI>().ToList();
		newThemeableElements = Object.FindObjectsOfType<MonoBehaviour>().OfType<NewIThemeableUI>().ToList();
		ApplyThemes(ambientTheme, characterTheme);
	}

	public void FindThemeableElements(bool apply)
	{
		themeableElements = Object.FindObjectsOfType<MonoBehaviour>().OfType<IThemeableUI>().ToList();
		newThemeableElements = Object.FindObjectsOfType<MonoBehaviour>().OfType<NewIThemeableUI>().ToList();
		if (apply)
		{
			ApplyThemes(ambientTheme, characterTheme);
		}
	}

	public void ApplyThemes(UIThemeData ambient, UIThemeData character)
	{
		ambientTheme = ambient;
		characterTheme = character;
		foreach (IThemeableUI themeableElement in themeableElements)
		{
			if (themeableElement is ThemeableUI themeableUI)
			{
				if (themeableUI.useCharacterTheme)
				{
					themeableUI.ApplyTheme(characterTheme);
				}
				else
				{
					themeableUI.ApplyTheme(ambientTheme);
				}
			}
		}
	}

	public void ApplyTheme(bool character = false)
	{
		foreach (IThemeableUI themeableElement in themeableElements)
		{
			if (themeableElement is ThemeableUI themeableUI)
			{
				if (character && themeableUI.useCharacterTheme)
				{
					themeableUI.ApplyTheme(characterTheme);
				}
				else if (!character && !themeableUI.useCharacterTheme)
				{
					themeableUI.ApplyTheme(ambientTheme);
				}
			}
		}
	}
}
