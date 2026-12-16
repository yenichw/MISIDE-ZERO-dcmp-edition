using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Convertion/Euler Rotation")]
	public class EulerRotation : NodeBase
	{
		[SerializeField]
		[Outlet]
		private QuaternionEvent _rotationEvent = new QuaternionEvent();

		[Inlet]
		public Vector3 eulerAngles
		{
			set
			{
				if (base.enabled)
				{
					_rotationEvent.Invoke(Quaternion.Euler(value));
				}
			}
		}
	}
}
