using System.Collections;
using UnityEngine;

public class LightingThemeOverride : MonoBehaviour
{
	public LightingThemeData voidTheme;

	private IEnumerator Start()
	{
		yield return new WaitForSeconds(1E-05f);
		Debug.Log("Nuclear override running");
		Debug.Log("Void alternate = " + Void.instance.alternate);
		LightingManager lightingManager = Object.FindObjectOfType<LightingManager>();
		Debug.Log("LightingManager found: " + (lightingManager != null));
		lightingManager.ApplyTheme(voidTheme);
		Debug.Log("Applied theme: " + voidTheme.name);
		Debug.Log("Ambient now: " + RenderSettings.ambientLight.ToString());
	}
}
