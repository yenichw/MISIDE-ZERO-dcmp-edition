using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "MiSide/UI Theme New")]
public class NewUIThemeData : ScriptableObject
{
	public string themeName;

	[Header("Color Bank")]
	public List<Color> themeColors = new List<Color>();
}
