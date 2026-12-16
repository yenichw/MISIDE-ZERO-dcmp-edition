using Klak.Math;
using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Filter/Float Filter")]
	public class FloatFilter : NodeBase
	{
		[SerializeField]
		private AnimationCurve _responseCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

		[SerializeField]
		private FloatInterpolator.Config _interpolator = FloatInterpolator.Config.Direct;

		[SerializeField]
		private float _amplitude = 1f;

		[SerializeField]
		private float _bias;

		[SerializeField]
		[Outlet]
		private FloatEvent _outputEvent = new FloatEvent();

		private float _inputValue;

		private FloatInterpolator _floatValue;

		[Inlet]
		public float input
		{
			set
			{
				if (base.enabled)
				{
					_inputValue = value;
					if (_interpolator.enabled)
					{
						_floatValue.targetValue = EvalResponse();
					}
					else
					{
						_outputEvent.Invoke(EvalResponse());
					}
				}
			}
		}

		private float EvalResponse()
		{
			return _responseCurve.Evaluate(_inputValue) * _amplitude + _bias;
		}

		private void Start()
		{
			_floatValue = new FloatInterpolator(EvalResponse(), _interpolator);
		}

		private void Update()
		{
			if (_interpolator.enabled)
			{
				_outputEvent.Invoke(_floatValue.Step());
			}
		}
	}
}
