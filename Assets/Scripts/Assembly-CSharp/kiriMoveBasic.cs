using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class kiriMoveBasic : MonoBehaviour
{
	public bool canMove = true;

	[Header("Input Controls")]
	[Tooltip("Drag your Fixed Joystick from the canvas into here")]
	public Joystick joystick;

	[Header("Movement Variables")]
	public float walkSpeed = 2f;

	public float targetSpeed;

	public float currentSpeed;

	private Vector3 lastMoveDirection;

	public float smoothSpeed = 5f;

	[Header("Transform")]
	public Transform orientation;

	public Transform feet;

	[Header("Components")]
	private Rigidbody rb;

	private CapsuleCollider cc;

	private Vector3 moveDirection;

	private Animator animator;

	public float damp = 0.1f;

	[HideInInspector]
	public float h;

	[HideInInspector]
	public float v;

	private void Awake()
	{
		rb = GetComponent<Rigidbody>();
		cc = GetComponent<CapsuleCollider>();
		animator = GetComponentInChildren<Animator>();
		if (rb == null)
		{
			Debug.LogError("ERROR: No Rigidbody found on this GameObject!");
		}
		if (cc == null)
		{
			Debug.LogError("ERROR: No Collider found on this GameObject!");
		}
		if (animator == null)
		{
			Debug.LogWarning("WARNING: No Animator found on this GameObject or in it's children!");
		}
	}

	private void Update()
	{
		if (canMove)
		{
			h = Input.GetAxisRaw("Horizontal");
			v = Input.GetAxisRaw("Vertical");
			if (joystick != null && joystick.isActiveAndEnabled && (Mathf.Abs(joystick.Horizontal) > 0.05f || Mathf.Abs(joystick.Vertical) > 0.05f))
			{
				h = joystick.Horizontal;
				v = joystick.Vertical;
			}
			Vector3 normalized = Vector3.ProjectOnPlane(orientation.forward, Vector3.up).normalized;
			Vector3 normalized2 = Vector3.ProjectOnPlane(orientation.right, Vector3.up).normalized;
			moveDirection = Vector3.ClampMagnitude(normalized * v + normalized2 * h, 1f);
		}
		else
		{
			moveDirection = Vector3.zero;
			h = 0f;
			v = 0f;
		}
	}

	private void FixedUpdate()
	{
		if (moveDirection != Vector3.zero)
		{
			lastMoveDirection = moveDirection.normalized;
			targetSpeed = walkSpeed * Mathf.Clamp01(moveDirection.magnitude);
		}
		else
		{
			targetSpeed = 0f;
		}
		currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, Time.fixedDeltaTime * smoothSpeed);
		if (Mathf.Abs(currentSpeed - targetSpeed) < 0.1f)
		{
			currentSpeed = targetSpeed;
		}
		Vector3 vector = lastMoveDirection * currentSpeed;
		rb.MovePosition(rb.position + vector * Time.fixedDeltaTime);
		rb.velocity = new Vector3(0f, rb.velocity.y, 0f);
		rb.angularVelocity = new Vector3(0f, 0f, 0f);
		if (animator != null)
		{
			animator.SetFloat("Speed", currentSpeed, damp, Time.deltaTime);
			animator.SetFloat("MoveX", h, damp, Time.deltaTime);
			animator.SetFloat("MoveY", v, damp, Time.deltaTime);
		}
	}

	public void ToggleMovement(bool enable, bool smoothSpeed = false)
	{
		canMove = enable;
		if (!enable)
		{
			targetSpeed = 0f;
			moveDirection = Vector3.zero;
			if (!smoothSpeed)
			{
				currentSpeed = 0f;
				h = 0f;
				v = 0f;
			}
		}
	}
}
