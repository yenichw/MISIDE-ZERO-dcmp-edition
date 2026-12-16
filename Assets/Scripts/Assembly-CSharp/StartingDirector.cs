using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;

public class StartingDirector : MonoBehaviour
{
	public PlayableDirector director;

	public UnityEvent Event;

	public string nextScene = "VSMenu";

	private void Start()
	{
		Cursor.visible = false;
	}

	public void LoadNextScene()
	{
		Void.instance.load.LoadScene(nextScene);
	}

	public void PlayEvent()
	{
		Event.Invoke();
	}
}
