using System;
using System.Collections;
using UnityEngine;

namespace MCPForUnity.Runtime.Helpers
{
	public sealed class ScreenshotCapturer : MonoBehaviour
	{
		private int _superSize = 1;

		private Action<Texture2D> _onComplete;

		public static void Begin(int superSize, Action<Texture2D> onComplete)
		{
			ScreenshotCapturer screenshotCapturer = new GameObject("__MCP_ScreenshotCapturer__")
			{
				hideFlags = HideFlags.HideAndDontSave
			}.AddComponent<ScreenshotCapturer>();
			screenshotCapturer._superSize = Mathf.Max(1, superSize);
			screenshotCapturer._onComplete = onComplete;
		}

		private IEnumerator Start()
		{
			yield return new WaitForEndOfFrame();
			Texture2D obj = null;
			try
			{
				obj = ScreenCapture.CaptureScreenshotAsTexture(_superSize);
			}
			catch (Exception ex)
			{
				Debug.LogError("[MCP for Unity] CaptureScreenshotAsTexture failed: " + ex.Message);
			}
			_onComplete?.Invoke(obj);
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}
}
