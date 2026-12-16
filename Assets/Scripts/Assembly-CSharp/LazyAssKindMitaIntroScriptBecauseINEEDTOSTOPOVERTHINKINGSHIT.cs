using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class LazyAssKindMitaIntroScriptBecauseINEEDTOSTOPOVERTHINKINGSHIT : MonoBehaviour
{
	public Animator animator;

	public float timeTillEnd;

	public UnityEvent endEvents;

	private void Start()
	{
		animator.SetBool("Sit", value: true);
	}

	public void StopSitting()
	{
		StartCoroutine(StopSittingRoutine());
	}

	private IEnumerator StopSittingRoutine()
	{
		animator.SetBool("Sit", value: false);
		yield return new WaitForSeconds(timeTillEnd);
		endEvents?.Invoke();
	}
}
