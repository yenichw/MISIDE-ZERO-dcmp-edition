using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class MitaMakeWay : MonoBehaviour
{
	[Header("Make way")]
	[Tooltip("Player distance that counts as standing in her way.")]
	public float triggerDistance = 0.35f;

	[Tooltip("How long the player has to stay that close before she moves.")]
	public float dwellTime = 0.3f;

	[Tooltip("How far one step back/aside goes.")]
	public float stepDistance = 1f;

	[Tooltip("Walking speed while she makes way.")]
	public float stepSpeed = 1.2f;

	[Tooltip("Degrees per second she turns while stepping aside.")]
	public float turnSpeed = 360f;

	[Tooltip("Total distance she is willing to give up before standing her ground.")]
	public float maxRetreatDistance = 1.8f;

	[Tooltip("Seconds between proximity checks.")]
	public float checkInterval = 0.1f;

	[Header("Fade when overlapping")]
	[Tooltip("Only used if the player somehow ends up inside her.")]
	public float overlapDistance = 0.5f;

	[Range(0f, 1f)]
	public float minAlpha = 0.15f;

	public float fadeSpeed = 5f;

	private MitaManager manager;

	private MitaMove move;

	private NavMeshAgent agent;

	private Transform player;

	private float blockedSince = -1f;

	private float nextCheck;

	private float nextPlayerLookup;

	private bool retreating;

	private bool stepUsesAgent;

	private bool restoreAgentRotation;

	private bool restoreTurn;

	private bool anchorSet;

	private Vector3 anchor;

	private Vector3 retreatDirection;

	private Vector3 stepGoal;

	private Renderer[] fadeRenderers;

	private Material[][] originalMaterials;

	private Material[][] fadeMaterials;

	private float currentAlpha = 1f;

	private static readonly float[] StepAngles = new float[5] { 0f, 50f, -50f, 95f, -95f };

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Bootstrap()
	{
		if (Object.FindObjectsOfType<MitaMakeWay>().Length == 0)
		{
			MitaManager mitaManager = Object.FindObjectOfType<MitaManager>();
			if (!(mitaManager == null))
			{
				mitaManager.gameObject.AddComponent<MitaMakeWay>();
			}
		}
	}

	private void Update()
	{
		if (manager == null)
		{
			ResolveSelf();
		}
		if (player == null)
		{
			if (Time.time < nextPlayerLookup)
			{
				return;
			}
			nextPlayerLookup = Time.time + 1f;
			ResolvePlayer();
		}
		if (player == null)
		{
			return;
		}
		float distance = FlatDistance();
		UpdateFade(distance);
		if (retreating)
		{
			if (CanStep() && stepUsesAgent == (agent != null && agent.enabled))
			{
				AdvanceRetreat();
			}
			else
			{
				StopRetreat();
			}
		}
		else if (!(Time.time < nextCheck))
		{
			nextCheck = Time.time + checkInterval;
			UpdateMakeWay(distance);
		}
	}

	private void ResolveSelf()
	{
		manager = GetComponent<MitaManager>();
		move = GetComponent<MitaMove>();
		agent = GetComponent<NavMeshAgent>();
	}

	private void ResolvePlayer()
	{
		if (PlayerManager.instance != null && PlayerManager.instance.person != null)
		{
			player = PlayerManager.instance.person.transform;
			return;
		}
		GameObject gameObject = GameObject.Find("Kiri");
		if (gameObject != null)
		{
			player = gameObject.transform;
		}
	}

	private float FlatDistance()
	{
		Vector3 vector = player.position - base.transform.position;
		vector.y = 0f;
		return vector.magnitude;
	}

	private bool CanStep()
	{
		if (manager == null || manager.state != MitaState.Idle || (DialogueManager.instance != null && DialogueManager.instance.isTalking))
		{
			return false;
		}
		if (move != null && (move.currentRoutine != null || (move.movementState != MovementState.Idle && move.movementState != MovementState.Following)))
		{
			return false;
		}
		if (!(agent == null) && agent.enabled)
		{
			if (agent.isOnNavMesh && !agent.pathPending)
			{
				return !agent.hasPath;
			}
			return false;
		}
		return true;
	}

	private void UpdateMakeWay(float distance)
	{
		if (distance > triggerDistance + 0.35f)
		{
			anchorSet = false;
		}
		if (!CanStep() || distance > triggerDistance)
		{
			blockedSince = -1f;
			return;
		}
		if (blockedSince < 0f)
		{
			blockedSince = Time.time;
		}
		if (Time.time - blockedSince >= dwellTime)
		{
			BeginStep();
		}
	}

	private void BeginStep()
	{
		Vector3 vector = base.transform.position - player.position;
		vector.y = 0f;
		if (vector.sqrMagnitude < 0.0001f)
		{
			vector = -base.transform.forward;
		}
		if (TryFindDirection(vector.normalized, out retreatDirection, out stepGoal))
		{
			if (!anchorSet)
			{
				anchor = base.transform.position;
				anchorSet = true;
			}
			retreating = true;
			blockedSince = -1f;
			stepUsesAgent = agent != null && agent.enabled;
			if (stepUsesAgent)
			{
				restoreAgentRotation = agent.updateRotation;
				agent.updateRotation = false;
			}
			restoreTurn = move != null && move.turn != null && move.turn.enabled;
			if (restoreTurn)
			{
				move.turn.enabled = false;
			}
		}
	}

	private void AdvanceRetreat()
	{
		Vector3 position = base.transform.position;
		if ((position - stepGoal).sqrMagnitude <= 0.0025f)
		{
			StopRetreat();
			return;
		}
		Quaternion to = Quaternion.LookRotation(retreatDirection, Vector3.up);
		base.transform.rotation = Quaternion.RotateTowards(base.transform.rotation, to, turnSpeed * Time.deltaTime);
		if (Vector3.Angle(base.transform.forward, retreatDirection) > 45f)
		{
			return;
		}
		Vector3 vector = Vector3.MoveTowards(position, stepGoal, stepSpeed * Time.deltaTime);
		NavMeshQueryFilter filter = NavigationFilter();
		if (NavMesh.Raycast(position, vector, out var _, filter))
		{
			StopRetreat();
			return;
		}
		if (move != null && move.animator != null)
		{
			move.animator.SetFloat("Speed", 1f);
		}
		NavMeshHit hit2;
		if (stepUsesAgent)
		{
			agent.Move(vector - position);
			if (!agent.updatePosition)
			{
				base.transform.position = agent.nextPosition;
			}
		}
		else if (NavMesh.SamplePosition(vector, out hit2, 0.15f, filter))
		{
			base.transform.position = hit2.position;
		}
		else
		{
			StopRetreat();
		}
	}

	private NavMeshQueryFilter NavigationFilter()
	{
		return new NavMeshQueryFilter
		{
			agentTypeID = ((agent != null) ? agent.agentTypeID : 0),
			areaMask = ((agent != null) ? agent.areaMask : (-1))
		};
	}

	private bool TryFindDirection(Vector3 away, out Vector3 direction, out Vector3 goal)
	{
		float b = (anchorSet ? (maxRetreatDistance - Vector3.Distance(anchor, base.transform.position)) : maxRetreatDistance);
		float num = Mathf.Min(stepDistance, b);
		NavMeshQueryFilter filter = NavigationFilter();
		if (num >= 0.2f)
		{
			float[] stepAngles = StepAngles;
			foreach (float y in stepAngles)
			{
				Vector3 vector = Quaternion.Euler(0f, y, 0f) * away;
				if (NavMesh.SamplePosition(base.transform.position + vector * num, out var hit, 0.3f, filter) && !NavMesh.Raycast(base.transform.position, hit.position, out var _, filter))
				{
					Vector3 vector2 = hit.position - base.transform.position;
					vector2.y = 0f;
					if (!(vector2.sqrMagnitude < 0.04f))
					{
						direction = vector2.normalized;
						goal = hit.position;
						return true;
					}
				}
			}
		}
		direction = away;
		goal = base.transform.position;
		return false;
	}

	private void StopRetreat()
	{
		if (!retreating)
		{
			return;
		}
		retreating = false;
		blockedSince = -1f;
		if (stepUsesAgent && agent != null)
		{
			agent.updateRotation = restoreAgentRotation;
		}
		if (move != null && (move.movementState == MovementState.Idle || move.movementState == MovementState.Following))
		{
			if (move.animator != null)
			{
				move.animator.SetFloat("Speed", 0f);
			}
			if (restoreTurn && move.turn != null)
			{
				move.turn.enabled = true;
			}
		}
	}

	private void UpdateFade(float distance)
	{
		float target = ((distance >= overlapDistance) ? 1f : Mathf.Lerp(minAlpha, 1f, Mathf.Clamp01(distance / Mathf.Max(0.01f, overlapDistance))));
		currentAlpha = Mathf.MoveTowards(currentAlpha, target, Time.deltaTime * fadeSpeed);
		if (currentAlpha > 0.99f)
		{
			if (fadeMaterials != null)
			{
				RestoreMaterials();
			}
		}
		else
		{
			EnsureFadeMaterials();
			ApplyAlpha(currentAlpha);
		}
	}

	private void EnsureFadeMaterials()
	{
		if (fadeMaterials != null)
		{
			return;
		}
		List<Renderer> list = new List<Renderer>();
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			if (!(renderer == null) && !(renderer is ParticleSystemRenderer) && !(renderer is LineRenderer) && !(renderer is TrailRenderer))
			{
				list.Add(renderer);
			}
		}
		fadeRenderers = list.ToArray();
		originalMaterials = new Material[fadeRenderers.Length][];
		fadeMaterials = new Material[fadeRenderers.Length][];
		for (int j = 0; j < fadeRenderers.Length; j++)
		{
			Renderer renderer2 = fadeRenderers[j];
			originalMaterials[j] = renderer2.sharedMaterials;
			fadeMaterials[j] = renderer2.materials;
			for (int k = 0; k < fadeMaterials[j].Length; k++)
			{
				MakeTransparent(fadeMaterials[j][k]);
			}
		}
	}

	private static void MakeTransparent(Material material)
	{
		if (!(material == null))
		{
			if (material.HasProperty("_SrcBlend"))
			{
				material.SetFloat("_SrcBlend", 5f);
			}
			if (material.HasProperty("_DstBlend"))
			{
				material.SetFloat("_DstBlend", 10f);
			}
			if (material.HasProperty("_SrcBlendAlpha"))
			{
				material.SetFloat("_SrcBlendAlpha", 1f);
			}
			if (material.HasProperty("_DstBlendAlpha"))
			{
				material.SetFloat("_DstBlendAlpha", 10f);
			}
			if (material.HasProperty("_OutlineSrcBlend"))
			{
				material.SetFloat("_OutlineSrcBlend", 5f);
			}
			if (material.HasProperty("_OutlineDstBlend"))
			{
				material.SetFloat("_OutlineDstBlend", 10f);
			}
			if (material.HasProperty("_BlendOp"))
			{
				material.SetFloat("_BlendOp", 0f);
			}
			if (material.HasProperty("_ZWrite"))
			{
				material.SetFloat("_ZWrite", 0f);
			}
			if (material.HasProperty("_Cutoff"))
			{
				material.SetFloat("_Cutoff", 0f);
			}
			if (material.HasProperty("_AlphaForceOpaque"))
			{
				material.SetFloat("_AlphaForceOpaque", 0f);
			}
			if (material.HasProperty("_AlphaToCoverage"))
			{
				material.SetFloat("_AlphaToCoverage", 0f);
			}
			if (material.HasProperty("_AlphaPremultiply"))
			{
				material.SetFloat("_AlphaPremultiply", 0f);
			}
			material.EnableKeyword("_ALPHABLEND_ON");
			material.SetOverrideTag("RenderType", "Transparent");
			material.renderQueue = 3000;
		}
	}

	private void ApplyAlpha(float alpha)
	{
		if (fadeMaterials == null)
		{
			return;
		}
		for (int i = 0; i < fadeMaterials.Length; i++)
		{
			Material[] array = fadeMaterials[i];
			if (array == null)
			{
				continue;
			}
			foreach (Material material in array)
			{
				if (!(material == null))
				{
					if (material.HasProperty("_AlphaMod"))
					{
						material.SetFloat("_AlphaMod", alpha - 1f);
					}
					else if (material.HasProperty("_Color"))
					{
						Color color = material.GetColor("_Color");
						color.a = alpha;
						material.SetColor("_Color", color);
					}
				}
			}
		}
	}

	private void RestoreMaterials()
	{
		for (int i = 0; i < fadeRenderers.Length; i++)
		{
			Renderer renderer = fadeRenderers[i];
			if (renderer == null)
			{
				continue;
			}
			renderer.sharedMaterials = originalMaterials[i];
			Material[] array = fadeMaterials[i];
			if (array == null)
			{
				continue;
			}
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j] != null)
				{
					Object.Destroy(array[j]);
				}
			}
		}
		fadeRenderers = null;
		originalMaterials = null;
		fadeMaterials = null;
		currentAlpha = 1f;
	}

	private void OnDisable()
	{
		StopRetreat();
		blockedSince = -1f;
		anchorSet = false;
		if (fadeMaterials != null)
		{
			RestoreMaterials();
		}
	}
}
