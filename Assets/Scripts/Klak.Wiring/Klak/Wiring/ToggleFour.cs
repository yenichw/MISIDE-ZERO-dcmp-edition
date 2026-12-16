using Klak.Math;
using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Switching/Toggle Four")]
	public class ToggleFour : NodeBase
	{
		[SerializeField]
		[Range(2f, 4f)]
		private int _stateCount = 4;

		[SerializeField]
		private float _value1;

		[SerializeField]
		private float _value2 = 1f;

		[SerializeField]
		private float _value3 = 2f;

		[SerializeField]
		private float _value4 = 3f;

		[SerializeField]
		private FloatInterpolator.Config _interpolator;

		[SerializeField]
		private bool _sendOnStartUp;

		[SerializeField]
		[Outlet]
		private VoidEvent _state1Event = new VoidEvent();

		[SerializeField]
		[Outlet]
		private VoidEvent _state2Event = new VoidEvent();

		[SerializeField]
		[Outlet]
		private VoidEvent _state3Event = new VoidEvent();

		[SerializeField]
		[Outlet]
		private VoidEvent _state4Event = new VoidEvent();

		[SerializeField]
		[Outlet]
		private FloatEvent _valueEvent = new FloatEvent();

		private int _state;

		private FloatInterpolator _value;

		[Inlet]
		public float trigger
		{
			set
			{
				if (base.enabled)
				{
					_state = (_state + 1) % _stateCount;
					switch (_state)
					{
					case 0:
						_value.targetValue = _value1;
						_state1Event.Invoke();
						break;
					case 1:
						_value.targetValue = _value2;
						_state2Event.Invoke();
						break;
					case 2:
						_value.targetValue = _value3;
						_state3Event.Invoke();
						break;
					default:
						_value.targetValue = _value4;
						_state4Event.Invoke();
						break;
					}
				}
			}
		}

		private void Start()
		{
			_value = new FloatInterpolator(_value1, _interpolator);
			if (_sendOnStartUp)
			{
				_state1Event.Invoke();
			}
		}

		private void Update()
		{
			_valueEvent.Invoke(_value.Step());
		}
	}
}
