using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace MagicaCloth
{
	public class SimpleInputManager : CreateSingleton<SimpleInputManager>
	{
		private const int MaxFinger = 3;

		public float tapRadiusCm = 0.5f;

		public float flickRangeCm = 0.01f;

		public float flickCheckSpeed = 1f;

		public float mouseWheelSpeed = 5f;

		private int mainFingerId = -1;

		private int subFingerId = -1;

		private Vector2[] downPos;

		private Vector2[] lastPos;

		private Vector2[] flickDownPos;

		private float[] flickDownTime;

		private float lastTime;

		private bool mobilePlatform;

		private bool[] mouseDown;

		private Vector2[] mouseOldMovePos;

		private float screenDpi;

		private float screenDpc;

		public static UnityAction<int, Vector2> OnTouchDown;

		public static UnityAction<int, Vector2, Vector2, Vector2> OnTouchMove;

		public static UnityAction<int, Vector2, Vector2, Vector2> OnDoubleTouchMove;

		public static UnityAction<int, Vector2> OnTouchUp;

		public static UnityAction<int, Vector2> OnTouchMoveCancel;

		public static UnityAction<int, Vector2> OnTouchTap;

		public static UnityAction<int, Vector2, Vector2, Vector2> OnTouchFlick;

		public static UnityAction<float, float> OnTouchPinch;

		public static UnityAction OnBackButton;

		public static float ScreenDpi => CreateSingleton<SimpleInputManager>.Instance.screenDpi;

		public static float ScreenDpc => CreateSingleton<SimpleInputManager>.Instance.screenDpc;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Init()
		{
			CreateSingleton<SimpleInputManager>.InitMember();
		}

		protected override void InitSingleton()
		{
			CalcScreenDpi();
			downPos = new Vector2[3];
			lastPos = new Vector2[3];
			flickDownPos = new Vector2[3];
			flickDownTime = new float[3];
			mouseDown = new bool[3];
			mouseOldMovePos = new Vector2[3];
			AllResetTouchInfo();
			mobilePlatform = Application.isMobilePlatform;
		}

		private void Update()
		{
			if (mobilePlatform)
			{
				UpdateMobile();
			}
			else
			{
				UpdateMouse();
			}
		}

		private void CalcScreenDpi()
		{
			screenDpi = Screen.dpi;
			if (screenDpi == 0f)
			{
				screenDpi = 96f;
			}
			screenDpc = screenDpi / 2.54f;
		}

		private void AllResetTouchInfo()
		{
			mainFingerId = -1;
			subFingerId = -1;
			for (int i = 0; i < 3; i++)
			{
				mouseDown[i] = false;
			}
		}

		public int GetTouchCount()
		{
			return Input.touchCount;
		}

		public bool IsUI()
		{
			if (mobilePlatform)
			{
				return EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId);
			}
			return EventSystem.current.IsPointerOverGameObject();
		}

		private void UpdateMobile()
		{
			int touchCount = Input.touchCount;
			if (touchCount == 0)
			{
				AllResetTouchInfo();
				if (Application.platform == RuntimePlatform.Android && Input.GetKey(KeyCode.Escape) && lastTime + 0.2f < Time.time)
				{
					lastTime = Time.time;
					if (OnBackButton != null)
					{
						OnBackButton();
					}
				}
				return;
			}
			for (int i = 0; i < touchCount; i++)
			{
				Touch touch = Input.GetTouch(i);
				int fingerId = touch.fingerId;
				if (fingerId >= 2)
				{
					continue;
				}
				if (touch.phase == TouchPhase.Began)
				{
					if (IsUI())
					{
						continue;
					}
					downPos[fingerId] = touch.position;
					lastPos[fingerId] = touch.position;
					flickDownPos[fingerId] = touch.position;
					if (fingerId == 0)
					{
						mainFingerId = fingerId;
					}
					else
					{
						subFingerId = fingerId;
					}
					if (fingerId == 0)
					{
						flickDownTime[fingerId] = Time.time;
						if (OnTouchDown != null)
						{
							OnTouchDown(fingerId, touch.position);
						}
					}
				}
				else if (touch.phase == TouchPhase.Moved)
				{
					if (mainFingerId >= 0 && subFingerId >= 0)
					{
						Vector2 vector = Vector2.zero;
						Vector2 vector2 = Vector2.zero;
						Vector2 vector3 = Vector2.zero;
						Vector2 vector4 = Vector2.zero;
						int num = 0;
						for (int j = 0; j < touchCount; j++)
						{
							Touch touch2 = Input.GetTouch(j);
							if (mainFingerId == touch2.fingerId)
							{
								vector = touch2.position;
								vector3 = touch2.deltaPosition;
								num++;
							}
							else if (subFingerId == touch2.fingerId)
							{
								vector2 = touch2.position;
								vector4 = touch2.deltaPosition;
								num++;
							}
						}
						if (num == 2)
						{
							float num2 = Vector2.Distance(vector, vector2);
							float num3 = Vector2.Distance(vector - vector3, vector2 - vector4);
							float num4 = num2 - num3;
							float arg = num4 / screenDpc / Time.deltaTime;
							float arg2 = num4 / (float)(Screen.width + Screen.height) * 0.5f / Time.deltaTime;
							if (OnTouchPinch != null)
							{
								OnTouchPinch(arg2, arg);
							}
						}
						if (fingerId == 0)
						{
							Vector2 vector5 = touch.position - lastPos[fingerId];
							Vector2 arg3 = vector5 / screenDpc / Time.deltaTime;
							Vector2 arg4 = CalcScreenRatioVector(vector5) / Time.deltaTime;
							if (OnDoubleTouchMove != null)
							{
								OnDoubleTouchMove(fingerId, touch.position, arg4, arg3);
							}
							lastPos[fingerId] = touch.position;
						}
						continue;
					}
					if (fingerId == 0 && mainFingerId >= 0)
					{
						Vector2 vector6 = touch.position - lastPos[fingerId];
						Vector2 arg5 = vector6 / screenDpc / Time.deltaTime;
						Vector2 arg6 = CalcScreenRatioVector(vector6) / Time.deltaTime;
						if (OnTouchMove != null)
						{
							OnTouchMove(fingerId, touch.position, arg6, arg5);
						}
						flickDownPos[fingerId] = (flickDownPos[fingerId] + touch.position) * 0.5f;
						flickDownTime[fingerId] = Time.time;
					}
					lastPos[fingerId] = touch.position;
				}
				else if (touch.phase == TouchPhase.Ended)
				{
					if (fingerId == 0)
					{
						mainFingerId = -1;
						subFingerId = -1;
					}
					else
					{
						subFingerId = -1;
					}
					if (fingerId != 0)
					{
						continue;
					}
					if (Vector2.Distance(downPos[fingerId], touch.position) / screenDpc <= tapRadiusCm)
					{
						if (OnTouchTap != null)
						{
							OnTouchTap(fingerId, touch.position);
						}
					}
					else
					{
						CheckFlic(fingerId, downPos[fingerId], touch.position, flickDownPos[fingerId], flickDownTime[fingerId]);
					}
					if (OnTouchUp != null)
					{
						OnTouchUp(fingerId, touch.position);
					}
				}
				else if (touch.phase == TouchPhase.Canceled)
				{
					if (fingerId == 0)
					{
						mainFingerId = -1;
						subFingerId = -1;
					}
					else
					{
						subFingerId = -1;
					}
					if (fingerId == 0 && OnTouchMoveCancel != null)
					{
						OnTouchMoveCancel(fingerId, touch.position);
					}
				}
			}
		}

		private Vector2 CalcScreenRatioVector(Vector2 vec)
		{
			return new Vector2(vec.x / (float)Screen.width, vec.y / (float)Screen.height);
		}

		private bool CheckFlic(int fid, Vector2 oldpos, Vector2 nowpos, Vector2 downpos, float flicktime)
		{
			if (Vector2.Distance(nowpos, downpos) / screenDpc > flickRangeCm)
			{
				Vector2 vector = nowpos - downpos;
				Vector2 vector2 = vector / screenDpc;
				float num = Time.time - flicktime;
				float num2 = vector2.x / num;
				float num3 = vector2.y / num;
				if (Mathf.Abs(num2) >= flickCheckSpeed || Mathf.Abs(num3) >= flickCheckSpeed)
				{
					if (OnTouchFlick != null)
					{
						OnTouchFlick(fid, nowpos, CalcScreenRatioVector(vector) / num, new Vector2(num2, num3));
					}
					return true;
				}
			}
			return false;
		}

		private void UpdateMouse()
		{
			if (Input.GetKeyDown(KeyCode.Backspace))
			{
				if (OnBackButton != null)
				{
					OnBackButton();
				}
				return;
			}
			for (int i = 0; i < 3; i++)
			{
				if (Input.GetMouseButtonDown(i))
				{
					if (IsUI())
					{
						continue;
					}
					if (!mouseDown[i] && i == 0)
					{
						flickDownTime[i] = Time.time;
					}
					mouseDown[i] = true;
					downPos[i] = Input.mousePosition;
					mouseOldMovePos[i] = Input.mousePosition;
					if (i == 0)
					{
						flickDownPos[i] = Input.mousePosition;
					}
					if (OnTouchDown != null)
					{
						OnTouchDown(i, Input.mousePosition);
					}
				}
				if (Input.GetMouseButtonUp(i) && mouseDown[i])
				{
					mouseDown[i] = false;
					if (i == 0)
					{
						CheckFlic(i, mouseOldMovePos[i], Input.mousePosition, flickDownPos[i], flickDownTime[i]);
					}
					mouseOldMovePos[i] = Vector2.zero;
					if (OnTouchUp != null)
					{
						OnTouchUp(i, Input.mousePosition);
					}
					if (Vector2.Distance(downPos[0], Input.mousePosition) / screenDpc <= tapRadiusCm && OnTouchTap != null)
					{
						OnTouchTap(i, Input.mousePosition);
					}
				}
				if (!mouseDown[i])
				{
					continue;
				}
				Vector2 vector = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
				Vector2 vector2 = vector - mouseOldMovePos[i];
				if (vector != mouseOldMovePos[i])
				{
					Vector2 arg = (Vector3)(vector2 / screenDpc) / Time.deltaTime;
					if (OnTouchMove != null)
					{
						OnTouchMove(i, Input.mousePosition, CalcScreenRatioVector(vector2) / Time.deltaTime, arg);
					}
				}
				mouseOldMovePos[i] = Input.mousePosition;
				flickDownPos[i] = (flickDownPos[i] + vector) * 0.5f;
				flickDownTime[i] = Time.time;
			}
			float axis = Input.GetAxis("Mouse ScrollWheel");
			if (Mathf.Abs(axis) > 0.01f)
			{
				axis *= mouseWheelSpeed;
				float arg2 = axis / Time.deltaTime;
				float arg3 = axis / (float)(Screen.width + Screen.height) * 0.5f / Time.deltaTime;
				if (OnTouchPinch != null)
				{
					OnTouchPinch(arg3, arg2);
				}
			}
		}
	}
}
