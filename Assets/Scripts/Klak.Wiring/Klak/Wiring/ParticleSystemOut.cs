using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Output/Component/Particle System Out")]
	public class ParticleSystemOut : NodeBase
	{
		[SerializeField]
		private ParticleSystem _particleSystem;

		private ParticleSystem.EmissionModule _emission;

		[Inlet]
		public float rateOverDistance
		{
			set
			{
				if (base.enabled && !(_particleSystem == null))
				{
					_emission.rateOverDistance = new ParticleSystem.MinMaxCurve(value);
				}
			}
		}

		[Inlet]
		public float rateOverTime
		{
			set
			{
				if (base.enabled && !(_particleSystem == null))
				{
					_emission.rateOverTime = new ParticleSystem.MinMaxCurve(value);
				}
			}
		}

		[Inlet]
		public void Emit(float count)
		{
			_particleSystem.Emit((int)count);
		}

		private void Start()
		{
			_emission = _particleSystem.emission;
		}
	}
}
