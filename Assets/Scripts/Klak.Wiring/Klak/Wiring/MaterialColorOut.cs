using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Output/Renderer/Material Color Out")]
	public class MaterialColorOut : NodeBase
	{
		[SerializeField]
		private Renderer _target;

		[SerializeField]
		private string _propertyName;

		private int _propertyID = -1;

		[Inlet]
		public Color colorInput
		{
			set
			{
				if (base.enabled && !(_target == null) && _propertyID >= 0)
				{
					_target.material.SetColor(_propertyID, value);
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
