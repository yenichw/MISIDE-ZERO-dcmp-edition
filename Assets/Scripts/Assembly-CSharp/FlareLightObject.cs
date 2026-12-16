using UnityEngine;

public class FlareLightObject : MonoBehaviour
{
	public float brightness = 1f;

	public Light lightSource;

	private LensFlare flare;

	private void Start()
	{
		flare = GetComponent<LensFlare>();
	}

	private void Update()
	{
		if ((bool)flare && (bool)lightSource)
		{
			flare.brightness = lightSource.intensity * brightness;
		}
	}
}
