using System.Collections.Generic;
using UnityEngine;

public class MitaLifeManager : MonoBehaviour, ILife
{
	private MitaManager manager;

	[HideInInspector]
	public Expressions expressions;

	[SerializeField]
	private List<ILife> behaviorSystems;

	[SerializeField]
	private List<LifeBehavior> weightedSystems;

	public bool lifePaused;

	[Header("Life References")]
	public LookLife lookLife;

	public AnimLife animLife;

	public DialogueLife dialogueLife;

	public MitaGestureReact gestureLife;

	[Tooltip("The median value of the time till a life event.")]
	public float timeTillEvent = 15f;

	[Tooltip("Range of time added/subtracted from the timeTillEvent.")]
	public float tillEventVariable = 5f;

	private float trueTimeTillEvent;

	private float timeCount;

	private void Awake()
	{
		manager = GetComponentInParent<MitaManager>();
		expressions = GetComponentInParent<Expressions>();
		behaviorSystems = new List<ILife>(GetComponentsInChildren<ILife>());
		gestureLife = GetComponent<MitaGestureReact>();
		trueTimeTillEvent = timeTillEvent + Random.Range(0f - tillEventVariable, tillEventVariable);
	}

	private void Update()
	{
		if (!lifePaused && manager.state == MitaState.Idle)
		{
			timeCount += Time.deltaTime;
			if (timeCount >= trueTimeTillEvent)
			{
				PlayRandom();
			}
		}
	}

	public void PlayRandom()
	{
		manager.state = MitaState.Animating;
		int index = Random.Range(0, behaviorSystems.Count);
		behaviorSystems[index].PlayRandom();
		trueTimeTillEvent = timeTillEvent + Random.Range(0f - tillEventVariable, tillEventVariable);
		timeCount = 0f;
	}

	public void OnRandomEnd()
	{
		manager.state = MitaState.Idle;
	}

	public void SetMitaState(MitaState state)
	{
		manager.state = state;
	}

	public void EnableLife(bool enable)
	{
		lifePaused = !enable;
	}

	public MitaState GetMitaState()
	{
		return manager.state;
	}

	public void AnimToggle(bool enable, bool enableEmotion = false)
	{
		float weight = ((!enable) ? 1 : 0);
		manager.animManager.SetLayerWeight(1, weight);
		expressions.enabled = enable && !enableEmotion;
		manager.IK.fbb.enabled = enable;
		manager.IK.laikFunctions.ClearTarget(enable);
	}
}
