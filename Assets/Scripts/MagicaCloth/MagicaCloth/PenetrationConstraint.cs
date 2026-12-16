using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class PenetrationConstraint : PhysicsManagerConstraint
	{
		[Serializable]
		public struct PenetrationData
		{
			public short vertexIndex;

			public short colliderIndex;

			public float3 localPos;

			public float3 localDir;

			public float distance;

			public bool IsValid()
			{
				return vertexIndex >= 0;
			}
		}

		public struct GroupData
		{
			public int teamId;

			public int active;

			public int mode;

			public float maxDepth;

			public CurveParam radius;

			public CurveParam distance;

			public ChunkData dataChunk;

			public ChunkData refDataChunk;

			public ChunkData bonePenetrationDataChunk;
		}

		[BurstCompile]
		private struct PenetrationJob : IJobParallelFor
		{
			public int runCount;

			[ReadOnly]
			public NativeArray<GroupData> groupList;

			[ReadOnly]
			public NativeArray<PenetrationData> dataList;

			[ReadOnly]
			public NativeArray<ReferenceDataIndex> refDataList;

			[ReadOnly]
			public NativeArray<float3> bonePenetrationDataList;

			[ReadOnly]
			public NativeArray<PhysicsManagerParticleData.ParticleFlag> flagList;

			[ReadOnly]
			public NativeArray<int> teamIdList;

			[ReadOnly]
			public NativeArray<float3> nextPosList;

			[ReadOnly]
			public NativeArray<quaternion> nextRotList;

			[ReadOnly]
			public NativeArray<int> transformIndexList;

			[ReadOnly]
			public NativeArray<float> depthList;

			[ReadOnly]
			public NativeArray<float3> basePosList;

			[ReadOnly]
			public NativeArray<quaternion> baseRotList;

			[ReadOnly]
			public NativeArray<int> colliderList;

			[ReadOnly]
			public NativeArray<float3> bonePosList;

			[ReadOnly]
			public NativeArray<quaternion> boneRotList;

			[ReadOnly]
			public NativeArray<float3> boneSclList;

			[ReadOnly]
			public NativeArray<PhysicsManagerTeamData.TeamData> teamDataList;

			[ReadOnly]
			public NativeArray<int> skinningBoneList;

			[WriteOnly]
			public NativeArray<float3> outNextPosList;

			public NativeArray<float3> posList;

			public void Execute(int index)
			{
				float3 float5 = nextPosList[index];
				outNextPosList[index] = float5;
				PhysicsManagerParticleData.ParticleFlag particleFlag = flagList[index];
				if (!particleFlag.IsValid() || particleFlag.IsFixed() || particleFlag.IsCollider())
				{
					return;
				}
				int index2 = teamIdList[index];
				PhysicsManagerTeamData.TeamData teamData = teamDataList[index2];
				if (!teamData.IsActive() || teamData.penetrationGroupIndex < 0 || !teamData.IsUpdate(runCount))
				{
					return;
				}
				GroupData groupData = groupList[teamData.penetrationGroupIndex];
				if (groupData.active == 0)
				{
					return;
				}
				int num = index - teamData.particleChunk.startIndex;
				float3 float6 = float5;
				float num2 = depthList[index];
				float num3 = groupData.radius.Evaluate(num2);
				float num4 = groupData.distance.Evaluate(num2);
				float3 scaleDirection = teamData.scaleDirection;
				float scaleRatio = teamData.scaleRatio;
				num4 *= scaleRatio;
				num3 *= scaleRatio;
				if (groupData.mode == 0)
				{
					ReferenceDataIndex referenceDataIndex = refDataList[groupData.refDataChunk.startIndex + num];
					if (referenceDataIndex.count > 0)
					{
						float3 float7 = basePosList[index];
						quaternion q = baseRotList[index];
						int startIndex = referenceDataIndex.startIndex;
						PenetrationData penetrationData = dataList[groupData.dataChunk.startIndex + startIndex];
						if (penetrationData.IsValid())
						{
							float3 float8 = math.mul(q, penetrationData.localDir * scaleDirection);
							float3 float9 = float7 + float8 * (num4 - num3);
							float3 float10 = float5 - float9;
							float num5 = math.length(float10);
							if (num5 > num3)
							{
								float10 *= num3 / num5;
								float5 = float9 + float10;
							}
						}
					}
				}
				else if (groupData.mode == 1)
				{
					ReferenceDataIndex referenceDataIndex2 = refDataList[groupData.refDataChunk.startIndex + num];
					if (referenceDataIndex2.count > 0)
					{
						float3 c = 0;
						int num6 = 0;
						int num7 = referenceDataIndex2.startIndex;
						int num8 = 0;
						while (num8 < referenceDataIndex2.count)
						{
							PenetrationData data = dataList[groupData.dataChunk.startIndex + num7];
							if (data.IsValid())
							{
								int num9 = colliderList[teamData.colliderChunk.startIndex + data.colliderIndex];
								if (flagList[num9].IsValid())
								{
									c += InverseSpherePosition(ref data, scaleRatio, scaleDirection, num4, num9, num3);
									num6++;
								}
							}
							num8++;
							num7++;
						}
						if (num6 > 0)
						{
							c /= (float)num6;
							float3 float11 = InverseSpherePenetration(c, num3, float5) - float5;
							float5 += float11;
						}
					}
				}
				else if (groupData.mode == 2 && num2 <= groupData.maxDepth)
				{
					float3 obj = basePosList[index];
					quaternion q2 = baseRotList[index];
					float3 v = bonePenetrationDataList[groupData.bonePenetrationDataChunk.startIndex + num];
					float3 float12 = math.mul(q2, v);
					float3 float13 = obj + float12 * (num3 - math.min(num4, num3));
					float3 float14 = float5 - float13;
					float num10 = math.length(float14);
					if (num10 > num3)
					{
						float14 *= num3 / num10;
						float5 = float13 + float14;
					}
					posList[index] += (float5 - float6) * 0.7f;
				}
				outNextPosList[index] = float5;
			}

			private float3 InverseSpherePosition(ref PenetrationData data, float teamScale, float3 scaleDirection, float distance, int cindex, float cr)
			{
				float3 float5 = nextPosList[cindex];
				quaternion q = nextRotList[cindex];
				int index = transformIndexList[cindex];
				float3 float6 = boneSclList[index];
				float3 float7 = math.mul(q, data.localPos * float6) + float5;
				float3 float8 = math.mul(q, data.localDir * scaleDirection);
				return float7 + float8 * (data.distance * teamScale - distance + cr);
			}

			private float3 InverseSpherePenetration(float3 c, float cr, float3 nextpos)
			{
				float3 float5 = nextpos - c;
				float num = math.length(float5);
				if (num > cr)
				{
					float5 *= cr / num;
					return c + float5;
				}
				return nextpos;
			}
		}

		private FixedChunkNativeArray<PenetrationData> dataList;

		private FixedChunkNativeArray<ReferenceDataIndex> refDataList;

		private FixedChunkNativeArray<float3> bonePenetrationDataList;

		public FixedNativeList<GroupData> groupList;

		public override void Create()
		{
			groupList = new FixedNativeList<GroupData>();
			dataList = new FixedChunkNativeArray<PenetrationData>();
			refDataList = new FixedChunkNativeArray<ReferenceDataIndex>();
			bonePenetrationDataList = new FixedChunkNativeArray<float3>();
		}

		public override void Release()
		{
			groupList.Dispose();
			dataList.Dispose();
			refDataList.Dispose();
			bonePenetrationDataList.Dispose();
		}

		public int AddGroup(int teamId, bool active, ClothParams.PenetrationMode mode, BezierParam distance, BezierParam radius, float maxDepth, PenetrationData[] moveLimitDataList, ReferenceDataIndex[] refDataArray, float3[] bonePenetrationDataArray)
		{
			GroupData element = default;
			element.teamId = teamId;
			element.active = (active ? 1 : 0);
			element.mode = (int)mode;
			element.distance.Setup(distance);
			element.radius.Setup(radius);
			element.maxDepth = maxDepth;
			if (moveLimitDataList != null && moveLimitDataList.Length != 0)
			{
				element.dataChunk = dataList.AddChunk(moveLimitDataList.Length);
				element.refDataChunk = refDataList.AddChunk(refDataArray.Length);
				dataList.ToJobArray().CopyFromFast(element.dataChunk.startIndex, moveLimitDataList);
				refDataList.ToJobArray().CopyFromFast(element.refDataChunk.startIndex, refDataArray);
			}
			if (bonePenetrationDataArray != null && bonePenetrationDataArray.Length != 0)
			{
				element.bonePenetrationDataChunk = bonePenetrationDataList.AddChunk(bonePenetrationDataArray.Length);
				bonePenetrationDataList.ToJobArray().CopyFromFast(element.bonePenetrationDataChunk.startIndex, bonePenetrationDataArray);
			}
			return groupList.Add(element);
		}

		public override void RemoveTeam(int teamId)
		{
			int penetrationGroupIndex = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId].penetrationGroupIndex;
			if (penetrationGroupIndex >= 0)
			{
				GroupData groupData = groupList[penetrationGroupIndex];
				dataList.RemoveChunk(groupData.dataChunk);
				refDataList.RemoveChunk(groupData.refDataChunk);
				bonePenetrationDataList.RemoveChunk(groupData.bonePenetrationDataChunk);
				groupList.Remove(penetrationGroupIndex);
			}
		}

		public void ChangeParam(int teamId, bool active, BezierParam distance, BezierParam radius, float maxDepth)
		{
			int penetrationGroupIndex = base.Manager.Team.teamDataList[teamId].penetrationGroupIndex;
			if (penetrationGroupIndex >= 0)
			{
				GroupData value = groupList[penetrationGroupIndex];
				value.active = (active ? 1 : 0);
				value.distance.Setup(distance);
				value.radius.Setup(radius);
				value.maxDepth = maxDepth;
				groupList[penetrationGroupIndex] = value;
			}
		}

		public override JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, JobHandle jobHandle)
		{
			if (groupList.Count == 0)
			{
				return jobHandle;
			}
			jobHandle = new PenetrationJob
			{
				runCount = runCount,
				groupList = groupList.ToJobArray(),
				dataList = dataList.ToJobArray(),
				refDataList = refDataList.ToJobArray(),
				bonePenetrationDataList = bonePenetrationDataList.ToJobArray(),
				flagList = base.Manager.Particle.flagList.ToJobArray(),
				teamIdList = base.Manager.Particle.teamIdList.ToJobArray(),
				nextPosList = base.Manager.Particle.InNextPosList.ToJobArray(),
				nextRotList = base.Manager.Particle.InNextRotList.ToJobArray(),
				transformIndexList = base.Manager.Particle.transformIndexList.ToJobArray(),
				depthList = base.Manager.Particle.depthList.ToJobArray(),
				basePosList = base.Manager.Particle.basePosList.ToJobArray(),
				baseRotList = base.Manager.Particle.baseRotList.ToJobArray(),
				colliderList = base.Manager.Team.colliderList.ToJobArray(),
				bonePosList = base.Manager.Bone.bonePosList.ToJobArray(),
				boneRotList = base.Manager.Bone.boneRotList.ToJobArray(),
				boneSclList = base.Manager.Bone.boneSclList.ToJobArray(),
				teamDataList = base.Manager.Team.teamDataList.ToJobArray(),
				skinningBoneList = base.Manager.Team.skinningBoneList.ToJobArray(),
				outNextPosList = base.Manager.Particle.OutNextPosList.ToJobArray(),
				posList = base.Manager.Particle.posList.ToJobArray()
			}.Schedule(base.Manager.Particle.Length, 64, jobHandle);
			base.Manager.Particle.SwitchingNextPosList();
			return jobHandle;
		}
	}
}
