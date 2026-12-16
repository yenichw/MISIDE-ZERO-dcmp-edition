using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Mixing/Float Mix")]
	public class FloatMix : NodeBase
	{
		public enum ModulationType
		{
			Off = 0,
			Add = 1,
			Subtract = 2,
			Multiply = 3,
			Divide = 4,
			Minimum = 5,
			Maximum = 6
		}

		[SerializeField]
		private ModulationType _modulationType = ModulationType.Add;

		[SerializeField]
		[Outlet]
		private FloatEvent _outputEvent = new FloatEvent();

		private float _inputValue;

		private float _modulationValue;

		[Inlet]
		public float input
		{
			set
			{
				if (base.enabled)
				{
					_inputValue = value;
					_outputEvent.Invoke(MixValues());
				}
			}
		}

		[Inlet]
		public float modulation
		{
			set
			{
				if (base.enabled)
				{
					_modulationValue = value;
					_outputEvent.Invoke(MixValues());
				}
			}
		}

		private float MixValues()
		{
			return _modulationType switch
			{
				ModulationType.Add => _inputValue + _modulationValue, 
				ModulationType.Subtract => _inputValue - _modulationValue, 
				ModulationType.Multiply => _inputValue * _modulationValue, 
				ModulationType.Divide => _inputValue / _modulationValue, 
				ModulationType.Minimum => Mathf.Min(_inputValue, _modulationValue), 
				ModulationType.Maximum => Mathf.Max(_inputValue, _modulationValue), 
				_ => _inputValue, 
			};
		}
	}
}
