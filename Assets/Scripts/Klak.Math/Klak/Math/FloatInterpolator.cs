using System;
using UnityEngine;

namespace Klak.Math
{
	public struct FloatInterpolator
	{
		[Serializable]
		public class Config
		{
			public enum InterpolationType
			{
				Direct = 0,
				Exponential = 1,
				DampedSpring = 2
			}

			[SerializeField]
			private InterpolationType _interpolationType = InterpolationType.DampedSpring;

			[SerializeField]
			[Range(0.1f, 100f)]
			private float _interpolationSpeed = 10f;

			public InterpolationType interpolationType
			{
				get
				{
					return _interpolationType;
				}
				set
				{
					_interpolationType = value;
				}
			}

			public bool enabled => interpolationType != InterpolationType.Direct;

			public float interpolationSpeed
			{
				get
				{
					return _interpolationSpeed;
				}
				set
				{
					_interpolationSpeed = value;
				}
			}

			public static Config Direct => new Config(InterpolationType.Direct, 10f);

			public static Config Quick => new Config(InterpolationType.DampedSpring, 50f);

			public Config()
			{
			}

			public Config(InterpolationType type, float speed)
			{
				_interpolationType = type;
				_interpolationSpeed = speed;
			}
		}

		private float _velocity;

		public Config config { get; set; }

		public float currentValue { get; set; }

		public float targetValue { get; set; }

		public FloatInterpolator(float initialValue, Config config)
		{
			this.config = config;
			float num = (targetValue = initialValue);
			currentValue = num;
			_velocity = 0f;
		}

		public float Step(float targetValue)
		{
			this.targetValue = targetValue;
			return Step();
		}

		public float Step()
		{
			if (config.interpolationType == Config.InterpolationType.Exponential)
			{
				currentValue = ETween.Step(currentValue, targetValue, config.interpolationSpeed);
			}
			else if (config.interpolationType == Config.InterpolationType.DampedSpring)
			{
				currentValue = DTween.Step(currentValue, targetValue, ref _velocity, config.interpolationSpeed);
			}
			else
			{
				currentValue = targetValue;
			}
			return currentValue;
		}
	}
}
