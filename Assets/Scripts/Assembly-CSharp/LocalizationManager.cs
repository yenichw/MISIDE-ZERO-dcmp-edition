using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class LocalizationManager
{
	[Serializable]
	public class LocalizationWrapper
	{
		public LocalizationEntry[] entries;

		public Dictionary<string, string> ToDict()
		{
			return entries.ToDictionary((LocalizationEntry e) => e.key, (LocalizationEntry e) => e.value);
		}
	}

	[Serializable]
	public class LocalizationEntry
	{
		public string key;

		public string value;
	}

	private static Dictionary<string, string> localizedTexts;

	private static string currentLanguage = "en";

	public static void LoadLanguage(string langCode)
	{
		currentLanguage = langCode;
		string text = "Localization/" + langCode;
		TextAsset textAsset = Resources.Load<TextAsset>(text);
		if (textAsset == null)
		{
			Debug.LogError("[Localization] Could not find file at Resources/" + text + ".json");
			localizedTexts = new Dictionary<string, string>();
		}
		else
		{
			localizedTexts = JsonUtility.FromJson<LocalizationWrapper>(textAsset.text).ToDict();
		}
	}

	public static string GetLocalizedText(string key)
	{
		if (localizedTexts.TryGetValue(key, out var value))
		{
			return value;
		}
		return "[Missing:" + key + "]";
	}
}
