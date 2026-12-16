using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIEffect_Demo_ColorControl : MonoBehaviour
{
	[Serializable]
	public class ColorEvent : UnityEvent<Color>
	{
	}

	[SerializeField]
	private Color m_Color;

	[SerializeField]
	private ColorEvent m_ColorEvent = new ColorEvent();

	private void Start()
	{
		Slider[] componentsInChildren = GetComponentsInChildren<Slider>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			int channel = i;
			if (channel == 0)
			{
				componentsInChildren[channel].value = m_Color.r;
			}
			else if (channel == 1)
			{
				componentsInChildren[channel].value = m_Color.g;
			}
			else if (channel == 2)
			{
				componentsInChildren[channel].value = m_Color.b;
			}
			else
			{
				componentsInChildren[channel].value = m_Color.a;
			}
			componentsInChildren[i].onValueChanged.AddListener((float value) =>
			{
				ChangeColor(channel, value);
			});
		}
	}

	private void ChangeColor(int channel, float value)
	{
		Color color = m_Color;
		switch (channel)
		{
		case 0:
			m_Color.r = value;
			break;
		case 1:
			m_Color.g = value;
			break;
		case 2:
			m_Color.b = value;
			break;
		default:
			m_Color.a = value;
			break;
		}
		if (color != m_Color)
		{
			m_ColorEvent.Invoke(m_Color);
		}
	}
}
