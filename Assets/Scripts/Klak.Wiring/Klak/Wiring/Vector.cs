using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Convertion/Vector")]
	public class Vector : NodeBase
	{
		[SerializeField]
		private Vector3 _baseVector = Vector3.up;

		[SerializeField]
		[Outlet]
		private Vector3Event _vectorEvent = new Vector3Event();

		[Inlet]
		public float scale
		{
			set
			{
				if (base.enabled)
				{
					_vectorEvent.Invoke(_baseVector * value);
				}
			}
		}
	}
}
