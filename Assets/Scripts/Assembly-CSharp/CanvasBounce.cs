using System.Collections;
using UnityEngine;

public class CanvasBounce : MonoBehaviour
{
	public Vector3 startScale = Vector3.zero;

	public Vector3 targetScale = new Vector3(0.3804234f, 0.3804234f, 0.3804234f);

	public float overshoot = 0.4f;

	public float duration = 0.1f;

	public bool easeOut = true;

	private void Start()
	{
		base.transform.localScale = startScale;
		StartCoroutine(BounceCoroutine());
	}

	private IEnumerator BounceCoroutine()
	{
		float elapsed = 0f;
		Vector3 overshootScale = startScale + (targetScale - startScale) * overshoot;
		while (elapsed < duration)
		{
			elapsed += Time.deltaTime;
			float num = Mathf.Clamp01(elapsed / duration);
			if (easeOut)
			{
				num = 1f - Mathf.Pow(1f - num, 3f);
			}
			Vector3 localScale;
			if (num < 0.5f)
			{
				float t = num / 0.5f;
				localScale = Vector3.Lerp(startScale, overshootScale, t);
			}
			else
			{
				float t2 = (num - 0.5f) / 0.5f;
				localScale = Vector3.Lerp(overshootScale, targetScale, t2);
			}
			base.transform.localScale = localScale;
			yield return null;
		}
		base.transform.localScale = targetScale;
	}
}
