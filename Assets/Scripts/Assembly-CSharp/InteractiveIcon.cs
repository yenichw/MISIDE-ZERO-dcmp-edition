using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class InteractiveIcon : MonoBehaviour
{
	private const float AlphaThreshold = 0.001f;

	public float fadeSpeed = 5f;

	public float appearDistance = 3f;

	public Transform targetObject;

	[SerializeField]
	private Image icon;

	[SerializeField]
	private List<Sprite> icons;

	private Transform playerCam;

	private CanvasGroup canvasGroup;

	private float targetAlpha;

	private bool show = true;

	private IEnumerator Start()
	{
		canvasGroup = GetComponent<CanvasGroup>();
		if (!targetObject)
		{
			targetObject = base.transform;
		}
		while (PlayerManager.instance == null || PlayerManager.instance.playerCam == null)
		{
			yield return null;
		}
		playerCam = PlayerManager.instance.playerCam.transform;
	}

	private void Update()
	{
		if (playerCam == null || targetObject == null)
		{
			return;
		}
		if (show)
		{
			Vector3 vector = playerCam.position - targetObject.position;
			targetAlpha = ((appearDistance >= 0f && vector.sqrMagnitude <= appearDistance * appearDistance) ? 1f : 0f);
		}
		float alpha = canvasGroup.alpha;
		float num = Mathf.Lerp(alpha, targetAlpha, Time.deltaTime * fadeSpeed);
		if (Mathf.Abs(num - targetAlpha) < 0.001f)
		{
			num = targetAlpha;
		}
		if (alpha != num)
		{
			canvasGroup.alpha = num;
		}
		if (num == 0f)
		{
			return;
		}
		Vector3 forward = base.transform.position - playerCam.position;
		if (forward.sqrMagnitude > 0f)
		{
			Quaternion quaternion = Quaternion.LookRotation(forward);
			if (base.transform.rotation != quaternion)
			{
				base.transform.rotation = quaternion;
			}
		}
	}

	public void ToggleIcon(bool enable)
	{
		show = enable;
		if (!enable)
		{
			targetAlpha = 0f;
		}
	}

	public void ChangeIcon(int index)
	{
		if (index <= icons.Count && index >= 0)
		{
			icon.sprite = icons[index];
		}
	}
}
