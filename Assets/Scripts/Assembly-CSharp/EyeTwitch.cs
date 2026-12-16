using UnityEngine;

public class EyeTwitch : MonoBehaviour
{
	[Header("Eye References")]
	public Transform leftEye;

	public Transform rightEye;

	[Header("Variables")]
	public float twitchIntervalMin;

	public float twitchIntervalMax;

	public float eyeTwitchRange;

	public float twitchSpeed;

	public float eyeSize;

	public float eyeSizeRange = 0.1f;

	private Quaternion leftDefault;

	private Quaternion rightDefault;

	private Quaternion leftTarget;

	private Quaternion rightTarget;

	private Vector3 eyeScale;

	private float eyeOffset;

	private float nextTwitchTime;

	private ZoneHandler zone;

	private void Start()
	{
		leftDefault = leftEye.localRotation;
		rightDefault = rightEye.localRotation;
		zone = Object.FindObjectOfType<ZoneHandler>();
		if (zone != null)
		{
			CheckZone(zone.SafeZone);
		}
		ScheduleNextTwitch();
	}

	private void CheckZone(bool isSafe)
	{
		twitchIntervalMin = (isSafe ? 2f : 1.5f);
		twitchIntervalMax = (isSafe ? 5f : 3f);
		eyeTwitchRange = (isSafe ? 20f : 25f);
		eyeSize = (isSafe ? 1f : 0.75f);
		twitchSpeed = (isSafe ? 10f : 15f);
	}

	private void LateUpdate()
	{
		eyeScale = new Vector3(eyeSize + eyeOffset, eyeSize + eyeOffset, eyeSize + eyeOffset);
		leftEye.localRotation = Quaternion.Slerp(leftEye.localRotation, leftTarget, Time.deltaTime * twitchSpeed);
		rightEye.localRotation = Quaternion.Slerp(rightEye.localRotation, rightTarget, Time.deltaTime * twitchSpeed);
		leftEye.localScale = Vector3.Lerp(leftEye.localScale, eyeScale, Time.deltaTime * twitchSpeed * 2f);
		rightEye.localScale = Vector3.Lerp(rightEye.localScale, eyeScale, Time.deltaTime * twitchSpeed * 2f);
		if (Time.time >= nextTwitchTime)
		{
			TriggerTwitch();
			ScheduleNextTwitch();
		}
	}

	private void ScheduleNextTwitch()
	{
		nextTwitchTime = Time.time + Random.Range(twitchIntervalMin, twitchIntervalMax);
	}

	private void TriggerTwitch()
	{
		Quaternion quaternion = Quaternion.Euler(new Vector3(Random.Range(0f - eyeTwitchRange, eyeTwitchRange), 0f, Random.Range(0f - eyeTwitchRange, eyeTwitchRange)));
		leftTarget = leftDefault * quaternion;
		rightTarget = rightDefault * quaternion;
		eyeOffset = Random.Range(0f - eyeSizeRange, eyeSizeRange);
	}
}
