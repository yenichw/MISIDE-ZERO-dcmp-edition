using System.Reflection;
using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Output/Component/Active Status Out")]
	public class ActiveStatusOut : NodeBase
	{
		[SerializeField]
		private Component _targetComponent;

		[SerializeField]
		private GameObject _targetGameObject;

		private PropertyInfo _propertyInfo;

		[Inlet]
		public void Enable()
		{
			if (base.enabled)
			{
				SetActive(flag: true);
			}
		}

		[Inlet]
		public void Disable()
		{
			if (base.enabled)
			{
				SetActive(flag: false);
			}
		}

		private void OnEnable()
		{
			if (_targetComponent != null)
			{
				_propertyInfo = _targetComponent.GetType().GetProperty("enabled");
			}
		}

		private void SetActive(bool flag)
		{
			if (_targetComponent != null && _propertyInfo != null)
			{
				_propertyInfo.SetValue(_targetComponent, flag, null);
			}
			if (_targetGameObject != null)
			{
				_targetGameObject.SetActive(flag);
			}
		}
	}
}
