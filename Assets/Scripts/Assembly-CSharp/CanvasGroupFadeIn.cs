using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class CanvasGroupFadeIn : MonoBehaviour
{
	[Header("Timing")]
	public float delayBeforeFade = 1f;

	public float fadeDuration = 0.5f;

	[Header("Options")]
	public bool useUnscaledTime = true;

	public bool destroyAfterFade = true;

	private CanvasGroup canvasGroup;

	private void Awake()
	{
		canvasGroup = GetComponent<CanvasGroup>();
		canvasGroup.alpha = 0f;
		canvasGroup.interactable = false;
		canvasGroup.blocksRaycasts = false;
	}

	private void Start()
	{
		StartCoroutine(FadeRoutine());
	}

	private IEnumerator FadeRoutine()
	{
		if (delayBeforeFade > 0f)
		{
			if (useUnscaledTime)
			{
				yield return new WaitForSecondsRealtime(delayBeforeFade);
			}
			else
			{
				yield return new WaitForSeconds(delayBeforeFade);
			}
		}
		float elapsed = 0f;
		while (elapsed < fadeDuration)
		{
			elapsed += (useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime);
			canvasGroup.alpha = Mathf.Clamp01(elapsed / fadeDuration);
			yield return null;
		}
		canvasGroup.alpha = 1f;
		canvasGroup.interactable = true;
		canvasGroup.blocksRaycasts = true;
		if (destroyAfterFade)
		{
			Object.Destroy(this);
		}
	}
}
