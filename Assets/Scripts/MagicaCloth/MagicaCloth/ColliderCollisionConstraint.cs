using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class ColliderCollisionConstraint : PhysicsManagerConstraint
	{
		[BurstCompile]
		private struct CollisionJob : IJobParallelFor
		{
			public int runCount;

			[ReadOnly]
			public NativeArray<PhysicsManagerParticleData.ParticleFlag> flagList;

			[ReadOnly]
			public NativeArray<int> teamIdList;

			[ReadOnly]
			public NativeArray<float3> radiusList;

			[NativeDisableParallelForRestriction]
			public NativeArray<float3> nextPosList;

			[ReadOnly]
			public NativeArray<quaternion> nextRotList;

			[ReadOnly]
			public NativeArray<float3> posList;

			[ReadOnly]
			public NativeArray<quaternion> rotList;

			[ReadOnly]
			public NativeArray<float3> localPosList;

			[ReadOnly]
			public NativeArray<float3> basePosList;

			[ReadOnly]
			public NativeArray<quaternion> baseRotList;

			[ReadOnly]
			public NativeArray<int> transformIndexList;

			[ReadOnly]
			public NativeArray<int> colliderList;

			[ReadOnly]
			public NativeArray<float3> boneSclList;

			[ReadOnly]
			public NativeArray<PhysicsManagerTeamData.TeamData> teamDataList;

			public NativeArray<float> frictionList;

			[WriteOnly]
			public NativeArray<int> collisionLinkIdList;

			[WriteOnly]
			public NativeArray<float3> collisionNormalList;

			public void Execute(int index)
			{
				PhysicsManagerParticleData.ParticleFlag particleFlag = flagList[index];
				if (!particleFlag.IsValid() || particleFlag.IsFixed() || particleFlag.IsCollider())
				{
					return;
				}
				int num = teamIdList[index];
				PhysicsManagerTeamData.TeamData teamData = teamDataList[num];
				if (!teamData.IsActive() || !teamData.IsFlag(32u) || !teamData.IsUpdate(runCount))
				{
					return;
				}
				float3 nextpos = nextPosList[index];
				float x = radiusList[index].x;
				x *= teamData.scaleRatio;
				int index2 = 0;
				float num2 = 100f;
				int num3 = 0;
				float3 value = 0;
				float3 normal = 0;
				for (int i = 0; i < 2; i++)
				{
					ChunkData colliderChunk = teamDataList[index2].colliderChunk;
					int num4 = colliderChunk.startIndex;
					int num5 = 0;
					while (num5 < colliderChunk.useLength)
					{
						int num6 = colliderList[num4];
						PhysicsManagerParticleData.ParticleFlag particleFlag2 = flagList[num6];
						if (particleFlag2.IsValid())
						{
							float num7 = 100f;
							if (particleFlag2.IsFlag(32u))
							{
								num7 = PlaneColliderDetection(ref nextpos, x, num6, out normal);
							}
							else if (particleFlag2.IsFlag(64u))
							{
								num7 = CapsuleColliderDetection(ref nextpos, x, num6, new float3(1f, 0f, 0f), out normal);
							}
							else if (particleFlag2.IsFlag(128u))
							{
								num7 = CapsuleColliderDetection(ref nextpos, x, num6, new float3(0f, 1f, 0f), out normal);
							}
							else if (particleFlag2.IsFlag(256u))
							{
								num7 = CapsuleColliderDetection(ref nextpos, x, num6, new float3(0f, 0f, 1f), out normal);
							}
							else if (!particleFlag2.IsFlag(512u))
							{
								num7 = SphereColliderDetection(ref nextpos, x, num6, out normal);
							}
							if (num7 < num2 && num7 <= 0.03f)
							{
								num3 = num6;
								value = normal;
								num2 = num7;
							}
						}
						num5++;
						num4++;
					}
					if (num <= 0)
					{
						break;
					}
					index2 = num;
				}
				if (num3 > 0)
				{
					float x2 = 1f - math.saturate(num2 / 0.03f);
					frictionList[index] = math.max(x2, frictionList[index]);
				}
				collisionLinkIdList[index] = num3;
				collisionNormalList[index] = value;
				nextPosList[index] = nextpos;
			}

			private float SphereColliderDetection(ref float3 nextpos, float radius, int cindex, out float3 normal)
			{
				float3 obj = nextPosList[cindex];
				float3 float5 = radiusList[cindex];
				int index = transformIndexList[cindex];
				float5 *= math.abs(boneSclList[index].x);
				_ = (float3)0;
				float3 float6 = 0;
				_ = (float3)0;
				float3 float7 = posList[cindex];
				float6 = math.normalize(nextpos - float7);
				float3 planePos = obj + float6 * (float5.x + radius);
				normal = float6;
				return MathUtility.IntersectPointPlaneDist(planePos, float6, nextpos, out nextpos);
			}

			private float CapsuleColliderDetection(ref float3 nextpos, float radius, int cindex, float3 dir, out float3 normal)
			{
				float3 float5 = nextPosList[cindex];
				quaternion q = nextRotList[cindex];
				float3 float6 = radiusList[cindex];
				int index = transformIndexList[cindex];
				float num = math.dot(math.abs(boneSclList[index]), dir);
				float6 *= num;
				_ = (float3)0;
				float3 float7 = 0;
				float3 obj = posList[cindex];
				quaternion q2 = rotList[cindex];
				float3 float8 = math.mul(q2, dir * float6.x);
				float3 float9 = obj - float8;
				float3 float10 = obj + float8;
				float y = float6.y;
				float z = float6.z;
				float s = MathUtility.ClosestPtPointSegmentRatio(nextpos, float9, float10);
				float num2 = math.lerp(y, z, s);
				float3 float11 = math.lerp(float9, float10, s);
				float3 v = math.mul(v: nextpos - float11, q: math.inverse(q2));
				float8 = math.mul(q, dir * float6.x);
				float9 = float5 - float8;
				float10 = float5 + float8;
				float11 = math.lerp(float9, float10, s);
				float3 x = math.mul(q, v);
				float7 = math.normalize(x);
				float3 planePos = float11 + float7 * (num2 + radius);
				normal = float7;
				return MathUtility.IntersectPointPlaneDist(planePos, float7, nextpos, out nextpos);
			}

			private float PlaneColliderDetection(ref float3 nextpos, float radius, int cindex, out float3 normal)
			{
				float3 obj = nextPosList[cindex];
				float3 float5 = math.mul(nextRotList[cindex], math.up());
				float3 planePos = obj + float5 * radius;
				normal = float5;
				return MathUtility.IntersectPointPlaneDist(planePos, float5, nextpos, out nextpos);
			}
		}

		public override void Create()
		{
		}

		public override void RemoveTeam(int teamId)
		{
		}

		public void ChangeParam(int teamId, bool useCollision)
		{
			base.Manager.Team.SetFlag(teamId, 32u, useCollision);
		}

		public override void Release()
		{
		}

		public override JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, JobHandle jobHandle)
		{
			if (base.Manager.Particle.ColliderCount <= 0)
			{
				return jobHandle;
			}
			jobHandle = new CollisionJob
			{
				runCount = runCount,
				flagList = base.Manager.Particle.flagList.ToJobArray(),
				teamIdList = base.Manager.Particle.teamIdList.ToJobArray(),
				radiusList = base.Manager.Particle.radiusList.ToJobArray(),
				nextPosList = base.Manager.Particle.InNextPosList.ToJobArray(),
				nextRotList = base.Manager.Particle.InNextRotList.ToJobArray(),
				posList = base.Manager.Particle.posList.ToJobArray(),
				rotList = base.Manager.Particle.rotList.ToJobArray(),
				localPosList = base.Manager.Particle.localPosList.ToJobArray(),
				basePosList = base.Manager.Particle.basePosList.ToJobArray(),
				baseRotList = base.Manager.Particle.baseRotList.ToJobArray(),
				transformIndexList = base.Manager.Particle.transformIndexList.ToJobArray(),
				colliderList = base.Manager.Team.colliderList.ToJobArray(),
				boneSclList = base.Manager.Bone.boneSclList.ToJobArray(),
				teamDataList = base.Manager.Team.teamDataList.ToJobArray(),
				frictionList = base.Manager.Particle.frictionList.ToJobArray(),
				collisionLinkIdList = base.Manager.Particle.collisionLinkIdList.ToJobArray(),
				collisionNormalList = base.Manager.Particle.collisionNormalList.ToJobArray()
			}.Schedule(base.Manager.Particle.Length, 64, jobHandle);
			return jobHandle;
		}
	}
}
