using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class TwistConstraint : PhysicsManagerConstraint
	{
		[Serializable]
		public struct TwistData
		{
			public ushort vertexIndex0;

			public ushort vertexIndex1;

			public bool IsValid()
			{
				if (vertexIndex0 <= 0)
				{
					return vertexIndex1 > 0;
				}
				return true;
			}
		}

		public struct GroupData
		{
			public int teamId;

			public int active;

			public float recoveryPower;

			public ChunkData dataChunk;

			public ChunkData refChunk;
		}

		[BurstCompile]
		private struct TwistJob2 : IJobParallelFor
		{
			public int runCount;

			public float updatePower;

			[ReadOnly]
			public NativeArray<TwistData> dataList;

			[ReadOnly]
			public NativeArray<ReferenceDataIndex> refDataList;

			[ReadOnly]
			public NativeArray<GroupData> groupList;

			[ReadOnly]
			public NativeArray<PhysicsManagerTeamData.TeamData> teamDataList;

			[ReadOnly]
			public NativeArray<int> teamIdList;

			[ReadOnly]
			public NativeArray<PhysicsManagerParticleData.ParticleFlag> flagList;

			[ReadOnly]
			public NativeArray<float3> basePosList;

			[ReadOnly]
			public NativeArray<float3> nextPosList;

			[ReadOnly]
			public NativeArray<float> frictionList;

			[WriteOnly]
			public NativeArray<float3> outNextPosList;

			public NativeArray<float3> posList;

			public void Execute(int index)
			{
				float3 float5 = nextPosList[index];
				outNextPosList[index] = float5;
				PhysicsManagerParticleData.ParticleFlag particleFlag = flagList[index];
				if (!particleFlag.IsValid() || particleFlag.IsFixed())
				{
					return;
				}
				PhysicsManagerTeamData.TeamData teamData = teamDataList[teamIdList[index]];
				if (teamData.twistGroupIndex < 0 || !teamData.IsUpdate(runCount))
				{
					return;
				}
				GroupData groupData = groupList[teamData.twistGroupIndex];
				if (groupData.active == 0)
				{
					return;
				}
				int startIndex = teamData.particleChunk.startIndex;
				int num = index - startIndex;
				ReferenceDataIndex referenceDataIndex = refDataList[groupData.refChunk.startIndex + num];
				if (referenceDataIndex.count == 0)
				{
					return;
				}
				float3 float6 = basePosList[index];
				float num2 = frictionList[index];
				float num3 = math.saturate(1f - num2 * 0.5f);
				float t = math.saturate(groupData.recoveryPower * updatePower);
				float3 float7 = 0;
				int num4 = 0;
				int num5 = groupData.dataChunk.startIndex + referenceDataIndex.startIndex;
				int num6 = 0;
				while (num6 < referenceDataIndex.count)
				{
					TwistData twistData = dataList[num5];
					if (twistData.IsValid())
					{
						int index2 = startIndex + twistData.vertexIndex1;
						float3 obj = nextPosList[index2];
						float3 to = basePosList[index2] - float6;
						float3 float8 = obj - float5;
						float3 obj2 = float5 + float8 * 0.5f;
						float8 = math.mul(MathUtility.FromToRotation(float8, to, t), float8);
						float3 float9 = obj2 - float8 * 0.5f - float5;
						float9 *= num3;
						float7 += float9;
						num4++;
					}
					num6++;
					num5++;
				}
				if (num4 > 0)
				{
					float7 /= (float)num4;
					outNextPosList[index] = float5 + float7;
					posList[index] += float7 * 0.9f;
				}
			}
		}

		private FixedChunkNativeArray<TwistData> dataList;

		private FixedChunkNativeArray<ReferenceDataIndex> refDataList;

		public FixedNativeList<GroupData> groupList;

		public override void Create()
		{
			dataList = new FixedChunkNativeArray<TwistData>();
			refDataList = new FixedChunkNativeArray<ReferenceDataIndex>();
			groupList = new FixedNativeList<GroupData>();
		}

		public override void Release()
		{
			dataList.Dispose();
			refDataList.Dispose();
			groupList.Dispose();
		}

		public int AddGroup(int teamId, bool active, float recoveryPower, TwistData[] dataArray, ReferenceDataIndex[] refArray)
		{
			if (dataArray == null || dataArray.Length == 0)
			{
				return -1;
			}
			GroupData element = new GroupData
			{
				teamId = teamId,
				active = (active ? 1 : 0),
				recoveryPower = recoveryPower,
				dataChunk = dataList.AddChunk(dataArray.Length),
				refChunk = refDataList.AddChunk(refArray.Length)
			};
			dataList.ToJobArray().CopyFromFast(element.dataChunk.startIndex, dataArray);
			refDataList.ToJobArray().CopyFromFast(element.refChunk.startIndex, refArray);
			return groupList.Add(element);
		}

		public override void RemoveTeam(int teamId)
		{
			int twistGroupIndex = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId].twistGroupIndex;
			if (twistGroupIndex >= 0)
			{
				GroupData groupData = groupList[twistGroupIndex];
				dataList.RemoveChunk(groupData.dataChunk);
				refDataList.RemoveChunk(groupData.refChunk);
				groupList.Remove(twistGroupIndex);
			}
		}

		public void ChangeParam(int teamId, bool active, float recoveryPower)
		{
			int twistGroupIndex = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId].twistGroupIndex;
			if (twistGroupIndex >= 0)
			{
				GroupData value = groupList[twistGroupIndex];
				value.active = (active ? 1 : 0);
				value.recoveryPower = recoveryPower;
				groupList[twistGroupIndex] = value;
			}
		}

		public override JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, JobHandle jobHandle)
		{
			if (groupList.Count == 0)
			{
				return jobHandle;
			}
			jobHandle = new TwistJob2
			{
				runCount = runCount,
				updatePower = updatePower,
				dataList = dataList.ToJobArray(),
				refDataList = refDataList.ToJobArray(),
				groupList = groupList.ToJobArray(),
				teamDataList = base.Manager.Team.teamDataList.ToJobArray(),
				teamIdList = base.Manager.Particle.teamIdList.ToJobArray(),
				flagList = base.Manager.Particle.flagList.ToJobArray(),
				basePosList = base.Manager.Particle.basePosList.ToJobArray(),
				nextPosList = base.Manager.Particle.InNextPosList.ToJobArray(),
				frictionList = base.Manager.Particle.frictionList.ToJobArray(),
				outNextPosList = base.Manager.Particle.OutNextPosList.ToJobArray(),
				posList = base.Manager.Particle.posList.ToJobArray()
			}.Schedule(base.Manager.Particle.Length, 64, jobHandle);
			base.Manager.Particle.SwitchingNextPosList();
			return jobHandle;
		}
	}
}
