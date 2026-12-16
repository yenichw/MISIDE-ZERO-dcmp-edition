using System.Collections;
using UnityEngine;

public class MitaTurn : MonoBehaviour
{
	public float turnThreshold = 90f;

	public float turnDuration = 0.5f;

	public float turnCooldown = 4f;

	private bool right;

	private float lastTurnTime;

	private float angle;

	private MitaManager manager;

	private Animator animator;

	private Transform player;

	private Transform mita;

	private Vector3 relativeDirection;

	private IEnumerator Start()
	{
		while (!PlayerManager.instance || !PlayerManager.instance.person)
		{
			yield return null;
		}
		manager = GetComponent<MitaManager>();
		mita = manager.transform;
		animator = manager.animManager;
		player = PlayerManager.instance.person.transform;
	}

	private void Update()
	{
		if ((bool)manager && (bool)player && (manager.state == MitaState.Idle || manager.state == MitaState.Talking))
		{
			CalculateRelativePos(player.position);
			if (!(Time.time < lastTurnTime + turnCooldown) && Mathf.Abs(angle) > turnThreshold)
			{
				TurnTowardsPlayer();
			}
		}
	}

	public void TurnTowardsTarget(GameObject go)
	{
		Vector3 position = go.transform.position;
		CalculateRelativePos(position);
		StartCoroutine(RotateTowardsTarget(go.transform.position));
	}

	public void TurnTowardsPlayer()
	{
		animator.SetBool("Right:Left", right);
		animator.SetTrigger("Turn");
		lastTurnTime = Time.time;
		StartCoroutine(RotateTowardsTarget(relativeDirection, turnDuration));
	}

	public IEnumerator RotateTowardsTarget(Vector3 direction, float duration = 0.5f)
	{
		MitaState prevState = manager.state;
		Quaternion startRot = base.transform.rotation;
		Vector3 vector = new Vector3(direction.x, 0f, direction.z);
		if (!(vector == Vector3.zero))
		{
			Quaternion targetRot = Quaternion.LookRotation(vector.normalized, Vector3.up);
			manager.state = MitaState.Moving;
			yield return new WaitForSeconds(0.25f);
			float t = 0f;
			while (t < duration)
			{
				base.transform.rotation = Quaternion.Slerp(startRot, targetRot, t / duration);
				t += Time.deltaTime;
				yield return null;
			}
			lastTurnTime = 0f;
			base.transform.rotation = targetRot;
			manager.state = prevState;
		}
	}

	private void CalculateRelativePos(Vector3 targetPos)
	{
		relativeDirection = (targetPos - mita.position).normalized;
		angle = Vector3.SignedAngle(mita.forward, relativeDirection, Vector3.up);
		if (angle > 0f)
		{
			right = true;
		}
		else
		{
			right = false;
		}
	}
}
