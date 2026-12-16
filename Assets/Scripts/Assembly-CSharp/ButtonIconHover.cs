using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonIconHover : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	[Header("Icon Settings")]
	public RectTransform icon;

	public Vector3 normalScale = Vector3.one;

	public Vector3 hoverScale = new Vector3(1.2f, 1.2f, 1.2f);

	public float smoothTime = 0.1f;

	private Vector3 currentVelocity;

	private Vector3 targetScale;

	private void Update()
	{
		if (icon != null)
		{
			icon.localScale = Vector3.SmoothDamp(icon.localScale, targetScale, ref currentVelocity, smoothTime);
		}
	}

	private void Start()
	{
		targetScale = normalScale;
		if (icon != null)
		{
			icon.localScale = normalScale;
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		targetScale = hoverScale;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		targetScale = normalScale;
	}
}
