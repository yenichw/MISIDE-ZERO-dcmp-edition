using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class LineWorker : PhysicsManagerWorker
	{
		[Serializable]
		public struct LineRotationData
		{
			public int vertexIndex;

			public int childCount;

			public int childStartDataIndex;

			public float3 localPos;

			public quaternion localRot;
		}

		[Serializable]
		public struct LineRotationRootInfo
		{
			public ushort startIndex;

			public ushort dataLength;
		}

		public struct GroupData
		{
			public int teamId;

			public int avarage;

			public ChunkData dataChunk;

			public ChunkData rootInfoChunk;
		}

		[BurstCompile]
		private struct LineRotationJob : IJobParallelFor
		{
			public int fixedUpdateCount;

			[ReadOnly]
			public NativeArray<LineRotationData> dataList;

			[ReadOnly]
			public NativeArray<LineRotationRootInfo> rootInfoList;

			[ReadOnly]
			public NativeArray<int> rootTeamList;

			[ReadOnly]
			public NativeArray<GroupData> groupList;

			[ReadOnly]
			public NativeArray<PhysicsManagerTeamData.TeamData> teamDataList;

			[ReadOnly]
			public NativeArray<PhysicsManagerParticleData.ParticleFlag> flagList;

			[ReadOnly]
			public NativeArray<float3> posList;

			[NativeDisableParallelForRestriction]
			public NativeArray<quaternion> rotList;

			public void Execute(int rootIndex)
			{
				int num = rootTeamList[rootIndex];
				if (num == 0)
				{
					return;
				}
				PhysicsManagerTeamData.TeamData teamData = teamDataList[num];
				if (!teamData.IsActive() || teamData.lineWorkerGroupIndex < 0 || teamData.IsPause())
				{
					return;
				}
				teamData.IsPhysicsUpdate();
				GroupData groupData = groupList[teamData.lineWorkerGroupIndex];
				LineRotationRootInfo lineRotationRootInfo = rootInfoList[rootIndex];
				int startIndex = groupData.dataChunk.startIndex;
				int num2 = lineRotationRootInfo.startIndex + startIndex;
				int dataLength = lineRotationRootInfo.dataLength;
				int startIndex2 = teamData.particleChunk.startIndex;
				if (dataLength <= 1)
				{
					return;
				}
				for (int i = 0; i < dataLength; i++)
				{
					LineRotationData lineRotationData = dataList[num2 + i];
					int vertexIndex = lineRotationData.vertexIndex;
					vertexIndex += startIndex2;
					PhysicsManagerParticleData.ParticleFlag particleFlag = flagList[vertexIndex];
					if (!particleFlag.IsValid())
					{
						continue;
					}
					float3 float5 = posList[vertexIndex];
					quaternion quaternion2 = rotList[vertexIndex];
					if (lineRotationData.childCount <= 0)
					{
						continue;
					}
					float3 float6 = 0;
					float3 to = 0;
					for (int j = 0; j < lineRotationData.childCount; j++)
					{
						LineRotationData lineRotationData2 = dataList[lineRotationData.childStartDataIndex + startIndex + j];
						int index = lineRotationData2.vertexIndex + startIndex2;
						PhysicsManagerParticleData.ParticleFlag particleFlag2 = flagList[index];
						float3 obj = posList[index];
						float3 float7 = math.normalize(math.mul(quaternion2, lineRotationData2.localPos * teamData.scaleDirection));
						float6 += float7;
						float3 float8 = math.normalize(obj - float5);
						to += float8;
						if (!particleFlag2.IsFlag(1024u))
						{
							quaternion a = MathUtility.FromToRotation(float7, float8);
							quaternion b = math.mul(quaternion2, new quaternion(lineRotationData2.localRot.value * teamData.quaternionScale));
							b = math.mul(a, b);
							rotList[index] = b;
						}
					}
					if (!particleFlag.IsFlag(1024u) && (!teamData.IsFlag(4u) || !particleFlag.IsKinematic()))
					{
						quaternion quaternion3 = MathUtility.FromToRotation(float6, to);
						if (groupData.avarage == 1)
						{
							quaternion3 = math.slerp(quaternion.identity, quaternion3, 0.5f);
						}
						quaternion2 = math.mul(quaternion3, quaternion2);
						rotList[vertexIndex] = math.normalize(quaternion2);
					}
				}
			}
		}

		private FixedChunkNativeArray<LineRotationData> dataList;

		private FixedChunkNativeArray<LineRotationRootInfo> rootInfoList;

		public FixedNativeList<GroupData> groupList;

		private FixedChunkNativeArray<int> rootTeamList;

		public override void Create()
		{
			dataList = new FixedChunkNativeArray<LineRotationData>();
			rootInfoList = new FixedChunkNativeArray<LineRotationRootInfo>();
			groupList = new FixedNativeList<GroupData>();
			rootTeamList = new FixedChunkNativeArray<int>();
		}

		public override void Release()
		{
			dataList.Dispose();
			rootInfoList.Dispose();
			groupList.Dispose();
			rootTeamList.Dispose();
		}

		public int AddGroup(int teamId, bool avarage, LineRotationData[] dataArray, LineRotationRootInfo[] rootInfoArray)
		{
			if (dataArray == null || dataArray.Length == 0 || rootInfoArray == null || rootInfoArray.Length == 0)
			{
				return -1;
			}
			_ = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			GroupData element = new GroupData
			{
				teamId = teamId,
				avarage = (avarage ? 1 : 0),
				dataChunk = dataList.AddChunk(dataArray.Length),
				rootInfoChunk = rootInfoList.AddChunk(rootInfoArray.Length)
			};
			dataList.ToJobArray().CopyFromFast(element.dataChunk.startIndex, dataArray);
			rootInfoList.ToJobArray().CopyFromFast(element.rootInfoChunk.startIndex, rootInfoArray);
			int result = groupList.Add(element);
			ChunkData chunk = rootTeamList.AddChunk(rootInfoArray.Length);
			rootTeamList.Fill(chunk, teamId);
			return result;
		}

		public override void RemoveGroup(int teamId)
		{
			int lineWorkerGroupIndex = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId].lineWorkerGroupIndex;
			if (lineWorkerGroupIndex >= 0)
			{
				GroupData groupData = groupList[lineWorkerGroupIndex];
				dataList.RemoveChunk(groupData.dataChunk);
				rootInfoList.RemoveChunk(groupData.rootInfoChunk);
				rootTeamList.RemoveChunk(groupData.rootInfoChunk);
				groupList.Remove(lineWorkerGroupIndex);
			}
		}

		public void ChangeParam(int teamId, bool avarage)
		{
			int lineWorkerGroupIndex = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId].lineWorkerGroupIndex;
			if (lineWorkerGroupIndex >= 0)
			{
				GroupData value = groupList[lineWorkerGroupIndex];
				value.avarage = (avarage ? 1 : 0);
				groupList[lineWorkerGroupIndex] = value;
			}
		}

		public override void Warmup()
		{
		}

		public override JobHandle PreUpdate(JobHandle jobHandle)
		{
			return jobHandle;
		}

		public override JobHandle PostUpdate(JobHandle jobHandle)
		{
			if (groupList.Count == 0)
			{
				return jobHandle;
			}
			jobHandle = new LineRotationJob
			{
				fixedUpdateCount = base.Manager.UpdateTime.FixedUpdateCount,
				dataList = dataList.ToJobArray(),
				rootInfoList = rootInfoList.ToJobArray(),
				rootTeamList = rootTeamList.ToJobArray(),
				groupList = groupList.ToJobArray(),
				teamDataList = base.Manager.Team.teamDataList.ToJobArray(),
				flagList = base.Manager.Particle.flagList.ToJobArray(),
				posList = base.Manager.Particle.posList.ToJobArray(),
				rotList = base.Manager.Particle.rotList.ToJobArray()
			}.Schedule(rootTeamList.Length, 8, jobHandle);
			return jobHandle;
		}
	}
}
