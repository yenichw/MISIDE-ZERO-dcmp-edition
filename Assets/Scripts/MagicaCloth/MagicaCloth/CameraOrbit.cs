using System;
using UnityEngine;
using UnityEngine.Events;

namespace MagicaCloth
{
	public class CameraOrbit : MonoBehaviour
	{
		public enum MoveMode
		{
			None = 0,
			UpDown = 1,
			Free = 2
		}

		[SerializeField]
		private Transform cameraTransform;

		[Header("Camera Target")]
		public Transform cameraTarget;

		public Vector3 cameraTargetPos;

		public Vector3 cameraTargetOffset;

		[Header("Now Position")]
		[SerializeField]
		private float cameraDist = 1.5f;

		[SerializeField]
		private float cameraPitch = 21f;

		[SerializeField]
		private float cameraYaw = 180f;

		[Header("Parameter")]
		[SerializeField]
		private float cameraDistHokanTime = 0.1f;

		[SerializeField]
		private float cameraAngleHokanTime = 0.1f;

		[SerializeField]
		private float cameraDistSpeed = 0.02f;

		[SerializeField]
		private float cameraDistMax = 8f;

		[SerializeField]
		private float cameraDistMin = 0.1f;

		[SerializeField]
		private float cameraYawSpeed = 0.3f;

		[SerializeField]
		private float cameraPitchSpeed = 0.3f;

		[SerializeField]
		private float cameraMaxAngleSpeed = 100f;

		[SerializeField]
		private float cameraPitchMax = 89f;

		[SerializeField]
		private float cameraPitchMin = -89f;

		[SerializeField]
		private MoveMode moveMode = MoveMode.Free;

		[SerializeField]
		private float moveSpeed = 0.002f;

		private float setCameraDist;

		private float setCameraPitch;

		private float setCameraYaw;

		private float cameraDistVelocity;

		private float cameraPitchVelocity;

		private float cameraYawVelocity;

		private void Start()
		{
			if (cameraTransform == null)
			{
				Camera component = GetComponent<Camera>();
				if ((bool)component)
				{
					cameraTransform = component.transform;
				}
			}
			if (cameraTransform == null)
			{
				base.enabled = false;
			}
			setCameraDist = cameraDist;
			setCameraPitch = cameraPitch;
			setCameraYaw = cameraYaw;
		}

		private void OnEnable()
		{
			SimpleInputManager.OnTouchMove = (UnityAction<int, Vector2, Vector2, Vector2>)Delegate.Combine(SimpleInputManager.OnTouchMove, new UnityAction<int, Vector2, Vector2, Vector2>(OnTouchMove));
			SimpleInputManager.OnDoubleTouchMove = (UnityAction<int, Vector2, Vector2, Vector2>)Delegate.Combine(SimpleInputManager.OnDoubleTouchMove, new UnityAction<int, Vector2, Vector2, Vector2>(OnDoubleTouchMove));
			SimpleInputManager.OnTouchPinch = (UnityAction<float, float>)Delegate.Combine(SimpleInputManager.OnTouchPinch, new UnityAction<float, float>(OnTouchPinch));
		}

		private void OnDisable()
		{
			SimpleInputManager.OnTouchMove = (UnityAction<int, Vector2, Vector2, Vector2>)Delegate.Remove(SimpleInputManager.OnTouchMove, new UnityAction<int, Vector2, Vector2, Vector2>(OnTouchMove));
			SimpleInputManager.OnDoubleTouchMove = (UnityAction<int, Vector2, Vector2, Vector2>)Delegate.Remove(SimpleInputManager.OnDoubleTouchMove, new UnityAction<int, Vector2, Vector2, Vector2>(OnDoubleTouchMove));
			SimpleInputManager.OnTouchPinch = (UnityAction<float, float>)Delegate.Remove(SimpleInputManager.OnTouchPinch, new UnityAction<float, float>(OnTouchPinch));
		}

		private void LateUpdate()
		{
			updateCamera();
		}

		private void updateCamera()
		{
			if (!(cameraTransform == null))
			{
				if ((bool)cameraTarget)
				{
					cameraTargetPos = cameraTarget.position;
				}
				cameraDist = Mathf.SmoothDamp(cameraDist, setCameraDist, ref cameraDistVelocity, cameraDistHokanTime);
				cameraPitch = Mathf.SmoothDampAngle(cameraPitch, setCameraPitch, ref cameraPitchVelocity, cameraAngleHokanTime);
				cameraYaw = Mathf.SmoothDampAngle(cameraYaw, setCameraYaw, ref cameraYawVelocity, cameraAngleHokanTime);
				Quaternion quaternion = Quaternion.Euler(cameraPitch, cameraYaw, 0f);
				quaternion = base.transform.rotation * quaternion;
				Vector3 vector = new Vector3(0f, 0f, 0f - cameraDist);
				Vector3 vector2 = quaternion * vector;
				Vector3 vector3 = cameraTargetPos + cameraTargetOffset;
				Vector3 localPosition = vector3 + vector2;
				cameraTransform.localPosition = localPosition;
				Quaternion rotation = Quaternion.LookRotation(vector3 - cameraTransform.position);
				cameraTransform.rotation = rotation;
			}
		}

		private void updatePitchYaw(Vector2 speed)
		{
			setCameraYaw += speed.x * cameraYawSpeed;
			setCameraPitch += (0f - speed.y) * cameraPitchSpeed;
			setCameraPitch = Mathf.Clamp(setCameraPitch, cameraPitchMin, cameraPitchMax);
		}

		private void updateOffset(Vector2 speed)
		{
			if (!(cameraTransform == null))
			{
				if (moveMode == MoveMode.UpDown)
				{
					cameraTargetOffset.y -= speed.y * moveSpeed;
				}
				else if (moveMode == MoveMode.Free)
				{
					Vector3 vector = cameraTransform.up * (0f - speed.y) * moveSpeed;
					vector += cameraTransform.right * (0f - speed.x) * moveSpeed;
					cameraTargetOffset += vector;
				}
			}
		}

		private void updateZoom(float speed)
		{
			float num = speed * cameraDistSpeed;
			float value = Mathf.InverseLerp(cameraDistMin, cameraDistMax, setCameraDist);
			value = Mathf.Clamp(value, 0.1f, 1f);
			setCameraDist -= num * value;
			setCameraDist = Mathf.Clamp(setCameraDist, cameraDistMin, cameraDistMax);
		}

		private void OnTouchMove(int fid, Vector2 screenPos, Vector2 screenVelocity, Vector2 cmVelocity)
		{
			screenVelocity *= Time.deltaTime * 60f;
			switch (fid)
			{
			case 2:
				updateOffset(screenVelocity);
				break;
			case 0:
				screenVelocity = Vector2.ClampMagnitude(screenVelocity, cameraMaxAngleSpeed);
				updatePitchYaw(screenVelocity);
				break;
			}
		}

		private void OnDoubleTouchMove(int fid, Vector2 screenPos, Vector2 screenVelocity, Vector2 cmVelocity)
		{
			if (CreateSingleton<SimpleInputManager>.Instance.GetTouchCount() >= 3)
			{
				updateOffset(screenVelocity);
			}
		}

		private void OnTouchPinch(float speedscr, float speedcm)
		{
			if (CreateSingleton<SimpleInputManager>.Instance.GetTouchCount() < 3)
			{
				updateZoom(speedcm);
			}
		}
	}
}
