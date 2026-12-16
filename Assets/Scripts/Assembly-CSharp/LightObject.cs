using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Light))]
public class LightObject : MonoBehaviour, ILighting
{
	[SerializeField]
	private float lerpTime;

	[SerializeField]
	private int themeIndex;

	private Light lightComponent;

	private Coroutine colorRoutine;

	private void Awake()
	{
		lightComponent = GetComponent<Light>();
	}

	public void ApplyColor(Color color, bool lerp, float duration = 1f)
	{
		if ((bool)lightComponent)
		{
			StopColorRoutine();
			if (lerp && duration > 0f && base.isActiveAndEnabled)
			{
				colorRoutine = StartCoroutine(LerpColor(color, duration));
			}
			else
			{
				lightComponent.color = color;
			}
		}
	}

	private IEnumerator LerpColor(Color target, float time)
	{
		Color start = lightComponent.color;
		float t = 0f;
		while (t < time)
		{
			t += Time.deltaTime;
			lightComponent.color = Color.Lerp(start, target, t / time);
			yield return null;
		}
		lightComponent.color = target;
		colorRoutine = null;
	}

	private void StopColorRoutine()
	{
		if (colorRoutine != null)
		{
			StopCoroutine(colorRoutine);
		}
		colorRoutine = null;
	}

	private void OnDisable()
	{
		StopColorRoutine();
	}

	public int GetThemeIndex()
	{
		return themeIndex;
	}

	public LightingObjectType GetObjectType()
	{
		return LightingObjectType.Light;
	}
}
