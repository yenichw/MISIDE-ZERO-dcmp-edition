using UnityEngine;

namespace Klak.Math
{
	public static class ETween
	{
		public static float Step(float current, float target, float omega)
		{
			float t = Mathf.Exp((0f - omega) * Time.deltaTime);
			return Mathf.Lerp(target, current, t);
		}

		public static float StepAngle(float current, float target, float omega)
		{
			float num = Mathf.Exp((0f - omega) * Time.deltaTime);
			float num2 = Mathf.DeltaAngle(current, target);
			return target - num2 * num;
		}

		public static Vector3 Step(Vector3 current, Vector3 target, float omega)
		{
			float t = Mathf.Exp((0f - omega) * Time.deltaTime);
			return Vector3.Lerp(target, current, t);
		}

		public static Quaternion Step(Quaternion current, Quaternion target, float omega)
		{
			if (current == target)
			{
				return target;
			}
			float t = Mathf.Exp((0f - omega) * Time.deltaTime);
			return Quaternion.Lerp(target, current, t);
		}
	}
}
