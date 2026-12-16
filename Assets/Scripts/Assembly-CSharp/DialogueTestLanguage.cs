using System;
using System.Text;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.ResourceManagement.AsyncOperations;

public static class DialogueTestLanguage
{
	public struct LanguageOption
	{
		public string code;

		public string displayName;

		public LanguageOption(string code, string displayName)
		{
			this.code = code;
			this.displayName = displayName;
		}
	}

	private const string OldPlayerPrefsKey = "Dialogue.TestLanguageOverride";

	private const string TextPlayerPrefsKey = "Dialogue.TestTextLanguageOverride";

	private const string VoicePlayerPrefsKey = "Dialogue.TestVoiceLanguageOverride";

	public static readonly LanguageOption[] Languages = new LanguageOption[22]
	{
		new LanguageOption("en", "English"),
		new LanguageOption("ru", "Russian"),
		new LanguageOption("pt-PT", "Portuguese Portugal"),
		new LanguageOption("ru-old", "Russian Old"),
		new LanguageOption("es", "Spanish Spain"),
		new LanguageOption("es-MX", "Spanish Mexico"),
		new LanguageOption("zh-CN", "Chinese Simplified"),
		new LanguageOption("fr", "French"),
		new LanguageOption("pl", "Polish"),
		new LanguageOption("vi", "Vietnamese"),
		new LanguageOption("ro", "Romanian"),
		new LanguageOption("id", "Indonesian"),
		new LanguageOption("fil", "Filipino"),
		new LanguageOption("tr", "Turkish"),
		new LanguageOption("it", "Italian"),
		new LanguageOption("sk", "Slovak"),
		new LanguageOption("de", "German"),
		new LanguageOption("pt-BR", "Portuguese Brazil"),
		new LanguageOption("nl", "Dutch"),
		new LanguageOption("ja", "Japanese"),
		new LanguageOption("uk", "Ukrainian"),
		new LanguageOption("si", "Sinhala")
	};

	public static string TextOverrideLanguageCode => PlayerPrefs.GetString("Dialogue.TestTextLanguageOverride", PlayerPrefs.GetString("Dialogue.TestLanguageOverride", string.Empty));

	public static string VoiceOverrideLanguageCode => PlayerPrefs.GetString("Dialogue.TestVoiceLanguageOverride", string.Empty);

	public static bool HasTextOverride => !string.IsNullOrWhiteSpace(TextOverrideLanguageCode);

	public static bool HasVoiceOverride => !string.IsNullOrWhiteSpace(VoiceOverrideLanguageCode);

	public static string OverrideLanguageCode => TextOverrideLanguageCode;

	public static bool HasOverride => HasTextOverride;

	public static event Action TextLanguageChanged;

	public static void SetTextOverride(string languageCode)
	{
		string text = NormalizeLanguageCode(languageCode);
		PlayerPrefs.SetString("Dialogue.TestTextLanguageOverride", text);
		PlayerPrefs.DeleteKey("Dialogue.TestLanguageOverride");
		PlayerPrefs.Save();
		ApplyUnityTextLocale(text);
		TextLanguageChanged?.Invoke();
		Debug.Log("[DialogueTestLanguage] Text language override set to: " + text);
	}

	public static void SetVoiceOverride(string languageCode)
	{
		string text = NormalizeLanguageCode(languageCode);
		PlayerPrefs.SetString("Dialogue.TestVoiceLanguageOverride", text);
		PlayerPrefs.Save();
		Debug.Log("[DialogueTestLanguage] Voice language override set to: " + text);
	}

	public static void ClearTextOverride()
	{
		PlayerPrefs.DeleteKey("Dialogue.TestTextLanguageOverride");
		PlayerPrefs.DeleteKey("Dialogue.TestLanguageOverride");
		PlayerPrefs.Save();
		ApplyUnityTextLocale("en");
		TextLanguageChanged?.Invoke();
		Debug.Log("[DialogueTestLanguage] Text language override cleared.");
	}

	public static void ClearVoiceOverride()
	{
		PlayerPrefs.DeleteKey("Dialogue.TestVoiceLanguageOverride");
		PlayerPrefs.Save();
		Debug.Log("[DialogueTestLanguage] Voice language override cleared.");
	}

	public static void ClearAllOverrides()
	{
		PlayerPrefs.DeleteKey("Dialogue.TestTextLanguageOverride");
		PlayerPrefs.DeleteKey("Dialogue.TestVoiceLanguageOverride");
		PlayerPrefs.DeleteKey("Dialogue.TestLanguageOverride");
		PlayerPrefs.Save();
		ApplyUnityTextLocale("en");
		TextLanguageChanged?.Invoke();
		Debug.Log("[DialogueTestLanguage] All dialogue test overrides cleared.");
	}

	public static string ResolveTextLanguage(string realLanguageCode)
	{
		if (HasTextOverride)
		{
			return TextOverrideLanguageCode;
		}
		return NormalizeLanguageCode(realLanguageCode);
	}

	public static string ResolveVoiceLanguage(string realLanguageCode, string resolvedTextLanguageCode)
	{
		if (HasVoiceOverride)
		{
			return VoiceOverrideLanguageCode;
		}
		return NormalizeLanguageCode(string.IsNullOrWhiteSpace(resolvedTextLanguageCode) ? realLanguageCode : resolvedTextLanguageCode);
	}

	public static void SetOverride(string languageCode)
	{
		SetTextOverride(languageCode);
	}

	public static void ClearOverride()
	{
		ClearTextOverride();
	}

	public static string ResolveLanguage(string realLanguageCode)
	{
		return ResolveTextLanguage(realLanguageCode);
	}

	public static void ApplySavedTextOverrideToUnityLocale(string fallbackLanguageCode = "en")
	{
		ApplyUnityTextLocale(ResolveTextLanguage(fallbackLanguageCode));
		TextLanguageChanged?.Invoke();
	}

	public static string NormalizeLanguageCode(string languageCode)
	{
		if (string.IsNullOrWhiteSpace(languageCode))
		{
			return string.Empty;
		}
		return languageCode.Trim().Replace('_', '-').ToLowerInvariant();
	}

	private static void ApplyUnityTextLocale(string languageCode)
	{
		string normalized = NormalizeLanguageCode(languageCode);
		if (string.IsNullOrWhiteSpace(normalized))
		{
			normalized = "en";
		}
		AsyncOperationHandle<LocalizationSettings> initializationOperation = LocalizationSettings.InitializationOperation;
		if (initializationOperation.IsDone)
		{
			ApplyUnityTextLocaleNow(normalized);
			return;
		}
		initializationOperation.Completed += (AsyncOperationHandle<LocalizationSettings> _) =>
		{
			ApplyUnityTextLocaleNow(normalized);
		};
	}

	private static void ApplyUnityTextLocaleNow(string languageCode)
	{
		string text = NormalizeLanguageCode(languageCode);
		if (LocalizationSettings.AvailableLocales == null)
		{
			Debug.LogWarning("[DialogueTestLanguage] LocalizationSettings.AvailableLocales is null.");
			return;
		}
		foreach (Locale locale in LocalizationSettings.AvailableLocales.Locales)
		{
			if (!(locale == null))
			{
				string text2 = NormalizeLanguageCode(locale.Identifier.Code);
				bool num = text2 == text;
				bool flag = text2.StartsWith(text + "-", StringComparison.OrdinalIgnoreCase) || text.StartsWith(text2 + "-", StringComparison.OrdinalIgnoreCase);
				if (num | flag)
				{
					LocalizationSettings.SelectedLocale = locale;
					Debug.Log("[DialogueTestLanguage] Unity Localization locale applied: " + locale.LocaleName + " (" + locale.Identifier.Code + ")");
					return;
				}
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Locale locale2 in LocalizationSettings.AvailableLocales.Locales)
		{
			if (!(locale2 == null))
			{
				stringBuilder.AppendLine(locale2.LocaleName + " (" + locale2.Identifier.Code + ")");
			}
		}
		Debug.LogWarning("[DialogueTestLanguage] Could not find Unity Locale for code: " + languageCode + "\nAvailable locales:\n" + stringBuilder);
		if (text != "en")
		{
			ApplyUnityTextLocaleNow("en");
		}
	}
}
