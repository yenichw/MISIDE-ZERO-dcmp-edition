using RootMotion.FinalIK;
using UnityEngine;

public class FBBIKFunctions : MonoBehaviour
{
	[Tooltip("Multiplier for rotation weight (1 = all, 0 = none).")]
	public float rotBuffer;

	private FullBodyBipedIK fbb;

	private Transform rightHandTarget;

	private Transform leftHandTarget;

	private float rightHandWeight;

	private float leftHandWeight;

	private float blendSpeed = 5f;

	private void Start()
	{
		fbb = GetComponentInChildren<FullBodyBipedIK>();
	}

	private void LateUpdate()
	{
		fbb.solver.rightHandEffector.target = rightHandTarget;
		float b = (rightHandTarget ? 1f : 0f);
		rightHandWeight = Mathf.Lerp(rightHandWeight, b, Time.deltaTime * blendSpeed);
		fbb.solver.rightHandEffector.positionWeight = rightHandWeight;
		fbb.solver.rightHandEffector.rotationWeight = rightHandWeight * rotBuffer;
		fbb.solver.leftHandEffector.target = leftHandTarget;
		float b2 = (leftHandTarget ? 1f : 0f);
		leftHandWeight = Mathf.Lerp(leftHandWeight, b2, Time.deltaTime * blendSpeed);
		fbb.solver.leftHandEffector.positionWeight = leftHandWeight;
		fbb.solver.leftHandEffector.rotationWeight = leftHandWeight * rotBuffer;
		if ((bool)rightHandTarget)
		{
			fbb.solver.rightHandEffector.position = rightHandTarget.position;
			fbb.solver.rightHandEffector.rotation = rightHandTarget.rotation;
		}
		if ((bool)leftHandTarget)
		{
			fbb.solver.leftHandEffector.position = leftHandTarget.position;
			fbb.solver.leftHandEffector.rotation = leftHandTarget.rotation;
		}
	}

	public void SetRightHandTarget(Transform target)
	{
		rightHandTarget = target;
	}

	public void ClearRightHandTarget()
	{
		rightHandTarget = null;
	}

	public void SetLeftHandTarget(Transform target)
	{
		leftHandTarget = target;
	}

	public void ClearLeftHandTarget()
	{
		leftHandTarget = null;
	}

	public void SetBlendSpeed(float speed)
	{
		blendSpeed = speed;
	}

	public bool HasActiveTarget()
	{
		return rightHandTarget != null;
	}
}
