using UnityEngine;

public class OpenLinkButton : MonoBehaviour
{
	public void OpenLink(string url)
	{
		if (!string.IsNullOrEmpty(url))
		{
			Application.OpenURL(url);
		}
		else
		{
			Debug.LogWarning("No URL set on " + base.gameObject.name + "!");
		}
	}
}
