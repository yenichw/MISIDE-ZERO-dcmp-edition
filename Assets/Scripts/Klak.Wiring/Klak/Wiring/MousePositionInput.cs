using Klak.Math;
using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Input/Mouse Position Input")]
	public class MousePositionInput : NodeBase
	{
		[SerializeField]
		private FloatInterpolator.Config _interpolator;

		[SerializeField]
		[Outlet]
		private FloatEvent _xEvent = new FloatEvent();

		[SerializeField]
		[Outlet]
		private FloatEvent _yEvent = new FloatEvent();

		private FloatInterpolator _xValue;

		private FloatInterpolator _yValue;

		private void Start()
		{
			_xValue = new FloatInterpolator(0f, _interpolator);
			_yValue = new FloatInterpolator(0f, _interpolator);
		}

		private void Update()
		{
			Vector3 mousePosition = Input.mousePosition;
			_xValue.targetValue = mousePosition.x / (float)Screen.width;
			_yValue.targetValue = mousePosition.y / (float)Screen.height;
			_xEvent.Invoke(_xValue.Step());
			_yEvent.Invoke(_yValue.Step());
		}
	}
}
