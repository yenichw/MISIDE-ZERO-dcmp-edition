using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Coffee.UIEffects;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
	public static DialogueManager instance;

	public bool isTalking;

	public bool useEvents = true;

	[Header("Dialogue UI")]
	public CanvasGroup dialogueCanvas;

	public GameObject dialogueLinePrefab;

	public Transform dialogueContainer;

	[Header("Display Settings")]
	public float barFadeSpeed = 3f;

	public float typeSpeed = 0.025f;

	public float lineSlideDistance = 50f;

	public float lineFadeSpeed = 1f;

	[Header("Localization Testing")]
	[Tooltip("Optional language code override for testing. Leave blank to use Unity's selected locale.")]
	public string testLanguageCode;

	[Header("Chirp Settings")]
	[Tooltip("Pairs speakerName to fallback chirp AudioClip")]
	public List<ChirpData> chirpList;

	[SerializeField]
	[Tooltip("Only dialogue trees under this sequence animate Kiri's mouth.")]
	private Transform kiriSpeechSequence;

	private AudioClip defaultChirp;

	private Coroutine nodeCoroutine;

	private Coroutine fadeCoroutine;

	private Coroutine chirpCoroutine;

	private List<GameObject> activeLineGOs = new List<GameObject>();

	private AudioSource currentVoiceSource;

	private DialogueTree currentTree;

	private bool playingVoice;

	private const float SpeechReferenceLevel = 0.018f;

	private SkinnedMeshRenderer speakingHead;

	private Mesh speechMesh;

	private int speechIndex;

	private float speechWeight;

	private float speechPeak = 0.018f;

	private float restWeight;

	private float appliedSpeechWeight;

	private bool speechPoseApplied;

	private AudioClip speechClip;

	private float chirpMouthUntil;

	private readonly float[] speechSamples = new float[256];

	public UnityEvent startDialogue;

	public UnityEvent endDialogue;

	private void Awake()
	{
		if (instance != null && instance != this)
		{
			Object.Destroy(base.gameObject);
			return;
		}
		instance = this;
		if (dialogueCanvas != null)
		{
			dialogueCanvas.alpha = 0f;
			dialogueCanvas.gameObject.SetActive(value: false);
		}
		defaultChirp = null;
	}

	public void DisplayNode(DialogueNode node, DialogueTree tree)
	{
		string currentLanguageCode = GetCurrentLanguageCode();
		DisplayNode(node, tree, currentLanguageCode, currentLanguageCode);
	}

	public void DisplayNode(DialogueNode node, DialogueTree tree, string textLanguageCode, string voiceLanguageCode)
	{
		if (tree == null || dialogueCanvas == null || dialogueLinePrefab == null || dialogueContainer == null)
		{
			Debug.LogError("[DialogueManager] Dialogue UI or tree is not assigned.", this);
			return;
		}
		CancelDisplay();
		currentTree = tree;
		if (string.IsNullOrWhiteSpace(textLanguageCode))
		{
			textLanguageCode = GetCurrentLanguageCode();
		}
		if (string.IsNullOrWhiteSpace(voiceLanguageCode))
		{
			voiceLanguageCode = textLanguageCode;
		}
		nodeCoroutine = StartCoroutine(HandleNode(node, tree, textLanguageCode, voiceLanguageCode));
	}

	public void CancelDisplay(DialogueTree tree = null)
	{
		if (!(tree != null) || !(currentTree != tree))
		{
			if (nodeCoroutine != null)
			{
				StopCoroutine(nodeCoroutine);
			}
			if (fadeCoroutine != null)
			{
				StopCoroutine(fadeCoroutine);
			}
			nodeCoroutine = null;
			fadeCoroutine = null;
			StopChirpLoop();
			ClearSpeech();
			if (currentTree != null)
			{
				currentTree.CancelVoiceWait();
			}
			if (currentVoiceSource != null)
			{
				currentVoiceSource.Stop();
			}
			currentVoiceSource = null;
			playingVoice = false;
			currentTree = null;
			ClearLines();
		}
	}

	private void ClearLines()
	{
		foreach (GameObject activeLineGO in activeLineGOs)
		{
			if (!(activeLineGO == null))
			{
				Text component = activeLineGO.GetComponent<Text>();
				if (component != null)
				{
					component.text = string.Empty;
				}
				activeLineGO.SetActive(value: false);
				Object.Destroy(activeLineGO);
			}
		}
		activeLineGOs.Clear();
	}

	public void StopVoiceActing()
	{
		if (playingVoice)
		{
			if (currentVoiceSource != null)
			{
				currentVoiceSource.Stop();
			}
			playingVoice = false;
			ClearSpeech();
			currentTree?.CompleteVoiceWait();
		}
	}

	private void LateUpdate()
	{
		if (speakingHead == null || speechMesh == null || speakingHead.sharedMesh != speechMesh)
		{
			return;
		}
		RestoreSpeechPose();
		float num = 0f;
		AudioSource audioSource = currentVoiceSource;
		if (audioSource != null && audioSource.isActiveAndEnabled && (!AudioListener.pause || audioSource.ignoreListenerPause))
		{
			if (speechClip != null && audioSource.clip == speechClip && audioSource.isPlaying)
			{
				audioSource.GetOutputData(speechSamples, 0);
				float num2 = 0f;
				float[] array = speechSamples;
				foreach (float num3 in array)
				{
					num2 += num3 * num3;
				}
				float num4 = Mathf.Sqrt(num2 / (float)speechSamples.Length);
				speechPeak = Mathf.Max(num4, Mathf.Lerp(speechPeak, 0.018f, Time.unscaledDeltaTime));
				num = Mathf.Sqrt(Mathf.InverseLerp(0.001f, speechPeak * 1.25f, num4));
			}
			else if (chirpCoroutine != null && audioSource.isPlaying && Time.time < chirpMouthUntil)
			{
				num = 0.65f;
			}
		}
		float num5 = ((num > speechWeight) ? 16f : 10f);
		speechWeight = Mathf.MoveTowards(speechWeight, num, Time.unscaledDeltaTime * num5);
		if (!(speechWeight <= 0f))
		{
			restWeight = speakingHead.GetBlendShapeWeight(speechIndex);
			if (!(restWeight >= 70f))
			{
				appliedSpeechWeight = Mathf.Lerp(restWeight, 70f, speechWeight);
				speakingHead.SetBlendShapeWeight(speechIndex, appliedSpeechWeight);
				speechPoseApplied = true;
			}
		}
	}

	private void BindSpeech(SkinnedMeshRenderer head, AudioClip clip)
	{
		if (!(head == null) && !(head.sharedMesh == null))
		{
			Mesh sharedMesh = head.sharedMesh;
			int blendShapeIndex = sharedMesh.GetBlendShapeIndex("A");
			if (blendShapeIndex == -1)
			{
				blendShapeIndex = sharedMesh.GetBlendShapeIndex("A1");
			}
			if (blendShapeIndex != -1)
			{
				speakingHead = head;
				speechMesh = sharedMesh;
				speechIndex = blendShapeIndex;
				speechClip = clip;
			}
		}
	}

	private void RestoreSpeechPose()
	{
		if (speechPoseApplied && speakingHead != null && speechMesh != null && speakingHead.sharedMesh == speechMesh && speechIndex < speechMesh.blendShapeCount && Mathf.Approximately(speakingHead.GetBlendShapeWeight(speechIndex), appliedSpeechWeight))
		{
			speakingHead.SetBlendShapeWeight(speechIndex, restWeight);
		}
		speechPoseApplied = false;
	}

	private void ClearSpeech()
	{
		RestoreSpeechPose();
		speakingHead = null;
		speechMesh = null;
		speechWeight = 0f;
		speechPeak = 0.018f;
		speechClip = null;
		chirpMouthUntil = 0f;
	}

	private void OnDisable()
	{
		CancelDisplay();
		if (dialogueCanvas != null)
		{
			dialogueCanvas.alpha = 0f;
			dialogueCanvas.gameObject.SetActive(value: false);
		}
	}

	private void OnDestroy()
	{
		if (instance == this)
		{
			instance = null;
		}
	}

	private IEnumerator HandleNode(DialogueNode node, DialogueTree tree, string textLanguageCode, string voiceLanguageCode)
	{
		if (node == null)
		{
			tree.ContinueToNextNode();
			yield break;
		}
		if (!dialogueCanvas.gameObject.activeSelf)
		{
			dialogueCanvas.gameObject.SetActive(value: true);
		}
		if (dialogueCanvas.alpha < 1f)
		{
			yield return FadeCanvas(fadeIn: true);
		}
		GameObject gameObject = Object.Instantiate(dialogueLinePrefab, dialogueContainer);
		gameObject.SetActive(value: false);
		activeLineGOs.Add(gameObject);
		Text txt = gameObject.GetComponent<Text>();
		UIGradient component = gameObject.GetComponent<UIGradient>();
		UIShadow component2 = gameObject.GetComponent<UIShadow>();
		if (txt == null)
		{
			Debug.LogError("[DialogueManager] The dialogue line prefab needs a Text component.", gameObject);
			yield break;
		}
		txt.text = "";
		UIThemeData themeData = GetThemeData(node.speakerName);
		if (themeData != null)
		{
			if (component != null)
			{
				txt.color = themeData.backingColor;
				component.color1 = themeData.primaryGradientColor;
				component.color2 = themeData.secondaryGradientColor;
			}
			else
			{
				txt.color = themeData.textColor;
			}
			if (component2 != null)
			{
				component2.effectColor = themeData.tertiaryColor;
			}
		}
		string nodeKey = DialogueDevOverrideStore.MakeKey(tree, node);
		string dialogueText = node.GetDialogueText(textLanguageCode, out var subtitleLanguageCode);
		string dialogueText2 = DialogueDevOverrideStore.GetText(nodeKey, textLanguageCode, dialogueText);
		if (string.IsNullOrEmpty(dialogueText2))
		{
			dialogueText2 = "";
		}
		string languageCode = ((dialogueText2 == dialogueText) ? subtitleLanguageCode : textLanguageCode);
		txt.font = LocalizedFont.ForLanguage(languageCode, txt.font);
		FitSubtitle(txt, dialogueText2);
		gameObject.SetActive(value: true);
		bool flag = DialogueTestLanguage.NormalizeLanguageCode(voiceLanguageCode) == DialogueTestLanguage.NormalizeLanguageCode(textLanguageCode);
		if (flag && dialogueText2 == dialogueText)
		{
			voiceLanguageCode = subtitleLanguageCode;
		}
		yield return PlayBehaviors(tree, node, voiceLanguageCode, nodeKey, !flag);
		yield return TypeText(dialogueText2, txt);
		StopChirpLoop();
		yield return new WaitForSeconds(node.delay);
		nodeCoroutine = null;
		tree.ContinueToNextNode();
	}

	private IEnumerator PlayBehaviors(DialogueTree tree, DialogueNode node, string voiceLanguageCode, string nodeKey, bool allowNeutralFallback)
	{
		AudioSource src = tree.GetSpeakerAudioSource(node.speakerName);
		AudioClip voiceClip = node.GetVoiceClip(voiceLanguageCode, allowNeutralFallback);
		AudioClip voiceClipToPlay = DialogueDevOverrideStore.GetAudio(nodeKey, voiceLanguageCode, voiceClip);
		if (voiceClipToPlay != null && SettingsManager.VoiceActingEnabled)
		{
			if (voiceClipToPlay.loadState == AudioDataLoadState.Unloaded)
			{
				voiceClipToPlay.LoadAudioData();
			}
			float loadDeadline = Time.realtimeSinceStartup + 10f;
			while (SettingsManager.VoiceActingEnabled && voiceClipToPlay.loadState == AudioDataLoadState.Loading && Time.realtimeSinceStartup < loadDeadline)
			{
				yield return null;
			}
		}
		if (SettingsManager.VoiceActingEnabled && voiceClipToPlay != null && src != null && src.isActiveAndEnabled && voiceClipToPlay.loadState == AudioDataLoadState.Loaded)
		{
			StopChirpLoop();
			src.Stop();
			src.pitch = 1f;
			src.clip = voiceClipToPlay;
			src.loop = false;
			src.Play();
			currentVoiceSource = src;
			playingVoice = true;
			tree.WaitForVoice(src, voiceClipToPlay);
			Debug.Log("[DialogueManager] Playing voice | Node=" + node.name + " | Lang=" + voiceLanguageCode + " | Clip=" + voiceClipToPlay.name);
		}
		else
		{
			if (src != null && src.isActiveAndEnabled)
			{
				src.Stop();
				src.clip = null;
				currentVoiceSource = src;
				StartChirpLoop(tree.chirpTime, node.speakerName, src);
			}
			Debug.Log($"[DialogueManager] Using chirp | Node={node.name} | Lang={voiceLanguageCode} | VA={SettingsManager.VoiceActingEnabled}");
		}
		Expressions speakerExpressions = tree.GetSpeakerExpressions(node.speakerName);
		if (speakerExpressions != null)
		{
			speakerExpressions.PlayExpression(node.expression ?? string.Empty);
			if (currentVoiceSource != null && (node.speakerName != "Kiri" || (kiriSpeechSequence != null && tree.transform.IsChildOf(kiriSpeechSequence))))
			{
				BindSpeech(speakerExpressions.headRenderer, playingVoice ? voiceClipToPlay : null);
			}
		}
		MitaLifeManager life = tree.GetLife(node.speakerName);
		if (life != null)
		{
			if ((bool)life.animLife && node.animClip != null)
			{
				life.animLife.PlayAnim(node.animClip);
			}
			if ((bool)life.lookLife && node.lookBehavior != null)
			{
				life.lookLife.PlayLook(node.lookBehavior);
			}
		}
	}

	private IEnumerator TypeText(string fullText, Text target)
	{
		int[] elements = StringInfo.ParseCombiningCharacters(fullText);
		int visibleEnd = 0;
		WaitForSeconds wait = new WaitForSeconds(Mathf.Max(0f, typeSpeed));
		for (int i = 0; i < elements.Length; i++)
		{
			int num = elements[i];
			if (num < visibleEnd)
			{
				continue;
			}
			int num2 = ((i + 1 < elements.Length) ? elements[i + 1] : fullText.Length);
			if (target.supportRichText && fullText[num] == '<')
			{
				int num3 = fullText.IndexOf('>', num);
				if (num3 >= 0)
				{
					num2 = num3 + 1;
				}
			}
			visibleEnd = num2;
			target.text = fullText.Substring(0, visibleEnd);
			if (typeSpeed > 0f && fullText[num] != '<')
			{
				yield return wait;
			}
		}
		target.text = fullText;
	}

	private static void FitSubtitle(Text target, string fullText)
	{
		RectTransform rectTransform = target.rectTransform;
		target.horizontalOverflow = HorizontalWrapMode.Wrap;
		target.verticalOverflow = VerticalWrapMode.Truncate;
		target.resizeTextForBestFit = false;
		target.text = fullText;
		float height = rectTransform.rect.height;
		float num = Mathf.Max(height, target.preferredHeight);
		rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num);
		rectTransform.anchoredPosition += Vector2.up * (num - height) * rectTransform.pivot.y * rectTransform.localScale.y;
		target.text = string.Empty;
	}

	public void FadeOutBar(bool fadeIn)
	{
		if (!(dialogueCanvas == null))
		{
			if (fadeCoroutine != null)
			{
				StopCoroutine(fadeCoroutine);
			}
			fadeCoroutine = StartCoroutine(FadeCanvas(fadeIn));
		}
	}

	private IEnumerator FadeCanvas(bool fadeIn)
	{
		float t = 0f;
		float from = dialogueCanvas.alpha;
		float to = (fadeIn ? 1f : 0f);
		while (t < 1f)
		{
			t += Time.deltaTime * Mathf.Max(0.01f, barFadeSpeed);
			dialogueCanvas.alpha = Mathf.Lerp(from, to, t);
			yield return null;
		}
		dialogueCanvas.alpha = to;
		if (!fadeIn)
		{
			dialogueCanvas.gameObject.SetActive(value: false);
			ClearLines();
		}
	}

	private void StartChirpLoop(float interval, string speaker, AudioSource src)
	{
		StopChirpLoop();
		chirpCoroutine = StartCoroutine(ChirpRoutine(interval, speaker, src));
	}

	private void StopChirpLoop()
	{
		if (chirpCoroutine != null)
		{
			StopCoroutine(chirpCoroutine);
			chirpCoroutine = null;
		}
	}

	private string GetCurrentLanguageCode()
	{
		if (!string.IsNullOrWhiteSpace(testLanguageCode))
		{
			return testLanguageCode;
		}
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

	public void SetTestLanguage(string languageCode)
	{
		testLanguageCode = languageCode;
	}

	public void ClearTestLanguage()
	{
		testLanguageCode = string.Empty;
	}

	private IEnumerator ChirpRoutine(float interval, string speaker, AudioSource src)
	{
		int chirpCount = 0;
		int nextPitchChange = Random.Range(3, 5);
		while (true)
		{
			yield return new WaitForSeconds(interval);
			AudioClip audioClip = GetChirp(speaker) ?? defaultChirp;
			if (!(audioClip == null))
			{
				if (chirpCount % nextPitchChange == 0)
				{
					src.pitch = Random.Range(0.85f, 1.15f);
					nextPitchChange = Random.Range(3, 5);
				}
				else
				{
					src.pitch = 1f;
				}
				src.PlayOneShot(audioClip);
				if (speakingHead != null)
				{
					float b = Mathf.Min(interval * 0.7f, audioClip.length / src.pitch);
					chirpMouthUntil = Time.time + Mathf.Min(0.09f, b);
				}
				chirpCount++;
			}
		}
	}

	private AudioClip GetChirp(string speaker)
	{
		foreach (ChirpData chirp in chirpList)
		{
			if (chirp.speakerName == speaker)
			{
				return chirp.chirpSound;
			}
		}
		Debug.LogWarning("[DialogueManager] No chirp for '" + speaker + "'");
		return null;
	}

	private UIThemeData GetThemeData(string speaker)
	{
		UIThemeData uIThemeData = Resources.Load<UIThemeData>("UIProfiles/Character/" + speaker);
		if (uIThemeData == null)
		{
			Debug.LogWarning("[DialogueManager] No UIThemeData at 'UIProfiles/Character/" + speaker + "'");
		}
		return uIThemeData;
	}
}
