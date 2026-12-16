using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Profiling;

public class DevelopmentMenu : MonoBehaviour
{
	private struct LogMessage
	{
		public string message;

		public LogType type;
	}

	[Header("Controls")]
	public KeyCode toggleKey = KeyCode.F3;

	public bool showMenu = true;

	public bool isMinimized;

	private Rect windowRect;

	private int currentTab;

	private string[] tabNames = new string[4] { "Perf", "Graphics", "Hardware", "Console" };

	private float deltaTime;

	private float currentFps;

	private ProfilerRecorder gcMemoryRecorder;

	private int graphWidth = 330;

	private const int graphHeight = 80;

	private float[] frameTimes;

	private int frameIndex;

	private Texture2D graphTexture;

	private ProfilerRecorder drawCallsRecorder;

	private ProfilerRecorder setPassCallsRecorder;

	private ProfilerRecorder trianglesRecorder;

	private ProfilerRecorder verticesRecorder;

	private List<LogMessage> logs = new List<LogMessage>();

	private Vector2 scrollPosition;

	private Vector2 tabScrollPosition;

	private const float kBaseDPI = 96f;

	private float uiScale = 1f;

	private float cachedScale = -1f;

	private GUIStyle labelStyle;

	private GUIStyle boldLabelStyle;

	private GUIStyle buttonStyle;

	private GUIStyle toolbarStyle;

	private GUIStyle boxStyle;

	private GUIStyle textFieldStyle;

	private GUIStyle scrollViewStyle;

	private GUIStyle windowStyle;

	private const float kMinTouchDp = 44f;

	private void OnEnable()
	{
		graphTexture = new Texture2D(1, 1);
		graphTexture.SetPixel(0, 0, Color.white);
		graphTexture.Apply();
		drawCallsRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
		setPassCallsRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
		trianglesRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");
		verticesRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Vertices Count");
		gcMemoryRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Reserved Memory");
		Application.logMessageReceived += HandleLog;
	}

	private void OnDisable()
	{
		drawCallsRecorder.Dispose();
		setPassCallsRecorder.Dispose();
		trianglesRecorder.Dispose();
		verticesRecorder.Dispose();
		gcMemoryRecorder.Dispose();
		Application.logMessageReceived -= HandleLog;
	}

	private void Update()
	{
		if (Input.GetKeyDown(toggleKey))
		{
			showMenu = !showMenu;
		}
		deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
		currentFps = 1f / deltaTime;
		if (frameTimes == null || frameTimes.Length != graphWidth)
		{
			frameTimes = new float[graphWidth];
		}
		frameTimes[frameIndex] = Time.unscaledDeltaTime;
		frameIndex = (frameIndex + 1) % frameTimes.Length;
	}

	private void HandleLog(string logString, string stackTrace, LogType type)
	{
		logs.Add(new LogMessage
		{
			message = logString,
			type = type
		});
		if (logs.Count > 50)
		{
			logs.RemoveAt(0);
		}
	}

	private float Dp(float dp)
	{
		return Mathf.Round(dp * uiScale);
	}

	private void RebuildStyles()
	{
		int fontSize = Mathf.RoundToInt(13f * uiScale);
		int fontSize2 = Mathf.RoundToInt(14f * uiScale);
		int num = Mathf.RoundToInt(44f * uiScale);
		labelStyle = new GUIStyle(GUI.skin.label)
		{
			fontSize = fontSize,
			wordWrap = true
		};
		labelStyle.margin = new RectOffset(2, 2, Mathf.RoundToInt(3f * uiScale), Mathf.RoundToInt(3f * uiScale));
		boldLabelStyle = new GUIStyle(labelStyle)
		{
			fontStyle = FontStyle.Bold
		};
		buttonStyle = new GUIStyle(GUI.skin.button)
		{
			fontSize = fontSize
		};
		buttonStyle.fixedHeight = num;
		toolbarStyle = new GUIStyle(GUI.skin.button)
		{
			fontSize = fontSize
		};
		toolbarStyle.fixedHeight = num;
		boxStyle = new GUIStyle(GUI.skin.box)
		{
			fontSize = fontSize
		};
		textFieldStyle = new GUIStyle(GUI.skin.textField)
		{
			fontSize = fontSize
		};
		scrollViewStyle = new GUIStyle(GUI.skin.scrollView);
		windowStyle = new GUIStyle(GUI.skin.window)
		{
			fontSize = fontSize2
		};
		cachedScale = uiScale;
	}

	private void EnsureStyles()
	{
		float num = ((Screen.dpi > 0f) ? Screen.dpi : 96f);
		uiScale = Mathf.Clamp(num / 96f, 1f, 4f);
		if (!Mathf.Approximately(cachedScale, uiScale))
		{
			RebuildStyles();
		}
	}

	private void EnsureWindowRect()
	{
		float b = (float)Screen.width * 0.92f;
		float b2 = (float)Screen.height * 0.85f;
		float num = Mathf.Min(Dp(380f), b);
		float height = Mathf.Min(Dp(520f), b2);
		if (windowRect.width == 0f)
		{
			windowRect = new Rect(((float)Screen.width - num) * 0.5f, Dp(20f), num, height);
		}
		else
		{
			windowRect.width = num;
		}
		if (!isMinimized)
		{
			windowRect.height = height;
		}
		else
		{
			windowRect.height = Dp(50f) + (float)(Mathf.RoundToInt(44f * uiScale) * 2);
		}
		windowRect.x = Mathf.Clamp(windowRect.x, 0f, Mathf.Max(0f, (float)Screen.width - windowRect.width));
		windowRect.y = Mathf.Clamp(windowRect.y, 0f, Mathf.Max(0f, (float)Screen.height - windowRect.height));
		graphWidth = Mathf.RoundToInt(windowRect.width - Dp(30f));
	}

	private void OnGUI()
	{
		if (showMenu)
		{
			EnsureStyles();
			EnsureWindowRect();
			string text = (isMinimized ? "Dev Menu (Minimized)" : "Development Menu");
			windowRect = GUILayout.Window(1001, windowRect, DrawWindow, text, windowStyle);
		}
	}

	private void DrawWindow(int windowID)
	{
		float height = Dp(44f);
		GUILayout.BeginHorizontal();
		if (GUILayout.Button(isMinimized ? "▲ Expand" : "▼ Minimize", buttonStyle, GUILayout.Height(height)))
		{
			isMinimized = !isMinimized;
		}
		if (GUILayout.Button("✕ Close", buttonStyle, GUILayout.Height(height)))
		{
			showMenu = false;
		}
		GUILayout.EndHorizontal();
		if (!isMinimized)
		{
			GUILayout.Space(Dp(4f));
			GUIStyle gUIStyle = new GUIStyle(GUI.skin.button)
			{
				fontSize = toolbarStyle.fontSize
			};
			gUIStyle.fixedHeight = Dp(44f);
			currentTab = GUILayout.Toolbar(currentTab, tabNames, gUIStyle);
			GUILayout.Space(Dp(6f));
			tabScrollPosition = GUILayout.BeginScrollView(tabScrollPosition);
			switch (currentTab)
			{
			case 0:
				DrawPerformanceTab();
				break;
			case 1:
				DrawGraphicsTab();
				break;
			case 2:
				DrawHardwareTab();
				break;
			case 3:
				DrawConsoleTab();
				break;
			}
			GUILayout.EndScrollView();
		}
		GUI.DragWindow(new Rect(0f, 0f, 10000f, 20f + Dp(44f)));
	}

	private void DrawPerformanceTab()
	{
		GUILayout.Label($"FPS: {Mathf.RoundToInt(currentFps)}", textFieldStyle);
		GUILayout.Label($"Frame Time: {Time.unscaledDeltaTime * 1000f:F1} ms", labelStyle);
		GUILayout.Space(Dp(5f));
		long num = Profiler.GetTotalAllocatedMemoryLong() / 1048576;
		long num2 = Profiler.GetTotalReservedMemoryLong() / 1048576;
		GUILayout.Label($"Unity RAM (Allocated): {num} MB", labelStyle);
		GUILayout.Label($"Unity RAM (Reserved):  {num2} MB", labelStyle);
		GUILayout.Label($"GC Memory: {gcMemoryRecorder.LastValue / 1048576} MB", labelStyle);
		GUILayout.Space(Dp(10f));
		GUILayout.Label("Frame Time Graph (Target: 60 fps)", boldLabelStyle);
		DrawFrameGraph();
	}

	private void DrawGraphicsTab()
	{
		GUILayout.Label("Rendering Metrics (Active Camera):", boxStyle);
		GUILayout.Label($"Draw Calls:   {drawCallsRecorder.LastValue}", labelStyle);
		GUILayout.Label($"SetPass Calls:{setPassCallsRecorder.LastValue}", labelStyle);
		GUILayout.Label($"Triangles:    {trianglesRecorder.LastValue / 1000}k", labelStyle);
		GUILayout.Label($"Vertices:     {verticesRecorder.LastValue / 1000}k", labelStyle);
		GUILayout.Space(Dp(10f));
		GUILayout.Label("Screen & GPU:", boldLabelStyle);
		GUILayout.Label($"Resolution: {Screen.width}x{Screen.height} @ {Screen.currentResolution.refreshRate} Hz", labelStyle);
		GUILayout.Label($"VRAM Budget: {SystemInfo.graphicsMemorySize} MB", labelStyle);
	}

	private void DrawHardwareTab()
	{
		GUILayout.Label("System Information:", boxStyle);
		GUILayout.Label("OS:     " + SystemInfo.operatingSystem, labelStyle);
		GUILayout.Label("Device: " + SystemInfo.deviceModel, labelStyle);
		GUILayout.Space(Dp(8f));
		GUILayout.Label("CPU & Memory:", boldLabelStyle);
		GUILayout.Label("CPU:    " + SystemInfo.processorType, labelStyle);
		GUILayout.Label($"Cores:  {SystemInfo.processorCount}", labelStyle);
		GUILayout.Label($"System RAM: {SystemInfo.systemMemorySize} MB", labelStyle);
		GUILayout.Space(Dp(8f));
		GUILayout.Label("GPU:", boldLabelStyle);
		GUILayout.Label("Device: " + SystemInfo.graphicsDeviceName, labelStyle);
		GUILayout.Label($"API:    {SystemInfo.graphicsDeviceType}", labelStyle);
		if (SystemInfo.batteryStatus != BatteryStatus.Unknown)
		{
			GUILayout.Space(Dp(8f));
			GUILayout.Label($"Battery: {Mathf.RoundToInt(SystemInfo.batteryLevel * 100f)}% ({SystemInfo.batteryStatus})", labelStyle);
		}
	}

	private void DrawConsoleTab()
	{
		GUILayout.Label("Live Console (Last 50 Logs):", boxStyle);
		float height = Mathf.Min(windowRect.height * 0.55f, Dp(300f));
		scrollPosition = GUILayout.BeginScrollView(scrollPosition, GUILayout.Height(height));
		foreach (LogMessage log in logs)
		{
			if (log.type == LogType.Error || log.type == LogType.Exception)
			{
				GUI.color = Color.red;
			}
			else if (log.type == LogType.Warning)
			{
				GUI.color = Color.yellow;
			}
			else
			{
				GUI.color = Color.white;
			}
			GUILayout.Label(log.message, labelStyle);
		}
		GUI.color = Color.white;
		GUILayout.EndScrollView();
		if (GUILayout.Button("Clear Console", buttonStyle, GUILayout.Height(Dp(44f))))
		{
			logs.Clear();
		}
	}

	private void DrawFrameGraph()
	{
		if (frameTimes != null)
		{
			int num = graphWidth;
			int num2 = Mathf.RoundToInt(Dp(80f));
			Rect rect = GUILayoutUtility.GetRect(num, num2);
			GUI.color = new Color(0.1f, 0.1f, 0.1f, 0.85f);
			GUI.DrawTexture(rect, graphTexture);
			for (int i = 0; i < frameTimes.Length; i++)
			{
				int num3 = (frameIndex + i) % frameTimes.Length;
				float num4 = frameTimes[num3];
				float num5 = Mathf.Clamp01(num4 / 0.0333f) * (float)num2;
				float width = Mathf.Max(1f, rect.width / (float)frameTimes.Length);
				GUI.color = ((num4 <= 0.0167f) ? Color.green : ((num4 <= 0.0333f) ? Color.yellow : Color.red));
				GUI.DrawTexture(new Rect(rect.x + (float)i / (float)frameTimes.Length * rect.width, rect.y + (float)num2 - num5, width, num5), graphTexture);
			}
			GUI.color = Color.white;
		}
	}
}
