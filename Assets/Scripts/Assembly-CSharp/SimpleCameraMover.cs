using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class SimpleCameraMover : MonoBehaviour
{
	public List<CameraMovementVariables> targets;

	private Vector3 startPosition;

	private Quaternion startRotation;

	public float startCamSize;

	public AnimationCurve movementCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	public float duration = 1f;

	public bool manualAssignment;

	[SerializeField]
	[Tooltip("Preserve horizontal framing below this width-to-height ratio.")]
	private float minimumOrthographicAspect;

	private Camera cam;

	private float sizeBeforeRender;

	private bool adjustedForRender;

	private void Start()
	{
		cam = GetComponent<Camera>();
		if (!manualAssignment)
		{
			startPosition = base.transform.position;
			startRotation = base.transform.rotation;
			if (cam.orthographic)
			{
				startCamSize = cam.orthographicSize;
			}
		}
	}

	private void OnPreCull()
	{
		if (!(cam == null) && cam.orthographic && !(cam.aspect <= 0f) && !(cam.aspect >= minimumOrthographicAspect) && !adjustedForRender)
		{
			sizeBeforeRender = cam.orthographicSize;
			adjustedForRender = true;
			cam.orthographicSize = sizeBeforeRender * minimumOrthographicAspect / cam.aspect;
		}
	}

	private void OnPostRender()
	{
		RestoreOrthographicSize();
	}

	private void OnDisable()
	{
		RestoreOrthographicSize();
	}

	private void RestoreOrthographicSize()
	{
		if (adjustedForRender)
		{
			cam.orthographicSize = sizeBeforeRender;
			adjustedForRender = false;
		}
	}

	public void MoveToTarget(int index)
	{
		if (index < 0 || index >= targets.Count)
		{
			Debug.LogWarning("Invalid camera target index!");
			return;
		}
		CameraMovementVariables cameraMovementVariables = targets[index];
		StopAllCoroutines();
		StartCoroutine(MoveRoutine(cameraMovementVariables.targetPosition, cameraMovementVariables.targetRotation, cameraMovementVariables.camSize));
	}

	public void MoveToStart()
	{
		StopAllCoroutines();
		StartCoroutine(MoveRoutine(startPosition, startRotation, startCamSize));
	}

	private IEnumerator MoveRoutine(Vector3 pos, Quaternion rot, float size)
	{
		Vector3 initialPos = base.transform.position;
		Quaternion initialRot = base.transform.rotation;
		float initalSize = cam.orthographicSize;
		float time = 0f;
		while (time < duration)
		{
			float time2 = time / duration;
			float t = movementCurve.Evaluate(time2);
			base.transform.position = Vector3.Lerp(initialPos, pos, t);
			base.transform.rotation = Quaternion.Slerp(initialRot, rot, t);
			cam.orthographicSize = Mathf.Lerp(initalSize, size, t);
			time += Time.deltaTime;
			yield return null;
		}
		base.transform.position = pos;
		base.transform.rotation = rot;
		cam.orthographicSize = size;
	}
}
