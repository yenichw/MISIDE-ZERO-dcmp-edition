using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

public class DialogueGeneric : MonoBehaviour
{
	public PlayerInterface playerInterface;

	public UIGroupController UIGroup;

	public GameObject optionBase;

	public Vector2 optionDistance = new Vector2(4f, -16f);

	public int currentInt;

	public List<DialogueSet> dialogueSets;

	private DialogueSet currentSet;

	public LAIKFunctions playerLAIK;

	private bool open;

	private bool populatingOptions;

	private MitaInteract interact;

	private readonly HashSet<DialogueOption> completedOptions = new HashSet<DialogueOption>();

	private const string OldLanguagePrefsKey = "Dialogue.TestLanguageOverride";

	private const string TextLanguagePrefsKey = "Dialogue.TestTextLanguageOverride";

	private void OnEnable()
	{
		LocalizationSettings.SelectedLocaleChanged += OnSelectedLocaleChanged;
		DialogueTestLanguage.TextLanguageChanged += RefreshOptions;
	}

	private void OnDisable()
	{
		LocalizationSettings.SelectedLocaleChanged -= OnSelectedLocaleChanged;
		DialogueTestLanguage.TextLanguageChanged -= RefreshOptions;
	}

	private void OnSelectedLocaleChanged(Locale locale)
	{
		RefreshOptions();
	}

	private void RefreshOptions()
	{
		if (currentSet != null)
		{
			PopulateOptions(currentSet);
		}
	}

	private IEnumerator Start()
	{
		Debug.Log("[DialogueGeneric] Waiting for PlayerManager initialization...");
		while (!PlayerManager.instance || !PlayerManager.instance.playerInterface || !PlayerManager.instance.playerInterface.dialogues)
		{
			yield return null;
		}
		Debug.Log("[DialogueGeneric] PlayerManager and interface initialized! Initializing IK...");
		ApplySavedTextOverrideToUnityLocale(SettingsManager.GetSavedLanguageCode());
		playerInterface = PlayerManager.instance.playerInterface;
		UIGroup = playerInterface.dialogues;
		if (UIGroup == null)
		{
			Debug.LogError("[DialogueGeneric] UIGroup is STILL null after assignment. Check inspector.");
			yield break;
		}
		yield return new WaitForEndOfFrame();
		playerLAIK = PlayerManager.instance.IK.GetComponentInChildren<LAIKFunctions>();
		if (playerLAIK == null)
		{
			Debug.LogWarning("[DialogueGeneric] No PlayerLAIK found.");
		}
		if (dialogueSets == null || dialogueSets.Count == 0)
		{
			Debug.LogError("[DialogueGeneric] No dialogue sets assigned!");
			yield break;
		}
		interact = GetComponent<MitaInteract>();
		currentInt = Mathf.Clamp(currentInt, 0, dialogueSets.Count - 1);
		currentSet = dialogueSets[currentInt];
		PopulateOptions(currentSet);
	}

	private void Update()
	{
		if (open && Input.GetKeyDown(KeyCode.Escape))
		{
			CloseMenu();
		}
	}

	public void OpenMenu()
	{
		ApplySavedTextOverrideToUnityLocale(SettingsManager.GetSavedLanguageCode());
		if (currentSet != null)
		{
			PopulateOptions(currentSet);
		}
		PlayerManager.instance.DialogueToggle(enable: false);
		UIGroup.ShowGroup();
		if (playerLAIK != null)
		{
			playerLAIK.AssignTarget(interact.mitaManager.IK.face.gameObject);
		}
		interact.mitaManager.state = MitaState.Interacting;
		open = true;
	}

	public void CloseMenu()
	{
		open = false;
		if (playerLAIK != null)
		{
			playerLAIK.ClearTarget(enable: true);
		}
		interact.mitaManager.state = MitaState.Idle;
		StartCoroutine(CloseMenuRoutine());
		UIGroup.HideGroup();
	}

	private IEnumerator CloseMenuRoutine()
	{
		yield return new WaitForEndOfFrame();
		PlayerManager.instance.DialogueToggle(enable: true);
	}

	public void PopulateOptions(DialogueSet set)
	{
		if (populatingOptions)
		{
			return;
		}
		populatingOptions = true;
		try
		{
			PopulateOptionsNow(set);
		}
		finally
		{
			populatingOptions = false;
		}
	}

	private void PopulateOptionsNow(DialogueSet set)
	{
		if (set == null || set.dialogues == null || optionBase == null)
		{
			return;
		}
		if (playerInterface == null || playerInterface.dialogues == null)
		{
			Debug.LogError("[DialogueGeneric] Cannot populate options because playerInterface.dialogues is null.");
			return;
		}
		ApplySavedTextOverrideToUnityLocale(SettingsManager.GetSavedLanguageCode());
		Transform transform = playerInterface.dialogues.transform.Find("Options Container");
		if (transform == null)
		{
			Debug.LogError("[DialogueGeneric] Could not find Options Container.");
			return;
		}
		foreach (Transform item in transform)
		{
			item.gameObject.SetActive(value: false);
			UnityEngine.Object.Destroy(item.gameObject);
		}
		string testTextLanguage = GetTestTextLanguage(SettingsManager.GetSavedLanguageCode());
		string text = DialogueTestLanguage.ResolveVoiceLanguage(null, testTextLanguage);
		Debug.Log("[DialogueGeneric] Populating options. Text=" + testTextLanguage + ", Voice=" + text);
		List<RectTransform> list = new List<RectTransform>();
		foreach (DialogueOption dialogue in set.dialogues)
		{
			if (dialogue == null)
			{
				continue;
			}
			DialogueOption currentOption = dialogue;
			GameObject gameObject = UnityEngine.Object.Instantiate(optionBase, transform);
			gameObject.SetActive(value: true);
			Text componentInChildren = gameObject.GetComponentInChildren<Text>();
			TextLocalizer[] componentsInChildren = gameObject.GetComponentsInChildren<TextLocalizer>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].enabled = false;
			}
			if (componentInChildren != null && currentOption.description != null)
			{
				componentInChildren.font = LocalizedFont.ForLanguage(testTextLanguage, componentInChildren.font);
				componentInChildren.text = currentOption.description.GetText();
			}
			RectTransform rectTransform = gameObject.transform as RectTransform;
			if (rectTransform != null)
			{
				FitOptionText(rectTransform, componentInChildren);
				list.Add(rectTransform);
			}
			UIButtonCore btn = gameObject.GetComponent<UIButtonCore>();
			if (!(btn != null))
			{
				continue;
			}
			btn.on = !completedOptions.Contains(currentOption);
			btn.onClick.AddListener(() =>
			{
				string testTextLanguage2 = GetTestTextLanguage(SettingsManager.GetSavedLanguageCode());
				string text2 = DialogueTestLanguage.ResolveVoiceLanguage(null, testTextLanguage2);
				Debug.Log("[DialogueGeneric] Starting dialogue. Text=" + testTextLanguage2 + ", Voice=" + text2);
				CloseMenu();
				if (currentOption.tree != null)
				{
					currentOption.tree.StartDialogue(testTextLanguage2, text2);
				}
				if (currentOption.disableAfter)
				{
					btn.on = false;
					completedOptions.Add(currentOption);
				}
			});
			if (set.dialogues.Count > 0 && currentOption == set.dialogues[set.dialogues.Count - 1] && set.switchAfterClear)
			{
				btn.onClick.AddListener(() =>
				{
					SwitchOptions(currentInt + 1);
				});
			}
		}
		LayoutOptions(transform as RectTransform, list);
	}

	private static void FitOptionText(RectTransform option, Text label)
	{
		if (label == null)
		{
			return;
		}
		RectTransform rectTransform = label.rectTransform;
		if (rectTransform.parent == option && rectTransform.localScale.x > 0f)
		{
			float num = rectTransform.localPosition.x - rectTransform.rect.width * rectTransform.localScale.x * rectTransform.pivot.x;
			float num2 = Mathf.Max(4f, num - option.rect.xMin);
			float num3 = (option.rect.xMax - num2 - num) / rectTransform.localScale.x;
			if (num3 > 0f)
			{
				rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num3);
				Vector3 localPosition = rectTransform.localPosition;
				localPosition.x = num + num3 * rectTransform.localScale.x * rectTransform.pivot.x;
				rectTransform.localPosition = localPosition;
			}
		}
		label.horizontalOverflow = HorizontalWrapMode.Wrap;
		label.verticalOverflow = VerticalWrapMode.Truncate;
		float num4 = Mathf.Max(rectTransform.rect.height, label.preferredHeight);
		rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num4);
		if (rectTransform != option)
		{
			option.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, Mathf.Max(option.rect.height, num4 * Mathf.Abs(rectTransform.localScale.y) + Mathf.Abs(rectTransform.localPosition.y) * 2f + 8f));
		}
	}

	private void LayoutOptions(RectTransform parent, List<RectTransform> options)
	{
		if (options.Count == 0)
		{
			return;
		}
		float num = Mathf.Max(4f, Mathf.Abs(optionDistance.y) - options[0].rect.height * Mathf.Abs(options[0].localScale.y));
		float num2 = num * (float)(options.Count - 1);
		foreach (RectTransform option in options)
		{
			num2 += option.rect.height * Mathf.Abs(option.localScale.y);
		}
		Vector3 localPosition = options[0].localPosition;
		float num3 = localPosition.y + options[0].rect.height * Mathf.Abs(options[0].localScale.y) * (1f - options[0].pivot.y);
		float num4 = 1f;
		if (parent != null && parent.rect.height > 0f)
		{
			num3 = Mathf.Min(num3, parent.rect.yMax);
			float num5 = num3 - parent.rect.yMin;
			if (num5 > 0f && num2 > num5)
			{
				num4 = num5 / num2;
			}
		}
		for (int i = 0; i < options.Count; i++)
		{
			RectTransform rectTransform = options[i];
			rectTransform.localScale *= num4;
			float num6 = rectTransform.rect.height * Mathf.Abs(rectTransform.localScale.y);
			Vector3 localPosition2 = rectTransform.localPosition;
			localPosition2.x = localPosition.x + optionDistance.x * (float)i * num4;
			localPosition2.y = num3 - num6 * (1f - rectTransform.pivot.y);
			rectTransform.localPosition = localPosition2;
			num3 -= num6 + num * num4;
		}
	}

	public void SwitchOptions(int index)
	{
		if (index >= 0 && index < dialogueSets.Count)
		{
			currentInt = index;
			currentSet = dialogueSets[index];
			PopulateOptions(currentSet);
		}
	}

	public void CloseInteraction()
	{
	}

	private static string NormalizeLanguageCode(string languageCode)
	{
		if (string.IsNullOrWhiteSpace(languageCode))
		{
			return string.Empty;
		}
		return languageCode.Trim().Replace('_', '-').ToLowerInvariant();
	}

	private static string GetTestTextLanguage(string fallbackLanguageCode = "en")
	{
		string text = PlayerPrefs.GetString("Dialogue.TestTextLanguageOverride", PlayerPrefs.GetString("Dialogue.TestLanguageOverride", string.Empty));
		if (string.IsNullOrWhiteSpace(text))
		{
			return NormalizeLanguageCode(fallbackLanguageCode);
		}
		return NormalizeLanguageCode(text);
	}

	private static void ApplySavedTextOverrideToUnityLocale(string fallbackLanguageCode = "en")
	{
		ApplyUnityTextLocale(GetTestTextLanguage(fallbackLanguageCode));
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
			Debug.LogWarning("[DialogueGeneric] LocalizationSettings.AvailableLocales is null.");
			return;
		}
		foreach (Locale locale in LocalizationSettings.AvailableLocales.Locales)
		{
			if (locale == null)
			{
				continue;
			}
			string text2 = NormalizeLanguageCode(locale.Identifier.Code);
			bool num = text2 == text;
			bool flag = text2.StartsWith(text + "-", StringComparison.OrdinalIgnoreCase) || text.StartsWith(text2 + "-", StringComparison.OrdinalIgnoreCase);
			if (num | flag)
			{
				if (LocalizationSettings.SelectedLocale != locale)
				{
					LocalizationSettings.SelectedLocale = locale;
				}
				Debug.Log("[DialogueGeneric] Locale applied: " + locale.LocaleName + " (" + locale.Identifier.Code + ")");
				return;
			}
		}
		Debug.LogWarning("[DialogueGeneric] Could not find Unity Locale for code: " + languageCode);
	}
}
