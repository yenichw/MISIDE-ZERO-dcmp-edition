using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;

public class OOBProtection : MonoBehaviour
{
	[Header("General Variables")]
	public float limit;

	public Transform resetPoint;

	[SerializeField]
	private Transform playerPos;

	[Header("Alternate")]
	private bool alternate;

	[SerializeField]
	private AudioSource music;

	[SerializeField]
	private PlayableDirector disDirector;

	[SerializeField]
	private float disTime = 5f;

	private Coroutine altRoutine;

	public UnityEvent transportEvent;

	private void Start()
	{
		alternate = Void.instance.alternate;
		playerPos = PlayerManager.instance.person.transform;
	}

	private void FixedUpdate()
	{
		if (!(playerPos.position.y < limit) || altRoutine != null)
		{
			return;
		}
		if (!alternate)
		{
			if ((bool)resetPoint)
			{
				playerPos = resetPoint;
			}
			else
			{
				playerPos.position = Vector3.zero;
			}
			transportEvent?.Invoke();
		}
		else
		{
			altRoutine = StartCoroutine(DisintegrationRoutine());
		}
	}

	private IEnumerator DisintegrationRoutine()
	{
		disDirector.Play();
		music.enabled = false;
		yield return new WaitForSeconds(disTime);
		Debug.LogWarning("01000011 01001111 01001101 01000101 00100000 01000010 01000001 01000011 01001011");
		Void.instance.DestroyGame();
	}
}
