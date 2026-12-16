using UnityEngine;
using UnityEngine.UI;

namespace Coffee.UIEffects
{
	public class UIEffect_Demo : MonoBehaviour
	{
		private void Start()
		{
			GetComponentInChildren<RectMask2D>().enabled = true;
		}

		public void SetTimeScale(float scale)
		{
			Time.timeScale = scale;
		}

		public void Open(Animator anim)
		{
			anim.gameObject.SetActive(value: true);
			anim.SetTrigger("Open");
		}

		public void Close(Animator anim)
		{
			anim.SetTrigger("Close");
		}

		public void Capture(Animator anim)
		{
			anim.SetTrigger("Capture");
		}

		public void SetCanvasOverlay(bool isOverlay)
		{
			GetComponent<Canvas>().renderMode = ((!isOverlay) ? RenderMode.ScreenSpaceCamera : RenderMode.ScreenSpaceOverlay);
		}

		public void SetRenderMode(int mode)
		{
			Canvas component = GetComponent<Canvas>();
			Camera worldCamera = component.worldCamera;
			Vector3 position = new Vector3(0f, 0f, -25f);
			Vector3 euler = new Vector3(0f, 0f, 0f);
			if (mode == 2)
			{
				SetRenderMode(1);
				component.renderMode = RenderMode.WorldSpace;
				position.x = 45f;
				euler.y = -20f;
			}
			else
			{
				component.renderMode = (RenderMode)mode;
			}
			worldCamera.transform.SetPositionAndRotation(position, Quaternion.Euler(euler));
		}
	}
}
