using System.Collections;
using UnityEngine;

public class MitaFollow : MonoBehaviour, IMovement
{
	public Transform followTarget;

	public FollowProfile profile;

	private MitaMove move;

	[SerializeField]
	private bool active;

	private IEnumerator Start()
	{
		while (!PlayerManager.instance || !PlayerManager.instance.person)
		{
			yield return null;
		}
		move = GetComponent<MitaMove>();
		followTarget = PlayerManager.instance.followTarget;
	}

	public void ToggleMovement(bool enabled)
	{
		active = enabled;
	}

	private void Update()
	{
		if (active && (bool)followTarget && (bool)move && move.manager.state == MitaState.Idle && move.currentRoutine == null && Vector3.Distance(followTarget.position, base.transform.position) > profile.farDistance)
		{
			move.currentRoutine = StartCoroutine(BeginFollowRoutine());
		}
	}

	private IEnumerator BeginFollowRoutine()
	{
		yield return new WaitForSeconds(profile.farTime);
		if (Vector3.Distance(followTarget.position, base.transform.position) > profile.farDistance && move.manager.state == MitaState.Idle)
		{
			move.currentRoutine = StartCoroutine(FollowRoutine());
		}
		else
		{
			move.StopCurrentRoutine();
		}
	}

	private IEnumerator FollowRoutine()
	{
		move.nma.enabled = true;
		move.manager.state = MitaState.Moving;
		while (Vector3.Distance(followTarget.position, base.transform.position) > profile.farDistance)
		{
			move.nma.SetDestination(followTarget.position);
			bool flag = move.nma.velocity.sqrMagnitude > 0.0025f;
			move.animator.SetFloat("Speed", flag ? 1f : 0f);
			yield return null;
		}
		move.animator.SetFloat("Speed", 0f);
		move.nma.enabled = false;
		move.manager.state = MitaState.Idle;
		move.StopCurrentRoutine();
		yield return null;
	}

	public void ChangeTarget(GameObject newTarget)
	{
		if (followTarget == null)
		{
			followTarget = PlayerManager.instance.followTarget;
		}
		else
		{
			followTarget = newTarget.transform;
		}
	}
}
