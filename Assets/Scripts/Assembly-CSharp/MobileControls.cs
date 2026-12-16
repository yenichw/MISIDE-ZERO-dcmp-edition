using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(100)]
public class MobileControls : MonoBehaviour
{
	[SerializeField]
	private RectTransform safeArea;

	[SerializeField]
	private Joystick stick;

	[SerializeField]
	private Button interactButton;

	[SerializeField]
	private Button pauseButton;

	[SerializeField]
	private Sprite resumeIcon;

	private PlayerManager player;

	private Sprite pauseIcon;

	private bool mobile;

	private Vector3 previousMouse;

	private float lastTouch;

	public bool TouchMode { get; private set; }

	public static void Attach(PlayerManager player)
	{
		if ((Application.isMobilePlatform || Input.touchSupported) && !(player.GetComponentInChildren<MobileControls>(includeInactive: true) != null))
		{
			GameObject gameObject = Resources.Load<GameObject>("Mobile Controls");
			if (gameObject != null)
			{
				Object.Instantiate(gameObject, player.transform, worldPositionStays: false);
			}
			else
			{
				Debug.LogError("The mobile controls prefab is missing.", player);
			}
		}
	}

	private void Start()
	{
		player = GetComponentInParent<PlayerManager>();
		if (player == null || safeArea == null || stick == null || interactButton == null || pauseButton == null)
		{
			Debug.LogError("The mobile controls have unassigned references.", this);
			base.enabled = false;
			return;
		}
		mobile = Application.isMobilePlatform;
		TouchMode = mobile;
		previousMouse = Input.mousePosition;
		if (mobile)
		{
			Input.simulateMouseWithTouches = false;
		}
		if (player.move != null)
		{
			player.move.joystick = stick;
		}
		interactButton.onClick.AddListener(Interact);
		pauseButton.onClick.AddListener(TogglePause);
		if (pauseButton.image != null)
		{
			pauseIcon = pauseButton.image.sprite;
		}
		UpdateSafeArea();
		UpdateVisibility();
	}

	private void Update()
	{
		if (!mobile)
		{
			UpdateDesktopTouchMode();
		}
		UpdateSafeArea();
		UpdateVisibility();
	}

	private void UpdateDesktopTouchMode()
	{
		Vector3 mousePosition = Input.mousePosition;
		if (Input.touchCount > 0)
		{
			TouchMode = true;
			lastTouch = Time.unscaledTime;
		}
		else if (TouchMode && Time.unscaledTime - lastTouch > 0.5f && ((mousePosition - previousMouse).sqrMagnitude > 4f || Input.anyKeyDown || Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.1f || Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.1f))
		{
			TouchMode = false;
		}
		previousMouse = mousePosition;
	}

	private void UpdateSafeArea()
	{
		if (Screen.width > 0 && Screen.height > 0)
		{
			Rect rect = Screen.safeArea;
			Vector2 vector = new Vector2(rect.xMin / (float)Screen.width, rect.yMin / (float)Screen.height);
			Vector2 vector2 = new Vector2(rect.xMax / (float)Screen.width, rect.yMax / (float)Screen.height);
			if (safeArea.anchorMin != vector)
			{
				safeArea.anchorMin = vector;
			}
			if (safeArea.anchorMax != vector2)
			{
				safeArea.anchorMax = vector2;
			}
		}
	}

	private void UpdateVisibility()
	{
		safeArea.gameObject.SetActive(TouchMode);
		if (TouchMode)
		{
			DynamicPauseMenu pause = player.pause;
			bool flag = pause != null && pause.isPaused;
			UpdatePauseIcon(flag);
			stick.gameObject.SetActive(!flag && player.move != null && player.move.isActiveAndEnabled && player.move.canMove);
			interactButton.gameObject.SetActive(!flag && player.interact != null && player.interact.CanPerformInteract);
			pauseButton.gameObject.SetActive(pause != null && pause.isActiveAndEnabled && pause.PauseAllowed);
		}
	}

	private void UpdatePauseIcon(bool paused)
	{
		Image image = pauseButton.image;
		Sprite sprite = (paused ? resumeIcon : pauseIcon);
		if (image != null && sprite != null && image.sprite != sprite)
		{
			image.sprite = sprite;
		}
	}

	private void Interact()
	{
		if (player.interact != null)
		{
			player.interact.PerformInteract();
		}
	}

	private void TogglePause()
	{
		if (player.pause != null)
		{
			player.pause.TogglePause();
		}
	}

	private void OnDisable()
	{
		if (stick != null)
		{
			stick.ResetInput();
		}
		if (safeArea != null)
		{
			safeArea.gameObject.SetActive(value: false);
		}
	}

	private void OnApplicationFocus(bool focused)
	{
		if (!focused && stick != null)
		{
			stick.ResetInput();
		}
	}
}
