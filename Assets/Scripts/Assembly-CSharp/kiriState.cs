using UnityEngine;

public class kiriState : MonoBehaviour
{
	public enum State
	{
		Neutral = 0,
		Calm = 1,
		Nervous = 2,
		Depressed = 3
	}

	public State currentState;

	private Animator animator;

	public kiriMove move;

	public EyeTwitch eye;

	public Blink blink;

	private void Awake()
	{
		animator = GetComponentInChildren<Animator>();
		move = GetComponent<kiriMove>();
		eye = GetComponent<EyeTwitch>();
		blink = GetComponent<Blink>();
		if (animator == null)
		{
			Debug.LogWarning("WARNING: No animator found in this GameObject or its Children!");
		}
		if (move == null)
		{
			Debug.LogWarning("WARNING: No movement script found!");
		}
		if (eye == null)
		{
			Debug.LogWarning("WARNING: No EyeTwitch script found!");
		}
		if (blink == null)
		{
			Debug.LogWarning("WARNING: No Blink script found!");
		}
	}

	public void SetState(State newState)
	{
		currentState = newState;
	}

	private void Update()
	{
		switch (currentState)
		{
		case State.Neutral:
			move.walkSpeed = 2f;
			move.sprintSpeed = 4f;
			move.crouchSpeed = 1.5f;
			animator.SetBool("Depressed", value: false);
			animator.SetBool("Calm", value: false);
			animator.SetBool("Anxious", value: false);
			animator.SetLayerWeight(1, 0.4f);
			animator.SetLayerWeight(2, 0.6f);
			animator.SetFloat("StateMod", 1f);
			animator.SetInteger("Emotion", 0);
			eye.twitchIntervalMin = 2f;
			eye.twitchIntervalMax = 5f;
			eye.eyeTwitchRange = 20f;
			eye.eyeSize = 1f;
			eye.twitchSpeed = 20f;
			blink.blinkSpeed = 5f;
			blink.blinkInterval = 5f;
			break;
		case State.Nervous:
			move.walkSpeed = 2f;
			move.sprintSpeed = 4.5f;
			move.crouchSpeed = 1.5f;
			animator.SetBool("Anxious", value: true);
			animator.SetBool("Calm", value: false);
			animator.SetBool("Depressed", value: false);
			animator.SetLayerWeight(1, 0.75f);
			animator.SetLayerWeight(2, 0.8f);
			animator.SetFloat("StateMod", 1.2f);
			eye.twitchIntervalMin = 1.5f;
			eye.twitchIntervalMax = 3f;
			eye.eyeTwitchRange = 30f;
			eye.eyeSize = 0.75f;
			eye.twitchSpeed = 20f;
			blink.blinkSpeed = 8f;
			blink.blinkInterval = 2f;
			break;
		case State.Calm:
			move.walkSpeed = 1.5f;
			move.sprintSpeed = 2.5f;
			move.crouchSpeed = 1f;
			animator.SetBool("Calm", value: true);
			animator.SetBool("Depressed", value: false);
			animator.SetBool("Anxious", value: false);
			animator.SetLayerWeight(1, 0.5f);
			animator.SetLayerWeight(2, 0.5f);
			animator.SetFloat("StateMod", 0.9f);
			if (move.isCrouch)
			{
				animator.SetFloat("MoveMod", 0.6f);
			}
			if (move.isSprint)
			{
				animator.SetFloat("MoveMod", 1.3f);
			}
			else
			{
				animator.SetFloat("MoveMod", 1f);
			}
			eye.twitchIntervalMin = 2.5f;
			eye.twitchIntervalMax = 7.5f;
			eye.eyeTwitchRange = 15f;
			eye.eyeSize = 1.1f;
			eye.twitchSpeed = 15f;
			blink.blinkSpeed = 4f;
			blink.blinkInterval = 6f;
			break;
		case State.Depressed:
			move.walkSpeed = 1f;
			move.sprintSpeed = 2f;
			animator.SetBool("Depressed", value: true);
			animator.SetBool("Calm", value: false);
			animator.SetBool("Anxious", value: false);
			animator.SetLayerWeight(1, 0.33f);
			animator.SetLayerWeight(2, 0.25f);
			animator.SetFloat("StateMod", 0.75f);
			if (move.isSprint)
			{
				animator.SetFloat("MoveMod", 1.3f);
			}
			else
			{
				animator.SetFloat("MoveMod", 1f);
			}
			eye.eyeSize = 0.9f;
			eye.twitchSpeed = 0f;
			blink.blinkSpeed = 2f;
			blink.blinkInterval = 10f;
			break;
		}
	}
}
