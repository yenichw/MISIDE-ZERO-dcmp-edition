using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Mixing/Float Vector Mix")]
	public class FloatVectorMix : NodeBase
	{
		[SerializeField]
		[Outlet]
		private Vector3Event _outputEvent = new Vector3Event();

		private float _floatValue;

		private Vector3 _vectorValue;

		[Inlet]
		public float floatInput
		{
			set
			{
				if (base.enabled)
				{
					_floatValue = value;
					InvokeEvent();
				}
			}
		}

		[Inlet]
		public Vector3 vectorInput
		{
			set
			{
				if (base.enabled)
				{
					_vectorValue = value;
					InvokeEvent();
				}
			}
		}

		private void InvokeEvent()
		{
			_outputEvent.Invoke(_floatValue * _vectorValue);
		}
	}
}
