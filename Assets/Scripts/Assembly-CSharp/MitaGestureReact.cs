using System.Collections.Generic;
using UnityEngine;

public class MitaGestureReact : MonoBehaviour
{
	public MitaGestureData gestureData;

	private MitaLifeManager manager;

	private Dictionary<string, DialogueTree> dialogues = new Dictionary<string, DialogueTree>();

	private Dictionary<string, AnimationClip> animations = new Dictionary<string, AnimationClip>();

	private Dictionary<string, string> emotions = new Dictionary<string, string>();

	private void Start()
	{
		manager = GetComponent<MitaLifeManager>();
		foreach (GestureDialoguePair dialoguePair in gestureData.dialoguePairs)
		{
			dialogues[dialoguePair.gesture] = dialoguePair.dialogue;
		}
		foreach (GestureAnimationPair animationPair in gestureData.animationPairs)
		{
			animations[animationPair.gesture] = animationPair.animation;
		}
		foreach (GestureEmotionPair emotionPair in gestureData.emotionPairs)
		{
			emotions[emotionPair.gesture] = emotionPair.emotion;
		}
	}

	public void ReactToGesture(string gesture)
	{
		if ((dialogues.Count != 0 || animations.Count != 0 || emotions.Count != 0) && manager.GetMitaState() == MitaState.Idle && !manager.lifePaused)
		{
			if (dialogues.Count != 0 && dialogues.TryGetValue(gesture, out var value))
			{
				value.StartDialogue();
			}
			if (emotions.Count != 0 && emotions.TryGetValue(gesture, out var value2))
			{
				manager.expressions.PlayExpressionForSeconds(value2, 4f);
			}
			if (animations.Count != 0 && animations.TryGetValue(gesture, out var value3))
			{
				manager.animLife.animFunctions.PlayClip(value3, "Gesture", "Gesture");
				manager.animLife.animFunctions.animator.SetTrigger("Gesture");
			}
			if (!dialogues.ContainsKey(gesture) && !animations.ContainsKey(gesture) && !emotions.ContainsKey(gesture))
			{
				Debug.LogWarning("Nothing assigned for gesture: " + gesture);
			}
		}
	}
}
