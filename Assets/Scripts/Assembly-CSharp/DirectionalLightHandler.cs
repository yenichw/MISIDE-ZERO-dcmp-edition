using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DirectionalLightHandler : MonoBehaviour
{
	public Transform sun;

	public List<Transform> sunrays;

	public float rotationTime = 0.25f;

	public bool dynamic;

	private List<Quaternion> initialOffsets = new List<Quaternion>();

	private void Start()
	{
		foreach (Transform sunray in sunrays)
		{
			Quaternion item = Quaternion.Inverse(sun.rotation) * sunray.rotation;
			initialOffsets.Add(item);
		}
	}

	private void Update()
	{
		for (int i = 0; i < sunrays.Count; i++)
		{
			sunrays[i].rotation = sun.rotation * initialOffsets[i];
		}
	}

	public void UpdateSunlight(GameObject newPos)
	{
	}

	private IEnumerator RotateOverTime(Quaternion targetRotation, float duration)
	{
		Quaternion initial = base.transform.rotation;
		float time = 0f;
		while (time < duration)
		{
			base.transform.rotation = Quaternion.Slerp(initial, targetRotation, time / duration);
			time += Time.deltaTime;
			yield return null;
		}
		base.transform.rotation = targetRotation;
	}
}
