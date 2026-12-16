using UnityEngine;

public class RoomPortal : MonoBehaviour
{
	[Tooltip("The two rooms this door/window connects.")]
	public RoomSector roomA;

	public RoomSector roomB;

	public bool isOpen;

	private void Start()
	{
		if (SectorManager.Instance != null)
		{
			SectorManager.Instance.allPortals.Add(this);
		}
	}

	public void SetPortalOpenState(bool openState)
	{
		if (isOpen != openState)
		{
			isOpen = openState;
			if (SectorManager.Instance != null)
			{
				SectorManager.Instance.UpdateVisibility();
			}
		}
	}
}
