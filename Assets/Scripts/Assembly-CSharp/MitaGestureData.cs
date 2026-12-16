using System;
using System.Collections.Generic;

[Serializable]
public class MitaGestureData
{
	public List<GestureDialoguePair> dialoguePairs;

	public List<GestureAnimationPair> animationPairs;

	public List<GestureEmotionPair> emotionPairs;
}
