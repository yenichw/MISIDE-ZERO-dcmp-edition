using UnityEngine;

[RequireComponent(typeof(InteractManager))]
public class MultiItemDialogue : MonoBehaviour, EInteract
{
	private InteractManager manager;

	public DialogueTree tree;

	public void EInteract()
	{
		if (manager.active)
		{
			int treeIndex = Random.Range(0, tree.startNodes.Count);
			tree.treeIndex = treeIndex;
			tree.StartDialogue();
		}
	}
}
