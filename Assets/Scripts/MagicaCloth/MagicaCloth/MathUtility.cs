using System;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace MagicaCloth
{
	public static class MathUtility
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float Clamp1(float a)
		{
			return math.clamp(a, -1f, 1f);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float Clamp01(float a)
		{
			return math.clamp(a, 0f, 1f);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float3 Project(float3 v, float3 n)
		{
			return math.dot(v, n) * n;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float Angle(float3 v1, float3 v2)
		{
			float num = math.length(v1);
			float num2 = math.length(v2);
			return math.acos(Clamp1(math.dot(v1, v2) / (num * num2)));
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float3 ClampVector(float3 v, float minlength, float maxlength)
		{
			float num = math.length(v);
			if (num > 1E-06f)
			{
				if (num > maxlength)
				{
					v *= maxlength / num;
				}
				else if (num < minlength)
				{
					v *= minlength / num;
				}
			}
			return v;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float3 ClampVector(float3 v, float maxlength)
		{
			float num = math.length(v);
			if (num > 1E-06f && num > maxlength)
			{
				v *= maxlength / num;
			}
			return v;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float3 ClampDistance(float3 from, float3 to, float maxlength)
		{
			float num = math.distance(from, to);
			if (num <= maxlength)
			{
				return to;
			}
			float s = maxlength / num;
			return math.lerp(from, to, s);
		}

		public static bool ClampAngle(float3 dir, float3 basedir, float maxAngle, out float3 outdir)
		{
			float3 x = math.normalize(dir);
			float3 y = math.normalize(basedir);
			float num = Clamp1(math.dot(x, y));
			float num2 = math.acos(num);
			if (num2 <= maxAngle)
			{
				outdir = dir;
				return false;
			}
			float num3 = (num2 - maxAngle) / num2;
			float3 x2 = math.cross(x, y);
			if (math.abs(1f + num) < 1E-06f)
			{
				num2 = MathF.PI;
				x2 = ((!(x.x > x.y) || !(x.x > x.z)) ? math.cross(x, new float3(1f, 0f, 0f)) : math.cross(x, new float3(0f, 1f, 0f)));
			}
			else if (math.abs(1f - num) < 1E-06f)
			{
				outdir = dir;
				return false;
			}
			quaternion q = quaternion.AxisAngle(math.normalize(x2), num2 * num3);
			outdir = math.mul(q, dir);
			return true;
		}

		public static quaternion FromToRotation(float3 from, float3 to, float t = 1f)
		{
			float3 x = math.normalize(from);
			float3 y = math.normalize(to);
			float num = Clamp1(math.dot(x, y));
			float num2 = math.acos(num);
			float3 x2 = math.cross(x, y);
			if (math.abs(1f + num) < 1E-06f)
			{
				num2 = MathF.PI;
				x2 = ((!(x.x > x.y) || !(x.x > x.z)) ? math.cross(x, new float3(1f, 0f, 0f)) : math.cross(x, new float3(0f, 1f, 0f)));
			}
			else if (math.abs(1f - num) < 1E-06f)
			{
				return quaternion.identity;
			}
			return quaternion.AxisAngle(math.normalize(x2), num2 * t);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static quaternion FromToRotation(quaternion from, quaternion to)
		{
			return math.mul(to, math.inverse(from));
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float Angle(quaternion a, quaternion b)
		{
			float num = math.acos(Clamp1(math.dot(a, b))) * 2f;
			if (!(num > MathF.PI))
			{
				return num;
			}
			return MathF.PI * 2f - num;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static quaternion ClampAngle(quaternion from, quaternion to, float maxAngle)
		{
			float num = Angle(from, to);
			if (num <= maxAngle)
			{
				return to;
			}
			float t = maxAngle / num;
			return math.slerp(from, to, t);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float3 AxisToEuler(float3 axis)
		{
			float y = math.atan2(axis.x, axis.z);
			return new float3(math.atan2(0f - axis.y, math.length(axis - new float3(0f, axis.y, 0f))), y, 0f);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static quaternion AxisQuaternion(float3 dir)
		{
			return quaternion.Euler(AxisToEuler(dir));
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float ClosestPtPointSegmentRatio(float3 c, float3 a, float3 b)
		{
			float3 float5 = b - a;
			return math.saturate(math.dot(c - a, float5) / math.dot(float5, float5));
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float ClosestPtPointSegmentRatioNoClamp(float3 c, float3 a, float3 b)
		{
			float3 float5 = b - a;
			return math.dot(c - a, float5) / math.dot(float5, float5);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float3 ClosestPtPointSegment(float3 c, float3 a, float3 b)
		{
			float3 float5 = b - a;
			float x = math.dot(c - a, float5) / math.dot(float5, float5);
			x = math.saturate(x);
			return a + x * float5;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float3 ClosestPtPointSegmentNoClamp(float3 c, float3 a, float3 b)
		{
			float3 float5 = b - a;
			float num = math.dot(c - a, float5) / math.dot(float5, float5);
			return a + num * float5;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IntersectPointPlane(float3 planePos, float3 planeDir, float3 pos, out float3 outpos)
		{
			float3 float5 = pos - planePos;
			if (math.dot(planeDir, float5) < 0f)
			{
				float3 float6 = Project(float5, planeDir);
				outpos = pos - float6;
				return true;
			}
			outpos = pos;
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float IntersectPointPlaneDist(float3 planePos, float3 planeDir, float3 pos, out float3 outPos)
		{
			float3 float5 = pos - planePos;
			float3 float6 = Project(float5, planeDir);
			float num = math.length(float6);
			if (math.dot(planeDir, float5) < 0f)
			{
				outPos = pos - float6;
				return 0f - num;
			}
			outPos = pos;
			return num;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IntersectSegmentPlane(float3 a, float3 b, float3 p, float3 pn, out float3 opos)
		{
			float3 float5 = b - a;
			float num = (math.dot(pn, p) - math.dot(pn, a)) / math.dot(pn, float5);
			if (num >= 0f && num <= 1f)
			{
				opos = a + num * float5;
				return true;
			}
			opos = 0;
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IntersectPointSphere(float3 sc, float sr, float3 pos, out float3 outPos)
		{
			float3 x = pos - sc;
			float num = math.length(x);
			if (num < sr && num > 1E-05f)
			{
				outPos = pos + math.normalize(x) * (sr - num);
				return true;
			}
			outPos = pos;
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IntersectPointSphere(float3 p, float3 sc, float sr)
		{
			return math.lengthsq(p - sc) <= sr * sr;
		}

		public static bool IntersectRaySphere(float3 p, float3 d, float3 sc, float sr, out float3 q, out float t)
		{
			q = 0;
			t = 0f;
			float3 obj = p - sc;
			float num = math.dot(obj, d);
			float num2 = math.dot(obj, obj) - sr * sr;
			if (num2 > 0f && num > 0f)
			{
				return false;
			}
			float num3 = num * num - num2;
			if (num3 < 0f)
			{
				return false;
			}
			t = 0f - num - math.sqrt(num3);
			if (t < 0f)
			{
				t = 0f;
			}
			q = p + t * d;
			return true;
		}

		public static bool IntersectLineSphare(float3 a, float3 b, float3 sc, float sr, out float3 q)
		{
			float3 x = b - a;
			float num = math.length(x);
			if (num == 0f)
			{
				q = a;
				return IntersectPointSphere(a, sc, sr);
			}
			float3 d = math.normalize(x);
			if (IntersectRaySphere(a, d, sc, sr, out q, out var _) && math.distance(a, q) < num)
			{
				return true;
			}
			return false;
		}

		public static bool IntersectRayCone(float3 o, float3 d, float3 c, float3 v, float cost, out float t, out float3 p)
		{
			p = 0;
			t = 0f;
			float num = cost * cost;
			float num2 = math.dot(d, v);
			float num3 = num2 * num2 - num;
			float3 float5 = c - o;
			float num4 = math.dot(float5, v);
			float num5 = 2f * (num2 * num4 - math.dot(d, float5 * num));
			float num6 = num4 * num4 - math.dot(float5, float5 * num);
			float num7 = num5 * num5 - 4f * num3 * num6;
			if (num7 < 0f)
			{
				return false;
			}
			if (num7 == 0f)
			{
				t = (0f - num5) / (2f * num3);
				t = 0f - t;
				p = o + d * t;
				float num8 = math.dot(v, p - c);
				if (t < 0f || num8 < 0f)
				{
					return false;
				}
			}
			else
			{
				float num9 = math.sqrt(num7);
				float num10 = (0f - num5 - num9) / (2f * num3);
				float num11 = (0f - num5 + num9) / (2f * num3);
				num10 = 0f - num10;
				num11 = 0f - num11;
				float3 float6 = o + d * num10;
				float3 float7 = o + d * num11;
				float num12 = math.dot(v, float6 - c);
				float num13 = math.dot(v, float7 - c);
				bool flag = num10 >= 0f && num12 >= 0f;
				bool flag2 = num11 >= 0f && num13 >= 0f;
				if (flag & flag2)
				{
					if (num10 < num11)
					{
						t = num10;
						p = float6;
					}
					else
					{
						t = num11;
						p = float7;
					}
				}
				else if (flag)
				{
					t = num10;
					p = float6;
				}
				else
				{
					if (!flag2)
					{
						return false;
					}
					t = num11;
					p = float7;
				}
			}
			return true;
		}

		public static bool IntersectLineConeSurface(float3 a, float3 b, float3 d, float dlen, float3 c, float3 v, float cost, float3 c1, float3 c2, out float3 p)
		{
			p = 0;
			if (!IntersectRayCone(a, d, c, v, cost, out var t, out p))
			{
				return false;
			}
			if (t > dlen)
			{
				return false;
			}
			float3 float5 = c2 - c1;
			float num = math.dot(p - c1, float5) / math.dot(float5, float5);
			if (num < 0f || num > 1f)
			{
				return false;
			}
			return true;
		}

		public static bool IntersectLineCylinderSurface(float3 sa, float3 sb, float3 p, float3 q, float r, out float t)
		{
			t = 0f;
			float3 float5 = q - p;
			float3 float6 = sa - p;
			float3 float7 = sb - sa;
			float num = math.dot(float6, float5);
			float num2 = math.dot(float7, float5);
			float num3 = math.dot(float5, float5);
			if (num < 0f && num + num2 < 0f)
			{
				return false;
			}
			if (num > num3 && num + num2 > num3)
			{
				return false;
			}
			float num4 = math.dot(float7, float7);
			float num5 = math.dot(float6, float7);
			float num6 = num3 * num4 - num2 * num2;
			float num7 = math.dot(float6, float6) - r * r;
			float num8 = num3 * num7 - num * num;
			if (math.abs(num6) < 1E-06f)
			{
				return false;
			}
			float num9 = num3 * num5 - num2 * num;
			float num10 = num9 * num9 - num6 * num8;
			if (num10 < 0f)
			{
				return false;
			}
			t = (0f - num9 - math.sqrt(num10)) / num6;
			if (t < 0f || t > 1f)
			{
				return false;
			}
			if (num + t * num2 < 0f)
			{
				if (num2 <= 0f)
				{
					return false;
				}
				t = (0f - num) / num2;
				return num7 + 2f * t * (num5 + t * num4) <= 0f;
			}
			if (num + t * num2 > num3)
			{
				if (num2 >= 0f)
				{
					return false;
				}
				t = (num3 - num) / num2;
				return num7 + num3 - 2f * num + t * (2f * (num5 - num2) + t * num4) <= 0f;
			}
			return true;
		}

		public static bool IntersectLineCylinderSurface(float3 a, float3 b, float3 c1, float3 c2, float r1, float r2, out float3 p)
		{
			p = 0;
			if (math.abs(1f - r1 / r2) > 0.001f)
			{
				float3 float5 = b - a;
				float num = math.length(float5);
				float5 /= num;
				float num2 = math.distance(c1, c2);
				float num3 = 0f;
				float num4 = 0f;
				float num5 = 0f;
				float3 float6;
				float3 c3;
				float num6;
				float num7;
				if (r1 < r2)
				{
					float6 = c2 - c1;
					float6 /= num2;
					num3 = r2 - r1;
					num4 = r1 / (num3 / num2);
					c3 = c1 - float6 * num4;
					num6 = num2 + num4;
					num7 = r2;
				}
				else
				{
					float6 = c1 - c2;
					float6 /= num2;
					num3 = r1 - r2;
					num4 = r2 / (num3 / num2);
					c3 = c2 - float6 * num4;
					num6 = num2 + num4;
					num7 = r1;
				}
				float num8 = math.sqrt(num6 * num6 + num7 * num7);
				num5 = num6 / num8;
				return IntersectLineConeSurface(a, b, float5, num, c3, float6, num5, c1, c2, out p);
			}
			if (IntersectLineCylinderSurface(a, b, c1, c2, r1, out var t))
			{
				p = math.lerp(a, b, t);
				return true;
			}
			return false;
		}

		public static bool IntersectLineCapsule(float3 a, float3 b, float3 c1, float3 c2, float r1, float r2, out float3 p)
		{
			p = a;
			float s = ClosestPtPointSegmentRatio(a, c1, c2);
			float num = math.distance(a, math.lerp(c1, c2, s));
			float num2 = math.lerp(r1, r2, s);
			if (num <= num2)
			{
				return true;
			}
			float3 x = c2 - c1;
			if (IntersectLineSphare(a, b, c1, r1, out p) && math.dot(x, p - c1) <= 0f)
			{
				return true;
			}
			if (IntersectLineSphare(a, b, c2, r2, out p) && math.dot(x, p - c2) >= 0f)
			{
				return true;
			}
			return IntersectLineCylinderSurface(a, b, c1, c2, r1, r2, out p);
		}

		public static bool IntersectTrianglePointDistance(float3 p, float3 p0, float3 p1, float3 p2, float restDist, float compressionStiffness, float stretchStiffness, out float3 corr, out float3 corr0, out float3 corr1, out float3 corr2)
		{
			corr = 0;
			corr0 = 0;
			corr1 = 0;
			corr2 = 0;
			float num = 1f / 3f;
			float num2 = num;
			float num3 = num;
			float3 float5 = p1 - p0;
			float3 float6 = p2 - p0;
			float3 x = p - p0;
			float num4 = math.dot(float5, float5);
			float num5 = math.dot(float6, float5);
			float num6 = math.dot(x, float5);
			float num7 = num5;
			float num8 = math.dot(float6, float6);
			float num9 = math.dot(x, float6);
			float num10 = num4 * num8 - num5 * num7;
			if (num10 != 0f)
			{
				float num11 = (num6 * num8 - num5 * num9) / num10;
				float num12 = (num4 * num9 - num6 * num7) / num10;
				num = 1f - num11 - num12;
				num2 = num11;
				num3 = num12;
				if (num < 0f)
				{
					float3 float7 = p2 - p1;
					float num13 = math.dot(float7, float7);
					num12 = ((num13 == 0f) ? 0.5f : (math.dot(float7, p - p1) / num13));
					if (num12 < 0f)
					{
						num12 = 0f;
					}
					if (num12 > 1f)
					{
						num12 = 1f;
					}
					num = 0f;
					num2 = 1f - num12;
					num3 = num12;
				}
				else if (num2 < 0f)
				{
					float3 float8 = p0 - p2;
					float num14 = math.dot(float8, float8);
					num12 = ((num14 == 0f) ? 0.5f : (math.dot(float8, p - p2) / num14));
					if (num12 < 0f)
					{
						num12 = 0f;
					}
					if (num12 > 1f)
					{
						num12 = 1f;
					}
					num2 = 0f;
					num3 = 1f - num12;
					num = num12;
				}
				else if (num3 < 0f)
				{
					float3 float9 = p1 - p0;
					float num15 = math.dot(float9, float9);
					num12 = ((num15 == 0f) ? 0.5f : (math.dot(float9, p - p0) / num15));
					if (num12 < 0f)
					{
						num12 = 0f;
					}
					if (num12 > 1f)
					{
						num12 = 1f;
					}
					num3 = 0f;
					num = 1f - num12;
					num2 = num12;
				}
			}
			float3 float10 = p0 * num + p1 * num2 + p2 * num3;
			float3 x2 = p - float10;
			float num16 = math.length(x2);
			if (num16 > restDist)
			{
				return false;
			}
			x2 = math.normalize(x2);
			float num17 = num16 - restDist;
			float3 float11 = x2;
			float3 float12 = -x2 * num;
			float3 float13 = -x2 * num2;
			float3 float14 = -x2 * num3;
			float num18 = 1f + num * num + num2 * num2 + num3 * num3;
			if (num18 == 0f)
			{
				return false;
			}
			num18 = num17 / num18;
			num18 = ((!(num17 < 0f)) ? (num18 * stretchStiffness) : (num18 * compressionStiffness));
			if (num18 == 0f)
			{
				return false;
			}
			corr = (0f - num18) * float11;
			corr0 = (0f - num18) * float12;
			corr1 = (0f - num18) * float13;
			corr2 = (0f - num18) * float14;
			return true;
		}

		public static bool IntersectTrianglePointDistanceSide(float3 p, float3 p0, float3 p1, float3 p2, float restDist, float compressionStiffness, float stretchStiffness, float side, out float3 corr, out float3 corr0, out float3 corr1, out float3 corr2)
		{
			corr = 0;
			corr0 = 0;
			corr1 = 0;
			corr2 = 0;
			float num = 1f / 3f;
			float num2 = num;
			float num3 = num;
			float3 float5 = p1 - p0;
			float3 float6 = p2 - p0;
			float3 x = p - p0;
			float num4 = math.dot(float5, float5);
			float num5 = math.dot(float6, float5);
			float num6 = math.dot(x, float5);
			float num7 = num5;
			float num8 = math.dot(float6, float6);
			float num9 = math.dot(x, float6);
			float num10 = num4 * num8 - num5 * num7;
			if (num10 != 0f)
			{
				float num11 = (num6 * num8 - num5 * num9) / num10;
				float num12 = (num4 * num9 - num6 * num7) / num10;
				num = 1f - num11 - num12;
				num2 = num11;
				num3 = num12;
				if (num < 0f)
				{
					float3 float7 = p2 - p1;
					float num13 = math.dot(float7, float7);
					num12 = ((num13 == 0f) ? 0.5f : (math.dot(float7, p - p1) / num13));
					if (num12 < 0f)
					{
						num12 = 0f;
					}
					if (num12 > 1f)
					{
						num12 = 1f;
					}
					num = 0f;
					num2 = 1f - num12;
					num3 = num12;
				}
				else if (num2 < 0f)
				{
					float3 float8 = p0 - p2;
					float num14 = math.dot(float8, float8);
					num12 = ((num14 == 0f) ? 0.5f : (math.dot(float8, p - p2) / num14));
					if (num12 < 0f)
					{
						num12 = 0f;
					}
					if (num12 > 1f)
					{
						num12 = 1f;
					}
					num2 = 0f;
					num3 = 1f - num12;
					num = num12;
				}
				else if (num3 < 0f)
				{
					float3 float9 = p1 - p0;
					float num15 = math.dot(float9, float9);
					num12 = ((num15 == 0f) ? 0.5f : (math.dot(float9, p - p0) / num15));
					if (num12 < 0f)
					{
						num12 = 0f;
					}
					if (num12 > 1f)
					{
						num12 = 1f;
					}
					num3 = 0f;
					num = 1f - num12;
					num2 = num12;
				}
			}
			float3 float10 = p0 * num + p1 * num2 + p2 * num3;
			float3 float11 = p - float10;
			float num16 = math.length(float11);
			if (num16 > restDist)
			{
				return false;
			}
			float3 x2 = math.cross(float5, float6) * side;
			float num17 = num16 - restDist;
			if (math.dot(x2, float11) < 0f)
			{
				float11 = -float11;
			}
			float11 = math.normalize(float11);
			float3 float12 = float11;
			float3 float13 = -float11 * num;
			float3 float14 = -float11 * num2;
			float3 float15 = -float11 * num3;
			float num18 = 1f + num * num + num2 * num2 + num3 * num3;
			if (num18 == 0f)
			{
				return false;
			}
			num18 = num17 / num18;
			num18 = ((!(num17 < 0f)) ? (num18 * stretchStiffness) : (num18 * compressionStiffness));
			if (num18 == 0f)
			{
				return false;
			}
			corr = (0f - num18) * float12;
			corr0 = (0f - num18) * float13;
			corr1 = (0f - num18) * float14;
			corr2 = (0f - num18) * float15;
			return true;
		}

		public static bool IntersectTrianglePointDistanceSide2(float3 p, float3 p0, float3 p1, float3 p2, float radius, float restDist, float compressionStiffness, float stretchStiffness, float side, out float3 corr, out float3 corr0, out float3 corr1, out float3 corr2)
		{
			corr = 0;
			corr0 = 0;
			corr1 = 0;
			corr2 = 0;
			float num = 1f / 3f;
			float num2 = num;
			float num3 = num;
			float3 float5 = p1 - p0;
			float3 float6 = p2 - p0;
			float3 x = p - p0;
			float num4 = math.dot(float5, float5);
			float num5 = math.dot(float6, float5);
			float num6 = math.dot(x, float5);
			float num7 = num5;
			float num8 = math.dot(float6, float6);
			float num9 = math.dot(x, float6);
			float num10 = num4 * num8 - num5 * num7;
			if (num10 != 0f)
			{
				float num11 = (num6 * num8 - num5 * num9) / num10;
				float num12 = (num4 * num9 - num6 * num7) / num10;
				num = 1f - num11 - num12;
				num2 = num11;
				num3 = num12;
				if (num < 0f)
				{
					float3 float7 = p2 - p1;
					float num13 = math.dot(float7, float7);
					num12 = ((num13 == 0f) ? 0.5f : (math.dot(float7, p - p1) / num13));
					if (num12 < 0f)
					{
						num12 = 0f;
					}
					if (num12 > 1f)
					{
						num12 = 1f;
					}
					num = 0f;
					num2 = 1f - num12;
					num3 = num12;
				}
				else if (num2 < 0f)
				{
					float3 float8 = p0 - p2;
					float num14 = math.dot(float8, float8);
					num12 = ((num14 == 0f) ? 0.5f : (math.dot(float8, p - p2) / num14));
					if (num12 < 0f)
					{
						num12 = 0f;
					}
					if (num12 > 1f)
					{
						num12 = 1f;
					}
					num2 = 0f;
					num3 = 1f - num12;
					num = num12;
				}
				else if (num3 < 0f)
				{
					float3 float9 = p1 - p0;
					float num15 = math.dot(float9, float9);
					num12 = ((num15 == 0f) ? 0.5f : (math.dot(float9, p - p0) / num15));
					if (num12 < 0f)
					{
						num12 = 0f;
					}
					if (num12 > 1f)
					{
						num12 = 1f;
					}
					num3 = 0f;
					num = 1f - num12;
					num2 = num12;
				}
			}
			float3 float10 = p0 * num + p1 * num2 + p2 * num3;
			float3 x2 = p - float10;
			float num16 = math.length(x2);
			if (num16 > restDist)
			{
				return false;
			}
			_ = math.cross(float5, float6) * side;
			float num17 = num16 - restDist;
			x2 = math.normalize(x2);
			float3 float11 = x2;
			float3 float12 = -x2 * num;
			float3 float13 = -x2 * num2;
			float3 float14 = -x2 * num3;
			float num18 = 1f + num * num + num2 * num2 + num3 * num3;
			if (num18 == 0f)
			{
				return false;
			}
			num18 = num17 / num18;
			num18 = ((!(num17 < 0f)) ? (num18 * stretchStiffness) : (num18 * compressionStiffness));
			if (num18 == 0f)
			{
				return false;
			}
			corr = (0f - num18) * float11;
			corr0 = (0f - num18) * float12;
			corr1 = (0f - num18) * float13;
			corr2 = (0f - num18) * float14;
			return true;
		}

		public static float DistanceTrianglePoint(float3 p, float3 p0, float3 p1, float3 p2)
		{
			float num = 1f / 3f;
			float num2 = num;
			float num3 = num;
			float3 float5 = p1 - p0;
			float3 float6 = p2 - p0;
			float3 x = p - p0;
			float num4 = math.dot(float5, float5);
			float num5 = math.dot(float6, float5);
			float num6 = math.dot(x, float5);
			float num7 = num5;
			float num8 = math.dot(float6, float6);
			float num9 = math.dot(x, float6);
			float num10 = num4 * num8 - num5 * num7;
			if (num10 != 0f)
			{
				float num11 = (num6 * num8 - num5 * num9) / num10;
				float num12 = (num4 * num9 - num6 * num7) / num10;
				num = 1f - num11 - num12;
				num2 = num11;
				num3 = num12;
				if (num < 0f)
				{
					float3 float7 = p2 - p1;
					float num13 = math.dot(float7, float7);
					num12 = ((num13 == 0f) ? 0.5f : (math.dot(float7, p - p1) / num13));
					if (num12 < 0f)
					{
						num12 = 0f;
					}
					if (num12 > 1f)
					{
						num12 = 1f;
					}
					num = 0f;
					num2 = 1f - num12;
					num3 = num12;
				}
				else if (num2 < 0f)
				{
					float3 float8 = p0 - p2;
					float num14 = math.dot(float8, float8);
					num12 = ((num14 == 0f) ? 0.5f : (math.dot(float8, p - p2) / num14));
					if (num12 < 0f)
					{
						num12 = 0f;
					}
					if (num12 > 1f)
					{
						num12 = 1f;
					}
					num2 = 0f;
					num3 = 1f - num12;
					num = num12;
				}
				else if (num3 < 0f)
				{
					float3 float9 = p1 - p0;
					float num15 = math.dot(float9, float9);
					num12 = ((num15 == 0f) ? 0.5f : (math.dot(float9, p - p0) / num15));
					if (num12 < 0f)
					{
						num12 = 0f;
					}
					if (num12 > 1f)
					{
						num12 = 1f;
					}
					num3 = 0f;
					num = 1f - num12;
					num2 = num12;
				}
			}
			float3 float10 = p0 * num + p1 * num2 + p2 * num3;
			return math.length(p - float10);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float3 TriangleCenter(float3 p0, float3 p1, float3 p2)
		{
			return (p0 + p1 + p2) / 3f;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float3 TriangleNormal(float3 p0, float3 p1, float3 p2)
		{
			return math.normalize(math.cross(p1 - p0, p2 - p0));
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static quaternion TriangleRotation(float3 p0, float3 p1, float3 p2)
		{
			float3 up = TriangleNormal(p0, p1, p2);
			float3 float5 = TriangleCenter(p0, p1, p2);
			return quaternion.LookRotation(math.normalize(p0 - float5), up);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static quaternion TriangleCenterRotation(float3 p0, float3 p1, float3 p2, float3 p3)
		{
			float3 obj = TriangleNormal(p0, p2, p3);
			float3 float5 = TriangleNormal(p1, p3, p2);
			float3 up = (obj + float5) * 0.5f;
			return quaternion.LookRotation(math.normalize(p3 - p2), up);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float DistanceTriangleCenter(float3 p, float3 p0, float3 p1, float3 p2)
		{
			float3 y = (p0 + p1 + p2) / 3f;
			return math.distance(p, y);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float DirectionPointTriangle(float3 p, float3 a, float3 b, float3 c)
		{
			float3 x = b - a;
			float3 y = c - a;
			float3 x2 = p - a;
			float3 y2 = math.cross(x, y);
			return math.sign(math.dot(x2, y2));
		}

		public static bool IntersectLineTriangle(float3 p, float3 q, float3 a, float3 b, float3 c, out float3 hitpos, out float t, out float3 n)
		{
			hitpos = 0;
			t = 0f;
			float3 x = b - a;
			float3 float5 = c - a;
			float3 x2 = p - q;
			n = math.cross(x, float5);
			float num = math.dot(x2, n);
			if (num <= 0f)
			{
				return false;
			}
			float3 float6 = p - a;
			t = math.dot(float6, n);
			if (t < 0f)
			{
				return false;
			}
			if (t > num)
			{
				return false;
			}
			float3 y = math.cross(x2, float6);
			float num2 = math.dot(float5, y);
			if (num2 < 0f || num2 > num)
			{
				return false;
			}
			float num3 = 0f - math.dot(x, y);
			if (num3 < 0f || num2 + num3 > num)
			{
				return false;
			}
			float num4 = 1f / num;
			t *= num4;
			num2 *= num4;
			num3 *= num4;
			float num5 = 1f - num2 - num3;
			hitpos = a * num5 + b * num2 + c * num3;
			return true;
		}

		public static float ClosestPtSegmentSegment(float3 p1, float3 q1, float3 p2, float3 q2, out float s, out float t, out float3 c1, out float3 c2)
		{
			s = 0f;
			t = 0f;
			float3 float5 = q1 - p1;
			float3 float6 = q2 - p2;
			float3 y = p1 - p2;
			float num = math.dot(float5, float5);
			float num2 = math.dot(float6, float6);
			float num3 = math.dot(float6, y);
			if (num <= 1E-06f && num2 <= 1E-06f)
			{
				s = (t = 0f);
				c1 = p1;
				c2 = p2;
				return math.dot(c1 - c2, c1 - c2);
			}
			if (num <= 1E-06f)
			{
				s = 0f;
				t = math.saturate(num3 / num2);
			}
			else
			{
				float num4 = math.dot(float5, y);
				if (num2 <= 1E-06f)
				{
					t = 0f;
					s = math.saturate((0f - num4) / num);
				}
				else
				{
					float num5 = math.dot(float5, float6);
					float num6 = num * num2 - num5 * num5;
					if (num6 != 0f)
					{
						s = math.saturate((num5 * num3 - num4 * num2) / num6);
					}
					else
					{
						s = 0f;
					}
					t = (num5 * s + num3) / num2;
					if (t < 0f)
					{
						t = 0f;
						s = math.saturate((0f - num4) / num);
					}
					else if (t > 1f)
					{
						t = 1f;
						s = math.saturate((num5 - num4) / num);
					}
				}
			}
			c1 = p1 + float5 * s;
			c2 = p2 + float6 * t;
			return math.dot(c1 - c2, c1 - c2);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float GetBezierValue(BezierParam bparam, float t)
		{
			return GetBezierValue(bparam.StartValue, bparam.EndValue, bparam.CurveValue, t);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float GetBezierValue(float sval, float eval, float curve, float t)
		{
			if (curve == 0f)
			{
				return math.lerp(sval, eval, t);
			}
			float num = math.lerp(eval, sval, curve * 0.5f + 0.5f);
			float num2 = 1f - t;
			return num2 * num2 * sval + 2f * num2 * t * num + t * t * eval;
		}
	}
}
