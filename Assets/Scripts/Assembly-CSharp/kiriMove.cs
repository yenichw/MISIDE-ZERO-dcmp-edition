using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class kiriMove : MonoBehaviour
{
	[Header("Movement Variables")]
	public float walkSpeed = 2f;

	public float sprintSpeed = 3f;

	public float crouchSpeed = 1.5f;

	public float targetSpeed;

	public float currentSpeed;

	private Vector3 lastMoveDirection;

	public float jumpHeight = 6f;

	public float smoothSpeed = 5f;

	[Header("State")]
	public bool isGrounded = true;

	public bool canJump;

	public bool canCrouch;

	public bool canSprint;

	public bool isCrouch;

	public bool isSprint;

	[Header("Transform")]
	public Transform orientation;

	public Transform feet;

	[Header("Jump Stuff")]
	public float groundCheck = 0.15f;

	public LayerMask groundLayer;

	[Header("Components")]
	private Rigidbody rb;

	private CapsuleCollider cc;

	private Vector3 moveDirection;

	private Animator animator;

	public float damp = 0.15f;

	public float h;

	public float v;

	public float s;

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
		h = Input.GetAxisRaw("Horizontal");
		v = Input.GetAxisRaw("Vertical");
		Vector3 normalized = Vector3.ProjectOnPlane(orientation.forward, Vector3.up).normalized;
		Vector3 normalized2 = Vector3.ProjectOnPlane(orientation.right, Vector3.up).normalized;
		moveDirection = (normalized * v + normalized2 * h).normalized;
		if (canCrouch && Input.GetKeyDown(KeyCode.C))
		{
			isCrouch = !isCrouch;
			ColliderAdjust();
		}
		if (canSprint && Input.GetKey(KeyCode.LeftShift) && h == 0f && v > 0f)
		{
			isSprint = true;
			s = 2f;
		}
		else
		{
			isSprint = false;
			s = 1f;
		}
		if (canJump && Input.GetKeyDown(KeyCode.Space) && isGrounded)
		{
			rb.AddForce(Vector3.up * jumpHeight, ForceMode.Impulse);
		}
	}

	private void FixedUpdate()
	{
		if (moveDirection != Vector3.zero)
		{
			lastMoveDirection = moveDirection.normalized;
			if (isCrouch)
			{
				targetSpeed = crouchSpeed;
			}
			else if (isSprint)
			{
				targetSpeed = sprintSpeed;
			}
			else
			{
				targetSpeed = walkSpeed;
			}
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
		isGrounded = Physics.CheckSphere(feet.position, groundCheck, groundLayer);
		rb.velocity = new Vector3(0f, rb.velocity.y, 0f);
		rb.angularVelocity = new Vector3(0f, 0f, 0f);
		animator.SetFloat("Speed", currentSpeed, damp, Time.deltaTime);
		animator.SetFloat("MoveX", h, damp, Time.deltaTime);
		animator.SetFloat("MoveY", v * s, damp, Time.deltaTime);
		animator.SetBool("isCrouching", isCrouch);
	}

	private void OnDrawGizmosSelected()
	{
		if (!(feet == null))
		{
			Gizmos.color = Color.green;
			Gizmos.DrawWireSphere(feet.position, groundCheck);
		}
	}

	private void ColliderAdjust()
	{
		if (isCrouch)
		{
			cc.height = 1f;
			cc.radius = 0.4f;
			cc.center = new Vector3(0f, 0.5f, 0.1f);
		}
		else
		{
			cc.height = 2f;
			cc.radius = 0.25f;
			cc.center = new Vector3(0f, 1f, 0.1f);
		}
	}
}
