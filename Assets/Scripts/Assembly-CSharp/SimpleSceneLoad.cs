using System.Collections;
using UnityEngine;

public class SimpleSceneLoad : MonoBehaviour
{
	[SerializeField]
	private string sceneName;

	[SerializeField]
	private float delay = 0.25f;

	private Loader load;

	private IEnumerator Start()
	{
		if (!Void.instance.load)
		{
			yield return null;
		}
		load = Void.instance.load;
	}

	public void OpenScene()
	{
		if (!string.IsNullOrEmpty(sceneName) && load != null)
		{
			load.targetSceneName = sceneName;
			StartCoroutine(ExitRoutine(delay));
		}
		else
		{
			Debug.LogWarning("Scene name not set on " + base.gameObject.name + ", or the loader has not initialized properly.");
		}
	}

	private IEnumerator ExitRoutine(float delay)
	{
		yield return new WaitForSeconds(delay);
		yield return load.LoadRoutine();
	}
}
