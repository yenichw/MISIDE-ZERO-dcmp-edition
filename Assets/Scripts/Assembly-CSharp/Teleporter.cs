using UnityEngine;

public class Teleporter : MonoBehaviour
{
	public Transform targetTransform;

	public void TeleportObject(GameObject obj)
	{
		obj.transform.position = targetTransform.position;
		obj.transform.rotation = targetTransform.rotation;
	}

	public void AssignTeleport(GameObject target)
	{
		targetTransform = target.transform;
	}
}
