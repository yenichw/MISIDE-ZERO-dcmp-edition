using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FootstepManager : MonoBehaviour
{
	[Header("If you're looking for StepTrigger, it's on the Animator!")]
	public string characterName;

	public List<ProfileMap> profileMappings;

	public bool isPlayer;

	private Dictionary<string, StepProfile> profileDict;

	private void Awake()
	{
		profileDict = profileMappings.ToDictionary((ProfileMap p) => characterName + p.surfaceName, (ProfileMap p) => p.profile);
	}

	public StepProfile GetProfile(string surfaceName)
	{
		string text = characterName + surfaceName;
		if (profileDict.TryGetValue(text, out var value))
		{
			return value;
		}
		if (profileDict.TryGetValue("Wood", out var value2))
		{
			Debug.Log("Manager: Returning Fallback: " + text);
			return value2;
		}
		Debug.LogWarning("No step profile found for " + characterName + surfaceName);
		return null;
	}
}
