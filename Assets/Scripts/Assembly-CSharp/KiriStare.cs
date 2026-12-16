using UnityEngine;

public class KiriStare : MonoBehaviour
{
	public Transform playerCam;

	[SerializeField]
	private float stareRange = 4f;

	[SerializeField]
	private LayerMask mitaLayer;

	[SerializeField]
	private float stareTimeThreshold = 1.25f;

	private MitaStare currentTarget;

	private float stareTimer;

	private void Update()
	{
		if (Physics.Raycast(new Ray(playerCam.position, playerCam.forward), out var hitInfo, stareRange, mitaLayer))
		{
			MitaStare componentInChildren = hitInfo.collider.GetComponentInChildren<MitaStare>();
			if (componentInChildren != null && componentInChildren.IsMitaIdle())
			{
				if (componentInChildren != currentTarget)
				{
					currentTarget?.OnStareEnd();
					currentTarget = componentInChildren;
					stareTimer = 0f;
				}
				stareTimer += Time.deltaTime;
				currentTarget.OnStareTick(stareTimer, stareTimeThreshold);
			}
		}
		else if (currentTarget != null)
		{
			currentTarget.OnStareEnd();
			currentTarget = null;
			stareTimer = 0f;
		}
	}
}
