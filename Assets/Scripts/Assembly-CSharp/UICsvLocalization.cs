using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public static class UICsvLocalization
{
	private static readonly string[] Files = new string[3] { "Text/UI_Menus", "Text/UI_Scenes", "Text/UI_Interfaces" };

	private static readonly Dictionary<string, string> HeaderCodes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{ "EN", "en" },
		{ "RU", "ru" },
		{ "RU (Old)", "ru-old" },
		{ "PT-PT", "pt-PT" },
		{ "ES (SPA)", "es" },
		{ "ES (MX)", "es-MX" },
		{ "CN", "zh-CN" },
		{ "FR", "fr" },
		{ "PL", "pl" },
		{ "VN", "vi" },
		{ "RO", "ro" },
		{ "ID", "id" },
		{ "PH", "fil" },
		{ "TR", "tr" },
		{ "ITA", "it" },
		{ "SK", "sk" },
		{ "GER", "de" },
		{ "PT-BR", "pt-BR" },
		{ "NL", "nl" },
		{ "DT", "nl" },
		{ "JP", "ja" },
		{ "UA", "uk" },
		{ "SIN", "si" }
	};

	private static Dictionary<string, Dictionary<string, string>> rows;

	public static string CurrentLanguageCode
	{
		get
		{
			string textOverrideLanguageCode = DialogueTestLanguage.TextOverrideLanguageCode;
			if (!string.IsNullOrWhiteSpace(textOverrideLanguageCode))
			{
				return textOverrideLanguageCode;
			}
			string savedLanguageCode = SettingsManager.GetSavedLanguageCode();
			if (!string.IsNullOrWhiteSpace(savedLanguageCode))
			{
				return savedLanguageCode;
			}
			Locale selectedLocale = LocalizationSettings.SelectedLocale;
			if (!(selectedLocale != null))
			{
				return "en";
			}
			return selectedLocale.Identifier.Code;
		}
	}

	public static bool TryTranslate(string english, out string translated)
	{
		translated = english;
		if (string.IsNullOrWhiteSpace(english))
		{
			return false;
		}
		string text = DialogueTestLanguage.NormalizeLanguageCode(CurrentLanguageCode);
		if (string.IsNullOrEmpty(text) || text == "en")
		{
			return false;
		}
		EnsureLoaded();
		if (TryTranslateSingle(english, text, out translated))
		{
			return true;
		}
		if (english.IndexOf('\n') < 0)
		{
			return false;
		}
		string[] array = english.Split('\n');
		bool flag = false;
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i];
			string text3 = text2.Trim();
			if (TryTranslateSingle(text3, text, out var translated2))
			{
				int num = text2.IndexOf(text3, StringComparison.Ordinal);
				array[i] = text2.Substring(0, num) + translated2 + text2.Substring(num + text3.Length);
				flag = true;
			}
		}
		if (flag)
		{
			translated = string.Join("\n", array);
		}
		return flag;
	}

	private static bool TryTranslateSingle(string english, string language, out string translated)
	{
		translated = english;
		if (string.IsNullOrWhiteSpace(english))
		{
			return false;
		}
		string key = NormalizeKey(english);
		if (!rows.TryGetValue(key, out var value))
		{
			return false;
		}
		if (value.TryGetValue(language, out var value2) && !string.IsNullOrWhiteSpace(value2))
		{
			translated = value2;
			return true;
		}
		int num = language.IndexOf('-');
		if (num > 0 && value.TryGetValue(language.Substring(0, num), out value2) && !string.IsNullOrWhiteSpace(value2))
		{
			translated = value2;
			return true;
		}
		return false;
	}

	private static void EnsureLoaded()
	{
		if (rows != null)
		{
			return;
		}
		rows = new Dictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);
		string[] files = Files;
		foreach (string text in files)
		{
			TextAsset textAsset = Resources.Load<TextAsset>(text);
			if (textAsset == null)
			{
				Debug.LogWarning("[UICsvLocalization] Missing Resources/" + text + ".csv");
				continue;
			}
			List<List<string>> list = ParseCsv(textAsset.text);
			if (list.Count == 0)
			{
				continue;
			}
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			for (int j = 0; j < list[0].Count; j++)
			{
				if (HeaderCodes.TryGetValue(list[0][j].Trim(), out var value))
				{
					dictionary[j] = value;
				}
			}
			for (int k = 1; k < list.Count; k++)
			{
				List<string> list2 = list[k];
				if (list2.Count == 0 || string.IsNullOrWhiteSpace(list2[0]) || list2[0].TrimStart().StartsWith("//", StringComparison.Ordinal))
				{
					continue;
				}
				string key = NormalizeKey(list2[0]);
				if (!rows.TryGetValue(key, out var value2))
				{
					value2 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
					rows[key] = value2;
				}
				foreach (KeyValuePair<int, string> item in dictionary)
				{
					if (item.Key < list2.Count && !string.IsNullOrWhiteSpace(list2[item.Key]))
					{
						value2[item.Value] = list2[item.Key].Trim();
					}
				}
			}
		}
	}

	private static string NormalizeKey(string value)
	{
		value = value.Normalize(NormalizationForm.FormKC).ToLowerInvariant();
		StringBuilder stringBuilder = new StringBuilder(value.Length);
		bool flag = false;
		string text = value;
		foreach (char c in text)
		{
			if (char.IsLetterOrDigit(c))
			{
				if (flag && stringBuilder.Length > 0)
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.Append(c);
				flag = false;
			}
			else
			{
				flag = true;
			}
		}
		string text2 = stringBuilder.ToString();
		return text2 switch
		{
			"fov" => "fov field of view", 
			"camera fov" => "fov field of view", 
			"sfx" => "sfx sound effects", 
			"vsync" => "v sync", 
			"ambient occlusion" => "ambient occlusion ao", 
			"anti aliasing" => "anti aliasing aa", 
			"depth of field" => "depth of field dof", 
			"shadow quality" => "shadow quality shadows", 
			"world quality" => "world quality quality", 
			"general development" => "development", 
			"you can press one of the following keybinds to make sure they work as intended" => "you can press one of the keys to make sure they work as intended", 
			"winners of the art contest an event hosted by nick" => "winners of the art contest hosted by nick", 
			"click anywhere to go back to the main menu" => "click anywhere to return to the menu", 
			_ => text2, 
		};
	}

	private static List<List<string>> ParseCsv(string source)
	{
		List<List<string>> list = new List<List<string>>();
		List<string> list2 = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		for (int i = 0; i < source.Length; i++)
		{
			char c = source[i];
			if (flag)
			{
				if (c == '"' && i + 1 < source.Length && source[i + 1] == '"')
				{
					stringBuilder.Append('"');
					i++;
				}
				else if (c == '"')
				{
					flag = false;
				}
				else
				{
					stringBuilder.Append(c);
				}
				continue;
			}
			switch (c)
			{
			case '"':
				flag = true;
				break;
			case ',':
				list2.Add(stringBuilder.ToString());
				stringBuilder.Clear();
				break;
			case '\n':
			case '\r':
				if (c == '\r' && i + 1 < source.Length && source[i + 1] == '\n')
				{
					i++;
				}
				list2.Add(stringBuilder.ToString());
				stringBuilder.Clear();
				list.Add(list2);
				list2 = new List<string>();
				break;
			default:
				stringBuilder.Append(c);
				break;
			}
		}
		if (stringBuilder.Length > 0 || list2.Count > 0)
		{
			list2.Add(stringBuilder.ToString());
			list.Add(list2);
		}
		return list;
	}
}
