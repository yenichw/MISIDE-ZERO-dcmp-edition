using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class ClampDistanceConstraint : PhysicsManagerConstraint
	{
		[Serializable]
		public struct ClampDistanceData
		{
			public ushort vertexIndex;

			public ushort targetVertexIndex;

			public float length;

			public bool IsValid()
			{
				if (vertexIndex <= 0)
				{
					return targetVertexIndex > 0;
				}
				return true;
			}
		}

		public struct GroupData
		{
			public int teamId;

			public int active;

			public float minRatio;

			public float maxRatio;

			public float velocityInfluence;

			public ChunkData dataChunk;

			public ChunkData refChunk;
		}

		[BurstCompile]
		private struct ClampDistanceJob : IJobParallelFor
		{
			public int runCount;

			[ReadOnly]
			public NativeArray<ClampDistanceData> clampDistanceList;

			[ReadOnly]
			public NativeArray<GroupData> groupList;

			[ReadOnly]
			public NativeArray<ReferenceDataIndex> refDataList;

			[ReadOnly]
			public NativeArray<PhysicsManagerTeamData.TeamData> teamDataList;

			[ReadOnly]
			public NativeArray<int> teamIdList;

			[ReadOnly]
			public NativeArray<PhysicsManagerParticleData.ParticleFlag> flagList;

			[NativeDisableParallelForRestriction]
			public NativeArray<float3> nextPosList;

			[ReadOnly]
			public NativeArray<float3> basePosList;

			public NativeArray<float3> posList;

			[ReadOnly]
			public NativeArray<float> frictionList;

			public void Execute(int index)
			{
				PhysicsManagerParticleData.ParticleFlag particleFlag = flagList[index];
				if (!particleFlag.IsValid() || particleFlag.IsFixed())
				{
					return;
				}
				PhysicsManagerTeamData.TeamData teamData = teamDataList[teamIdList[index]];
				if (!teamData.IsActive() || teamData.clampDistanceGroupIndex < 0 || !teamData.IsUpdate(runCount))
				{
					return;
				}
				int startIndex = teamData.particleChunk.startIndex;
				int num = index - startIndex;
				GroupData groupData = groupList[teamData.clampDistanceGroupIndex];
				if (groupData.active == 0)
				{
					return;
				}
				bool flag = teamData.IsFlag(8u);
				float3 float5 = nextPosList[index];
				float3 x = basePosList[index];
				ReferenceDataIndex referenceDataIndex = refDataList[groupData.refChunk.startIndex + num];
				if (referenceDataIndex.count <= 0)
				{
					return;
				}
				int index2 = groupData.dataChunk.startIndex + referenceDataIndex.startIndex;
				ClampDistanceData clampDistanceData = clampDistanceList[index2];
				if (clampDistanceData.IsValid())
				{
					int index3 = startIndex + clampDistanceData.targetVertexIndex;
					float3 float6 = nextPosList[index3];
					float3 v = float5 - float6;
					float length = clampDistanceData.length;
					length *= teamData.scaleRatio;
					if (flag)
					{
						length = (math.distance(x, basePosList[index3]) + length) * 0.5f;
					}
					v = MathUtility.ClampVector(v, length * groupData.minRatio, length * groupData.maxRatio);
					float3 float7 = float5;
					float5 = float6 + v;
					float num2 = frictionList[index];
					float s = math.saturate(1f - num2 * 0.5f);
					float5 = math.lerp(float7, float5, s);
					nextPosList[index] = float5;
					float3 float8 = (float5 - float7) * (1f - groupData.velocityInfluence);
					posList[index] += float8;
				}
			}
		}

		private FixedChunkNativeArray<ClampDistanceData> dataList;

		private FixedChunkNativeArray<ReferenceDataIndex> refDataList;

		public FixedNativeList<GroupData> groupList;

		public override void Create()
		{
			dataList = new FixedChunkNativeArray<ClampDistanceData>();
			refDataList = new FixedChunkNativeArray<ReferenceDataIndex>();
			groupList = new FixedNativeList<GroupData>();
		}

		public override void Release()
		{
			dataList.Dispose();
			refDataList.Dispose();
			groupList.Dispose();
		}

		public int AddGroup(int teamId, bool active, float minRatio, float maxRatio, float velocityInfluence, ClampDistanceData[] dataArray, ReferenceDataIndex[] refDataArray)
		{
			if (dataArray == null || dataArray.Length == 0 || refDataArray == null || refDataArray.Length == 0)
			{
				return -1;
			}
			_ = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			GroupData element = new GroupData
			{
				teamId = teamId,
				active = (active ? 1 : 0),
				minRatio = minRatio,
				maxRatio = maxRatio,
				velocityInfluence = velocityInfluence,
				dataChunk = dataList.AddChunk(dataArray.Length),
				refChunk = refDataList.AddChunk(refDataArray.Length)
			};
			dataList.ToJobArray().CopyFromFast(element.dataChunk.startIndex, dataArray);
			refDataList.ToJobArray().CopyFromFast(element.refChunk.startIndex, refDataArray);
			return groupList.Add(element);
		}

		public override void RemoveTeam(int teamId)
		{
			int clampDistanceGroupIndex = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId].clampDistanceGroupIndex;
			if (clampDistanceGroupIndex >= 0)
			{
				GroupData groupData = groupList[clampDistanceGroupIndex];
				dataList.RemoveChunk(groupData.dataChunk);
				refDataList.RemoveChunk(groupData.refChunk);
				groupList.Remove(clampDistanceGroupIndex);
			}
		}

		public void ChangeParam(int teamId, bool active, float minRatio, float maxRatio, float velocityInfluence)
		{
			int clampDistanceGroupIndex = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId].clampDistanceGroupIndex;
			if (clampDistanceGroupIndex >= 0)
			{
				GroupData value = groupList[clampDistanceGroupIndex];
				value.active = (active ? 1 : 0);
				value.minRatio = minRatio;
				value.maxRatio = maxRatio;
				value.velocityInfluence = velocityInfluence;
				groupList[clampDistanceGroupIndex] = value;
			}
		}

		public override JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, JobHandle jobHandle)
		{
			if (groupList.Count == 0)
			{
				return jobHandle;
			}
			jobHandle = new ClampDistanceJob
			{
				runCount = runCount,
				clampDistanceList = dataList.ToJobArray(),
				groupList = groupList.ToJobArray(),
				refDataList = refDataList.ToJobArray(),
				teamDataList = base.Manager.Team.teamDataList.ToJobArray(),
				teamIdList = base.Manager.Particle.teamIdList.ToJobArray(),
				flagList = base.Manager.Particle.flagList.ToJobArray(),
				nextPosList = base.Manager.Particle.InNextPosList.ToJobArray(),
				basePosList = base.Manager.Particle.basePosList.ToJobArray(),
				posList = base.Manager.Particle.posList.ToJobArray(),
				frictionList = base.Manager.Particle.frictionList.ToJobArray()
			}.Schedule(base.Manager.Particle.Length, 64, jobHandle);
			return jobHandle;
		}
	}
}
