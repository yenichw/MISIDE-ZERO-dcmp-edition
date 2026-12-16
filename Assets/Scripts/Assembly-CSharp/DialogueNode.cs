using System;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

[CreateAssetMenu(menuName = "Dialogue/Node")]
public class DialogueNode : ScriptableObject
{
	public LocalizedString dialogueKey;

	[TextArea(2, 6)]
	public string dialogueText;

	public DialogueLocalizationEntry[] localizedText;

	public DialogueNode[] nextNodes;

	[Header("Fallback / English Voice Line")]
	public AudioClip voiceClip;

	public string speakerName;

	public float delay = 0.75f;

	public string expression;

	public LookBehavior lookBehavior;

	public AnimationClip animClip;

	public string GetDialogueText(string languageCode)
	{
		string subtitleLanguageCode;
		return GetDialogueText(languageCode, out subtitleLanguageCode);
	}

	public string GetDialogueText(string languageCode, out string subtitleLanguageCode)
	{
		DialogueLocalizationEntry dialogueLocalizationEntry = FindBestLocalizationEntry(languageCode, requireText: true, requireVoice: false);
		if (dialogueLocalizationEntry != null)
		{
			subtitleLanguageCode = NormalizeLanguageCode(dialogueLocalizationEntry.languageCode);
			return dialogueLocalizationEntry.text;
		}
		if (dialogueKey != null && !dialogueKey.IsEmpty)
		{
			string localizedString = dialogueKey.GetLocalizedString();
			if (!string.IsNullOrWhiteSpace(localizedString))
			{
				subtitleLanguageCode = LocalizationSettings.SelectedLocale?.Identifier.Code ?? "en";
				return localizedString;
			}
		}
		subtitleLanguageCode = "en";
		return dialogueText;
	}

	public AudioClip GetVoiceClip(string languageCode, bool allowNeutralFallback = true)
	{
		string text = NormalizeLanguageCode(languageCode);
		DialogueLocalizationEntry dialogueLocalizationEntry = FindBestLocalizationEntry(text, requireText: false, requireVoice: true, allowNeutralFallback);
		if (dialogueLocalizationEntry != null)
		{
			return dialogueLocalizationEntry.voiceClip;
		}
		if (text.Length != 0 && !(text == "en") && (!allowNeutralFallback || !text.StartsWith("en-", StringComparison.Ordinal)))
		{
			return null;
		}
		return voiceClip;
	}

	private DialogueLocalizationEntry FindBestLocalizationEntry(string languageCode, bool requireText, bool requireVoice, bool allowNeutralFallback = true)
	{
		if (localizedText == null || localizedText.Length == 0 || string.IsNullOrWhiteSpace(languageCode))
		{
			return null;
		}
		string text = NormalizeLanguageCode(languageCode);
		DialogueLocalizationEntry[] array = localizedText;
		foreach (DialogueLocalizationEntry dialogueLocalizationEntry in array)
		{
			if (IsUsableEntry(dialogueLocalizationEntry, requireText, requireVoice) && NormalizeLanguageCode(dialogueLocalizationEntry.languageCode) == text)
			{
				return dialogueLocalizationEntry;
			}
		}
		int num = text.IndexOf('-');
		if (allowNeutralFallback && num > 0)
		{
			string text2 = text.Substring(0, num);
			array = localizedText;
			foreach (DialogueLocalizationEntry dialogueLocalizationEntry2 in array)
			{
				if (IsUsableEntry(dialogueLocalizationEntry2, requireText, requireVoice) && NormalizeLanguageCode(dialogueLocalizationEntry2.languageCode) == text2)
				{
					return dialogueLocalizationEntry2;
				}
			}
		}
		return null;
	}

	private static bool IsUsableEntry(DialogueLocalizationEntry entry, bool requireText, bool requireVoice)
	{
		if (entry == null || string.IsNullOrWhiteSpace(entry.languageCode))
		{
			return false;
		}
		if (requireText && string.IsNullOrWhiteSpace(entry.text))
		{
			return false;
		}
		if (requireVoice && entry.voiceClip == null)
		{
			return false;
		}
		return true;
	}

	private static string NormalizeLanguageCode(string languageCode)
	{
		return DialogueTestLanguage.NormalizeLanguageCode(languageCode);
	}
}
