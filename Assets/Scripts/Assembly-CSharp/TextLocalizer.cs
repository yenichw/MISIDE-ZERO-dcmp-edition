using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class TextLocalizer : MonoBehaviour, ILocalization
{
	[SerializeField]
	private bool liveUpdate;

	public LocalizedUI textKey;

	[Tooltip("Wrap long prose to the nearest scroll viewport, retaining its top edge.")]
	public bool wrapWithinViewport;

	[SerializeField]
	[Tooltip("Keep the label on one line within its authored width.")]
	private bool fitSingleLine;

	[Tooltip("A separately styled word placed after this label, such as the selected character name.")]
	public RectTransform followingText;

	private Text text;

	private TextMeshProUGUI TMP;

	private string originalText;

	private int originalFontSize;

	private Font originalFont;

	private TMP_FontAsset originalTmpFont;

	private Material originalTmpMaterial;

	private Text followingLabel;

	private float followingGap;

	private Coroutine layoutRoutine;

	private bool localeSubscribed;

	private SliderFeedback sliderFeedback;

	private void Awake()
	{
		text = GetComponent<Text>();
		TMP = GetComponent<TextMeshProUGUI>();
		sliderFeedback = GetComponentInParent<SliderFeedback>(includeInactive: true);
		originalText = ((text != null) ? text.text : ((TMP != null) ? TMP.text : string.Empty));
		if (TMP != null)
		{
			originalTmpFont = TMP.font;
			originalTmpMaterial = TMP.fontSharedMaterial;
		}
		if (text != null)
		{
			originalFont = text.font;
			originalFontSize = text.fontSize;
			if (followingText != null)
			{
				followingLabel = followingText.GetComponent<Text>();
				float num = text.rectTransform.localPosition.x - text.rectTransform.rect.width * text.rectTransform.localScale.x * text.rectTransform.pivot.x;
				float num2 = followingText.localPosition.x - followingText.rect.width * followingText.localScale.x * followingText.pivot.x;
				followingGap = Mathf.Max(0.5f, num2 - num - text.preferredWidth * text.rectTransform.localScale.x);
			}
		}
	}

	private void OnEnable()
	{
		var initOp = LocalizationSettings.InitializationOperation;
		if (initOp.IsDone)
		{
			LocalizationSettings.SelectedLocaleChanged += OnSelectedLocaleChanged;
			localeSubscribed = true;
		}
		else
		{
			initOp.Completed += delegate(UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<LocalizationSettings> op)
			{
				if (base.isActiveAndEnabled)
				{
					LocalizationSettings.SelectedLocaleChanged += OnSelectedLocaleChanged;
					localeSubscribed = true;
				}
			};
		}
		DialogueTestLanguage.TextLanguageChanged += ApplyLocale;
		if (followingLabel != null)
		{
			followingLabel.RegisterDirtyLayoutCallback(RefreshLayout);
		}
		ApplyLocale();
	}

	private void OnDisable()
	{
		if (localeSubscribed)
		{
			LocalizationSettings.SelectedLocaleChanged -= OnSelectedLocaleChanged;
			localeSubscribed = false;
		}
		DialogueTestLanguage.TextLanguageChanged -= ApplyLocale;
		if (followingLabel != null)
		{
			followingLabel.UnregisterDirtyLayoutCallback(RefreshLayout);
		}
		if (layoutRoutine != null)
		{
			StopCoroutine(layoutRoutine);
		}
		layoutRoutine = null;
		ApplyFont(string.Empty);
	}

	private void OnSelectedLocaleChanged(Locale locale)
	{
		ApplyLocale();
	}

	public void ApplyLocale()
	{
		ApplyFont(UICsvLocalization.CurrentLanguageCode);
		if (this.text != null && sliderFeedback != null && sliderFeedback.text == this.text)
		{
			this.text.text = sliderFeedback.GetDisplayText();
			RefreshLayout();
		}
		else if (textKey != null)
		{
			string text = textKey.GetText();
			if ((bool)this.text)
			{
				this.text.text = text;
			}
			if ((bool)TMP)
			{
				TMP.text = text;
			}
			RefreshLayout();
		}
		else if (!string.IsNullOrEmpty(originalText))
		{
			string text2 = (UICsvLocalization.TryTranslate(originalText, out var translated) ? translated : originalText);
			if ((bool)this.text)
			{
				this.text.text = text2;
			}
			if ((bool)TMP)
			{
				TMP.text = text2;
			}
			RefreshLayout();
		}
	}

	private void ApplyFont(string languageCode)
	{
		if (text != null)
		{
			text.font = LocalizedFont.ForLanguage(languageCode, originalFont);
		}
		if (!(TMP != null))
		{
			return;
		}
		TMP_FontAsset tMP_FontAsset = LocalizedFont.ForLanguage(languageCode, originalTmpFont);
		if (TMP.font != tMP_FontAsset)
		{
			TMP.font = tMP_FontAsset;
			if (tMP_FontAsset == originalTmpFont)
			{
				TMP.fontSharedMaterial = originalTmpMaterial;
			}
		}
	}

	private void RefreshLayout()
	{
		ApplyLayout();
		if (layoutRoutine == null && base.isActiveAndEnabled)
		{
			layoutRoutine = StartCoroutine(ApplyLayoutAfterCanvas());
		}
	}

	private IEnumerator ApplyLayoutAfterCanvas()
	{
		yield return null;
		ApplyLayout();
		layoutRoutine = null;
	}

	private void ApplyLayout()
	{
		if (text == null)
		{
			return;
		}
		text.fontSize = originalFontSize;
		if (followingText != null)
		{
			LayoutFollowingText();
		}
		if (wrapWithinViewport)
		{
			ScrollRect componentInParent = GetComponentInParent<ScrollRect>();
			if (componentInParent != null && componentInParent.viewport != null)
			{
				RectTransform rectTransform = text.rectTransform;
				Vector3[] array = new Vector3[4];
				componentInParent.viewport.GetWorldCorners(array);
				float x = rectTransform.InverseTransformPoint(array[0]).x;
				float x2 = rectTransform.InverseTransformPoint(array[2]).x;
				float num = Mathf.Abs(x2 - x) * 0.9f;
				if (num > 0f)
				{
					rectTransform.position += rectTransform.TransformVector(Vector3.right * ((x + x2) * 0.5f));
					rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num);
					text.resizeTextForBestFit = false;
					text.horizontalOverflow = HorizontalWrapMode.Wrap;
					text.verticalOverflow = VerticalWrapMode.Truncate;
					text.cachedTextGeneratorForLayout.Invalidate();
					float height = rectTransform.rect.height;
					float num2 = Mathf.Max(1f, text.preferredHeight);
					rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num2);
					rectTransform.anchoredPosition += Vector2.up * (height - num2) * (1f - rectTransform.pivot.y) * rectTransform.localScale.y;
				}
			}
		}
		else if (fitSingleLine)
		{
			FitTextWidth(text, text.rectTransform.rect.width);
		}
		else if (!text.resizeTextForBestFit)
		{
			FitControlLabel();
		}
	}

	private void LayoutFollowingText()
	{
		RectTransform rectTransform = text.rectTransform;
		float num = rectTransform.localPosition.x - rectTransform.rect.width * rectTransform.localScale.x * rectTransform.pivot.x;
		if (followingLabel != null && rectTransform.parent is RectTransform rectTransform2 && rectTransform.localScale.x > 0f)
		{
			float num2 = followingLabel.preferredWidth * followingText.localScale.x;
			float num3 = rectTransform2.rect.xMax - 3f - num2 - followingGap - num;
			FitTextWidth(text, num3 / rectTransform.localScale.x);
		}
		Vector3 localPosition = followingText.localPosition;
		localPosition.x = num + text.preferredWidth * rectTransform.localScale.x + followingGap + followingText.rect.width * followingText.localScale.x * followingText.pivot.x;
		followingText.localPosition = localPosition;
	}

	private void FitControlLabel()
	{
		RectTransform rectTransform = this.text.rectTransform;
		RectTransform rectTransform2 = rectTransform.parent as RectTransform;
		if (rectTransform2 == null || rectTransform2.GetComponent<Selectable>() == null || rectTransform.localScale.x <= 0f)
		{
			return;
		}
		float num = rectTransform.localPosition.x - rectTransform.rect.width * rectTransform.localScale.x * rectTransform.pivot.x;
		float num2 = rectTransform2.rect.xMax - rectTransform2.rect.width * 0.08f;
		Text text = ((sliderFeedback != null) ? sliderFeedback.text : null);
		foreach (Transform item in rectTransform2)
		{
			bool flag = text != null && text.resizeTextForBestFit && item == text.rectTransform;
			if (item == rectTransform || (!flag && item.GetComponentInChildren<Selectable>(includeInactive: true) == null && item.name != "Icon" && item.name != "Toggle(Backing)"))
			{
				continue;
			}
			RectTransform rectTransform3 = item as RectTransform;
			if (!(rectTransform3 == null) && rectTransform3.gameObject.activeSelf)
			{
				Vector3[] array = new Vector3[4];
				rectTransform3.GetWorldCorners(array);
				float x = rectTransform2.InverseTransformPoint(array[0]).x;
				float x2 = rectTransform2.InverseTransformPoint(array[2]).x;
				if (rectTransform3.localPosition.x > rectTransform.localPosition.x)
				{
					num2 = Mathf.Min(num2, x - 4f);
				}
				else
				{
					num = Mathf.Max(num, x2 + 4f);
				}
			}
		}
		float num3 = (num2 - num) / rectTransform.localScale.x;
		if (!(num3 <= 0f))
		{
			rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num3);
			Vector3 localPosition = rectTransform.localPosition;
			localPosition.x = num + num3 * rectTransform.localScale.x * rectTransform.pivot.x;
			rectTransform.localPosition = localPosition;
			FitTextWidth(this.text, Mathf.Max(1f, num3 - 2f / this.text.pixelsPerUnit));
			this.text.verticalOverflow = VerticalWrapMode.Truncate;
		}
	}

	internal static void FitTextWidth(Text label, float width)
	{
		if (!(width <= 0f))
		{
			label.resizeTextForBestFit = false;
			label.horizontalOverflow = HorizontalWrapMode.Overflow;
			label.cachedTextGeneratorForLayout.Invalidate();
			float preferredWidth = label.preferredWidth;
			if (preferredWidth > width)
			{
				label.fontSize = Mathf.Max(1, Mathf.FloorToInt((float)label.fontSize * width / preferredWidth));
			}
			while (label.fontSize > 1 && label.preferredWidth > width)
			{
				label.fontSize--;
			}
		}
	}
}
