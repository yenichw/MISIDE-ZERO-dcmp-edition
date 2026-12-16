using UnityEngine;

public class ClampToScreen : MonoBehaviour
{
	[SerializeField]
	private RectTransform rectTransform;

	[SerializeField]
	private float padding = 10f;

	private RectTransform canvasRect;

	private void Awake()
	{
		if (rectTransform == null)
		{
			rectTransform = GetComponent<RectTransform>();
		}
		Canvas componentInParent = GetComponentInParent<Canvas>();
		if (componentInParent != null)
		{
			canvasRect = componentInParent.GetComponent<RectTransform>();
		}
	}

	private void LateUpdate()
	{
		if (!(rectTransform == null) && !(canvasRect == null))
		{
			Vector2 anchoredPosition = rectTransform.anchoredPosition;
			float num = rectTransform.rect.width * 0.5f;
			float num2 = rectTransform.rect.height * 0.5f;
			float num3 = canvasRect.rect.width * 0.5f;
			float num4 = canvasRect.rect.height * 0.5f;
			anchoredPosition.x = Mathf.Clamp(anchoredPosition.x, 0f - num3 + num + padding, num3 - num - padding);
			anchoredPosition.y = Mathf.Clamp(anchoredPosition.y, 0f - num4 + num2 + padding, num4 - num2 - padding);
			rectTransform.anchoredPosition = anchoredPosition;
		}
	}
}
