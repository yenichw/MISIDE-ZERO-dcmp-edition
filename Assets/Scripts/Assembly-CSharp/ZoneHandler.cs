using UnityEngine;

public class ZoneHandler : MonoBehaviour
{
	public delegate void OnSafeZoneChanged(bool isSafe);

	public static ZoneHandler Instance;

	[Header("Zone Flags")]
	public bool SafeZone = true;

	public static event OnSafeZoneChanged SafeZoneChanged;

	public void SetSafeZone(bool value)
	{
		SafeZone = value;
		Debug.Log("SafeZone updated to: " + value);
		SafeZoneChanged?.Invoke(value);
	}

	public bool IsSafeZone()
	{
		return SafeZone;
	}
}
