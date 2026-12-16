using UnityEngine;

[RequireComponent(typeof(InteractManager))]
public class ItemDialogue : MonoBehaviour, EInteract
{
	public DialogueTree tree;

	public void EInteract()
	{
		tree.StartDialogue();
		InteractManager component = GetComponent<InteractManager>();
		if ((bool)component)
		{
			component.DestroyInteractive();
		}
	}
}
