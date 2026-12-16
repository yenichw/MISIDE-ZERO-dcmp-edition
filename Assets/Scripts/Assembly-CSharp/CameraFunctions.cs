using System.Collections;
using UnityEngine;

public class CameraFunctions : MonoBehaviour
{
	private Transitioner trans;

	private IEnumerator Start()
	{
		while (!Void.instance || !Void.instance.trans)
		{
			yield return null;
		}
		trans = Void.instance.trans;
	}

	public void BlackScreen(bool enable)
	{
		trans.Fade(enable);
	}

	public void FadeOutThenIn(float time = 1f)
	{
		StartCoroutine(OutInRoutine(time));
	}

	private IEnumerator OutInRoutine(float time)
	{
		trans.Fade(fadeIn: false);
		yield return new WaitForSeconds(time);
		trans.Fade(fadeIn: true);
	}
}
