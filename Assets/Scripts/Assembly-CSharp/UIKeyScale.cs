using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public class UIKeyScale : MonoBehaviour
{
	[Header("Key Settings")]
	public KeyCode key = KeyCode.W;

	[Header("Scale Settings")]
	public float scaleMultiplier = 1.1f;

	public float scaleSpeed = 10f;

	[Header("Color Settings")]
	public Color highlightColor = Color.white;

	[Range(0f, 1f)]
	public float whiteIntensity = 0.5f;

	public float colorSpeed = 10f;

	[Header("Sound Settings")]
	[Tooltip("Assign up to 4 sounds")]
	public AudioClip[] pressSounds;

	[Tooltip("Turn on/off sound playback")]
	public bool playSound;

	[Header("Blocking UI")]
	[Tooltip("If the cursor is over this object, the key feedback will not trigger")]
	public RectTransform blockingUI;

	private Vector3 originalScale;

	private Vector3 targetScale;

	private Graphic graphic;

	private Color originalColor;

	private AudioSource audioSource;

	private Coroutine scaleRoutine;

	private Coroutine colorRoutine;

	private void Awake()
	{
		graphic = GetComponent<Graphic>();
		if (graphic == null)
		{
			Debug.LogError("UIKeyHoldFeedback: No Graphic component found!", this);
			base.enabled = false;
		}
		else
		{
			audioSource = GetComponent<AudioSource>();
			audioSource.playOnAwake = false;
		}
	}

	private void Start()
	{
		originalScale = base.transform.localScale;
		targetScale = originalScale * scaleMultiplier;
		originalColor = graphic.color;
	}

	private void Update()
	{
		if (blockingUI != null && RectTransformUtility.RectangleContainsScreenPoint(blockingUI, Input.mousePosition))
		{
			return;
		}
		if (Input.GetKeyDown(key))
		{
			if (playSound)
			{
				PlayRandomSound();
			}
			StartScale(targetScale);
			StartColor(GetHighlightColor());
		}
		if (Input.GetKeyUp(key))
		{
			StartScale(originalScale);
			StartColor(originalColor);
		}
	}

	private void PlayRandomSound()
	{
		if (pressSounds != null && pressSounds.Length != 0)
		{
			AudioClip audioClip = pressSounds[Random.Range(0, pressSounds.Length)];
			if (audioClip != null)
			{
				audioSource.PlayOneShot(audioClip);
			}
		}
	}

	private Color GetHighlightColor()
	{
		return Color.Lerp(originalColor, highlightColor, whiteIntensity);
	}

	private void StartScale(Vector3 scale)
	{
		if (scaleRoutine != null)
		{
			StopCoroutine(scaleRoutine);
		}
		scaleRoutine = StartCoroutine(ScaleTo(scale));
	}

	private void StartColor(Color color)
	{
		if (colorRoutine != null)
		{
			StopCoroutine(colorRoutine);
		}
		colorRoutine = StartCoroutine(ColorTo(color));
	}

	private IEnumerator ScaleTo(Vector3 scale)
	{
		while (Vector3.Distance(base.transform.localScale, scale) > 0.01f)
		{
			base.transform.localScale = Vector3.Lerp(base.transform.localScale, scale, Time.deltaTime * scaleSpeed);
			yield return null;
		}
		base.transform.localScale = scale;
	}

	private IEnumerator ColorTo(Color color)
	{
		while (Vector4.Distance(graphic.color, color) > 0.01f)
		{
			graphic.color = Color.Lerp(graphic.color, color, Time.deltaTime * colorSpeed);
			yield return null;
		}
		graphic.color = color;
	}
}
