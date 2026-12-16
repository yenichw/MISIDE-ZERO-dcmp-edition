using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class MitaMove : MonoBehaviour
{
	public MitaManager manager;

	public MovementState movementState;

	public MitaTurn turn;

	public Animator animator;

	[HideInInspector]
	public Coroutine moveRoutine;

	[HideInInspector]
	public NavMeshAgent nma;

	[HideInInspector]
	public Coroutine currentRoutine;

	private List<IMovement> movementSystems;

	private AIMoveTo moveTo;

	private MitaFollow follow;

	private AIChase chase;

	private void Start()
	{
		if (!manager)
		{
			manager = GetComponent<MitaManager>();
		}
		if (!turn)
		{
			turn = GetComponent<MitaTurn>();
		}
		nma = GetComponent<NavMeshAgent>();
		movementSystems = GetComponentsInChildren<IMovement>().ToList();
		moveTo = GetComponent<AIMoveTo>();
		follow = GetComponent<MitaFollow>();
		chase = GetComponent<AIChase>();
		if (movementState == MovementState.NoMove)
		{
			currentRoutine = null;
		}
		RunMovementState();
	}

	public void SetMovementState(MovementState newState)
	{
		movementState = newState;
		RunMovementState();
	}

	public void SetMovementString(string newState)
	{
		if (Enum.TryParse<MovementState>(newState, out var result))
		{
			movementState = result;
			RunMovementState();
		}
		else
		{
			Debug.LogError("Invalid Movement State name: " + newState);
		}
	}

	public void StopCurrentRoutine()
	{
		if (currentRoutine != null)
		{
			StopCoroutine(currentRoutine);
			currentRoutine = null;
		}
	}

	private void RunMovementState()
	{
		if (!animator || !nma)
		{
			return;
		}
		foreach (IMovement movementSystem in movementSystems)
		{
			movementSystem.ToggleMovement(enabled: false);
		}
		turn.enabled = false;
		currentRoutine = null;
		switch (movementState)
		{
		case MovementState.Idle:
			turn.enabled = true;
			break;
		case MovementState.Moving:
			moveTo.ToggleMovement(enabled: true);
			break;
		case MovementState.Following:
			turn.enabled = true;
			follow.ToggleMovement(enabled: true);
			break;
		case MovementState.Chasing:
			chase.ToggleMovement(enabled: true);
			break;
		case MovementState.NoMove:
			break;
		}
	}
}
