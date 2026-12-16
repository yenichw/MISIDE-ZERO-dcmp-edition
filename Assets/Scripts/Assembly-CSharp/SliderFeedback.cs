using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SliderFeedback : MonoBehaviour
{
	public List<TextValues> list;

	public Slider slider;

	public Text text;

	public bool displayNumber = true;

	private bool frameRateReadout;

	private void Start()
	{
		SettingsMenu[] array = Object.FindObjectsOfType<SettingsMenu>(includeInactive: true);
		foreach (SettingsMenu settingsMenu in array)
		{
			if (slider != null && settingsMenu.fpsSlider == slider)
			{
				frameRateReadout = true;
				break;
			}
		}
		UpdateText();
		if (slider != null)
		{
			slider.onValueChanged.AddListener(OnValueChanged);
		}
	}

	private void OnDestroy()
	{
		if (slider != null)
		{
			slider.onValueChanged.RemoveListener(OnValueChanged);
		}
	}

	private void OnValueChanged(float value)
	{
		UpdateText();
	}

	private void UpdateText()
	{
		if (text != null)
		{
			text.text = GetDisplayText();
		}
	}

	public string GetDisplayText()
	{
		if (slider == null)
		{
			return string.Empty;
		}
		int num = Mathf.RoundToInt(slider.value);
		if (displayNumber)
		{
			return num.ToString();
		}
		if (frameRateReadout)
		{
			int frameRateLimit = SettingsManager.GetFrameRateLimit(slider.value, Application.isMobilePlatform);
			if (frameRateLimit >= 0)
			{
				return frameRateLimit.ToString();
			}
		}
		if (list != null)
		{
			foreach (TextValues item in list)
			{
				string translated;
				if (item != null && item.value == num)
				{
					return UICsvLocalization.TryTranslate(item.display, out translated) ? translated : item.display;
				}
			}
		}
		return num.ToString();
	}
}
