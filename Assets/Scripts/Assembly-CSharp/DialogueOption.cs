using System;

[Serializable]
public class DialogueOption
{
	public LocalizedUI description;

	public DialogueTree tree;

	public bool disableAfter = true;
}
