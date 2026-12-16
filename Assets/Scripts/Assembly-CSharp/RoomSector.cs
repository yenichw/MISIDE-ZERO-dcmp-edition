using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class RoomSector : MonoBehaviour
{
	private float lastRoomUpdateTime;

	private List<GameObject> roomContents = new List<GameObject>();

	public string floorMaterial = "Wood";

	private void Awake()
	{
		foreach (Transform item in base.transform)
		{
			roomContents.Add(item.gameObject);
		}
	}

	private void Start()
	{
		if (SectorManager.Instance != null)
		{
			SectorManager.Instance.allRooms.Add(this);
		}
		GetComponent<Collider>().isTrigger = true;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && !(Time.time - lastRoomUpdateTime < 0.2f))
		{
			lastRoomUpdateTime = Time.time;
			Debug.Log("Player entered: " + base.gameObject.name);
			SectorManager.Instance.SetCurrentRoom(this, floorMaterial);
		}
	}

	public void SetRoomActive(bool isActive)
	{
		int count = roomContents.Count;
		for (int i = 0; i < count; i++)
		{
			GameObject gameObject = roomContents[i];
			if (gameObject != null && gameObject.activeSelf != isActive)
			{
				gameObject.SetActive(isActive);
			}
		}
	}
}
