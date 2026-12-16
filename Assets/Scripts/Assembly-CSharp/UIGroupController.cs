using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class UIGroupController : MonoBehaviour
{
	[Header("Optional Audio")]
	public AudioSource audioSource;

	public AudioClip showClip;

	public AudioClip hideClip;

	public AudioClip moveClip;

	[Header("Transition Settings")]
	public float fadeDuration = 0.25f;

	public AnimationCurve curve;

	public Vector3 showPosition;

	public Vector3 hidePosition;

	[Tooltip("Use this if you want to animate a property without fading it in/out.")]
	public Vector3 targetPosition;

	public bool animatePosition;

	public List<GameObject> uiElements = new List<GameObject>();

	private CanvasGroup cg;

	private Vector3 originalPos;

	private Coroutine transitionRoutine;

	private void Awake()
	{
		cg = GetComponent<CanvasGroup>();
		originalPos = base.transform.localPosition;
		uiElements.Clear();
		foreach (Transform item in base.transform)
		{
			uiElements.Add(item.gameObject);
		}
		if (!animatePosition)
		{
			showPosition = originalPos;
		}
	}

	public void ShowGroup()
	{
		if (transitionRoutine != null)
		{
			StopCoroutine(transitionRoutine);
		}
		transitionRoutine = StartCoroutine(ShowRoutine());
	}

	public void HideGroup()
	{
		if (transitionRoutine != null)
		{
			StopCoroutine(transitionRoutine);
		}
		transitionRoutine = StartCoroutine(HideRoutine());
	}

	public void MoveGroup(bool moveToStart)
	{
		if (transitionRoutine != null)
		{
			StopCoroutine(transitionRoutine);
		}
		if (moveToStart)
		{
			transitionRoutine = StartCoroutine(MoveRoutine(moveToStart: true));
		}
		else
		{
			transitionRoutine = StartCoroutine(MoveRoutine(moveToStart: false));
		}
	}

	public IEnumerator ShowRoutine()
	{
		if ((bool)audioSource && (bool)showClip)
		{
			audioSource.PlayOneShot(showClip);
		}
		if (animatePosition)
		{
			base.transform.localPosition = hidePosition;
		}
		cg.interactable = false;
		cg.blocksRaycasts = false;
		float t = 0f;
		while (t < fadeDuration)
		{
			t += Time.unscaledDeltaTime;
			float num = Mathf.Lerp(0f, 1f, t / fadeDuration);
			cg.alpha = num;
			if (animatePosition)
			{
				base.transform.localPosition = Vector3.Lerp(hidePosition, showPosition, num);
			}
			yield return null;
		}
		cg.alpha = 1f;
		if (animatePosition)
		{
			base.transform.localPosition = showPosition;
		}
		cg.interactable = true;
		cg.blocksRaycasts = true;
	}

	public IEnumerator HideRoutine()
	{
		if ((bool)audioSource && (bool)hideClip)
		{
			audioSource.PlayOneShot(hideClip);
		}
		cg.interactable = false;
		cg.blocksRaycasts = false;
		float t = 0f;
		while (t < fadeDuration)
		{
			t += Time.unscaledDeltaTime;
			float num = Mathf.Lerp(1f, 0f, t / fadeDuration);
			cg.alpha = num;
			if (animatePosition)
			{
				base.transform.localPosition = Vector3.Lerp(showPosition, hidePosition, num);
			}
			yield return null;
		}
		cg.alpha = 0f;
		if (animatePosition)
		{
			base.transform.localPosition = hidePosition;
		}
	}

	public IEnumerator MoveRoutine(bool moveToStart)
	{
		if ((bool)audioSource && (bool)showClip)
		{
			audioSource.PlayOneShot(moveClip);
		}
		float t = 0f;
		while (t < fadeDuration)
		{
			t += Time.unscaledDeltaTime;
			if (moveToStart)
			{
				base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, originalPos, t / fadeDuration);
			}
			else
			{
				base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, targetPosition, t / fadeDuration);
			}
			yield return null;
		}
	}
}
