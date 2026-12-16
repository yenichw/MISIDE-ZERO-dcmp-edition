using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimedEvents : MonoBehaviour
{
	public List<EventTimePair> eventTimes;

	public void StartEvents(float delay)
	{
		StartCoroutine(RunEventSequence(delay));
	}

	private IEnumerator RunEventSequence(float delay)
	{
		yield return new WaitForSeconds(delay);
		foreach (EventTimePair timePair in eventTimes)
		{
			yield return new WaitForSecondsRealtime(timePair.time);
			timePair.ev?.Invoke();
		}
	}
}
