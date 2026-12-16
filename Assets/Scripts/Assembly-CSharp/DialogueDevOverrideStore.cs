using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class DialogueDevOverrideStore
{
	[Serializable]
	private class OverrideFile
	{
		public List<TextOverride> texts = new List<TextOverride>();

		public List<AudioOverride> audios = new List<AudioOverride>();
	}

	[Serializable]
	private class TextOverride
	{
		public string nodeKey;

		public string languageCode;

		public string text;
	}

	[Serializable]
	private class AudioOverride
	{
		public string nodeKey;

		public string languageCode;

		public string filePath;

		[NonSerialized]
		public AudioClip loadedClip;
	}

	private static OverrideFile file;

	private static bool loaded;

	public static string SavePath => Path.Combine(Application.persistentDataPath, "DialogueDevOverrides.json");

	public static void Load()
	{
	}

	public static void Save()
	{
	}

	public static string MakeKey(DialogueTree tree, DialogueNode node)
	{
		string obj = ((tree != null) ? tree.gameObject.name : "NoTree");
		string text = ((node != null) ? node.name : "NoNode");
		return obj + "::" + text;
	}

	public static string GetText(string nodeKey, string languageCode, string fallback)
	{
		return fallback;
	}

	public static void SetText(string nodeKey, string languageCode, string text)
	{
	}

	public static AudioClip GetAudio(string nodeKey, string languageCode, AudioClip fallback)
	{
		return fallback;
	}

	public static IEnumerator LoadAudioOverrideFromFile(string nodeKey, string languageCode, string filePath, Action<bool, string> onDone = null)
	{
		yield break;
	}

	public static void ClearNodeOverrides(string nodeKey)
	{
	}

	private static TextOverride FindText(string nodeKey, string languageCode)
	{
		languageCode = Normalize(languageCode);
		foreach (TextOverride text in file.texts)
		{
			if (!(text.nodeKey != nodeKey) && LanguageMatches(Normalize(text.languageCode), languageCode))
			{
				return text;
			}
		}
		return null;
	}

	private static AudioOverride FindAudio(string nodeKey, string languageCode)
	{
		languageCode = Normalize(languageCode);
		foreach (AudioOverride audio in file.audios)
		{
			if (!(audio.nodeKey != nodeKey) && LanguageMatches(Normalize(audio.languageCode), languageCode))
			{
				return audio;
			}
		}
		return null;
	}

	private static bool LanguageMatches(string entryCode, string targetCode)
	{
		if (entryCode == targetCode)
		{
			return true;
		}
		if (entryCode.StartsWith(targetCode + "-", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (targetCode.StartsWith(entryCode + "-", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	private static string Normalize(string code)
	{
		if (string.IsNullOrWhiteSpace(code))
		{
			return string.Empty;
		}
		return code.Trim().Replace("_", "-").ToLowerInvariant();
	}

	private static AudioType GetAudioType(string path)
	{
		switch (Path.GetExtension(path).ToLowerInvariant())
		{
		case ".wav":
			return AudioType.WAV;
		case ".ogg":
			return AudioType.OGGVORBIS;
		case ".mp3":
			return AudioType.MPEG;
		case ".aif":
		case ".aiff":
			return AudioType.AIFF;
		default:
			return AudioType.UNKNOWN;
		}
	}
}
