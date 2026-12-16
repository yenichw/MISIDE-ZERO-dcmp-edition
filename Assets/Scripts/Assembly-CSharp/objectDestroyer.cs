using UnityEngine;

public class objectDestroyer : MonoBehaviour
{
	public void Annihilate()
	{
		Object.Destroy(base.gameObject);
	}
}
