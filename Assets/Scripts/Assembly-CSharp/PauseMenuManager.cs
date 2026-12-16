using System.Collections;
using UnityEngine;

public class PauseMenuManager : MonoBehaviour
{
	[Header("References")]
	public GameObject pauseMenuUI;

	public Animator kiriAnimator;

	public string exitAnim;

	public AudioClip pauseAudio;

	public AudioClip ambientPauseAudio;

	private AudioSource source;

	private AudioFader fade;

	private bool isPaused;

	[Header("Transitions")]
	public float exitTime;

	private void Awake()
	{
		source = GetComponent<AudioSource>();
		fade = GetComponent<AudioFader>();
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			if (isPaused)
			{
				ResumeGame();
			}
			else
			{
				PauseGame();
			}
		}
	}

	public void PauseGame()
	{
		StartCoroutine(PauseRoutine());
	}

	private IEnumerator PauseRoutine()
	{
		source.PlayOneShot(pauseAudio);
		pauseMenuUI.SetActive(value: true);
		Time.timeScale = 0f;
		yield return new WaitForEndOfFrame();
		isPaused = true;
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
		source.loop = true;
		source.clip = ambientPauseAudio;
		source.Play();
	}

	public void ResumeGame()
	{
		source.loop = false;
		source.Stop();
		pauseMenuUI.SetActive(value: false);
		Time.timeScale = 1f;
		isPaused = false;
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
	}

	public void LoadMainMenu()
	{
		Time.timeScale = 1f;
		StartCoroutine(ExitRoutine(Quit: false));
	}

	public void QuitGame()
	{
		Time.timeScale = 1f;
		StartCoroutine(ExitRoutine(Quit: true));
	}

	private IEnumerator ExitRoutine(bool Quit)
	{
		fade.FadeOut();
		UIGroupController component = pauseMenuUI.GetComponent<UIGroupController>();
		yield return component.HideRoutine();
		if (kiriAnimator != null)
		{
			kiriAnimator.SetTrigger(exitAnim);
		}
		else
		{
			yield return new WaitForSeconds(exitTime);
		}
		if (!Quit)
		{
			Void.instance.load.LoadScene("VSMenu");
		}
		else
		{
			Application.Quit();
		}
	}
}
