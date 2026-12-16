using System.Collections;
using UnityEngine;

public class ActivateOnTrigger : MonoBehaviour
{
	[Header("Assign the GameObject to activate")]
	public GameObject objectToActivate;

	[Header("Time in seconds before it gets destroyed")]
	public float lifetime = 5f;

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && objectToActivate != null)
		{
			objectToActivate.SetActive(value: true);
			StartCoroutine(DestroyAfterTime(lifetime));
		}
	}

	private IEnumerator DestroyAfterTime(float delay)
	{
		yield return new WaitForSeconds(delay);
		Object.Destroy(objectToActivate);
	}
}
