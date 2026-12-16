using System.Collections;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
public class EventTrigger : MonoBehaviour
{
	public float cooldownTime;

	public float delayTime;

	public UnityEvent enterEvent;

	public UnityEvent exitEvent;

	[SerializeField]
	private bool destroyAfterEntry;

	[SerializeField]
	private bool destroyAfterExit;

	private bool onCooldown;

	private void OnTriggerEnter(Collider collider)
	{
		if (!collider.CompareTag("Player") || onCooldown)
		{
			return;
		}
		if (cooldownTime != 0f)
		{
			StartCoroutine(CooldownRoutine(cooldownTime));
		}
		if (delayTime == 0f)
		{
			enterEvent?.Invoke();
			if (destroyAfterEntry)
			{
				Object.Destroy(this);
			}
		}
		else
		{
			StartCoroutine(PlayDelayedEvent());
		}
	}

	private void OnTriggerExit(Collider collider)
	{
		if (collider.CompareTag("Player") && !onCooldown)
		{
			if (cooldownTime != 0f)
			{
				StartCoroutine(CooldownRoutine(cooldownTime));
			}
			exitEvent?.Invoke();
			if (destroyAfterExit)
			{
				Object.Destroy(this);
			}
		}
	}

	private IEnumerator CooldownRoutine(float cooldown)
	{
		onCooldown = true;
		yield return new WaitForSeconds(cooldown);
		onCooldown = false;
	}

	private IEnumerator PlayDelayedEvent()
	{
		yield return new WaitForSeconds(delayTime);
		enterEvent?.Invoke();
		if (destroyAfterEntry)
		{
			Object.Destroy(this);
		}
	}
}
