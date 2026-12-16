using System.Collections;
using UnityEngine;

public class LightChanger : MonoBehaviour
{
	[SerializeField]
	private LightingManager manager;

	public LightingThemeData lightData;

	private bool lerpLight = true;

	private float lerpTime = 2.5f;

	private IEnumerator Start()
	{
		if (!manager)
		{
			while (!LightingManager.instance)
			{
				yield return null;
			}
			manager = LightingManager.instance;
		}
	}

	public void ChangeLighting()
	{
		manager.ApplyTheme(lightData, lerpLight, lerpTime);
	}
}
