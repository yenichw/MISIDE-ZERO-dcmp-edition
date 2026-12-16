using System;
using UnityEngine;

public class CameraStare : MonoBehaviour
{
	public Transform bone;

	public Transform target;

	public float maxAngle = 60f;

	private void LateUpdate()
	{
		if ((bool)bone && (bool)target)
		{
			Vector3 normalized = (target.position - bone.position).normalized;
			Vector3 forward = Vector3.RotateTowards(base.transform.forward, normalized, MathF.PI / 180f * maxAngle, 0f);
			bone.rotation = Quaternion.LookRotation(forward, base.transform.up);
		}
	}
}
