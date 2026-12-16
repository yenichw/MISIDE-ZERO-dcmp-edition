using Klak.Math;
using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Input/Noise")]
	public class Noise : NodeBase
	{
		[SerializeField]
		private float _frequency = 1f;

		[SerializeField]
		[Range(1f, 8f)]
		private int _octaves = 1;

		[SerializeField]
		private float _bias;

		[SerializeField]
		private float _amplitude = 1f;

		[SerializeField]
		[Outlet]
		private FloatEvent _outputEvent = new FloatEvent();

		private float _time;

		private void InvokeEvent(float noise)
		{
			_outputEvent.Invoke((noise + _bias) * _amplitude);
		}

		private void Start()
		{
			_time = Random.Range(-10000f, 0f);
		}

		private void Update()
		{
			_time += Time.deltaTime * _frequency;
			if (_octaves > 1)
			{
				InvokeEvent(Perlin.Fbm(_time, _octaves));
			}
			else
			{
				InvokeEvent(Perlin.Noise(_time));
			}
		}
	}
}
