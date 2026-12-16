using System.Collections;
using UnityEngine;

public class KindLevelEnd : MonoBehaviour
{
	private Loader load;

	private IEnumerator Start()
	{
		if (!Void.instance.load)
		{
			yield return null;
		}
		load = Void.instance.load;
		if (Void.instance.alternate)
		{
			load.targetSceneName = "HELLOKIRI";
		}
		else
		{
			load.targetSceneName = "VSMenu";
		}
	}

	public void EndGame(float delay)
	{
		StartCoroutine(ExitRoutine(delay));
	}

	private IEnumerator ExitRoutine(float delay)
	{
		yield return new WaitForSeconds(delay);
		yield return load.LoadRoutine();
	}
}
