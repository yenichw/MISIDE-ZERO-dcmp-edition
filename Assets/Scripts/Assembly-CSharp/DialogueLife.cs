using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DialogueLife : MonoBehaviour, ILife
{
	public List<DialogueTree> dialogues;

	public float waitTime = 4f;

	[SerializeField]
	private float dialogueDistance = 8f;

	private MitaLifeManager manager;

	private Transform player;

	private Transform mita;

	private void Awake()
	{
		manager = GetComponentInParent<MitaLifeManager>();
		mita = manager.transform;
	}

	private IEnumerator Start()
	{
		while (PlayerManager.instance == null || PlayerManager.instance.person == null)
		{
			yield return null;
		}
		player = PlayerManager.instance.person.transform;
	}

	public void PlayRandom()
	{
		if (dialogues.Count == 0 || Vector3.Distance(player.position, mita.position) > dialogueDistance)
		{
			Debug.Log("Mita: Player is too far to initiate dialogue. Returning...");
			manager.OnRandomEnd();
		}
		else
		{
			int index = Random.Range(0, dialogues.Count);
			dialogues[index].StartDialogue();
			StartCoroutine(DialogueEndRoutine());
		}
	}

	private IEnumerator DialogueEndRoutine()
	{
		yield return new WaitForSeconds(waitTime);
		manager.OnRandomEnd();
	}

	public void SwapTrees(GameObject gameObject)
	{
		dialogues = gameObject.GetComponentsInChildren<DialogueTree>().ToList();
	}

	public void AddTree(GameObject gameObject)
	{
		dialogues.Add(gameObject.GetComponent<DialogueTree>());
	}
}
