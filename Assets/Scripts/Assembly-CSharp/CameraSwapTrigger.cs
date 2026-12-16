using UnityEngine;

public class CameraSwapTrigger : MonoBehaviour
{
	public Camera mainCam;

	public Camera kitchenCam;

	public bool useKeyPress;

	public KeyCode swapKey = KeyCode.E;

	private bool isSwapped;

	private void OnTriggerEnter(Collider other)
	{
		if (!useKeyPress && other.CompareTag("Player"))
		{
			SwapCameras();
		}
	}

	private void Update()
	{
		if (useKeyPress && Input.GetKeyDown(swapKey) && !isSwapped)
		{
			SwapCameras();
		}
	}

	private void SwapCameras()
	{
		mainCam.enabled = false;
		kitchenCam.enabled = true;
		isSwapped = true;
	}
}
