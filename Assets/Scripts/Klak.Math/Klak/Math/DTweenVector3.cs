using UnityEngine;

namespace Klak.Math
{
	internal struct DTweenVector3
	{
		public Vector3 position;

		public Vector3 velocity;

		public float omega;

		public DTweenVector3(Vector3 position, float omega)
		{
			this.position = position;
			velocity = Vector3.zero;
			this.omega = omega;
		}

		public void Step(Vector3 target)
		{
			position = DTween.Step(position, target, ref velocity, omega);
		}

		public static implicit operator Vector3(DTweenVector3 m)
		{
			return m.position;
		}
	}
}
