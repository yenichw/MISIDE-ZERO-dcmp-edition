using UnityEngine;
using UnityEngine.EventSystems;

public class kiriLook : MonoBehaviour
{
	private const float TouchDegreesPerReferencePixel = 0.1f;

	private const float TouchReferenceShortSide = 1080f;

	[Header("Transform")]
	public Transform body;

	public Transform lookPivot;

	public Transform lookTarget;

	[Header("Options")]
	public float sensitivity;

	public float headTiltLimit;

	public float sensitivityScale = 0.05f;

	public float defaultLimit = 75f;

	public float limitedLimit = 15f;

	[Header("Default Rotations")]
	private float bodyRotationY;

	private float headRotationX;

	private Quaternion bodyBaseRotation;

	[SerializeField]
	private float verticalBuffer = 5f;

	[Header("States")]
	public bool looklock;

	public bool looklimited;

	private int cameraTouchId = -1;

	private void Start()
	{
		bodyBaseRotation = body.localRotation;
		Cursor.lockState = ((!(Cursor.visible = Application.isMobilePlatform)) ? CursorLockMode.Locked : CursorLockMode.None);
		UpdateSensitivity();
	}

	private void OnDisable()
	{
		cameraTouchId = -1;
	}

	private void OnApplicationFocus(bool focused)
	{
		if (!focused)
		{
			cameraTouchId = -1;
		}
	}

	private void LateUpdate()
	{
		if (looklock)
		{
			cameraTouchId = -1;
			return;
		}
		int touchCount = Input.touchCount;
		if (touchCount == 0)
		{
			cameraTouchId = -1;
			ApplyCameraRotation(Input.GetAxis("Mouse X") * sensitivity, Input.GetAxis("Mouse Y") * sensitivity);
			return;
		}
		if (cameraTouchId >= 0)
		{
			for (int i = 0; i < touchCount; i++)
			{
				Touch touch = Input.GetTouch(i);
				if (touch.fingerId == cameraTouchId)
				{
					if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
					{
						break;
					}
					if (touch.phase == TouchPhase.Moved)
					{
						Vector2 touchRotation = GetTouchRotation(touch.deltaPosition, sensitivity, Screen.width, Screen.height);
						ApplyCameraRotation(touchRotation.x, touchRotation.y);
					}
					return;
				}
			}
			cameraTouchId = -1;
		}
		for (int j = 0; j < touchCount; j++)
		{
			Touch touch2 = Input.GetTouch(j);
			if (touch2.phase == TouchPhase.Began && (!(EventSystem.current != null) || !EventSystem.current.IsPointerOverGameObject(touch2.fingerId)))
			{
				cameraTouchId = touch2.fingerId;
				break;
			}
		}
	}

	private static Vector2 GetTouchRotation(Vector2 delta, float multiplier, int width, int height)
	{
		float num = Mathf.Max(1f, Mathf.Min(width, height));
		return delta * (multiplier * 0.1f * 1080f / num);
	}

	private void ApplyCameraRotation(float inputX, float inputY)
	{
		if (!looklimited)
		{
			headTiltLimit = defaultLimit;
			bodyRotationY += inputX;
			headRotationX -= inputY / verticalBuffer;
			headRotationX = Mathf.Clamp(headRotationX, 0f - headTiltLimit, headTiltLimit);
			body.localRotation = bodyBaseRotation * Quaternion.Euler(0f, bodyRotationY, 0f);
			lookPivot.localRotation = Quaternion.Euler(headRotationX, 0f, 0f);
		}
		else
		{
			headTiltLimit = limitedLimit;
			bodyRotationY += inputX;
			bodyRotationY = Mathf.Clamp(bodyRotationY, 0f - headTiltLimit, headTiltLimit);
			headRotationX -= inputY / verticalBuffer;
			headRotationX = Mathf.Clamp(headRotationX, 0f - headTiltLimit, headTiltLimit);
			lookPivot.localRotation = Quaternion.Euler(headRotationX, bodyRotationY, 0f);
		}
	}

	public void UpdateSensitivity()
	{
		float value = ((SettingsManager.Instance != null) ? SettingsManager.Instance.settings : null)?.sensitivity ?? 30f;
		sensitivity = Mathf.Clamp(value, 15f, 150f) * sensitivityScale;
	}
}
