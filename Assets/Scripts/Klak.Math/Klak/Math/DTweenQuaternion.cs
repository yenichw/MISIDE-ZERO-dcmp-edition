using UnityEngine;

namespace Klak.Math
{
	internal struct DTweenQuaternion
	{
		public Quaternion rotation;

		public Vector4 velocity;

		public float omega;

		public DTweenQuaternion(Quaternion rotation, float omega)
		{
			this.rotation = rotation;
			velocity = Vector4.zero;
			this.omega = omega;
		}

		public void Step(Quaternion target)
		{
			rotation = DTween.Step(rotation, target, ref velocity, omega);
		}

		public static implicit operator Quaternion(DTweenQuaternion m)
		{
			return m.rotation;
		}
	}
}
