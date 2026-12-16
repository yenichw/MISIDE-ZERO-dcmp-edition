using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ColorChangerUI : MonoBehaviour
{
	public Graphic graphic;

	public Color targetColor;

	public float duration;

	public bool multi;

	private void Awake()
	{
		if (graphic == null && !multi)
		{
			graphic = GetComponent<Graphic>();
		}
	}

	public void ChangeColor()
	{
		graphic.DOColor(targetColor, duration);
	}

	public void ChangeColors()
	{
		Graphic[] componentsInChildren = GetComponentsInChildren<Graphic>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].DOColor(targetColor, duration);
		}
	}
}
