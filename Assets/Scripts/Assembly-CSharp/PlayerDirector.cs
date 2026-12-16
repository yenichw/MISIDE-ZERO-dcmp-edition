using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class PlayerDirector : MonoBehaviour
{
	public PlayableDirector director;

	public string targetTrackName = "Kiri Track";

	private IEnumerator Start()
	{
		while (PlayerManager.instance == null || PlayerManager.instance.animator == null)
		{
			yield return null;
		}
		if (director == null)
		{
			director = GetComponent<PlayableDirector>();
		}
		foreach (PlayableBinding output in director.playableAsset.outputs)
		{
			if (output.sourceObject is AnimationTrack && output.streamName == targetTrackName)
			{
				director.SetGenericBinding(output.sourceObject, PlayerManager.instance.animator);
				Debug.Log("Bound track '" + output.streamName + "' to " + PlayerManager.instance.animator.gameObject.name + ".");
			}
		}
		yield return null;
	}
}
