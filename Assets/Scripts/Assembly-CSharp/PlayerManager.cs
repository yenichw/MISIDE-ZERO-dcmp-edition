using UnityEngine;

public class PlayerManager : MonoBehaviour
{
	public static PlayerManager instance;

	public GameObject person;

	public Transform followTarget;

	[Header("Components")]
	public Camera playerCam;

	public Animator animator;

	public AnimatorFunctions animFunctions;

	public Collider col;

	public Rigidbody rb;

	[Header("IK")]
	public KiriIK IK;

	[Header("Scripts")]
	public kiriMoveBasic move;

	public kiriLook look;

	public PlayerCursor cursor;

	public Expressions express;

	public KiriInventory inventory;

	public KiriInteract interact;

	public DynamicPauseMenu pause;

	public PlayerInterface playerInterface;

	private bool tempResetBool;

	private void Start()
	{
		if (instance != null && instance != this)
		{
			Object.Destroy(base.gameObject);
			return;
		}
		instance = this;
		if (look != null)
		{
			look.UpdateSensitivity();
		}
		MobileControls.Attach(this);
	}

	public void DestroyPlayer()
	{
		Object.Destroy(this);
	}

	public void ResetPlayerPerson()
	{
		animator.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
		animator.transform.localPosition = Vector3.zero;
	}

	public void TeleportPlayer(Transform transform, bool copyRotation = false)
	{
	}

	public void InteractionToggle(bool enable)
	{
		if (interact != null)
		{
			interact.ToggleInteract(enable);
		}
		look.enabled = enable;
		move.ToggleMovement(enable);
		IK.fbb.enabled = enable;
		IK.GetComponent<LAIKFunctions>().ClearTarget(enable);
		cursor.Toggle(enable);
		if ((bool)pause)
		{
			pause.enabled = enable;
		}
		col.enabled = enable;
		rb.isKinematic = !enable;
	}

	public void DialogueToggle(bool enable)
	{
		if (interact != null)
		{
			interact.ToggleInteract(enable);
		}
		look.enabled = enable;
		move.ToggleMovement(enable);
		if ((bool)pause)
		{
			pause.enabled = enable;
		}
		int num;
		int lockState;
		if (enable)
		{
			num = ((!Application.isMobilePlatform) ? 1 : 0);
			if (num != 0)
			{
				lockState = 1;
				goto IL_0061;
			}
		}
		else
		{
			num = 0;
		}
		lockState = 0;
		goto IL_0061;
		IL_0061:
		Cursor.lockState = (CursorLockMode)lockState;
		Cursor.visible = num == 0;
		cursor.Toggle(enable);
	}

	public void ToggleMove(bool enable)
	{
		if (enable)
		{
			move.enabled = true;
		}
		else
		{
			move.enabled = false;
		}
	}

	public void ToggleLook(string state)
	{
		if (state == "On")
		{
			look.looklock = false;
			look.looklimited = false;
		}
		if (state == "Limit")
		{
			look.looklock = false;
			look.looklimited = true;
		}
		if (state == "Off")
		{
			look.looklimited = false;
			look.looklock = true;
		}
	}
}
