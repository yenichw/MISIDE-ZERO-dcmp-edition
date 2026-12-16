using System.Collections;
using UnityEngine;

public class QuickEffectScriptCauseImSoDone : MonoBehaviour
{
	public float delay;

	public GameObject intrface;

	private IEnumerator Start()
	{
		Transitioner trans = Void.instance.load.trans;
		yield return trans.FadeOut();
		yield return new WaitForSeconds(delay);
		intrface.SetActive(value: true);
		Cursor.lockState = CursorLockMode.None;
		yield return trans.FadeIn();
	}
}
