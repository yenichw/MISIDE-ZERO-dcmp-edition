using System.Collections;
using EPOOutline;
using UnityEngine;

[RequireComponent(typeof(Outlinable))]
public class OutlineObject : MonoBehaviour
{
	public Color outlineColor = Color.white;

	public float lerpDuration = 0.25f;

	private Outlinable outlinable;

	private Coroutine outlineRoutine;

	private void Awake()
	{
		outlinable = GetComponent<Outlinable>();
		if (outlinable.OutlineTargets.Count == 0)
		{
			outlinable.AddAllChildRenderersToRenderingList();
		}
	}

	public void ToggleOutline(bool enable)
	{
		if (enable)
		{
			EnableOutline(outlineColor);
		}
		else
		{
			DisableOutline();
		}
	}

	public void EnableOutline(Color color)
	{
		if (!(outlinable == null) && base.gameObject.activeInHierarchy)
		{
			outlineColor = color;
			if (outlineRoutine != null)
			{
				StopCoroutine(outlineRoutine);
			}
			outlineRoutine = StartCoroutine(FadeOutline(enable: true));
		}
	}

	public void DisableOutline()
	{
		if (outlinable == null)
		{
			return;
		}
		if (!base.gameObject.activeInHierarchy)
		{
			if (outlinable != null)
			{
				outlinable.enabled = false;
			}
			outlineRoutine = null;
		}
		else
		{
			if (outlineRoutine != null)
			{
				StopCoroutine(outlineRoutine);
			}
			outlineRoutine = StartCoroutine(FadeOutline(enable: false));
		}
	}

	public IEnumerator FadeOutline(bool enable, bool destroy = false)
	{
		float t = 0f;
		if (enable)
		{
			outlinable.enabled = true;
			outlinable.OutlineParameters.Color = new Color(outlineColor.r, outlineColor.g, outlineColor.b, 0f);
		}
		Color startColor = outlinable.OutlineParameters.Color;
		Color targetColor = outlineColor;
		targetColor.a = (enable ? 50f : 0f);
		while (t < lerpDuration)
		{
			t += Time.deltaTime;
			Color color = Color.Lerp(startColor, targetColor, t / lerpDuration);
			outlinable.OutlineParameters.Color = color;
			yield return null;
		}
		outlinable.OutlineParameters.Color = targetColor;
		if (!enable)
		{
			yield return new WaitForSeconds(t / lerpDuration);
			outlinable.enabled = false;
		}
		outlineRoutine = null;
		if (destroy)
		{
			Object.Destroy(this);
		}
	}

	private void OnDestroy()
	{
		Object.Destroy(outlinable);
	}
}
