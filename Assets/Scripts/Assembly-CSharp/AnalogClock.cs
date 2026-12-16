using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(AudioSource))]
public class AnalogClock : MonoBehaviour
{
	public enum ClockMode
	{
		Default = 0,
		Crazy = 1,
		Abstract = 2
	}

	[Header("Mode")]
	public ClockMode mode;

	public UnityEvent tickEvent;

	[Header("Transforms")]
	public Transform HandS;

	public Transform HandM;

	public Transform HandH;

	[Header("Variables")]
	public float zRot = 90f;

	public bool start = true;

	public bool tick = true;

	public bool hourTick;

	[Header("Audio")]
	public AudioClip[] tickNoise;

	public AudioClip chimeNoise;

	public AudioClip crazyNoise;

	private AudioSource source;

	private DateTime time;

	private int lastChimedHour = -1;

	private Coroutine currentModeRoutine;

	private void Start()
	{
		time = DateTime.Now;
		source = GetComponent<AudioSource>();
		if (start)
		{
			SetMode(mode);
		}
	}

	public void SetDefaultClock()
	{
		SetMode(ClockMode.Default);
	}

	public void SetCrazyClockSpeed(float speed = 5f)
	{
		SetMode(ClockMode.Crazy, speed);
	}

	public void SetAbstractClock()
	{
		SetMode(ClockMode.Abstract);
	}

	public void SetMode(ClockMode newMode, float crazyMultiplier = 5f)
	{
		if (currentModeRoutine != null)
		{
			StopCoroutine(currentModeRoutine);
		}
		mode = newMode;
		switch (mode)
		{
		case ClockMode.Crazy:
			currentModeRoutine = StartCoroutine(CrazyClockRoutine(crazyMultiplier));
			break;
		case ClockMode.Abstract:
			currentModeRoutine = StartCoroutine(AbstractClockRoutine());
			break;
		default:
			currentModeRoutine = StartCoroutine(DefaultClockRoutine());
			break;
		}
	}

	private IEnumerator DefaultClockRoutine()
	{
		while (true)
		{
			time = DateTime.Now;
			HandS.localRotation = Quaternion.Euler(0f, (float)(-time.Second) * 6f, zRot);
			HandM.localRotation = Quaternion.Euler(0f, (float)(-time.Minute) * 6f, zRot);
			HandH.localRotation = Quaternion.Euler(0f, (float)(-time.Hour) * 30f, zRot);
			if (source != null)
			{
				if (tick)
				{
					TickPlay();
				}
				if (hourTick && time.Minute == 0 && time.Second == 0 && time.Hour != lastChimedHour)
				{
					PlayChime();
					lastChimedHour = time.Hour;
				}
			}
			yield return new WaitForSeconds(1f);
		}
	}

	private IEnumerator CrazyClockRoutine(float speed)
	{
		float angleS = 0f;
		float angleM = 0f;
		float angleH = 0f;
		if (source != null)
		{
			StartCoroutine(CrazyTick(speed));
		}
		while (true)
		{
			float num = Time.deltaTime * speed * 360f;
			angleS += num;
			angleM += num * 0.1f;
			angleH += num * 0.01f;
			HandS.localRotation = Quaternion.Euler(0f, (0f - angleS) % 360f, zRot);
			HandM.localRotation = Quaternion.Euler(0f, (0f - angleM) % 360f, zRot);
			HandH.localRotation = Quaternion.Euler(0f, (0f - angleH) % 360f, zRot);
			yield return null;
		}
	}

	private IEnumerator CrazyTick(float speed)
	{
		source.clip = crazyNoise;
		while (true)
		{
			TickPlay();
			yield return new WaitForSeconds(1f / speed);
		}
	}

	private IEnumerator AbstractClockRoutine()
	{
		while (true)
		{
			float num = UnityEngine.Random.Range(0f, 360f);
			float num2 = UnityEngine.Random.Range(0f, 360f);
			float num3 = UnityEngine.Random.Range(0f, 360f);
			HandS.localRotation = Quaternion.Euler(0f, 0f - num, zRot);
			HandM.localRotation = Quaternion.Euler(0f, 0f - num2, zRot);
			HandH.localRotation = Quaternion.Euler(0f, 0f - num3, zRot);
			if (tickEvent != null)
			{
				tickEvent?.Invoke();
			}
			if (source != null && tick)
			{
				TickPlay();
			}
			yield return new WaitForSeconds(1f);
		}
	}

	public void TickPlay()
	{
		if (tickNoise != null && tickNoise.Length != 0)
		{
			AudioClip clip = tickNoise[UnityEngine.Random.Range(0, tickNoise.Length)];
			source.PlayOneShot(clip);
		}
	}

	public void PlayChime()
	{
		if (chimeNoise != null)
		{
			source.PlayOneShot(chimeNoise);
		}
	}
}
