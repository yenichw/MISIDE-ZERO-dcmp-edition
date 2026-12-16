using System.Collections;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(AudioSource))]
public class MitaCanvasIntro : MonoBehaviour
{
	[Header("Positions")]
	public Vector2 upperPosition;

	public Vector2 bottomPosition;

	[Header("Timing")]
	public float moveDownDuration = 1f;

	public float stayAtBottomTime = 2f;

	public float moveUpDuration = 1.2f;

	[Header("Easing")]
	[Tooltip("Fast at start, slow at the end")]
	public AnimationCurve moveDownCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	[Tooltip("Smooth or snappy return")]
	public AnimationCurve moveUpCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	[Header("Audio")]
	public AudioClip audioClip;

	[Tooltip("Delay before audio plays (seconds, supports milliseconds)")]
	public float audioStartDelay = 0.1f;

	public float audioVolume = 1f;

	[Header("Lifetime")]
	[Tooltip("Time before this GameObject is destroyed")]
	public float destroyAfterSeconds = 7f;

	[Header("Options")]
	public bool loop;

	private RectTransform rectTransform;

	private AudioSource audioSource;

	private void Awake()
	{
		rectTransform = GetComponent<RectTransform>();
		audioSource = GetComponent<AudioSource>();
		audioSource.playOnAwake = false;
		audioSource.volume = audioVolume;
	}

	private void Start()
	{
		rectTransform.anchoredPosition = upperPosition;
		if (audioClip != null)
		{
			StartCoroutine(PlayAudioAfterDelay());
		}
		StartCoroutine(MoveSequence());
		Object.Destroy(base.gameObject, destroyAfterSeconds);
	}

	private IEnumerator PlayAudioAfterDelay()
	{
		yield return new WaitForSeconds(audioStartDelay);
		audioSource.PlayOneShot(audioClip);
	}

	private IEnumerator MoveSequence()
	{
		yield return StartCoroutine(Move(upperPosition, bottomPosition, moveDownDuration, moveDownCurve));
		yield return new WaitForSeconds(stayAtBottomTime);
		yield return StartCoroutine(Move(bottomPosition, upperPosition, moveUpDuration, moveUpCurve));
		if (loop)
		{
			StartCoroutine(MoveSequence());
		}
	}

	private IEnumerator Move(Vector2 from, Vector2 to, float duration, AnimationCurve curve)
	{
		float elapsed = 0f;
		while (elapsed < duration)
		{
			elapsed += Time.deltaTime;
			float time = Mathf.Clamp01(elapsed / duration);
			float t = curve.Evaluate(time);
			rectTransform.anchoredPosition = Vector2.LerpUnclamped(from, to, t);
			yield return null;
		}
		rectTransform.anchoredPosition = to;
	}
}
