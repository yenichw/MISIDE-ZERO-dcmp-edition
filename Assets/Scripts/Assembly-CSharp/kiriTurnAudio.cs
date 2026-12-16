using UnityEngine;

public class kiriTurnAudio : MonoBehaviour
{
	public AudioSource shuffleSource;

	public float turnThreshold = 1f;

	public float fadeInSpeed = 2f;

	public float fadeOutSpeed = 0.75f;

	private float lastYRotation;

	private void Start()
	{
		if (shuffleSource == null)
		{
			shuffleSource = GetComponent<AudioSource>();
		}
		shuffleSource.loop = true;
		shuffleSource.volume = 0f;
		shuffleSource.playOnAwake = false;
		lastYRotation = base.transform.parent.eulerAngles.y;
		if (!shuffleSource.isPlaying)
		{
			shuffleSource.Play();
		}
	}

	private void Update()
	{
		float y = base.transform.parent.eulerAngles.y;
		bool num = Mathf.Abs(Mathf.DeltaAngle(lastYRotation, y)) > turnThreshold;
		float target = (num ? 0.15f : 0f);
		float num2 = (num ? fadeInSpeed : fadeOutSpeed);
		shuffleSource.volume = Mathf.MoveTowards(shuffleSource.volume, target, Time.deltaTime * num2);
		lastYRotation = y;
	}
}
