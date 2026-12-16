using System;
using UnityEngine;

[Serializable]
public class CameraMovementVariables
{
	public Vector3 targetPosition;

	public Quaternion targetRotation;

	public float camSize = 1f;
}
