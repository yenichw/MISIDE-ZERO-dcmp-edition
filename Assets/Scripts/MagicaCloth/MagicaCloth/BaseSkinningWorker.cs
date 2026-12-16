using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class BaseSkinningWorker : PhysicsManagerWorker
	{
		[Serializable]
		public struct BaseSkinningData
		{
			public float3 localPos;

			public float3 localNor;

			public float3 localTan;

			public int4 boneIndices;

			public float4 weights;

			public short weightCount;

			public bool IsValid()
			{
				return weightCount > 0;
			}
		}

		public struct GroupData
		{
			public int teamId;

			public int active;

			public int updateFixed;

			public ChunkData dataChunk;

			public ChunkData bindPoseChunk;
		}

		[BurstCompile]
		private struct BaseSkinningJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<GroupData> groupList;

			[ReadOnly]
			public NativeArray<BaseSkinningData> dataList;

			[ReadOnly]
			public NativeArray<float4x4> bindPoseList;

			[ReadOnly]
			public NativeArray<PhysicsManagerTeamData.TeamData> teamDataList;

			[ReadOnly]
			public NativeArray<int> skinningBoneList;

			[ReadOnly]
			public NativeArray<float3> bonePosList;

			[ReadOnly]
			public NativeArray<quaternion> boneRotList;

			[ReadOnly]
			public NativeArray<float3> boneSclList;

			[ReadOnly]
			public NativeArray<PhysicsManagerParticleData.ParticleFlag> flagList;

			[ReadOnly]
			public NativeArray<int> teamIdList;

			[WriteOnly]
			public NativeArray<float3> snapBasePosList;

			[WriteOnly]
			public NativeArray<quaternion> snapBaseRotList;

			public void Execute(int index)
			{
				PhysicsManagerParticleData.ParticleFlag particleFlag = flagList[index];
				if (!particleFlag.IsValid() || particleFlag.IsCollider())
				{
					return;
				}
				int index2 = teamIdList[index];
				PhysicsManagerTeamData.TeamData teamData = teamDataList[index2];
				if (!teamData.IsActive() || teamData.baseSkinningGroupIndex < 0)
				{
					return;
				}
				GroupData groupData = groupList[teamData.baseSkinningGroupIndex];
				if (groupData.active == 0 || (groupData.updateFixed == 0 && particleFlag.IsFixed()))
				{
					return;
				}
				float3 value = 0;
				float3 forward = 0;
				float3 up = 0;
				int num = index - teamData.particleChunk.startIndex;
				int startIndex = groupData.bindPoseChunk.startIndex;
				int startIndex2 = teamData.skinningBoneChunk.startIndex;
				BaseSkinningData baseSkinningData = dataList[groupData.dataChunk.startIndex + num];
				if (baseSkinningData.IsValid())
				{
					for (int i = 0; i < baseSkinningData.weightCount; i++)
					{
						int num2 = baseSkinningData.boneIndices[i];
						float num3 = baseSkinningData.weights[i];
						float4x4 a = bindPoseList[startIndex + num2];
						float4 float5 = math.mul(a, new float4(baseSkinningData.localPos, 1f));
						float4 float6 = math.mul(a, new float4(baseSkinningData.localNor, 0f));
						float4 float7 = math.mul(a, new float4(baseSkinningData.localTan, 0f));
						int index3 = skinningBoneList[startIndex2 + num2];
						float3 obj = bonePosList[index3];
						quaternion q = boneRotList[index3];
						float3 float8 = boneSclList[index3];
						float3 float9 = (obj + math.mul(q, float5.xyz * float8)) * num3;
						float3 float10 = math.normalize(math.mul(q, float6.xyz)) * num3;
						float3 float11 = math.normalize(math.mul(q, float7.xyz)) * num3;
						value += float9;
						forward += float10;
						up += float11;
					}
					snapBasePosList[index] = value;
					snapBaseRotList[index] = quaternion.LookRotation(forward, up);
				}
			}
		}

		private FixedChunkNativeArray<BaseSkinningData> dataList;

		private FixedChunkNativeArray<float4x4> bindPoseList;

		public FixedNativeList<GroupData> groupList;

		public override void Create()
		{
			groupList = new FixedNativeList<GroupData>();
			dataList = new FixedChunkNativeArray<BaseSkinningData>();
			bindPoseList = new FixedChunkNativeArray<float4x4>();
		}

		public override void Release()
		{
			groupList.Dispose();
			dataList.Dispose();
			bindPoseList.Dispose();
		}

		public int AddGroup(int teamId, bool active, bool updateFixed, BaseSkinningData[] skinningDataList, float4x4[] skinningBindPoseList)
		{
			GroupData element = new GroupData
			{
				teamId = teamId,
				active = (active ? 1 : 0),
				updateFixed = (updateFixed ? 1 : 0),
				dataChunk = dataList.AddChunk(skinningDataList.Length),
				bindPoseChunk = bindPoseList.AddChunk(skinningBindPoseList.Length)
			};
			dataList.ToJobArray().CopyFromFast(element.dataChunk.startIndex, skinningDataList);
			bindPoseList.ToJobArray().CopyFromFast(element.bindPoseChunk.startIndex, skinningBindPoseList);
			return groupList.Add(element);
		}

		public override void RemoveGroup(int teamId)
		{
			int baseSkinningGroupIndex = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId].baseSkinningGroupIndex;
			if (baseSkinningGroupIndex >= 0)
			{
				GroupData groupData = groupList[baseSkinningGroupIndex];
				dataList.RemoveChunk(groupData.dataChunk);
				bindPoseList.RemoveChunk(groupData.bindPoseChunk);
				groupList.Remove(baseSkinningGroupIndex);
			}
		}

		public void ChangeParam(int teamId, bool updateFixed)
		{
			int baseSkinningGroupIndex = base.Manager.Team.teamDataList[teamId].baseSkinningGroupIndex;
			if (baseSkinningGroupIndex >= 0)
			{
				GroupData value = groupList[baseSkinningGroupIndex];
				value.updateFixed = (updateFixed ? 1 : 0);
				groupList[baseSkinningGroupIndex] = value;
			}
		}

		public override void Warmup()
		{
		}

		public override JobHandle PreUpdate(JobHandle jobHandle)
		{
			if (groupList.Count == 0)
			{
				return jobHandle;
			}
			jobHandle = new BaseSkinningJob
			{
				groupList = groupList.ToJobArray(),
				dataList = dataList.ToJobArray(),
				bindPoseList = bindPoseList.ToJobArray(),
				teamDataList = base.Manager.Team.teamDataList.ToJobArray(),
				skinningBoneList = base.Manager.Team.skinningBoneList.ToJobArray(),
				bonePosList = base.Manager.Bone.bonePosList.ToJobArray(),
				boneRotList = base.Manager.Bone.boneRotList.ToJobArray(),
				boneSclList = base.Manager.Bone.boneSclList.ToJobArray(),
				flagList = base.Manager.Particle.flagList.ToJobArray(),
				teamIdList = base.Manager.Particle.teamIdList.ToJobArray(),
				snapBasePosList = base.Manager.Particle.snapBasePosList.ToJobArray(),
				snapBaseRotList = base.Manager.Particle.snapBaseRotList.ToJobArray()
			}.Schedule(base.Manager.Particle.Length, 64, jobHandle);
			return jobHandle;
		}

		public override JobHandle PostUpdate(JobHandle jobHandle)
		{
			return jobHandle;
		}
	}
}
