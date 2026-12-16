using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class DoorInteractionZone : MonoBehaviour
{
	public Transform L;

	public Transform R;

	private FBBIKFunctions ikHandler;

	private Animator anim;

	private IEnumerator Start()
	{
		while (PlayerManager.instance == null || PlayerManager.instance.IK == null || PlayerManager.instance.animator == null)
		{
			yield return null;
		}
		ikHandler = PlayerManager.instance.IK.GetComponent<FBBIKFunctions>();
		anim = PlayerManager.instance.animator.GetComponent<Animator>();
	}

	private void OnTriggerEnter(Collider other)
	{
		Vector3 normalized = (PlayerManager.instance.move.transform.position - base.transform.position).normalized;
		float num = Vector3.Dot(-base.transform.right, normalized);
		if (other.CompareTag("Player"))
		{
			if (num > 0f)
			{
				ikHandler.SetRightHandTarget(R);
			}
			else
			{
				ikHandler.SetLeftHandTarget(L);
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			ikHandler.ClearRightHandTarget();
			ikHandler.ClearLeftHandTarget();
		}
	}

	private void OnEnable()
	{
		L.gameObject.SetActive(value: true);
		R.gameObject.SetActive(value: true);
	}

	private void OnDisable()
	{
		L.gameObject.SetActive(value: false);
		R.gameObject.SetActive(value: false);
	}
}
