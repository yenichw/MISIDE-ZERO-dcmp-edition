using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(HingeJoint), typeof(Rigidbody))]
public class SimpleDoor : MonoBehaviour
{
	[Header("Door Settings")]
	public bool isLocked;

	public bool autoClose = true;

	public float autoCloseSpeed = 2f;

	public float autoCloseThreshold = 2f;

	[Header("Culling Integration")]
	[Tooltip("Drag the RoomPortal script for this door here so it knows when to render the next room.")]
	public RoomPortal portal;

	[Header("Force Close Settings")]
	public bool lockAfterForceClose;

	public float forceCloseDuration = 0.75f;

	public AudioClip slamSound;

	public ParticleSystem slamDust;

	[Header("Sound Effects")]
	public AudioClip[] openSound;

	public AudioClip[] closeSound;

	public AudioClip lockedSound;

	public AudioSource audioSource;

	[Header("Physics Safety")]
	[Tooltip("Upper bound on how fast the leaf may spin. Stops capsule depenetration shoves from flinging the door.")]
	public float maxAngularSpeed = 5f;

	private DoorInteractionZone zone;

	private HingeJoint hinge;

	private Rigidbody rb;

	private bool isOpen;

	private bool isScriptedPose;

	private Quaternion closedLocalRotation;

	private Vector3 closedLocalPosition;

	[SerializeField]
	private NavMeshObstacle obstacle;

	private void Start()
	{
		hinge = GetComponent<HingeJoint>();
		rb = GetComponent<Rigidbody>();
		if (!obstacle)
		{
			obstacle = GetComponentInParent<NavMeshObstacle>();
		}
		zone = GetComponentInChildren<DoorInteractionZone>();
		if (audioSource == null)
		{
			audioSource = GetComponentInChildren<AudioSource>();
		}
		if (slamDust == null)
		{
			slamDust = GetComponentInChildren<ParticleSystem>();
		}
		closedLocalPosition = base.transform.localPosition;
		closedLocalRotation = base.transform.localRotation;
		if (!isLocked)
		{
			rb.isKinematic = false;
		}
		rb.maxAngularVelocity = maxAngularSpeed;
		Vector3 normalized = base.transform.TransformDirection(hinge.axis).normalized;
		if (hinge.connectedBody == null && hinge.connectedArticulationBody == null && Mathf.Abs(Vector3.Dot(normalized, Vector3.up)) > 0.999f)
		{
			rb.constraints |= RigidbodyConstraints.FreezePositionY;
			rb.solverIterations = Mathf.Max(rb.solverIterations, 32);
			rb.solverVelocityIterations = Mathf.Max(rb.solverVelocityIterations, 8);
		}
		hinge.useSpring = autoClose;
		ApplySpring(autoCloseSpeed);
	}

	private void KeepOnHinge()
	{
		if (!(rb == null) && !(hinge == null) && !isScriptedPose)
		{
			Vector3 normalized = hinge.axis.normalized;
			Quaternion quaternion = Quaternion.Inverse(closedLocalRotation) * base.transform.localRotation;
			float y = Vector3.Dot(new Vector3(quaternion.x, quaternion.y, quaternion.z), normalized);
			float num = Mathf.DeltaAngle(0f, 2f * Mathf.Atan2(y, quaternion.w) * 57.29578f);
			if (hinge.useLimits)
			{
				JointLimits limits = hinge.limits;
				num = Mathf.Clamp(num, limits.min, limits.max);
			}
			Quaternion quaternion2 = closedLocalRotation * Quaternion.AngleAxis(num, normalized);
			Vector3 vector = Vector3.Scale(hinge.anchor, base.transform.localScale);
			Vector3 vector2 = closedLocalPosition + closedLocalRotation * vector - quaternion2 * vector;
			bool num2 = (base.transform.localPosition - vector2).sqrMagnitude > 0.0001f;
			bool flag = Quaternion.Angle(base.transform.localRotation, quaternion2) > 1f;
			if (num2 || flag)
			{
				base.transform.SetLocalPositionAndRotation(vector2, quaternion2);
				rb.velocity = Vector3.zero;
				rb.angularVelocity = Vector3.zero;
			}
		}
	}

	private void LimitSpin()
	{
		if (!(rb == null) && !(hinge == null))
		{
			Vector3 normalized = base.transform.TransformDirection(hinge.axis).normalized;
			Vector3 angularVelocity = Vector3.Project(rb.angularVelocity, normalized);
			if (angularVelocity.sqrMagnitude > maxAngularSpeed * maxAngularSpeed)
			{
				rb.angularVelocity = angularVelocity.normalized * maxAngularSpeed;
			}
			else if (angularVelocity.sqrMagnitude < rb.angularVelocity.sqrMagnitude - 0.0001f)
			{
				rb.angularVelocity = angularVelocity;
			}
		}
	}

	private void FixedUpdate()
	{
		if (isLocked)
		{
			rb.isKinematic = true;
			hinge.useSpring = false;
			return;
		}
		if (!isScriptedPose)
		{
			rb.isKinematic = false;
		}
		LimitSpin();
		KeepOnHinge();
		float angle = hinge.angle;
		if (!isOpen && Mathf.Abs(angle) > autoCloseThreshold)
		{
			isOpen = true;
			hinge.useSpring = autoClose;
			PlaySound(GetRandomClip(openSound));
			if (portal != null)
			{
				portal.SetPortalOpenState(openState: true);
			}
		}
		if (isOpen && Mathf.Abs(angle) < autoCloseThreshold && rb.angularVelocity.magnitude < 0.2f)
		{
			isOpen = false;
			hinge.useSpring = false;
			rb.angularVelocity = Vector3.zero;
			PlaySound(GetRandomClip(closeSound));
			if (portal != null)
			{
				portal.SetPortalOpenState(openState: false);
			}
		}
		if (autoClose)
		{
			hinge.useSpring = true;
		}
		if (obstacle != null)
		{
			obstacle.enabled = Mathf.Abs(hinge.angle) > 43f;
		}
	}

	public void LockDoor(bool locked)
	{
		StartCoroutine(CloseLockRoutine(locked));
	}

	public void ForceClose()
	{
		StartCoroutine(ForceCloseRoutine());
	}

	private IEnumerator ForceCloseRoutine()
	{
		isScriptedPose = true;
		rb.isKinematic = true;
		rb.angularVelocity = Vector3.zero;
		Quaternion startRot = base.transform.localRotation;
		Quaternion targetRot = closedLocalRotation;
		float t = 0f;
		while (t < 0.25f)
		{
			t += Time.deltaTime;
			base.transform.localRotation = Quaternion.Slerp(startRot, targetRot, t / 0.25f);
			yield return null;
		}
		base.transform.SetLocalPositionAndRotation(closedLocalPosition, targetRot);
		isOpen = false;
		if (portal != null)
		{
			portal.SetPortalOpenState(openState: false);
		}
		PlaySound(slamSound);
		if (slamDust != null)
		{
			slamDust.Play();
		}
		yield return new WaitForSeconds(forceCloseDuration);
		isScriptedPose = false;
		if (lockAfterForceClose)
		{
			isLocked = true;
		}
		else
		{
			rb.isKinematic = false;
		}
	}

	private IEnumerator CloseLockRoutine(bool locked)
	{
		hinge.useSpring = !locked;
		if (locked)
		{
			if (Mathf.Abs(hinge.angle) > autoCloseThreshold)
			{
				isScriptedPose = true;
				rb.isKinematic = true;
				rb.angularVelocity = Vector3.zero;
				Quaternion startRot = base.transform.localRotation;
				Quaternion targetRot = closedLocalRotation;
				float t = 0f;
				while (t < 0.5f)
				{
					t += Time.deltaTime;
					base.transform.localRotation = Quaternion.Slerp(startRot, targetRot, t / 0.5f);
					yield return null;
				}
				base.transform.SetLocalPositionAndRotation(closedLocalPosition, targetRot);
				isScriptedPose = false;
			}
			if ((bool)lockedSound)
			{
				PlaySound(lockedSound);
			}
		}
		isLocked = locked;
		rb.isKinematic = locked;
		if (zone != null)
		{
			zone.enabled = !locked;
		}
	}

	private void ApplySpring(float strength)
	{
		JointSpring spring = hinge.spring;
		spring.spring = strength;
		spring.damper = 1.5f;
		spring.targetPosition = 0f;
		hinge.spring = spring;
	}

	private AudioClip GetRandomClip(AudioClip[] clips)
	{
		if (clips == null || clips.Length == 0)
		{
			return null;
		}
		return clips[Random.Range(0, clips.Length)];
	}

	public void PlaySound(AudioClip clip)
	{
		if ((bool)audioSource && !(clip == null))
		{
			audioSource.clip = clip;
			audioSource.pitch = Random.Range(0.96f, 1.04f);
			audioSource.Play();
		}
	}
}
