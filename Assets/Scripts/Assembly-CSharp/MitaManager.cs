using System;
using UnityEngine;

public class MitaManager : MonoBehaviour
{
	public MitaState state;

	public MitaMove move;

	public MitaIK IK;

	public Animator animManager;

	public MitaLifeManager lifeManager;

	public MitaInteract interact;

	private void Start()
	{
		if (!move)
		{
			move = GetComponent<MitaMove>();
		}
		if (!IK)
		{
			IK = GetComponentInChildren<MitaIK>();
		}
		if (!animManager)
		{
			animManager = GetComponentInChildren<Animator>();
		}
		if (!lifeManager)
		{
			lifeManager = GetComponentInChildren<MitaLifeManager>();
		}
		if (!interact)
		{
			interact = GetComponentInChildren<MitaInteract>();
		}
	}

	private void Update()
	{
		if (DialogueManager.instance.isTalking)
		{
			state = MitaState.Talking;
		}
	}

	public void SetState(string stateString)
	{
		if (Enum.TryParse<MitaState>(stateString, out var result))
		{
			state = result;
		}
		else
		{
			Debug.LogWarning("Invalid MitaState string: " + stateString);
		}
	}
}
