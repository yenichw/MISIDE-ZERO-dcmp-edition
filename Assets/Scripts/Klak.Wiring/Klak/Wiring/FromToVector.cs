using Klak.Math;
using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Convertion/From To Vector")]
	public class FromToVector : NodeBase
	{
		[SerializeField]
		private Vector3 _fromVector = Vector3.zero;

		[SerializeField]
		private Vector3 _toVector = Vector3.up;

		[SerializeField]
		[Outlet]
		private Vector3Event _vectorEvent = new Vector3Event();

		[Inlet]
		public float parameter
		{
			set
			{
				if (base.enabled)
				{
					Vector3 arg = BasicMath.Lerp(_fromVector, _toVector, value);
					_vectorEvent.Invoke(arg);
				}
			}
		}
	}
}
