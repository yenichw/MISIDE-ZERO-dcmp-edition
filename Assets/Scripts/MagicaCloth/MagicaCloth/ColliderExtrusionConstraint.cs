using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class ColliderExtrusionConstraint : PhysicsManagerConstraint
	{
		[BurstCompile]
		private struct CollisionExtrusionJob : IJobParallelFor
		{
			public int runCount;

			[ReadOnly]
			public NativeArray<PhysicsManagerParticleData.ParticleFlag> flagList;

			[ReadOnly]
			public NativeArray<int> teamIdList;

			[NativeDisableParallelForRestriction]
			public NativeArray<float3> nextPosList;

			[ReadOnly]
			public NativeArray<quaternion> nextRotList;

			public NativeArray<int> collisionLinkIdList;

			[NativeDisableParallelForRestriction]
			public NativeArray<float3> posList;

			[ReadOnly]
			public NativeArray<quaternion> rotList;

			[ReadOnly]
			public NativeArray<float> frictionList;

			[ReadOnly]
			public NativeArray<float3> collisionNormalList;

			[ReadOnly]
			public NativeArray<PhysicsManagerTeamData.TeamData> teamDataList;

			public void Execute(int index)
			{
				PhysicsManagerParticleData.ParticleFlag particleFlag = flagList[index];
				if (!particleFlag.IsValid() || particleFlag.IsFixed() || particleFlag.IsCollider())
				{
					return;
				}
				int index2 = teamIdList[index];
				PhysicsManagerTeamData.TeamData teamData = teamDataList[index2];
				if (!teamData.IsActive() || !teamData.IsFlag(32u) || !teamData.IsUpdate(runCount))
				{
					return;
				}
				int num = collisionLinkIdList[index];
				collisionLinkIdList[index] = 0;
				if (num <= 0)
				{
					return;
				}
				PhysicsManagerParticleData.ParticleFlag particleFlag2 = flagList[num];
				if (!particleFlag2.IsValid() || !particleFlag2.IsCollider())
				{
					return;
				}
				float num2 = frictionList[index];
				if (!(num2 < 1E-06f))
				{
					float3 float5 = nextPosList[index];
					float3 float6 = posList[num];
					quaternion q = rotList[num];
					float3 v = math.mul(v: float5 - float6, q: math.inverse(q));
					float3 float7 = nextPosList[num];
					float3 float8 = math.mul(nextRotList[num], v) + float7;
					float3 float9 = float8 - float5;
					float num3 = math.length(float9);
					if (!(num3 < 1E-06f))
					{
						float num4 = math.max(math.pow(math.dot(collisionNormalList[index], float9 / num3), 0.5f), 0f);
						num4 *= math.saturate(num2);
						float3 float10 = float5;
						float5 = math.lerp(float5, float8, num4);
						nextPosList[index] = float5;
						float3 float11 = (float5 - float10) * 0.75f;
						posList[index] += float11;
					}
				}
			}
		}

		public override void Create()
		{
		}

		public override void RemoveTeam(int teamId)
		{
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
			jobHandle = new CollisionExtrusionJob
			{
				runCount = runCount,
				flagList = base.Manager.Particle.flagList.ToJobArray(),
				teamIdList = base.Manager.Particle.teamIdList.ToJobArray(),
				nextPosList = base.Manager.Particle.InNextPosList.ToJobArray(),
				nextRotList = base.Manager.Particle.InNextRotList.ToJobArray(),
				collisionLinkIdList = base.Manager.Particle.collisionLinkIdList.ToJobArray(),
				posList = base.Manager.Particle.posList.ToJobArray(),
				rotList = base.Manager.Particle.rotList.ToJobArray(),
				frictionList = base.Manager.Particle.frictionList.ToJobArray(),
				collisionNormalList = base.Manager.Particle.collisionNormalList.ToJobArray(),
				teamDataList = base.Manager.Team.teamDataList.ToJobArray()
			}.Schedule(base.Manager.Particle.Length, 64, jobHandle);
			return jobHandle;
		}
	}
}
