using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MitaStare : MonoBehaviour
{
	public float stareReactCooldown = 3f;

	public string stareExpression;

	public List<DialogueTree> dialogues;

	public AnimationCurve stareCurve;

	public float headWeight;

	public float bodyWeight;

	private Expressions expressions;

	private LookLife lookLife;

	private bool hasReacted;

	private float cooldownTimer;

	private MitaLifeManager manager;

	private Coroutine stareRoutine;

	private void Start()
	{
		manager = GetComponentInParent<MitaLifeManager>();
		expressions = GetComponentInParent<Expressions>();
		lookLife = GetComponentInParent<LookLife>();
	}

	private void Update()
	{
		if (hasReacted)
		{
			cooldownTimer -= Time.deltaTime;
			if (cooldownTimer <= 0f)
			{
				hasReacted = false;
			}
		}
	}

	public void OnStareTick(float currentTime, float threshold)
	{
		if (hasReacted || currentTime < threshold || manager.GetMitaState() != MitaState.Idle)
		{
			return;
		}
		hasReacted = true;
		cooldownTimer = stareReactCooldown;
		expressions.PlayExpression(stareExpression);
		if (lookLife != null)
		{
			if (stareRoutine != null)
			{
				lookLife.StopCoroutine(stareRoutine);
			}
			stareRoutine = lookLife.StartCoroutine(lookLife.StareRoutine(bodyWeight, headWeight, stareCurve));
		}
		if (dialogues.Count != 0)
		{
			int index = Random.Range(0, dialogues.Count);
			dialogues[index].StartDialogue();
		}
		manager.SetMitaState(MitaState.Animating);
	}

	public void OnStareEnd()
	{
		if (stareRoutine != null)
		{
			lookLife.StopCoroutine(stareRoutine);
			manager.SetMitaState(MitaState.Idle);
			manager.lookLife.look.SetDefaultWeight();
		}
		stareRoutine = null;
	}

	public bool IsMitaIdle()
	{
		return manager.GetMitaState() == MitaState.Idle;
	}

	public void SwapTrees(GameObject gameObject)
	{
		dialogues = gameObject.GetComponentsInChildren<DialogueTree>().ToList();
	}
}
