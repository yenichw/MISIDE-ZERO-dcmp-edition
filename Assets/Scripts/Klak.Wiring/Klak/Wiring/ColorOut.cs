using System.Reflection;
using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Output/Generic/Color Out")]
	public class ColorOut : NodeBase
	{
		[SerializeField]
		private Component _target;

		[SerializeField]
		private string _propertyName;

		private PropertyInfo _propertyInfo;

		[Inlet]
		public Color input
		{
			set
			{
				if (base.enabled && !(_target == null) && !(_propertyInfo == null))
				{
					_propertyInfo.SetValue(_target, value, null);
				}
			}
		}

		private void OnEnable()
		{
			if (!(_target == null) && !string.IsNullOrEmpty(_propertyName))
			{
				_propertyInfo = _target.GetType().GetProperty(_propertyName);
			}
		}
	}
}
