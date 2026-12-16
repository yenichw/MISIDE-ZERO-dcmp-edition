using System.Collections.Generic;
using UnityEngine;

public class SectorManager : MonoBehaviour
{
	public delegate void RoomChanged(string newMaterial);

	public static SectorManager Instance;

	[HideInInspector]
	public List<RoomSector> allRooms = new List<RoomSector>();

	[HideInInspector]
	public List<RoomPortal> allPortals = new List<RoomPortal>();

	private RoomSector currentRoom;

	public string currentFloorType { get; private set; }

	public static event RoomChanged OnRoomChanged;

	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
		}
	}

	public RoomSector GetCurrentRoom()
	{
		return currentRoom;
	}

	public void SetCurrentRoom(RoomSector room, string floorType)
	{
		if (currentRoom != room)
		{
			currentRoom = room;
			currentFloorType = floorType;
			UpdateVisibility();
		}
	}

	public void UpdateVisibility()
	{
		Debug.Log("UpdateVisibility Called. Current Room is: " + ((currentRoom != null) ? currentRoom.gameObject.name : "NULL"));
		if (currentRoom == null)
		{
			return;
		}
		int count = allRooms.Count;
		for (int i = 0; i < count; i++)
		{
			allRooms[i].SetRoomActive(isActive: false);
		}
		currentRoom.SetRoomActive(isActive: true);
		int count2 = allPortals.Count;
		for (int j = 0; j < count2; j++)
		{
			RoomPortal roomPortal = allPortals[j];
			if (roomPortal.isOpen)
			{
				if (roomPortal.roomA == currentRoom && roomPortal.roomB != null)
				{
					roomPortal.roomB.SetRoomActive(isActive: true);
				}
				else if (roomPortal.roomB == currentRoom && roomPortal.roomA != null)
				{
					roomPortal.roomA.SetRoomActive(isActive: true);
				}
			}
		}
	}
}
