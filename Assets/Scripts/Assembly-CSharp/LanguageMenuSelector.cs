using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LanguageMenuSelector : MonoBehaviour
{
	private struct Choice
	{
		public readonly string Name;

		public readonly string Code;

		public Choice(string name, string code)
		{
			Name = name;
			Code = code;
		}
	}

	private static readonly Choice[] Choices = new Choice[22]
	{
		new Choice("English", "en"),
		new Choice("Russian", "ru"),
		new Choice("Russian (Old)", "ru-old"),
		new Choice("Portuguese", "pt-PT"),
		new Choice("Spanish", "es"),
		new Choice("Spanish (LATAM)", "es-MX"),
		new Choice("Chinese", "zh-CN"),
		new Choice("French", "fr"),
		new Choice("Polish", "pl"),
		new Choice("Vietnamese", "vi"),
		new Choice("Romanian", "ro"),
		new Choice("Indonesian", "id"),
		new Choice("Filipino", "fil"),
		new Choice("Turkish", "tr"),
		new Choice("Italian", "it"),
		new Choice("Slovak", "sk"),
		new Choice("German", "de"),
		new Choice("Portuguese (Brazil)", "pt-BR"),
		new Choice("Dutch", "nl"),
		new Choice("Japanese", "ja"),
		new Choice("Ukrainian", "uk"),
		new Choice("Sinhala", "si")
	};

	private static readonly HashSet<int> BoundButtons = new HashSet<int>();

	public static string DisplayName(string code)
	{
		Choice[] choices = Choices;
		for (int i = 0; i < choices.Length; i++)
		{
			Choice choice = choices[i];
			if (string.Equals(choice.Code, code, StringComparison.OrdinalIgnoreCase))
			{
				return choice.Name;
			}
		}
		return code;
	}

	public static void Bind(Transform root)
	{
		Transform transform = root.Find("Menus/Language Menu/Scroll View/Viewport/Content");
		if (transform != null)
		{
			Populate(transform);
		}
		UIButtonCore[] componentsInChildren = root.GetComponentsInChildren<UIButtonCore>(includeInactive: true);
		foreach (UIButtonCore uIButtonCore in componentsInChildren)
		{
			string text = null;
			Choice[] choices = Choices;
			for (int j = 0; j < choices.Length; j++)
			{
				Choice choice = choices[j];
				if (string.Equals(choice.Name, uIButtonCore.gameObject.name, StringComparison.OrdinalIgnoreCase))
				{
					text = choice.Code;
					break;
				}
			}
			if (text != null && BoundButtons.Add(uIButtonCore.GetInstanceID()))
			{
				string selectedCode = text;
				uIButtonCore.onClick.AddListener(() =>
				{
					SelectLanguage(selectedCode);
				});
			}
		}
	}

	private static void Populate(Transform content)
	{
		Transform transform = content.Find("English");
		if (transform == null)
		{
			return;
		}
		RectTransform rectTransform = content as RectTransform;
		RectTransform rectTransform2 = transform as RectTransform;
		Text componentInChildren = transform.GetComponentInChildren<Text>(includeInactive: true);
		if (componentInChildren == null)
		{
			return;
		}
		RectTransform rectTransform3 = componentInChildren.rectTransform;
		Vector3 localScale = rectTransform3.localScale;
		float num = rectTransform3.localPosition.x + rectTransform3.rect.xMin * localScale.x;
		int fontSize = componentInChildren.fontSize;
		float num2 = Mathf.Max(300f, (float)Choices.Length * 32.926f + 36f);
		rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, num2);
		for (int i = 0; i < Choices.Length; i++)
		{
			Choice choice = Choices[i];
			Transform transform2 = content.Find(choice.Name);
			if (transform2 == null)
			{
				transform2 = UnityEngine.Object.Instantiate(transform, content);
				transform2.name = choice.Name;
			}
			RectTransform rectTransform4 = transform2 as RectTransform;
			rectTransform4.anchoredPosition = new Vector2(rectTransform2.anchoredPosition.x, num2 * 0.5f - 18.702f - (float)i * 32.926f);
			transform2.SetSiblingIndex(i);
			Text componentInChildren2 = transform2.GetComponentInChildren<Text>(includeInactive: true);
			if (!(componentInChildren2 == null))
			{
				TextLocalizer component = componentInChildren2.GetComponent<TextLocalizer>();
				if (component != null)
				{
					component.enabled = false;
				}
				RectTransform rectTransform5 = componentInChildren2.rectTransform;
				float num3 = (rectTransform4.rect.xMax - rectTransform4.rect.width * 0.08f - num) / localScale.x;
				rectTransform5.localScale = localScale;
				rectTransform5.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num3);
				Vector3 localPosition = rectTransform5.localPosition;
				localPosition.x = num - rectTransform5.rect.xMin * localScale.x;
				localPosition.y = rectTransform4.rect.center.y;
				rectTransform5.localPosition = localPosition;
				componentInChildren2.text = choice.Name.ToUpperInvariant();
				componentInChildren2.alignment = TextAnchor.MiddleLeft;
				componentInChildren2.alignByGeometry = true;
				componentInChildren2.fontSize = fontSize;
				TextLocalizer.FitTextWidth(componentInChildren2, Mathf.Max(1f, num3 - 2f / componentInChildren2.pixelsPerUnit));
			}
		}
	}

	private static void SelectLanguage(string code)
	{
		SettingsManager settingsManager = UnityEngine.Object.FindObjectOfType<SettingsManager>();
		if (settingsManager == null || settingsManager.settings == null)
		{
			Debug.LogError("[LanguageMenuSelector] SettingsManager is missing.");
			return;
		}
		settingsManager.settings.language = code;
		settingsManager.SaveSettings();
		DialogueTestLanguage.ClearAllOverrides();
		DialogueTestLanguage.ApplySavedTextOverrideToUnityLocale(code);
		SettingsMenu[] array = UnityEngine.Object.FindObjectsOfType<SettingsMenu>(includeInactive: true);
		for (int i = 0; i < array.Length; i++)
		{
			array[i].RefreshLanguageDisplay();
		}
		Debug.Log("[LanguageMenuSelector] Saved language: " + code);
	}
}
