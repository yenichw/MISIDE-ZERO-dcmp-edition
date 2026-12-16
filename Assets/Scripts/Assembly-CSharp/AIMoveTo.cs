using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class AIMoveTo : MonoBehaviour, IMovement
{
	public NavMeshAgent nma;

	public Animator animator;

	public float distanceTolerance = 0.25f;

	public UnityEvent destinationEvent;

	private bool active;

	private void Start()
	{
		if (!nma)
		{
			nma = GetComponent<NavMeshAgent>();
		}
		if (!animator)
		{
			animator = GetComponent<MitaMove>().animator;
		}
	}

	public void ToggleMovement(bool enabled)
	{
		active = enabled;
	}

	public IEnumerator MoveToPoint(Vector3 targetPoint)
	{
		if (!active)
		{
			yield break;
		}
		nma.stoppingDistance = distanceTolerance;
		while (true)
		{
			nma.destination = targetPoint;
			if (Vector3.Distance(base.transform.position, targetPoint) < distanceTolerance)
			{
				destinationEvent?.Invoke();
			}
			yield return null;
		}
	}
}
