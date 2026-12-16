using System.Reflection;
using UnityEngine;

public class UIEffect_Demo_PropertyControl : MonoBehaviour
{
	[SerializeField]
	private string m_PropertyName;

	[SerializeField]
	private Object[] m_Objects;

	public void ChangeValue(int value)
	{
		Object[] objects = m_Objects;
		foreach (Object obj in objects)
		{
			if ((bool)obj)
			{
				PropertyInfo property = obj.GetType().GetProperty(m_PropertyName);
				Debug.LogFormat("{0} {1} {2}", obj.GetType(), m_PropertyName, property);
				if (!(property == null))
				{
					property.SetValue(obj, value, new object[0]);
				}
			}
		}
	}
}
