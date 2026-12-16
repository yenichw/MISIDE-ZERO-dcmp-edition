using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
	public Camera playerCam;

	private SettingsManager settings;

	public FXManager fx;

	public float targetFOV;

	public float currentFOV;

	private void Start()
	{
		settings = Void.instance.settings.GetComponent<SettingsManager>();
		UpdateFovViaSettings();
		currentFOV = playerCam.fieldOfView;
	}

	public void UpdateFovViaSettings()
	{
		playerCam.fieldOfView = settings.fov;
		currentFOV = playerCam.fieldOfView;
	}
}
