using UnityEngine;
using UnityEngine.UI;

public class FPSCounter : MonoBehaviour
{
	public Text fpsText;

	private float deltaTime;

	private int displayedFps = -1;

	private void Update()
	{
		deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
		if (!(deltaTime <= 0f) && !(fpsText == null) && fpsText.isActiveAndEnabled && !(fpsText.canvasRenderer.GetInheritedAlpha() <= 0f))
		{
			int num = Mathf.CeilToInt(1f / deltaTime);
			if (num != displayedFps)
			{
				displayedFps = num;
				fpsText.text = num + " FPS";
			}
		}
	}
}
