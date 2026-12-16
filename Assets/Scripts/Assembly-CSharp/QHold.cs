using System.Collections;
using UnityEngine;

public class QHold : MonoBehaviour, QInteract
{
	public Transform playerPos;

	[SerializeField]
	private Transform player;

	[SerializeField]
	private Animator playerAnim;

	private Animator mitaAnim;

	[SerializeField]
	private string boolName = "QInteract";

	private bool isHolding;

	private IEnumerator Start()
	{
		if (!PlayerManager.instance || !PlayerManager.instance.animator || !PlayerManager.instance.person)
		{
			yield return null;
		}
		Debug.Log("[QInteract]: Passed Player Manager.");
		mitaAnim = GetComponentInChildren<Animator>();
		playerAnim = PlayerManager.instance.animator;
		player = PlayerManager.instance.person.transform;
	}

	public void QInteract()
	{
		if (!playerPos || !playerAnim || !mitaAnim)
		{
			Debug.LogWarning("Missing component required for this QInteraction.");
			return;
		}
		isHolding = !isHolding;
		player.SetPositionAndRotation(playerPos.position, playerPos.rotation);
		playerAnim.SetBool(boolName, !isHolding);
		mitaAnim.SetBool(boolName, !isHolding);
	}
}
