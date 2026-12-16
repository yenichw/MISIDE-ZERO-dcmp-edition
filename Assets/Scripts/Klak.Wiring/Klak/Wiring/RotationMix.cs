using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Mixing/Rotation Mix")]
	public class RotationMix : NodeBase
	{
		[SerializeField]
		[Outlet]
		private QuaternionEvent _outputEvent = new QuaternionEvent();

		private Quaternion _inputValue;

		private Quaternion _modulationValue;

		[Inlet]
		public Quaternion input
		{
			set
			{
				if (base.enabled)
				{
					_inputValue = value;
					InvokeEvent();
				}
			}
		}

		[Inlet]
		public Quaternion modulation
		{
			set
			{
				if (base.enabled)
				{
					_modulationValue = value;
					InvokeEvent();
				}
			}
		}

		private void InvokeEvent()
		{
			_outputEvent.Invoke(_inputValue * _modulationValue);
		}
	}
}
