using UnityEngine;
using UnityEngine.Playables;

[RequireComponent(typeof(PlayerDirector))]
[RequireComponent(typeof(InteractManager))]
public class ItemInteract : MonoBehaviour, EInteract
{
	public Transform interactPoint;

	[Tooltip("Use this if you plan on parenting an object to an item bone.")]
	public bool leftHand;

	[Header("Timeline")]
	public PlayableDirector director;

	[Tooltip("Optional dialogue to play on start.")]
	public DialogueTree tree;

	[Header("Fallback Settings")]
	public DialogueTree fallbackDialogue;

	private InteractManager interact;

	private TransformFollower follower;

	private void Start()
	{
		if (!director)
		{
			GetComponent<PlayableDirector>();
		}
	}

	public void EInteract()
	{
		interact = GetComponent<InteractManager>();
		if ((bool)director && director.playableAsset != null)
		{
			PlayerManager.instance.InteractionToggle(enable: false);
			Transform component = PlayerManager.instance.person.GetComponent<Transform>();
			component.position = interactPoint.position;
			component.rotation = interactPoint.rotation;
			director.Play();
			if ((bool)tree)
			{
				tree.StartDialogue();
			}
			interact.DestroyInteractive();
			Object.Destroy(GetComponent<PlayerDirector>());
		}
		else
		{
			Debug.LogWarning("No director/timeline found.");
			if ((bool)fallbackDialogue)
			{
				fallbackDialogue.StartDialogue();
			}
		}
	}
}
