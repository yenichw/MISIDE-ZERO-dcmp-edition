using UnityEngine;

public class QSimple : MonoBehaviour, QInteract
{
	public MonoBehaviour kiriMove;

	public MonoBehaviour kiriLook;

	public MonoBehaviour mitaIKScript;

	public Animator mitaAnimator;

	public Animator kiriAnimator;

	public string TriggerName = "Q_Hug";

	public float interactionLength = 2f;

	public Transform kiriSnapPoint;

	public Transform kiriRoot;

	public float snapTolerance = 0.1f;

	private bool interactionPlaying;

	public void QInteract()
	{
		if (!interactionPlaying)
		{
			interactionPlaying = true;
			if (Vector3.Distance(kiriRoot.position, kiriSnapPoint.position) > snapTolerance)
			{
				kiriRoot.position = kiriSnapPoint.position;
				kiriRoot.rotation = kiriSnapPoint.rotation;
			}
			if (kiriMove != null)
			{
				kiriMove.enabled = false;
			}
			if (kiriLook != null)
			{
				kiriLook.enabled = false;
			}
			if (mitaIKScript != null)
			{
				mitaIKScript.enabled = false;
			}
			mitaAnimator.SetTrigger(TriggerName);
			kiriAnimator.SetTrigger(TriggerName);
			Invoke("EndInteraction", interactionLength);
		}
	}

	private void EndInteraction()
	{
		if (kiriMove != null)
		{
			kiriMove.enabled = true;
		}
		if (kiriLook != null)
		{
			kiriLook.enabled = true;
		}
		if (mitaIKScript != null)
		{
			mitaIKScript.enabled = true;
		}
		interactionPlaying = false;
	}
}
