using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;

public class MealSequenceScript : MonoBehaviour, EInteract
{
	public LightingManager lightManager;

	public LightingThemeData newTheme;

	public LookWeightData newLookData;

	private LookWeightData oldLookData;

	public float cameraTimeSwap = 3f;

	public Camera playerCamera;

	public Camera mitaCamera;

	public PlayerFunctions playerManager;

	public MitaManager mitaManager;

	public PlayableDirector startDirector;

	public PlayableDirector eatDirector;

	public PlayableDirector endDirector;

	[SerializeField]
	private Animator playerAnim;

	[SerializeField]
	private Animator mitaAnim;

	[SerializeField]
	private Transform playerPos;

	[SerializeField]
	private Transform mitaPos;

	public Transform startPosPlayer;

	public Transform startPosMita;

	public UnityEvent startEvent;

	public UnityEvent endEvent;

	public GameObject meal;

	private IEnumerator Start()
	{
		if (!PlayerManager.instance || !PlayerManager.instance.animator || (bool)PlayerManager.instance.person)
		{
			yield return null;
		}
		playerAnim = PlayerManager.instance.animator;
		playerPos = PlayerManager.instance.person.transform;
		startDirector = GetComponent<PlayableDirector>();
		yield return new WaitForSeconds(0.5f);
		meal.gameObject.SetActive(value: false);
	}

	public void EInteract()
	{
		StartMeal();
	}

	public void StartMeal()
	{
		if (!playerAnim || !mitaAnim)
		{
			Debug.LogError("One of the Required Animators for this sequence is missing!");
		}
		if (!startDirector || !mitaManager || !playerManager)
		{
			Debug.LogError("One of the required Components for this sequence is missing!");
		}
		if (!playerPos || !mitaPos)
		{
			Debug.LogError("One of the required Transforms for this sequence is missing!");
		}
		if ((bool)playerPos && (bool)mitaPos && (bool)startDirector && (bool)mitaManager && (bool)playerManager && (bool)playerAnim && (bool)mitaAnim)
		{
			oldLookData = mitaManager.IK.mitaLook.lookData;
			playerPos.position = startPosPlayer.position;
			playerPos.rotation = startPosPlayer.rotation;
			mitaPos.position = startPosMita.position;
			mitaPos.rotation = startPosMita.rotation;
			playerManager.InteractionToggle(enable: false);
			playerAnim.SetLayerWeight(3, 1f);
			mitaAnim.SetLayerWeight(5, 1f);
			playerAnim.SetTrigger("MealStart");
			mitaAnim.SetTrigger("MealStart");
			mitaManager.IK.mitaLook.SetProfile(newLookData, smooth: false);
			startDirector.Play();
			startEvent?.Invoke();
		}
	}

	public void MealCameraSwap(bool swapTo)
	{
		StartCoroutine(CameraSwapRoutine(swapTo));
	}

	private IEnumerator CameraSwapRoutine(bool swapTo)
	{
		if (!mitaCamera || !Camera.main)
		{
			yield return null;
		}
		if (!playerCamera)
		{
			playerCamera = Camera.main;
		}
		yield return new WaitForSeconds(cameraTimeSwap);
		if (!swapTo)
		{
			Camera.main.enabled = false;
			mitaCamera.enabled = true;
		}
		else
		{
			mitaCamera.enabled = false;
			playerCamera.enabled = true;
		}
	}

	public void EatMeal(float time)
	{
		StartCoroutine(EatRoutine(time));
	}

	private IEnumerator EatRoutine(float time)
	{
		eatDirector.Play();
		yield return new WaitForSeconds(time);
	}

	public void EndMeal()
	{
		lightManager.ApplyTheme(newTheme);
		mitaManager.IK.mitaLook.SetProfile(oldLookData);
		endEvent?.Invoke();
	}
}
