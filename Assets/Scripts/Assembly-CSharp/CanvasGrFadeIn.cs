using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class CanvasGrFadeIn : MonoBehaviour
{
	[Header("Timing")]
	public float delayBeforeFade = 1f;

	public float fadeDuration = 0.5f;

	[Header("Options")]
	public bool useUnscaledTime = true;

	public bool destroyAfterFade = true;

	private CanvasGroup canvasGroup;

	private EventSystem eventSystem;

	private void Awake()
	{
		canvasGroup = GetComponent<CanvasGroup>();
		eventSystem = EventSystem.current;
		canvasGroup.alpha = 0f;
		if (eventSystem != null)
		{
			eventSystem.enabled = false;
		}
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
		if (eventSystem != null)
		{
			eventSystem.enabled = true;
		}
		if (destroyAfterFade)
		{
			Object.Destroy(this);
		}
	}
}
