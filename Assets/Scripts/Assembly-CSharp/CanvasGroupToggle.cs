using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class CanvasGroupToggle : MonoBehaviour
{
	[Header("Key Settings")]
	public KeyCode toggleKey = KeyCode.Tab;

	[Header("Fade Settings")]
	public float fadeSpeed = 5f;

	private CanvasGroup canvasGroup;

	private bool isVisible;

	private Coroutine fadeRoutine;

	private void Awake()
	{
		canvasGroup = GetComponent<CanvasGroup>();
		if (canvasGroup == null)
		{
			Debug.LogError("CanvasGroupToggle: No CanvasGroup component found!", this);
			base.enabled = false;
		}
		else
		{
			canvasGroup.alpha = 0f;
			canvasGroup.interactable = false;
			canvasGroup.blocksRaycasts = false;
		}
	}

	private void Update()
	{
		if (Input.GetKeyDown(toggleKey))
		{
			isVisible = !isVisible;
			if (fadeRoutine != null)
			{
				StopCoroutine(fadeRoutine);
			}
			fadeRoutine = StartCoroutine(FadeCanvas(isVisible));
		}
	}

	private IEnumerator FadeCanvas(bool show)
	{
		float targetAlpha = (show ? 1f : 0f);
		while (!Mathf.Approximately(canvasGroup.alpha, targetAlpha))
		{
			canvasGroup.alpha = Mathf.MoveTowards(canvasGroup.alpha, targetAlpha, fadeSpeed * Time.deltaTime);
			yield return null;
		}
		canvasGroup.interactable = show;
		canvasGroup.blocksRaycasts = show;
	}
}
