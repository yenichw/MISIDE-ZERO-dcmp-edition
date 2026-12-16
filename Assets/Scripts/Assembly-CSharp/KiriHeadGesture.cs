using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KiriHeadGesture : MonoBehaviour
{
	[Header("Gesture Sensitivity")]
	public float gestureCooldown = 3f;

	public float threshold = 60f;

	public int crossThreshold = 4;

	public float timeWindow = 0.3f;

	public float detectionDistance = 3f;

	private float lastGestureTime;

	private List<float> pitchDeltas = new List<float>();

	private List<float> yawDeltas = new List<float>();

	private float lastPitch;

	private float lastYaw;

	private Transform headTransform;

	private Transform bodyTransform;

	private MitaLifeManager closestMita;

	private IEnumerator Start()
	{
		while (!PlayerManager.instance || !PlayerManager.instance.look || !PlayerManager.instance.person)
		{
			yield return null;
		}
		headTransform = PlayerManager.instance.look.transform;
		bodyTransform = PlayerManager.instance.person.transform;
		lastPitch = headTransform.eulerAngles.x;
		lastYaw = bodyTransform.eulerAngles.y;
		closestMita = null;
	}

	private void Update()
	{
		if (!headTransform || !bodyTransform || (double)PlayerManager.instance.move.currentSpeed > 0.3)
		{
			return;
		}
		float closestDist = detectionDistance;
		float x = headTransform.eulerAngles.x;
		float y = bodyTransform.eulerAngles.y;
		float item = Mathf.DeltaAngle(lastPitch, x);
		float item2 = Mathf.DeltaAngle(lastYaw, y);
		pitchDeltas.Add(item);
		yawDeltas.Add(item2);
		if (pitchDeltas.Count > 30)
		{
			pitchDeltas.RemoveAt(0);
		}
		if (yawDeltas.Count > 30)
		{
			yawDeltas.RemoveAt(0);
		}
		lastPitch = x;
		lastYaw = y;
		if (Time.time - lastGestureTime > gestureCooldown)
		{
			if (DetectNod())
			{
				lastGestureTime = Time.time;
				Debug.Log("Detected nod.");
				MitaReactTo("Nod", closestDist);
			}
			else if (DetectShake())
			{
				lastGestureTime = Time.time;
				Debug.Log("Detected shake.");
				MitaReactTo("Shake", closestDist);
			}
		}
	}

	private bool DetectNod()
	{
		int num = 0;
		float num2 = 0f;
		for (int i = 1; i < pitchDeltas.Count; i++)
		{
			num2 += Mathf.Abs(pitchDeltas[i]);
			if (Mathf.Sign(pitchDeltas[i]) != Mathf.Sign(pitchDeltas[i - 1]))
			{
				num++;
			}
		}
		if (num >= crossThreshold)
		{
			return num2 > threshold;
		}
		return false;
	}

	private bool DetectShake()
	{
		int num = 0;
		float num2 = 0f;
		for (int i = 1; i < yawDeltas.Count; i++)
		{
			num2 += Mathf.Abs(yawDeltas[i]);
			if (Mathf.Sign(yawDeltas[i]) != Mathf.Sign(yawDeltas[i - 1]))
			{
				num++;
			}
		}
		if (num >= crossThreshold)
		{
			return num2 > threshold;
		}
		return false;
	}

	private void MitaReactTo(string gesture, float closestDist)
	{
		MitaLifeManager mitaLifeManager = null;
		MitaLifeManager[] array = Object.FindObjectsOfType<MitaLifeManager>();
		foreach (MitaLifeManager mitaLifeManager2 in array)
		{
			float num = Vector3.Distance(mitaLifeManager2.transform.position, PlayerManager.instance.person.transform.position);
			if (num < closestDist)
			{
				mitaLifeManager = mitaLifeManager2;
				closestDist = num;
			}
		}
		if ((bool)mitaLifeManager)
		{
			closestMita = mitaLifeManager;
			closestMita.gestureLife.ReactToGesture(gesture);
		}
	}
}
