using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Input/Random Value")]
	public class RandomValue : NodeBase
	{
		[SerializeField]
		private float _minimum;

		[SerializeField]
		private float _maximum = 1f;

		[SerializeField]
		private bool _sendOnStartUp;

		[SerializeField]
		[Outlet]
		private FloatEvent _outputEvent = new FloatEvent();

		[Inlet]
		public void Bang()
		{
			if (base.enabled)
			{
				_outputEvent.Invoke(Random.Range(_minimum, _maximum));
			}
		}

		private void Start()
		{
			if (_sendOnStartUp)
			{
				Bang();
			}
		}
	}
}
