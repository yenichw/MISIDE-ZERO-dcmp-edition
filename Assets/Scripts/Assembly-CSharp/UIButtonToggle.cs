using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIButtonToggle : MonoBehaviour
{
	public bool value;

	[Header("Icons")]
	public Sprite checkSprite;

	public Sprite xSprite;

	public Image iconImage;

	public UnityEvent<bool> onValueChanged;

	private void Start()
	{
		UpdateVisuals();
	}

	public void Toggle()
	{
		value = !value;
		UpdateVisuals();
		onValueChanged?.Invoke(value);
	}

	public void SetValueWithoutNotify(bool enabled)
	{
		value = enabled;
		UpdateVisuals();
	}

	private void UpdateVisuals()
	{
		if (iconImage != null)
		{
			iconImage.sprite = (value ? checkSprite : xSprite);
		}
	}
}
