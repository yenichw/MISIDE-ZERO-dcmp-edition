using UnityEngine;

public class BackgroundSpin : MonoBehaviour
{
	public float rotationSpeed = 90f;

	private void Update()
	{
		base.transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
	}
}
