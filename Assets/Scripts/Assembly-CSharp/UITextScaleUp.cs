using System.Collections;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class UITextScaleUp : MonoBehaviour
{
	[Header("Scale")]
	public Vector3 targetScale = new Vector3(1.2f, 1.2f, 1f);

	[Header("Timing")]
	public float scaleDuration = 0.5f;

	[Header("Easing")]
	public AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	private RectTransform rectTransform;

	private Vector3 startScale;

	private void Awake()
	{
		rectTransform = GetComponent<RectTransform>();
		startScale = rectTransform.localScale;
	}

	private void Start()
	{
		rectTransform.localScale = startScale;
		StartCoroutine(ScaleUp());
	}

	private IEnumerator ScaleUp()
	{
		float elapsed = 0f;
		while (elapsed < scaleDuration)
		{
			elapsed += Time.deltaTime;
			float time = Mathf.Clamp01(elapsed / scaleDuration);
			float t = scaleCurve.Evaluate(time);
			rectTransform.localScale = Vector3.LerpUnclamped(startScale, targetScale, t);
			yield return null;
		}
		rectTransform.localScale = targetScale;
	}
}
