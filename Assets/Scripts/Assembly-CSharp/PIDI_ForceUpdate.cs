using UnityEngine;

public class PIDI_ForceUpdate : MonoBehaviour
{
	public bool affectAllReflections;

	public PIDI_PlanarReflection[] reflections = new PIDI_PlanarReflection[0];

	public void Start()
	{
		GetComponent<Camera>().depthTextureMode = DepthTextureMode.Depth;
		if (affectAllReflections)
		{
			reflections = Object.FindObjectsOfType<PIDI_PlanarReflection>();
		}
	}

	public void OnPreRender()
	{
		for (int i = 0; i < reflections.Length; i++)
		{
			reflections[i].OnWillRenderObject(GetComponent<Camera>());
		}
	}
}
