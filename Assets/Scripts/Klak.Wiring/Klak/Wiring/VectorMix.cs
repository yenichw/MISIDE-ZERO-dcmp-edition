using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Mixing/Vector Mix")]
	public class VectorMix : NodeBase
	{
		public enum ModulationType
		{
			Off = 0,
			Add = 1,
			Subtract = 2,
			Multiply = 3,
			Cross = 4,
			Minimum = 5,
			Maximum = 6
		}

		[SerializeField]
		private ModulationType _modulationType = ModulationType.Add;

		[SerializeField]
		[Outlet]
		private Vector3Event _outputEvent = new Vector3Event();

		private Vector3 _inputValue;

		private Vector3 _modulationValue;

		[Inlet]
		public Vector3 input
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
		public Vector3 modulation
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

		private Vector3 MixValues()
		{
			return _modulationType switch
			{
				ModulationType.Add => _inputValue + _modulationValue, 
				ModulationType.Subtract => _inputValue - _modulationValue, 
				ModulationType.Multiply => Vector3.Scale(_inputValue, _modulationValue), 
				ModulationType.Cross => Vector3.Cross(_inputValue, _modulationValue), 
				ModulationType.Minimum => Vector3.Min(_inputValue, _modulationValue), 
				ModulationType.Maximum => Vector3.Max(_inputValue, _modulationValue), 
				_ => _inputValue, 
			};
		}
	}
}
