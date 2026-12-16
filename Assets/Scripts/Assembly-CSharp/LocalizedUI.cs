using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

[CreateAssetMenu(menuName = "MiSide/LocalizedUIText")]
public class LocalizedUI : ScriptableObject
{
	public LocalizedString textKey;

	public string backupText;

	public string GetText()
	{
		if (UICsvLocalization.TryTranslate(backupText, out var translated))
		{
			return translated;
		}
		if (textKey != null && !textKey.IsEmpty)
		{
			string localizedString = textKey.GetLocalizedString();
			if (!string.IsNullOrEmpty(localizedString))
			{
				return localizedString;
			}
		}
		return backupText;
	}

	public void ApplyTo(Text uiText, bool autoUpdate = false)
	{
		if (uiText == null)
		{
			return;
		}
		if (UICsvLocalization.TryTranslate(backupText, out var translated))
		{
			uiText.text = translated;
		}
		else if (textKey != null && !textKey.IsEmpty)
		{
			if (autoUpdate)
			{
				textKey.StringChanged += (string val) =>
				{
					uiText.text = val;
				};
				return;
			}
			AsyncOperationHandle<string> localizedStringAsync = textKey.GetLocalizedStringAsync();
			localizedStringAsync.Completed += (AsyncOperationHandle<string> handle) =>
			{
				uiText.text = handle.Result;
			};
		}
		else if (!string.IsNullOrEmpty(backupText))
		{
			uiText.text = backupText;
		}
	}

	public void ApplyTo(TextMeshProUGUI tmpText, bool autoUpdate = false)
	{
		if (tmpText == null)
		{
			return;
		}
		if (UICsvLocalization.TryTranslate(backupText, out var translated))
		{
			tmpText.text = translated;
		}
		else if (textKey != null && !textKey.IsEmpty)
		{
			if (autoUpdate)
			{
				textKey.StringChanged += (string val) =>
				{
					tmpText.text = val;
				};
				return;
			}
			AsyncOperationHandle<string> localizedStringAsync = textKey.GetLocalizedStringAsync();
			localizedStringAsync.Completed += (AsyncOperationHandle<string> handle) =>
			{
				tmpText.text = handle.Result;
			};
		}
		else if (!string.IsNullOrEmpty(backupText))
		{
			tmpText.text = backupText;
		}
	}
}
