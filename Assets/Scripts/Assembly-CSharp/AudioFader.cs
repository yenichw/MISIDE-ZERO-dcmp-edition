using System.Collections;
using UnityEngine;

public class AudioFader : MonoBehaviour
{
	public AudioSource source;

	public float fadeSpeed = 2f;

	public bool useUnscaledTime;

	public bool fadeOnStart;

	private Coroutine fadeRoutine;

	private void Awake()
	{
		if (!source)
		{
			source = GetComponent<AudioSource>();
		}
		if (fadeOnStart)
		{
			FadeIn(1f);
		}
	}

	public void FadeIn(float targetVolume)
	{
		if (fadeRoutine != null)
		{
			StopCoroutine(fadeRoutine);
		}
		fadeRoutine = StartCoroutine(FadeVolume(targetVolume, destroyAfter: false));
	}

	public void FadeOut(bool destroyAfter = false)
	{
		if (fadeRoutine != null)
		{
			StopCoroutine(fadeRoutine);
		}
		fadeRoutine = StartCoroutine(FadeVolume(0f, destroyAfter));
	}

	private IEnumerator FadeVolume(float target, bool destroyAfter)
	{
		while (!Mathf.Approximately(source.volume, target))
		{
			float num = (useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime);
			source.volume = Mathf.MoveTowards(source.volume, target, fadeSpeed * num);
			yield return null;
		}
		if (destroyAfter && Mathf.Approximately(target, 0f))
		{
			Object.Destroy(base.gameObject);
		}
	}
}
