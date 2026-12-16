using UnityEngine;

public class KiriIdleSimple : MonoBehaviour
{
	public float threshold = 30f;

	public int timesThreshold = 5;

	public DialogueTree tree;

	public bool pauseIdleDialogue;

	private float timer;

	private int times;

	private void Start()
	{
		timer = 0f;
	}

	private void Update()
	{
		if (!tree || tree.startNodes.Count == 0 || DialogueManager.instance.isTalking || pauseIdleDialogue)
		{
			return;
		}
		timer += Time.deltaTime;
		if (Input.anyKey || Input.GetAxis("Mouse X") != 0f || Input.GetAxis("Mouse Y") != 0f || DialogueManager.instance.isTalking)
		{
			timer = 0f;
			times = 0;
		}
		else
		{
			if (!(timer > threshold))
			{
				return;
			}
			if (times == timesThreshold)
			{
				if (Void.instance.alternate)
				{
					Debug.Log("01000100 01001111 01001110 00100111 01010100 00100000 01001011 01000101 01000101 01010000 00100000 01001101 01000101 00100000 01010111 01000001 01001001 01010100 01001001 01001110 01000111");
					Application.Quit();
				}
				else
				{
					Debug.Log("Zero: I'm not gonna wait around forever for ya!");
					Application.Quit();
				}
			}
			else
			{
				int treeIndex = Random.Range(0, tree.startNodes.Count);
				tree.treeIndex = treeIndex;
				tree.StartDialogue();
				times++;
				timer = 0f;
			}
		}
	}

	public void ChangeTree(GameObject newTree)
	{
		tree = newTree.GetComponent<DialogueTree>();
	}
}
