using System.Collections.Generic;
using UnityEngine;

public class AudioOcclusion : MonoBehaviour
{
	private class Entry
	{
		public AudioSource source;

		public AudioLowPassFilter filter;
	}

	[Tooltip("Low-pass cutoff used while the source is behind geometry.")]
	public float occludedCutoff = 650f;

	[Tooltip("Cutoff used when the listener has a clear line to the source.")]
	public float openCutoff = 22000f;

	[Tooltip("How quickly the filter moves between the two cutoffs.")]
	public float fadeSpeed = 8f;

	[Tooltip("Seconds between scans for newly spawned audio sources.")]
	public float refreshInterval = 1.5f;

	[Tooltip("Seconds between occlusion raycasts.")]
	public float checkInterval = 0.15f;

	[Tooltip("Sources quieter than this are ignored to keep the scan cheap.")]
	public float minVolume = 0.001f;

	[Tooltip("Occlusion checks spread over several ticks so busy scenes do not spike.")]
	public int checksPerTick = 4;

	[Tooltip("Seconds before the cached listener is looked up again.")]
	public float listenerRefreshInterval = 2f;

	private static AudioOcclusion instance;

	private readonly List<Entry> entries = new List<Entry>();

	private readonly RaycastHit[] hitBuffer = new RaycastHit[16];

	private float nextRefresh;

	private float nextCheck;

	private float nextListenerLookup;

	private Transform listenerCache;

	private int checkCursor;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Bootstrap()
	{
		if (!(instance != null))
		{
			GameObject obj = new GameObject("[Audio Occlusion]");
			instance = obj.AddComponent<AudioOcclusion>();
			Object.DontDestroyOnLoad(obj);
		}
	}

	private void Awake()
	{
		if (instance == null)
		{
			instance = this;
		}
	}

	private void Update()
	{
		if (Time.time >= nextRefresh)
		{
			RefreshSources();
			nextRefresh = Time.time + refreshInterval;
		}
		if (Time.time < nextCheck)
		{
			return;
		}
		nextCheck = Time.time + checkInterval;
		Transform transform = ListenerTransform();
		if (transform == null)
		{
			return;
		}
		int num = entries.Count;
		if (num == 0)
		{
			return;
		}
		int num2 = Mathf.Max(1, checksPerTick);
		for (int i = 0; i < num2; i++)
		{
			if (num == 0)
			{
				break;
			}
			if (checkCursor >= num)
			{
				checkCursor = 0;
			}
			Entry entry = entries[checkCursor];
			if (entry.source == null || entry.filter == null)
			{
				entries.RemoveAt(checkCursor);
				num--;
				continue;
			}
			if (!entry.source.isPlaying || entry.source.volume <= minVolume)
			{
				Smooth(entry.filter, openCutoff);
			}
			else
			{
				float target = (IsOccluded(transform, entry) ? occludedCutoff : openCutoff);
				Smooth(entry.filter, target);
			}
			checkCursor++;
		}
	}

	private void RefreshSources()
	{
		AudioSource[] array = Object.FindObjectsOfType<AudioSource>();
		foreach (AudioSource audioSource in array)
		{
			if (!(audioSource == null) && !(audioSource.spatialBlend < 0.5f) && !audioSource.transform.IsChildOf(base.transform) && (!(audioSource.outputAudioMixerGroup != null) || !audioSource.outputAudioMixerGroup.name.ToLower().Contains("voc")) && !HasEntry(audioSource))
			{
				AudioLowPassFilter audioLowPassFilter = audioSource.GetComponent<AudioLowPassFilter>();
				if (audioLowPassFilter == null)
				{
					audioLowPassFilter = audioSource.gameObject.AddComponent<AudioLowPassFilter>();
				}
				audioLowPassFilter.cutoffFrequency = openCutoff;
				entries.Add(new Entry
				{
					source = audioSource,
					filter = audioLowPassFilter
				});
			}
		}
	}

	private bool HasEntry(AudioSource source)
	{
		for (int i = 0; i < entries.Count; i++)
		{
			if (entries[i].source == source)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsOccluded(Transform listener, Entry entry)
	{
		Vector3 position = listener.position;
		Vector3 vector = entry.source.transform.position - position;
		float magnitude = vector.magnitude;
		if (magnitude < 0.35f)
		{
			return false;
		}
		int num = Physics.RaycastNonAlloc(position, vector / magnitude, hitBuffer, magnitude, -5, QueryTriggerInteraction.Ignore);
		for (int i = 0; i < num; i++)
		{
			Transform transform = hitBuffer[i].transform;
			if (!(transform == null) && !transform.IsChildOf(entry.source.transform) && !transform.IsChildOf(base.transform))
			{
				return true;
			}
		}
		return num == hitBuffer.Length;
	}

	private void Smooth(AudioLowPassFilter filter, float target)
	{
		float cutoffFrequency = filter.cutoffFrequency;
		if (!(Mathf.Abs(cutoffFrequency - target) < 5f))
		{
			filter.cutoffFrequency = Mathf.Lerp(cutoffFrequency, target, Time.deltaTime * fadeSpeed);
		}
	}

	private Transform ListenerTransform()
	{
		if (listenerCache != null && Time.time < nextListenerLookup)
		{
			return listenerCache;
		}
		AudioListener audioListener = Object.FindObjectOfType<AudioListener>();
		listenerCache = ((audioListener != null) ? audioListener.transform : null);
		nextListenerLookup = Time.time + Mathf.Max(0.25f, listenerRefreshInterval);
		return listenerCache;
	}
}
