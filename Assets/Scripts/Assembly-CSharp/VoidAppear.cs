using System.Collections.Generic;
using UnityEngine;

public class VoidAppear : MonoBehaviour
{
	public List<GameObject> objects;

	private void Start()
	{
		if (Void.instance.alternate)
		{
			base.gameObject.SetActive(value: true);
			Debug.LogError("FAILED TO CONTAIN LEAK. LEAVE INSTANCES IMMEDIATELY.");
			return;
		}
		foreach (GameObject @object in objects)
		{
			@object.SetActive(value: false);
		}
	}
}
