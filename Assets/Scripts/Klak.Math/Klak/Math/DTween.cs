using Klak.VectorMathExtension;
using UnityEngine;

namespace Klak.Math
{
	public struct DTween
	{
		public float position;

		public float velocity;

		public float omega;

		public static float Step(float current, float target, ref float velocity, float omega)
		{
			float deltaTime = Time.deltaTime;
			float num = velocity - (current - target) * (omega * omega * deltaTime);
			float num2 = 1f + omega * deltaTime;
			velocity = num / (num2 * num2);
			return current + velocity * deltaTime;
		}

		public static Vector2 Step(Vector2 current, Vector2 target, ref Vector2 velocity, float omega)
		{
			float deltaTime = Time.deltaTime;
			Vector2 vector = velocity - (current - target) * (omega * omega * deltaTime);
			float num = 1f + omega * deltaTime;
			velocity = vector / (num * num);
			return current + velocity * deltaTime;
		}

		public static Vector3 Step(Vector3 current, Vector3 target, ref Vector3 velocity, float omega)
		{
			float deltaTime = Time.deltaTime;
			Vector3 vector = velocity - (current - target) * (omega * omega * deltaTime);
			float num = 1f + omega * deltaTime;
			velocity = vector / (num * num);
			return current + velocity * deltaTime;
		}

		public static Vector4 Step(Vector4 current, Vector4 target, ref Vector4 velocity, float omega)
		{
			float deltaTime = Time.deltaTime;
			Vector4 vector = velocity - (current - target) * (omega * omega * deltaTime);
			float num = 1f + omega * deltaTime;
			velocity = vector / (num * num);
			return current + velocity * deltaTime;
		}

		public static Quaternion Step(Quaternion current, Quaternion target, ref Vector4 velocity, float omega)
		{
			Vector4 vector = current.ToVector4();
			Vector4 vector2 = target.ToVector4();
			if (Vector4.Dot(vector, vector2) < 0f)
			{
				vector2 = -vector2;
			}
			float deltaTime = Time.deltaTime;
			Vector4 vector3 = velocity - (vector - vector2) * (omega * omega * deltaTime);
			float num = 1f + omega * deltaTime;
			velocity = vector3 / (num * num);
			return (vector + velocity * deltaTime).ToNormalizedQuaternion();
		}

		public DTween(float position, float omega)
		{
			this.position = position;
			velocity = 0f;
			this.omega = omega;
		}

		public void Step(float target)
		{
			position = Step(position, target, ref velocity, omega);
		}

		public static implicit operator float(DTween m)
		{
			return m.position;
		}
	}
}
