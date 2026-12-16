using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Convertion/Axis Rotation")]
	public class AxisRotation : NodeBase
	{
		[SerializeField]
		private Vector3 _rotationAxis = Vector3.up;

		[SerializeField]
		private float _angleMultiplier = 90f;

		[SerializeField]
		[Outlet]
		private QuaternionEvent _rotationEvent = new QuaternionEvent();

		[Inlet]
		public float angle
		{
			set
			{
				if (base.enabled)
				{
					Quaternion arg = Quaternion.AngleAxis(value * _angleMultiplier, _rotationAxis);
					_rotationEvent.Invoke(arg);
				}
			}
		}
	}
}
