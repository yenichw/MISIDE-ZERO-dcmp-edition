using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	public class PhysicsManagerWindData : PhysicsManagerAccess
	{
		public enum WindType
		{
			None = 0,
			Direction = 1,
			Area = 2
		}

		public enum ShapeType
		{
			Box = 0,
			Sphere = 1
		}

		public enum DirectionType
		{
			OneDirection = 0,
			Radial = 1
		}

		public struct WindData
		{
			public uint flag;

			public WindType windType;

			public ShapeType shapeType;

			public int transformIndex;

			public float3 areaSize;

			public float main;

			public float turbulence;

			public float frequency;

			public float3 direction;

			public DirectionType directionType;

			public float areaVolume;

			public float areaLength;

			public CurveParam attenuation;

			public bool IsFlag(uint flag)
			{
				return (this.flag & flag) != 0;
			}

			public void SetFlag(uint flag, bool sw)
			{
				if (sw)
				{
					this.flag |= flag;
				}
				else
				{
					this.flag &= ~flag;
				}
			}

			public void SetEnable(bool sw)
			{
				if (sw)
				{
					flag |= 1u;
				}
				else
				{
					flag &= 4294967294u;
				}
			}

			public bool IsActive()
			{
				return (flag & 1) != 0;
			}
		}

		public const uint Flag_Enable = 1u;

		public const uint Flag_Addition = 2u;

		public FixedNativeList<WindData> windDataList;

		public int Count
		{
			get
			{
				if (windDataList == null)
				{
					return 0;
				}
				return windDataList.Count;
			}
		}

		public override void Create()
		{
			windDataList = new FixedNativeList<WindData>();
		}

		public override void Dispose()
		{
			if (windDataList != null)
			{
				windDataList.Dispose();
			}
		}

		public int CreateWind(WindType windType, ShapeType shapeType, float3 areaSize, bool addition, float main, float turbulence, float frequency, float3 direction, DirectionType directinType, float areaVolume, float areaLength, BezierParam attenuation)
		{
			WindData element = default;
			uint num = 1u;
			num |= (uint)(addition ? 2 : 0);
			element.flag = num;
			element.windType = windType;
			element.shapeType = shapeType;
			element.transformIndex = -1;
			element.areaSize = areaSize;
			element.main = main;
			element.turbulence = turbulence;
			element.frequency = frequency;
			element.direction = direction;
			element.directionType = directinType;
			element.areaVolume = areaVolume;
			element.areaLength = areaLength;
			element.attenuation.Setup(attenuation);
			return windDataList.Add(element);
		}

		public void RemoveWind(int windId)
		{
			if (windId >= 0)
			{
				windDataList.Remove(windId);
			}
		}

		public void SetEnable(int windId, bool sw, Transform target)
		{
			if (windId < 0)
			{
				return;
			}
			WindData value = windDataList[windId];
			value.SetEnable(sw);
			if (sw)
			{
				if (value.transformIndex == -1)
				{
					value.transformIndex = base.Bone.AddBone(target);
				}
			}
			else if (value.transformIndex >= 0)
			{
				base.Bone.RemoveBone(value.transformIndex);
				value.transformIndex = -1;
			}
			windDataList[windId] = value;
		}

		public bool IsActive(int windId)
		{
			if (windId >= 0)
			{
				return windDataList[windId].IsActive();
			}
			return false;
		}

		public void SetFlag(int windId, uint flag, bool sw)
		{
			if (windId >= 0)
			{
				WindData value = windDataList[windId];
				value.SetFlag(flag, sw);
				windDataList[windId] = value;
			}
		}

		public void SetParameter(int windId, float3 areaSize, bool addition, float main, float turbulence, float frequency, float3 direction, float areaVolume, float areaLength, BezierParam attenuation)
		{
			if (windId >= 0)
			{
				WindData value = windDataList[windId];
				value.SetFlag(2u, addition);
				value.areaSize = areaSize;
				value.main = main;
				value.turbulence = turbulence;
				value.frequency = frequency;
				value.direction = direction;
				value.areaVolume = areaVolume;
				value.areaLength = areaLength;
				value.attenuation.Setup(attenuation);
				windDataList[windId] = value;
			}
		}

		internal static float3 CalcWindForce(float time, float2 noiseBasePos, float3 mainDir, float main, float turbulence, float frequency, float randomScale)
		{
			float num = main / 30f;
			float num2 = 15f + 15f * num;
			float num3 = 1f + 2f * num;
			num3 *= frequency;
			float2 xy = noiseBasePos.xy;
			float2 yx = noiseBasePos.yx;
			xy.x += time * num3;
			yx.y += time * num3;
			float num4 = noise.snoise(xy);
			float num5 = noise.snoise(yx);
			float num6 = math.radians(num4 * num2);
			float num7 = math.radians(num5 * num2);
			float x = num6 * turbulence;
			num7 *= turbulence;
			quaternion b = quaternion.Euler(x, num7, 0f);
			float3 obj = math.forward(math.mul(MathUtility.AxisQuaternion(mainDir), b));
			float2 p = noiseBasePos * 6.36913f;
			p.x += time * (1f + 1f * num) * frequency;
			float num8 = math.max(noise.cnoise(p) * randomScale, -1f);
			main += main * num8;
			return obj * main;
		}
	}
}
