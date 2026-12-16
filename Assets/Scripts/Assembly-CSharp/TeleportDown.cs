using UnityEngine;

public class TeleportDown : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			Vector3 position = other.transform.position;
			position.y -= 50000f;
			other.transform.position = position;
		}
	}
}
