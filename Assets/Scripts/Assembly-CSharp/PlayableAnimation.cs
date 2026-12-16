using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;

public class PlayableAnimation : MonoBehaviour
{
	public bool destroyAfter;

	[Header("Pause Blocking")]
	public DynamicPauseMenu pauseMenu;

	public bool blockPauseWhilePlaying = true;

	[Header("Events")]
	public UnityEvent startEvent;

	public UnityEvent endEvent;

	private PlayableDirector director;

	private bool isPlaying;

	private void Awake()
	{
		director = GetComponent<PlayableDirector>();
		if (director == null)
		{
			Debug.LogError("PlayableAnimation needs a PlayableDirector.", this);
			base.enabled = false;
		}
		else
		{
			director.stopped += OnPlayableStopped;
		}
	}

	private void Start()
	{
		if (pauseMenu == null)
		{
			pauseMenu = Object.FindObjectOfType<DynamicPauseMenu>();
		}
		if (director.playOnAwake)
		{
			Play();
		}
	}

	public void Play()
	{
		if (!(director == null) && !isPlaying)
		{
			isPlaying = true;
			if (blockPauseWhilePlaying && pauseMenu != null)
			{
				pauseMenu.SetPauseAllowed(allowed: false);
			}
			startEvent?.Invoke();
			director.Play();
		}
	}

	public void Stop()
	{
		if (!(director == null))
		{
			director.Stop();
		}
	}

	private void OnPlayableStopped(PlayableDirector stoppedDirector)
	{
		if (!(stoppedDirector != director) && isPlaying)
		{
			isPlaying = false;
			endEvent?.Invoke();
			if (blockPauseWhilePlaying && pauseMenu != null)
			{
				pauseMenu.SetPauseAllowed(allowed: true);
			}
			if (destroyAfter)
			{
				Object.Destroy(director);
				Object.Destroy(this);
			}
		}
	}

	private void OnDestroy()
	{
		if (director != null)
		{
			director.stopped -= OnPlayableStopped;
		}
		if (blockPauseWhilePlaying && pauseMenu != null)
		{
			pauseMenu.SetPauseAllowed(allowed: true);
		}
	}
}
