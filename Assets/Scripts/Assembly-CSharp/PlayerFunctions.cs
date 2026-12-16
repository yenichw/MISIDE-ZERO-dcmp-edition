using System.Collections;
using UnityEngine;

public class PlayerFunctions : MonoBehaviour
{
	public PlayerManager player;

	private IEnumerator Start()
	{
		while (!PlayerManager.instance)
		{
			yield return null;
		}
		player = PlayerManager.instance;
	}

	public void InteractionToggle(bool enable)
	{
		player.InteractionToggle(enable);
	}

	public void DialogueToggle(bool enable)
	{
		player.DialogueToggle(enable);
	}
}
