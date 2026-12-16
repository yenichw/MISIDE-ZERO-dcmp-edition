using Klak.Math;
using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Input/Axis Input")]
	public class AxisInput : NodeBase
	{
		[SerializeField]
		private string _axisName = "Horizontal";

		[SerializeField]
		private FloatInterpolator.Config _interpolator;

		[SerializeField]
		[Outlet]
		private FloatEvent _valueEvent = new FloatEvent();

		private FloatInterpolator _axisValue;

		private void Start()
		{
			_axisValue = new FloatInterpolator(0f, _interpolator);
		}

		private void Update()
		{
			_axisValue.targetValue = Input.GetAxis(_axisName);
			_valueEvent.Invoke(_axisValue.Step());
		}
	}
}
