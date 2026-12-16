using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Switching/Threshold")]
	public class Threshold : NodeBase
	{
		private enum State
		{
			Dormant = 0,
			Enabled = 1,
			Disabled = 2
		}

		[SerializeField]
		private float _threshold = 0.01f;

		[SerializeField]
		private float _delayToOff;

		[SerializeField]
		[Outlet]
		private VoidEvent _onEvent = new VoidEvent();

		[SerializeField]
		[Outlet]
		private VoidEvent _offEvent = new VoidEvent();

		private State _currentState;

		private float _currentValue;

		private float _delayTimer;

		[Inlet]
		public float input
		{
			set
			{
				if (base.enabled)
				{
					_currentValue = value;
					if (_currentValue >= _threshold && _currentState != State.Enabled)
					{
						_onEvent.Invoke();
						_currentState = State.Enabled;
					}
				}
			}
		}

		private void Update()
		{
			if (_currentValue >= _threshold)
			{
				_delayTimer = 0f;
			}
			else if (_currentValue < _threshold && _currentState != State.Disabled)
			{
				_delayTimer += Time.deltaTime;
				if (_delayTimer >= _delayToOff)
				{
					_offEvent.Invoke();
					_currentState = State.Disabled;
				}
			}
		}
	}
}
