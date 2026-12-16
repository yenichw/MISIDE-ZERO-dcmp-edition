using System.Collections;
using RootMotion.FinalIK;
using UnityEngine;

public class DynamicPauseMenu : MonoBehaviour
{
	private enum PauseState
	{
		Playing = 0,
		Pausing = 1,
		Paused = 2,
		Resuming = 3
	}

	[Header("General References")]
	public PlayerManager player;

	public GameObject pauseMenu;

	public Animator animator;

	public Transform rightHandTarget;

	private AudioSource source;

	private UIGroupController pauseUI;

	private Loader load;

	[Header("Variables")]
	public float exitDelay;

	public float lerpSpeed = 3f;

	[HideInInspector]
	public bool isPaused;

	public AudioClip showClip;

	public AudioClip hideClip;

	[SerializeField]
	private Vector3 mouseOffset;

	private bool whilePausing;

	private float rHandWeight;

	private float rHandRotWeight;

	[Header("IK References")]
	public FingerRig frik;

	public LAIKFunctions laik;

	public ArmIK aik;

	public FullBodyBipedIK fbbik;

	private PauseState pauseState;

	private Coroutine currentPauseRoutine;

	[SerializeField]
	private bool pauseAllowed = true;

	public bool PauseAllowed => pauseAllowed;

	private void Start()
	{
		load = Void.instance.GetComponentInChildren<Loader>();
		if (source == null)
		{
			source = GetComponent<AudioSource>();
		}
		if (pauseMenu == null)
		{
			pauseMenu = base.gameObject;
		}
		pauseUI = pauseMenu.GetComponent<UIGroupController>();
		source = pauseMenu.GetComponent<AudioSource>();
		if (laik == null)
		{
			laik = PlayerManager.instance.IK.laikFunctions.GetComponent<LAIKFunctions>();
		}
	}

	private void LateUpdate()
	{
		if (Input.GetKeyDown(KeyCode.Escape) && !whilePausing)
		{
			if (!isPaused)
			{
				Pause();
			}
			else
			{
				Resume();
			}
		}
		UpdateIKDuringPause();
	}

	private void Pause()
	{
		if (pauseAllowed && pauseState == PauseState.Playing)
		{
			if (currentPauseRoutine != null)
			{
				StopCoroutine(currentPauseRoutine);
			}
			currentPauseRoutine = StartCoroutine(PauseRoutine());
		}
	}

	public void Resume()
	{
		if (pauseState == PauseState.Paused)
		{
			if (currentPauseRoutine != null)
			{
				StopCoroutine(currentPauseRoutine);
			}
			currentPauseRoutine = StartCoroutine(ResumeRoutine());
		}
	}

	private IEnumerator PauseRoutine()
	{
		pauseState = PauseState.Pausing;
		whilePausing = true;
		isPaused = true;
		player.look.enabled = false;
		player.move.ToggleMovement(enable: false);
		if (laik != null)
		{
			laik.ClearTarget(enable: false);
		}
		player.cursor.cursor.HideGroup();
		animator.SetLayerWeight(2, 1f);
		animator.ResetTrigger("Resume");
		animator.SetTrigger("Pause");
		if (frik != null)
		{
			frik.weight = 1f;
		}
		if (fbbik != null)
		{
			fbbik.enabled = false;
		}
		yield return new WaitForSecondsRealtime(0.733f);
		player.express.PlayExpression("Thinking");
		pauseUI.ShowGroup();
		if (source != null && showClip != null)
		{
			source.PlayOneShot(showClip);
		}
		Cursor.visible = true;
		Cursor.lockState = CursorLockMode.Confined;
		whilePausing = false;
		pauseState = PauseState.Paused;
		currentPauseRoutine = null;
	}

	private IEnumerator ResumeRoutine()
	{
		pauseState = PauseState.Resuming;
		whilePausing = true;
		pauseUI.HideGroup();
		if (source != null && hideClip != null)
		{
			source.PlayOneShot(hideClip);
		}
		animator.ResetTrigger("Pause");
		animator.SetTrigger("Resume");
		if (frik != null)
		{
			frik.weight = 0f;
		}
		yield return new WaitForSecondsRealtime(0.667f);
		if (fbbik != null)
		{
			fbbik.enabled = true;
		}
		player.express.ClearAll();
		player.cursor.cursor.ShowGroup();
		Cursor.visible = false;
		Cursor.lockState = CursorLockMode.Locked;
		animator.SetLayerWeight(2, 0f);
		if (laik != null)
		{
			laik.ClearTarget(enable: true);
		}
		player.look.enabled = true;
		player.move.ToggleMovement(enable: true);
		whilePausing = false;
		isPaused = false;
		pauseState = PauseState.Playing;
		currentPauseRoutine = null;
	}

	public void ReturnToMenu()
	{
		load.targetSceneName = "VSMenu";
		StartCoroutine(ExitRoutine());
	}

	private IEnumerator ExitRoutine()
	{
		Resume();
		yield return new WaitForSeconds(exitDelay);
		StartCoroutine(load.LoadRoutine());
	}

	private Vector3 GetWorldCursorPoint()
	{
		return player.playerCam.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0.05f)) + player.playerCam.transform.right * mouseOffset.x + player.playerCam.transform.up * mouseOffset.y + player.playerCam.transform.forward * mouseOffset.z;
	}

	private void UpdateIKDuringPause()
	{
		float num = ((isPaused || whilePausing) ? 1f : 0f);
		rHandWeight = Mathf.Lerp(rHandWeight, num, Time.deltaTime * lerpSpeed);
		rHandRotWeight = Mathf.Lerp(rHandRotWeight, num / 4f, Time.deltaTime * lerpSpeed);
		aik.solver.IKRotation = rightHandTarget.rotation;
		aik.solver.IKPositionWeight = rHandWeight;
		aik.solver.IKRotationWeight = rHandRotWeight;
		if (isPaused)
		{
			aik.solver.IKPosition = rightHandTarget.position;
			Vector3 worldCursorPoint = GetWorldCursorPoint();
			rightHandTarget.position = Vector3.Lerp(rightHandTarget.position, worldCursorPoint, Time.deltaTime * 10f);
		}
	}

	public void SetPauseAllowed(bool allowed)
	{
		pauseAllowed = allowed;
		if (!allowed && pauseState == PauseState.Paused)
		{
			Resume();
		}
	}

	public void TogglePause()
	{
		if (pauseAllowed && pauseState != PauseState.Pausing && pauseState != PauseState.Resuming)
		{
			if (pauseState == PauseState.Paused)
			{
				Resume();
			}
			else if (pauseState == PauseState.Playing)
			{
				Pause();
			}
		}
	}
}
