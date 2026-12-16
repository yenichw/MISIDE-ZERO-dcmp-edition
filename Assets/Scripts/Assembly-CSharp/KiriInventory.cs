using System.Collections.Generic;
using UnityEngine;

public class KiriInventory : MonoBehaviour
{
	private HashSet<string> inventory = new HashSet<string>();

	public void AddItem(string itemID)
	{
		if (!inventory.Contains(itemID))
		{
			inventory.Add(itemID);
			Debug.Log("Item added: " + itemID);
		}
	}

	public bool HasItem(string itemID)
	{
		return inventory.Contains(itemID);
	}

	public void RemoveItem(string itemID)
	{
		if (inventory.Contains(itemID))
		{
			inventory.Remove(itemID);
			Debug.Log("Item removed: " + itemID);
		}
	}

	public List<string> GetAllItems()
	{
		return new List<string>(inventory);
	}
}
