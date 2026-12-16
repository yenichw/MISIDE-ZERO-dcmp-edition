using System.Collections;
using RootMotion.FinalIK;
using UnityEngine;

public class LAIKFunctions : MonoBehaviour
{
	public Transform lookTarget;

	public Transform targetTransform;

	public Transform targetObject;

	public AnimationCurve lookCurve;

	public float targetSpeed = 10f;

	public float lookSpeed = 3f;

	[SerializeField]
	private Transform defaultTarget;

	[SerializeField]
	private Transform defaultObject;

	private float lookWeight;

	[HideInInspector]
	public LookAtIK lookAt;

	private void Awake()
	{
		lookAt = GetComponentInChildren<LookAtIK>();
		lookAt.solver.target = lookTarget;
	}

	private void LateUpdate()
	{
		float num = Time.deltaTime * lookSpeed;
		float num2 = lookCurve.Evaluate(Time.time);
		float b = (targetTransform ? 1f : 0f);
		lookWeight = Mathf.Lerp(lookWeight, b, num2 * num);
		lookAt.solver.IKPositionWeight = lookWeight;
		if ((bool)lookTarget && (bool)targetTransform && !Mathf.Approximately(0f, b))
		{
			lookTarget.position = Vector3.Lerp(lookTarget.position, targetTransform.position, num2 * num);
			if ((bool)targetObject)
			{
				targetTransform.position = Vector3.Lerp(targetObject.position, targetObject.position, Time.deltaTime * lookSpeed * targetSpeed);
			}
		}
	}

	public void ClearTarget(bool enable)
	{
		targetTransform = (enable ? defaultTarget : null);
	}

	public void ClearObject(bool enable)
	{
		targetObject = (enable ? defaultObject : null);
	}

	public void AssignTarget(GameObject target)
	{
		targetTransform = target.transform;
	}

	public void AssignObject(GameObject target)
	{
		targetObject = target.transform;
	}

	public void TargetForTime(Transform target, float time)
	{
		StartCoroutine(LookRoutine(target, time));
	}

	private IEnumerator LookRoutine(Transform target, float time)
	{
		if (!(target == null))
		{
			targetObject = target;
			yield return new WaitForSeconds(time);
			ClearTarget(enable: true);
		}
	}

	public void PosForTime(Vector3 target, float time)
	{
		StartCoroutine(LookRoutinePos(target, time));
	}

	private IEnumerator LookRoutinePos(Vector3 target, float time)
	{
		ClearObject(enable: false);
		targetTransform.position = target;
		yield return new WaitForSeconds(time);
		ClearTarget(enable: true);
		if ((bool)defaultObject)
		{
			ClearObject(enable: true);
		}
	}
}
