using System.Collections;
using UnityEngine;

public class AudioPitch : MonoBehaviour
{
	public AudioSource source;

	public float fadeSpeed = 2f;

	public bool useUnscaledTime;

	private Coroutine pitchRoutine;

	private void Awake()
	{
		if (!source)
		{
			source = GetComponent<AudioSource>();
		}
	}

	public void FadeToPitch(float targetPitch, bool destroyAfter = false)
	{
		if (pitchRoutine != null)
		{
			StopCoroutine(pitchRoutine);
		}
		pitchRoutine = StartCoroutine(AdjustPitch(targetPitch, destroyAfter));
	}

	private IEnumerator AdjustPitch(float target, bool destroyAfter)
	{
		while (!Mathf.Approximately(source.pitch, target))
		{
			float num = (useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime);
			source.pitch = Mathf.MoveTowards(source.pitch, target, fadeSpeed * num);
			yield return null;
		}
		if (destroyAfter && Mathf.Approximately(target, 0f))
		{
			Object.Destroy(base.gameObject);
		}
	}
}
