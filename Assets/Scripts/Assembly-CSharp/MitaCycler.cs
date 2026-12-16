using System;
using UnityEngine;

[Serializable]
public class MitaCycler
{
	public UIThemeData theme;

	public AudioClip music;

	public GameObject currentMita;

	public LocalizedUI name;

	public LocalizedUI number;

	public bool incomplete;
}
