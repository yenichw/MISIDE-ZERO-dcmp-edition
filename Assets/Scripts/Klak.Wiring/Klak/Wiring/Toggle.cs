using Klak.Math;
using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Switching/Toggle")]
	public class Toggle : NodeBase
	{
		[SerializeField]
		private float _offValue;

		[SerializeField]
		private float _onValue = 1f;

		[SerializeField]
		private FloatInterpolator.Config _interpolator;

		[SerializeField]
		private bool _sendOnStartUp;

		[SerializeField]
		[Outlet]
		private VoidEvent _offEvent = new VoidEvent();

		[SerializeField]
		[Outlet]
		private VoidEvent _onEvent = new VoidEvent();

		[SerializeField]
		[Outlet]
		private FloatEvent _valueEvent = new FloatEvent();

		private bool _state;

		private FloatInterpolator _value;

		[Inlet]
		public float trigger
		{
			set
			{
				if (base.enabled)
				{
					_state = !_state;
					if (_state)
					{
						_value.targetValue = _onValue;
						_onEvent.Invoke();
					}
					else
					{
						_value.targetValue = _offValue;
						_offEvent.Invoke();
					}
				}
			}
		}

		private void Start()
		{
			_value = new FloatInterpolator(_offValue, _interpolator);
			if (_sendOnStartUp)
			{
				_offEvent.Invoke();
			}
		}

		private void Update()
		{
			_valueEvent.Invoke(_value.Step());
		}
	}
}
