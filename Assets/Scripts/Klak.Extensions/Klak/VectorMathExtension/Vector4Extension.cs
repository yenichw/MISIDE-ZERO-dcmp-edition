using UnityEngine;

namespace Klak.VectorMathExtension
{
	public static class Vector4Extension
	{
		public static Quaternion ToQuaternion(this Vector4 v)
		{
			return new Quaternion(v.x, v.y, v.z, v.w);
		}

		public static Quaternion ToNormalizedQuaternion(this Vector4 v)
		{
			v = Vector4.Normalize(v);
			return new Quaternion(v.x, v.y, v.z, v.w);
		}
	}
}
