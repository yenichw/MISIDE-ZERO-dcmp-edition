using UnityEngine;

public class TransformFollower : MonoBehaviour
{
	public bool follow = true;

	public Transform target;

	public Transform parent;

	public Vector3 offsetPosition;

	public Vector3 offsetRotation;

	public bool worldSpace = true;

	public float followSpeed = 5f;

	public bool lerp;

	private void Update()
	{
		if ((bool)target && (bool)parent && follow)
		{
			Vector3 vector = (worldSpace ? parent.TransformPoint(offsetPosition) : offsetPosition);
			Quaternion quaternion = (worldSpace ? (parent.rotation * Quaternion.Euler(offsetRotation)) : Quaternion.Euler(offsetRotation));
			if (lerp)
			{
				target.position = Vector3.Lerp(target.position, vector, Time.deltaTime * followSpeed);
				target.rotation = Quaternion.Lerp(target.rotation, quaternion, Time.deltaTime * followSpeed);
			}
			else
			{
				target.position = vector;
				target.rotation = quaternion;
			}
		}
	}

	public void SwitchParent(GameObject newParent)
	{
		parent = newParent.transform;
	}

	public void ClearParent()
	{
		parent = null;
	}
}
