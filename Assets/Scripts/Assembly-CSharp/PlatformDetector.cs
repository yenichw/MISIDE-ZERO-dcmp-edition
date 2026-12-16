using UnityEngine;

public class PlatformDetector : MonoBehaviour
{
	public GameObject Joystick;

	public GameObject MobileInteract;

	public GameObject MobilePause;

	public void Awake()
	{
		bool active = Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer;
		if (Joystick != null)
		{
			Joystick.SetActive(active);
		}
		if (MobileInteract != null)
		{
			MobileInteract.SetActive(active);
		}
		if (MobilePause != null)
		{
			MobilePause.SetActive(active);
		}
	}
}
