using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ScareTrigger : MonoBehaviour
{
	[Header("Scare")]
	public AudioSource source;

	[Tooltip("Optional object to switch on for the scare.")]
	public GameObject activate;

	[Tooltip("Seconds before the object is switched off again. 0 keeps it on.")]
	public float activeTime;

	public bool once = true;

	[Header("Camera shake")]
	public bool shakeCamera = true;

	public float shakeDuration = 0.35f;

	public float shakeMagnitude = 0.03f;

	private bool triggered;

	private void OnTriggerEnter(Collider other)
	{
		if (!other.CompareTag("Player") || (once && triggered))
		{
			return;
		}
		triggered = true;
		if (source == null)
		{
			AudioSource[] array = Object.FindObjectsOfType<AudioSource>();
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].gameObject.name == "Scratch")
				{
					source = array[i];
					break;
				}
			}
		}
		if (source != null)
		{
			source.Play();
		}
		if (activate != null)
		{
			activate.SetActive(value: true);
			if (activeTime > 0f)
			{
				StartCoroutine(HideAfterTime());
			}
		}
		if (shakeCamera)
		{
			StartCoroutine(Shake());
		}
	}

	private IEnumerator HideAfterTime()
	{
		yield return new WaitForSeconds(activeTime);
		if (activate != null)
		{
			activate.SetActive(value: false);
		}
	}

	private IEnumerator Shake()
	{
		Camera main = Camera.main;
		if (!(main == null))
		{
			Transform cameraTransform = main.transform;
			Vector3 basePosition = cameraTransform.localPosition;
			float elapsed = 0f;
			while (elapsed < shakeDuration)
			{
				elapsed += Time.deltaTime;
				float num = 1f - Mathf.Clamp01(elapsed / shakeDuration);
				cameraTransform.localPosition = basePosition + Random.insideUnitSphere * shakeMagnitude * num;
				yield return null;
			}
			cameraTransform.localPosition = basePosition;
		}
	}
}
