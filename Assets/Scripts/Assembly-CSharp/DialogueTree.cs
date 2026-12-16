using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

[RequireComponent(typeof(AudioSource))]
public class DialogueTree : MonoBehaviour
{
	[Header("Core Settings")]
	[Tooltip("First node to play when this tree starts")]
	public List<DialogueNode> startNodes;

	public float chirpTime = 0.115f;

	[Tooltip("Automatically begin at Start()?")]
	public bool autoStart;

	[Tooltip("Seconds to wait before auto-start/completion")]
	public float initialDelay = 0.25f;

	public float exitDelay = 0.25f;

	[Header("Runtime Variables (optional)")]
	public int treeIndex;

	public int nodeIndex;

	public List<string> flags;

	public List<string> inventoryItems;

	public UnityEvent startDialogue;

	public UnityEvent endDialogue;

	private DialogueManager manager;

	private DialogueNode currentNode;

	private string activeTextLanguage = "en";

	private string activeVoiceLanguage = "en";

	private bool waitingForCurrentVoice;

	private bool continueQueued;

	private Coroutine voiceWaitRoutine;

	private Coroutine endRoutine;

	private Dictionary<string, bool> flagLookup;

	private Dictionary<string, DialogueNode> nodeLookup;

	public static DialogueTree ActiveTree { get; private set; }

	public DialogueNode CurrentNode => currentNode;

	public string ActiveTextLanguage => activeTextLanguage;

	public string ActiveVoiceLanguage => activeVoiceLanguage;

	private void Awake()
	{
		flagLookup = new Dictionary<string, bool>();
		nodeLookup = new Dictionary<string, DialogueNode>();
		if (flags != null)
		{
			foreach (string flag in flags)
			{
				flagLookup[flag] = false;
			}
		}
		if (startNodes != null && startNodes.Count > 0 && treeIndex >= 0 && treeIndex < startNodes.Count)
		{
			BuildNodeLookup(startNodes[treeIndex]);
		}
	}

	private IEnumerator Start()
	{
		while (!DialogueManager.instance)
		{
			yield return null;
		}
		manager = DialogueManager.instance;
		if (autoStart)
		{
			Invoke("StartDialogue", initialDelay);
		}
	}

	public void DevPlayNode(DialogueNode node, string textLanguageCode, string voiceLanguageCode)
	{
	}

	public void StartDialogue()
	{
		StartDialogue(string.Empty, string.Empty);
	}

	public void StartDialogue(string textLanguageCode, string voiceLanguageCode)
	{
		if (TryGetManager())
		{
			if (ActiveTree != null && ActiveTree != this)
			{
				ActiveTree.CancelPendingPlayback();
			}
			CancelPendingPlayback();
			manager.CancelDisplay();
			ActiveTree = this;
			string selectedUnityLanguageCode = GetSelectedUnityLanguageCode();
			activeTextLanguage = DialogueTestLanguage.ResolveTextLanguage(string.IsNullOrWhiteSpace(textLanguageCode) ? selectedUnityLanguageCode : textLanguageCode);
			activeVoiceLanguage = (string.IsNullOrWhiteSpace(voiceLanguageCode) ? DialogueTestLanguage.ResolveVoiceLanguage(selectedUnityLanguageCode, activeTextLanguage) : DialogueTestLanguage.NormalizeLanguageCode(voiceLanguageCode));
			Debug.Log("[DialogueTree] Starting '" + base.gameObject.name + "' | Text=" + activeTextLanguage + ", Voice=" + activeVoiceLanguage);
			manager.isTalking = true;
			startDialogue?.Invoke();
			if (manager.useEvents)
			{
				manager.startDialogue?.Invoke();
			}
			if (startNodes == null || startNodes.Count == 0)
			{
				Debug.LogError("[DialogueTree] No start nodes assigned.");
				QueueEndDialogue();
			}
			else
			{
				treeIndex = Mathf.Clamp(treeIndex, 0, startNodes.Count - 1);
				PlayNode(startNodes[treeIndex]);
			}
		}
	}

	private string GetSelectedUnityLanguageCode()
	{
		string savedLanguageCode = SettingsManager.GetSavedLanguageCode();
		if (!string.IsNullOrWhiteSpace(savedLanguageCode))
		{
			return savedLanguageCode;
		}
		Locale selectedLocale = LocalizationSettings.SelectedLocale;
		if (selectedLocale != null)
		{
			return selectedLocale.Identifier.Code;
		}
		return "en";
	}

	public void ContinueToNextNode()
	{
		if (!(ActiveTree != this))
		{
			if (waitingForCurrentVoice)
			{
				continueQueued = true;
				Debug.Log("[DialogueTree] Continue queued. Waiting for current voice clip to finish.");
			}
			else
			{
				ContinueToNextNodeNow();
			}
		}
	}

	private void ContinueToNextNodeNow()
	{
		if (currentNode != null && currentNode.nextNodes != null && currentNode.nextNodes.Length != 0)
		{
			nodeIndex = Mathf.Clamp(nodeIndex, 0, currentNode.nextNodes.Length - 1);
			PlayNode(currentNode.nextNodes[nodeIndex]);
		}
		else
		{
			QueueEndDialogue();
			Debug.Log("Ending Dialogue");
		}
	}

	public void WaitForVoice(AudioSource speakerSource, AudioClip voiceClip)
	{
		if (voiceWaitRoutine != null)
		{
			StopCoroutine(voiceWaitRoutine);
		}
		waitingForCurrentVoice = true;
		voiceWaitRoutine = StartCoroutine(WaitForVoiceThenAllowContinue(speakerSource, voiceClip));
	}

	private IEnumerator WaitForVoiceThenAllowContinue(AudioSource speakerSource, AudioClip voiceClip)
	{
		DialogueNode node = currentNode;
		yield return null;
		while (ActiveTree == this && currentNode == node && speakerSource != null && speakerSource.isActiveAndEnabled && speakerSource.clip == voiceClip && (speakerSource.isPlaying || AudioListener.pause || Time.timeScale <= 0f))
		{
			yield return null;
		}
		voiceWaitRoutine = null;
		CompleteVoiceWait();
	}

	public void CancelVoiceWait()
	{
		if (voiceWaitRoutine != null)
		{
			StopCoroutine(voiceWaitRoutine);
		}
		voiceWaitRoutine = null;
		waitingForCurrentVoice = false;
		continueQueued = false;
	}

	public void CompleteVoiceWait()
	{
		bool num = continueQueued && ActiveTree == this;
		CancelVoiceWait();
		if (num)
		{
			ContinueToNextNodeNow();
		}
	}

	public void PlayNode(DialogueNode node)
	{
		if (TryGetManager())
		{
			if (ActiveTree != null && ActiveTree != this)
			{
				ActiveTree.CancelPendingPlayback();
			}
			if (endRoutine != null)
			{
				StopCoroutine(endRoutine);
				endRoutine = null;
			}
			if (node == null)
			{
				QueueEndDialogue();
				return;
			}
			ActiveTree = this;
			currentNode = node;
			CancelVoiceWait();
			Debug.Log("[DialogueTree] Displaying node | Node=" + node.name + " | Text=" + activeTextLanguage + " | Voice=" + activeVoiceLanguage);
			manager.DisplayNode(node, this, activeTextLanguage, activeVoiceLanguage);
		}
	}

	public void RefreshCurrentNode()
	{
		if (currentNode == null)
		{
			Debug.LogWarning("[DialogueTree] Cannot refresh current node because currentNode is null.");
			return;
		}
		Debug.Log("[DialogueTree] Refreshing current node: " + currentNode.name);
		PlayNode(currentNode);
	}

	private IEnumerator EndDialogueRoutine()
	{
		yield return new WaitForSeconds(exitDelay);
		endRoutine = null;
		if (!(ActiveTree != this) && !(manager == null))
		{
			manager.CancelDisplay(this);
			manager.FadeOutBar(fadeIn: false);
			manager.isTalking = false;
			ActiveTree = null;
			currentNode = null;
			if (manager.useEvents)
			{
				manager.endDialogue?.Invoke();
			}
			endDialogue?.Invoke();
			Debug.Log("[DialogueTree] Finished '" + base.gameObject.name + "'");
		}
	}

	public AudioSource GetSpeakerAudioSource(string speakerName)
	{
		GameObject gameObject = GameObject.Find(speakerName + "/Audio/Speak");
		if (gameObject != null && gameObject.TryGetComponent<AudioSource>(out var component))
		{
			return component;
		}
		Debug.LogWarning("No Audio Source found under " + speakerName + "/Audio/Speak.");
		return GetComponent<AudioSource>();
	}

	public Expressions GetSpeakerExpressions(string speakerName)
	{
		GameObject gameObject = GameObject.Find(speakerName + "/" + speakerName + "Life");
		if (gameObject != null)
		{
			return gameObject.GetComponent<Expressions>();
		}
		Debug.LogWarning("No Expressions script found under " + speakerName + "/" + speakerName + "Life");
		return null;
	}

	public MitaLifeManager GetLife(string speakerName)
	{
		GameObject gameObject = GameObject.Find(speakerName + "/" + speakerName + "Life");
		if (gameObject != null)
		{
			return gameObject.GetComponent<MitaLifeManager>();
		}
		if (speakerName != "Kiri")
		{
			Debug.Log("No Life script was found.");
		}
		return null;
	}

	private bool TryGetManager()
	{
		if (manager == null)
		{
			manager = DialogueManager.instance;
		}
		if (manager != null)
		{
			return true;
		}
		Debug.LogWarning("[DialogueTree] Cannot play dialogue before DialogueManager is available.", this);
		return false;
	}

	private void QueueEndDialogue()
	{
		if (endRoutine == null)
		{
			endRoutine = StartCoroutine(EndDialogueRoutine());
		}
	}

	private void CancelPendingPlayback()
	{
		CancelInvoke("StartDialogue");
		CancelVoiceWait();
		if (endRoutine != null)
		{
			StopCoroutine(endRoutine);
		}
		endRoutine = null;
		currentNode = null;
	}

	private void OnDisable()
	{
		CancelPendingPlayback();
		if (ActiveTree != this)
		{
			return;
		}
		ActiveTree = null;
		if (manager != null)
		{
			manager.CancelDisplay(this);
			manager.FadeOutBar(fadeIn: false);
			manager.isTalking = false;
			if (manager.useEvents)
			{
				manager.endDialogue?.Invoke();
			}
		}
	}

	private void BuildNodeLookup(DialogueNode node)
	{
		if (node == null || nodeLookup.ContainsKey(node.name))
		{
			return;
		}
		nodeLookup[node.name] = node;
		if (node.nextNodes != null)
		{
			DialogueNode[] nextNodes = node.nextNodes;
			foreach (DialogueNode node2 in nextNodes)
			{
				BuildNodeLookup(node2);
			}
		}
	}

	public void JumpTo(string nodeName)
	{
		if (nodeLookup.TryGetValue(nodeName, out var value))
		{
			PlayNode(value);
		}
		else
		{
			Debug.LogWarning("[DialogueTree] No node '" + nodeName + "'");
		}
	}

	public void SetTreeInt(int index)
	{
		treeIndex = index;
	}

	public void SetNodeInt(int index)
	{
		nodeIndex = index;
	}

	public void UseEvents(bool enable)
	{
		manager.useEvents = enable;
	}
}
