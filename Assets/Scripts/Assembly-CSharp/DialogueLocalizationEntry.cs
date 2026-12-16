using System;
using UnityEngine;

[Serializable]
public class DialogueLocalizationEntry
{
	public string languageCode;

	[TextArea(2, 6)]
	public string text;

	[Header("Localized Voice Line")]
	public AudioClip voiceClip;
}
