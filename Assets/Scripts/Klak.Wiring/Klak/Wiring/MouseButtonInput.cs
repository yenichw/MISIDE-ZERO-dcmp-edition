using Klak.Math;
using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Input/Mouse Button Input")]
	public class MouseButtonInput : NodeBase
	{
		[SerializeField]
		private int _buttonIndex;

		[SerializeField]
		private float _offValue;

		[SerializeField]
		private float _onValue = 1f;

		[SerializeField]
		private FloatInterpolator.Config _interpolator;

		[SerializeField]
		[Outlet]
		private VoidEvent _buttonDownEvent = new VoidEvent();

		[SerializeField]
		[Outlet]
		private VoidEvent _buttonUpEvent = new VoidEvent();

		[SerializeField]
		[Outlet]
		private FloatEvent _valueEvent = new FloatEvent();

		private FloatInterpolator _floatValue;

		private void Start()
		{
			_floatValue = new FloatInterpolator(0f, _interpolator);
		}

		private void Update()
		{
			if (Input.GetMouseButtonDown(_buttonIndex))
			{
				_buttonDownEvent.Invoke();
				_floatValue.targetValue = _onValue;
			}
			else if (Input.GetMouseButtonUp(_buttonIndex))
			{
				_buttonUpEvent.Invoke();
				_floatValue.targetValue = _offValue;
			}
			_valueEvent.Invoke(_floatValue.Step());
		}
	}
}
