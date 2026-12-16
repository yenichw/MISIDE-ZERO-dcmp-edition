using UnityEngine;

namespace Klak.Math
{
	public struct DTweenVector2
	{
		public Vector2 position;

		public Vector2 velocity;

		public float omega;

		public DTweenVector2(Vector2 position, float omega)
		{
			this.position = position;
			velocity = Vector2.zero;
			this.omega = omega;
		}

		public void Step(Vector2 target)
		{
			position = DTween.Step(position, target, ref velocity, omega);
		}

		public static implicit operator Vector2(DTweenVector2 m)
		{
			return m.position;
		}
	}
}
