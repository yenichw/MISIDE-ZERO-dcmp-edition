using System.Collections.Generic;
using UnityEngine;

public class RandomText : MonoBehaviour
{
	public List<LocalizedUI> texts;

	public List<LocalizedUI> altTexts;

	[SerializeField]
	private TextLocalizer localizer;

	private void Start()
	{
		if (!localizer)
		{
			localizer = GetComponent<TextLocalizer>();
		}
		if (localizer == null || Void.instance == null)
		{
			Debug.LogWarning("[RandomText] Missing TextLocalizer or Void instance.", this);
			return;
		}
		List<LocalizedUI> list = (Void.instance.alternate ? altTexts : texts);
		if (list == null || list.Count == 0)
		{
			Debug.LogWarning("[RandomText] No localized text entries are configured.", this);
			return;
		}
		int index = Random.Range(0, list.Count);
		localizer.textKey = list[index];
		localizer.ApplyLocale();
	}
}
