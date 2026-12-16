using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ActManager : MonoBehaviour
{
	public List<InteractManager> interactions;

	[SerializeField]
	private bool firstInteraction;

	private bool current;

	private bool talkCheck;

	private void Start()
	{
		if (interactions.Count <= 0)
		{
			interactions = GetComponentsInChildren<InteractManager>().ToList();
		}
		ToggleInteraction(firstInteraction);
		if (firstInteraction)
		{
			SetCurrentInteraction();
		}
	}

	private void Update()
	{
		if (current && (bool)DialogueManager.instance)
		{
			if (DialogueManager.instance.isTalking && !talkCheck)
			{
				ToggleInteraction(enable: false);
				talkCheck = true;
			}
			if (!DialogueManager.instance.isTalking && talkCheck)
			{
				ToggleInteraction(enable: true);
				talkCheck = false;
			}
		}
	}

	public void SetCurrentInteraction()
	{
		current = true;
		ToggleInteraction(enable: true);
		ActManager[] array = Object.FindObjectsOfType<ActManager>();
		foreach (ActManager actManager in array)
		{
			if (actManager != this)
			{
				actManager.current = false;
			}
		}
	}

	public void ToggleInteraction(bool enable)
	{
		foreach (InteractManager interaction in interactions)
		{
			if ((bool)interaction)
			{
				interaction.ToggleInteractive(enable);
			}
		}
	}

	public void DestroyInteraction(bool trueDestroy)
	{
		foreach (InteractManager interaction in interactions)
		{
			if ((bool)interaction)
			{
				interaction.DestroyInteractive(trueDestroy);
			}
		}
	}
}
