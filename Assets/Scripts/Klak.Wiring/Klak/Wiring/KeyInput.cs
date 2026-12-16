using Klak.Math;
using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Input/Key Input")]
	public class KeyInput : NodeBase
	{
		[SerializeField]
		private KeyCode _keyCode = KeyCode.Space;

		[SerializeField]
		private float _offValue;

		[SerializeField]
		private float _onValue = 1f;

		[SerializeField]
		private FloatInterpolator.Config _interpolator;

		[SerializeField]
		[Outlet]
		private VoidEvent _keyDownEvent = new VoidEvent();

		[SerializeField]
		[Outlet]
		private VoidEvent _keyUpEvent = new VoidEvent();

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
			if (Input.GetKeyDown(_keyCode))
			{
				_keyDownEvent.Invoke();
				_floatValue.targetValue = _onValue;
			}
			else if (Input.GetKeyUp(_keyCode))
			{
				_keyUpEvent.Invoke();
				_floatValue.targetValue = _offValue;
			}
			_valueEvent.Invoke(_floatValue.Step());
		}
	}
}
