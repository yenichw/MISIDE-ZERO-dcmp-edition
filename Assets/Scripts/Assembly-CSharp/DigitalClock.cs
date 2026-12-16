using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public class DigitalClock : MonoBehaviour
{
	public enum DigiClockMode
	{
		Default = 0,
		Scrambled = 1,
		Message = 2
	}

	[Header("Mode")]
	public DigiClockMode mode;

	[Header("Variables")]
	public Text display;

	public string message;

	public bool hourTick;

	public bool start;

	[Tooltip("Higher values make for longer wait periods.")]
	public float scrambleSpeed;

	[Header("Audio")]
	public AudioClip beep;

	public AudioClip scramble;

	private AudioSource source;

	private DateTime time;

	private Color originalColor;

	private Coroutine currentModeRoutine;

	private Coroutine alarmRoutine;

	private void Start()
	{
		time = DateTime.Now;
		display = GetComponentInChildren<Text>();
		source = GetComponent<AudioSource>();
		if (start)
		{
			SetMode(mode);
		}
	}

	public void SetDigiMode(string modeString)
	{
		StopCoroutine(alarmRoutine);
		if (Enum.TryParse<DigiClockMode>(modeString, out var result))
		{
			SetMode(result);
		}
		else
		{
			Debug.LogWarning("Invalid clock mode: " + modeString);
		}
	}

	public void SetMessage(string newMessage)
	{
		message = newMessage;
		if (mode == DigiClockMode.Message)
		{
			SetMode(DigiClockMode.Message);
		}
	}

	public void Alarm(bool on)
	{
		if (on)
		{
			if (alarmRoutine == null)
			{
				alarmRoutine = StartCoroutine(AlarmRoutine());
			}
		}
		else if (alarmRoutine != null)
		{
			StopCoroutine(alarmRoutine);
			alarmRoutine = null;
			display.color = originalColor;
		}
	}

	public void SetMode(DigiClockMode newMode)
	{
		if (currentModeRoutine != null)
		{
			StopCoroutine(currentModeRoutine);
		}
		mode = newMode;
		switch (mode)
		{
		case DigiClockMode.Default:
			currentModeRoutine = StartCoroutine(DisplayTimeRoutine());
			break;
		case DigiClockMode.Scrambled:
			currentModeRoutine = StartCoroutine(ScrambleRoutine());
			break;
		case DigiClockMode.Message:
			currentModeRoutine = StartCoroutine(DisplayMessageRoutine());
			break;
		}
	}

	private IEnumerator DisplayTimeRoutine()
	{
		while (true)
		{
			time = DateTime.Now;
			string text = time.ToString("HH:mm");
			display.text = text;
			yield return new WaitForSeconds(1f);
		}
	}

	private IEnumerator ScrambleRoutine()
	{
		if (scramble != null)
		{
			source.clip = scramble;
			source.loop = true;
			source.Play();
		}
		while (true)
		{
			string text = "";
			for (int i = 0; i < 5; i++)
			{
				text = ((i != 2) ? (text + UnityEngine.Random.Range(0, 10)) : (text + ":"));
			}
			display.text = text;
			yield return new WaitForSeconds(1f * scrambleSpeed);
		}
	}

	private IEnumerator DisplayMessageRoutine()
	{
		display.text = message;
		yield break;
	}

	public IEnumerator AlarmRoutine()
	{
		Color c = display.color;
		while (true)
		{
			PlayBeep();
			display.color = Color.clear;
			yield return new WaitForSeconds(0.35f);
			display.color = c;
			yield return new WaitForSeconds(0.35f);
		}
	}

	private void PlayBeep()
	{
		if (beep != null)
		{
			source.PlayOneShot(beep);
		}
	}
}
