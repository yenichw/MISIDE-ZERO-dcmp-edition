using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MitaInteract : MonoBehaviour, EInteract, QInteract
{
	public float cooldown = 4f;

	private DialogueGeneric dialogue;

	private QInteract qInteract;

	[HideInInspector]
	public MitaManager mitaManager;

	[HideInInspector]
	public PlayerManager playerManager;

	[HideInInspector]
	public InteractManager interact;

	private bool trigger;

	private float timer;

	public bool canE;

	public bool canQ;

	[Header("Mobile UI Elements")]
	public GameObject mobileJoystick;

	public Text closePromptText;

	public Button closeMenuButton;

	private IEnumerator Start()
	{
		while (PlayerManager.instance == null)
		{
			yield return null;
		}
		playerManager = PlayerManager.instance;
		mitaManager = GetComponentInParent<MitaManager>();
		interact = GetComponent<InteractManager>();
		timer = 0f;
		if (!dialogue)
		{
			dialogue = GetComponent<DialogueGeneric>();
		}
		if (qInteract == null)
		{
			qInteract = GetComponent<QInteract>();
		}
		if (closePromptText != null)
		{
			closePromptText.text = "Press ESC to stop talking.";
		}
	}

	private void Update()
	{
		if ((bool)mitaManager)
		{
			ToggleInteractive(mitaManager.state == MitaState.Idle);
			if (trigger)
			{
				timer += Time.deltaTime;
			}
		}
	}

	public void EInteract()
	{
		if (!mitaManager || !playerManager || mitaManager.state != MitaState.Idle || !canE)
		{
			Debug.LogWarning("Mita cannot be interacted with!");
			return;
		}
		ToggleForInteraction(enabled: true);
		dialogue.OpenMenu();
		timer = 0f;
	}

	public void QInteract()
	{
		if ((bool)mitaManager && (bool)playerManager && mitaManager.state == MitaState.Idle && qInteract != null && canQ)
		{
			ToggleForInteraction(enabled: true);
			qInteract.QInteract();
			timer = 0f;
		}
	}

	public void CloseInteraction()
	{
		ToggleForInteraction(enabled: false);
		ToggleInteractive(enabled: false);
		if (closeMenuButton != null)
		{
			closeMenuButton.gameObject.SetActive(value: false);
		}
	}

	public void ToggleE(bool toggle)
	{
		canE = toggle;
	}

	public void ToggleQ(bool toggle)
	{
		canQ = toggle;
	}

	public void ToggleForInteraction(bool enabled)
	{
		mitaManager.state = (enabled ? MitaState.Interacting : MitaState.Idle);
		ToggleInteractive(!enabled);
		trigger = enabled;
	}

	public void ToggleInteractive(bool enabled)
	{
		interact.ToggleInteractive(enabled);
	}
}
