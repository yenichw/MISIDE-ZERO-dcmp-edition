using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Output/Renderer/Material Float Out")]
	public class MaterialFloatOut : NodeBase
	{
		[SerializeField]
		private Renderer _target;

		[SerializeField]
		private string _propertyName;

		private int _propertyID = -1;

		[Inlet]
		public float floatInput
		{
			set
			{
				if (base.enabled && !(_target == null) && _propertyID >= 0)
				{
					_target.material.SetFloat(_propertyID, value);
				}
			}
		}

		private void OnEnable()
		{
			if (!string.IsNullOrEmpty(_propertyName))
			{
				_propertyID = Shader.PropertyToID(_propertyName);
			}
		}
	}
}
