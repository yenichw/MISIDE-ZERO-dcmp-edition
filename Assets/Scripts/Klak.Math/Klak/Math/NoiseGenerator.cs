using UnityEngine;

namespace Klak.Math
{
	public struct NoiseGenerator
	{
		private const float _fbmNorm = 1.3333334f;

		private XXHash _hash1;

		private XXHash _hash2;

		private XXHash _hash3;

		private int _fractal;

		private float _frequency;

		private float _time;

		public int FractalLevel
		{
			get
			{
				return _fractal;
			}
			set
			{
				_fractal = value;
			}
		}

		public float Frequency
		{
			get
			{
				return _frequency;
			}
			set
			{
				_frequency = value;
			}
		}

		public NoiseGenerator(float frequency)
		{
			_hash1 = XXHash.RandomHash;
			_hash2 = XXHash.RandomHash;
			_hash3 = XXHash.RandomHash;
			_fractal = 2;
			_frequency = frequency;
			_time = 0f;
		}

		public NoiseGenerator(int seed, float frequency)
		{
			_hash1 = new XXHash(seed);
			_hash2 = new XXHash(seed ^ 0x1327495A);
			_hash3 = new XXHash(seed ^ 0x3CBE84F2);
			_fractal = 2;
			_frequency = frequency;
			_time = 0f;
		}

		public void Step()
		{
			_time += _frequency * Time.deltaTime;
		}

		public float Value01(int seed2)
		{
			float num = _hash1.Range(-100f, 100f, seed2);
			return Perlin.Fbm(_time + num, _fractal) * 1.3333334f * 0.5f + 0.5f;
		}

		public float Value(int seed2)
		{
			float num = _hash1.Range(-100f, 100f, seed2);
			return Perlin.Fbm(_time + num, _fractal) * 1.3333334f;
		}

		public Vector3 Vector(int seed2)
		{
			float num = _hash1.Range(-100f, 100f, seed2);
			float num2 = _hash2.Range(-100f, 100f, seed2);
			float num3 = _hash3.Range(-100f, 100f, seed2);
			return new Vector3(Perlin.Fbm(_time + num, _fractal) * 1.3333334f, Perlin.Fbm(_time + num2, _fractal) * 1.3333334f, Perlin.Fbm(_time + num3, _fractal) * 1.3333334f);
		}

		public Quaternion Rotation(int seed2, float angle)
		{
			float num = _hash1.Range(-100f, 100f, seed2);
			float num2 = _hash2.Range(-100f, 100f, seed2);
			float num3 = _hash3.Range(-100f, 100f, seed2);
			return Quaternion.Euler(Perlin.Fbm(_time + num, _fractal) * 1.3333334f * angle, Perlin.Fbm(_time + num2, _fractal) * 1.3333334f * angle, Perlin.Fbm(_time + num3, _fractal) * 1.3333334f * angle);
		}

		public Quaternion Rotation(int seed2, float rx, float ry, float rz)
		{
			float num = _hash1.Range(-100f, 100f, seed2);
			float num2 = _hash2.Range(-100f, 100f, seed2);
			float num3 = _hash3.Range(-100f, 100f, seed2);
			return Quaternion.Euler(Perlin.Fbm(_time + num, _fractal) * 1.3333334f * rx, Perlin.Fbm(_time + num2, _fractal) * 1.3333334f * ry, Perlin.Fbm(_time + num3, _fractal) * 1.3333334f * rz);
		}
	}
}
