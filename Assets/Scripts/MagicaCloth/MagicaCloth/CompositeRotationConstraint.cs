using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class CompositeRotationConstraint : PhysicsManagerConstraint
	{
		[Serializable]
		public struct RotationData
		{
			public int vertexIndex;

			public int parentVertexIndex;

			public float3 localPos;

			public quaternion localRot;

			public bool IsValid()
			{
				if (vertexIndex <= 0)
				{
					return parentVertexIndex > 0;
				}
				return true;
			}
		}

		[Serializable]
		public struct RootInfo
		{
			public ushort startIndex;

			public ushort dataLength;
		}

		public struct GroupData
		{
			public int teamId;

			public int useClamp;

			public int useRestore;

			public CurveParam maxAngle;

			public CurveParam restorePower;

			public float restoreVelocityInfluence;

			public ChunkData dataChunk;

			public ChunkData rootInfoChunk;
		}

		[BurstCompile]
		private struct RotationRootLineJob : IJobParallelFor
		{
			public float updatePower;

			public int runCount;

			public float maxMoveSpeed;

			[ReadOnly]
			public NativeArray<RotationData> dataList;

			[ReadOnly]
			public NativeArray<RootInfo> rootInfoList;

			[ReadOnly]
			public NativeArray<int> rootTeamList;

			[ReadOnly]
			public NativeArray<GroupData> groupList;

			[ReadOnly]
			public NativeArray<PhysicsManagerTeamData.TeamData> teamDataList;

			[ReadOnly]
			public NativeArray<CurveParam> teamGravityList;

			[ReadOnly]
			public NativeArray<float> depthList;

			[ReadOnly]
			public NativeArray<PhysicsManagerParticleData.ParticleFlag> flagList;

			[ReadOnly]
			public NativeArray<float> frictionList;

			[ReadOnly]
			public NativeArray<float3> basePosList;

			[ReadOnly]
			public NativeArray<quaternion> baseRotList;

			[NativeDisableParallelForRestriction]
			public NativeArray<float3> nextPosList;

			[NativeDisableParallelForRestriction]
			public NativeArray<quaternion> nextRotList;

			[NativeDisableParallelForRestriction]
			public NativeArray<float3> posList;

			[NativeDisableParallelForRestriction]
			public NativeArray<float> lengthBuffer;

			public void Execute(int rootIndex)
			{
				int num = rootTeamList[rootIndex];
				if (num == 0)
				{
					return;
				}
				PhysicsManagerTeamData.TeamData teamData = teamDataList[num];
				if (!teamData.IsActive() || teamData.compositeRotationGroupIndex < 0 || !teamData.IsUpdate(runCount))
				{
					return;
				}
				GroupData groupData = groupList[teamData.compositeRotationGroupIndex];
				if (groupData.useClamp == 0 && groupData.useRestore == 0)
				{
					return;
				}
				bool flag = teamData.IsFlag(8u);
				RootInfo rootInfo = rootInfoList[rootIndex];
				int num2 = rootInfo.startIndex + groupData.dataChunk.startIndex;
				int dataLength = rootInfo.dataLength;
				int startIndex = teamData.particleChunk.startIndex;
				if (groupData.useClamp == 1)
				{
					for (int i = 0; i < dataLength; i++)
					{
						RotationData rotationData = dataList[num2 + i];
						int parentVertexIndex = rotationData.parentVertexIndex;
						if (parentVertexIndex >= 0)
						{
							int vertexIndex = rotationData.vertexIndex;
							vertexIndex += startIndex;
							parentVertexIndex += startIndex;
							float3 x = nextPosList[vertexIndex];
							float3 y = nextPosList[parentVertexIndex];
							float value = math.distance(x, y);
							lengthBuffer[num2 + i] = value;
						}
					}
				}
				for (int j = 0; j < 2; j++)
				{
					for (int k = 0; k < dataLength; k++)
					{
						RotationData rotationData2 = dataList[num2 + k];
						int parentVertexIndex2 = rotationData2.parentVertexIndex;
						if (parentVertexIndex2 < 0)
						{
							continue;
						}
						int vertexIndex2 = rotationData2.vertexIndex;
						vertexIndex2 += startIndex;
						parentVertexIndex2 += startIndex;
						PhysicsManagerParticleData.ParticleFlag particleFlag = flagList[vertexIndex2];
						if (!particleFlag.IsValid())
						{
							continue;
						}
						float3 float5 = nextPosList[vertexIndex2];
						_ = nextRotList[vertexIndex2];
						float t = depthList[vertexIndex2];
						float num3 = frictionList[vertexIndex2];
						float num4 = math.saturate(1f - num3 * 0.5f);
						PhysicsManagerParticleData.ParticleFlag particleFlag2 = flagList[parentVertexIndex2];
						float3 float6 = nextPosList[parentVertexIndex2];
						quaternion quaternion2 = baseRotList[parentVertexIndex2];
						quaternion quaternion3 = nextRotList[parentVertexIndex2];
						float num5 = frictionList[parentVertexIndex2];
						float num6 = math.saturate(1f - num5 * 0.5f);
						float num7 = math.abs(teamGravityList[num].Evaluate(t));
						float3 gravityVector = ((num7 > 1E-06f) ? teamData.gravityDirection : ((float3)0));
						float3 v = rotationData2.localPos;
						quaternion localRot = rotationData2.localRot;
						if (flag)
						{
							quaternion b = baseRotList[vertexIndex2];
							float3 obj = basePosList[vertexIndex2];
							float3 float7 = basePosList[parentVertexIndex2];
							float3 x2 = obj - float7;
							if (math.lengthsq(x2) < 1E-09f)
							{
								continue;
							}
							x2 = math.normalize(x2);
							quaternion obj2 = math.inverse(quaternion2);
							v = math.mul(obj2, x2);
							localRot = math.mul(obj2, b);
						}
						else
						{
							v *= teamData.scaleDirection;
							localRot = localRot.value * teamData.quaternionScale;
						}
						if (groupData.useClamp == 1)
						{
							quaternion obj3 = (particleFlag2.IsMove() ? quaternion3 : quaternion2);
							float3 x3 = float5 - float6;
							float3 float8 = math.mul(obj3, v);
							float x4 = math.length(x3);
							float y2 = lengthBuffer[num2 + k];
							x4 = math.lerp(x4, y2, 0.5f);
							x3 = math.normalize(x3) * x4;
							float num8 = groupData.maxAngle.Evaluate(t);
							float num9 = math.radians(num8);
							float num10 = math.acos(math.dot(x3, float8));
							if (!particleFlag.IsFixed())
							{
								float3 outdir = x3;
								if (num10 > num9)
								{
									MathUtility.ClampAngle(x3, float8, num9, out outdir);
									_ = num9 / num10;
								}
								float3 obj4 = float6 + x3 * 0.5f;
								float3 float9 = obj4 - outdir * 0.5f;
								float3 obj5 = obj4 + outdir * 0.5f;
								float3 float10 = float9 - float6;
								float3 float11 = obj5 - float5;
								float10 *= num6;
								float11 *= num4;
								float num11 = math.lerp(0.5f, 0.2f, math.pow(math.saturate(num8 / 90f), 0.5f));
								if (particleFlag.IsMove())
								{
									nextPosList[vertexIndex2] = float5 + float11;
									posList[vertexIndex2] += float11 * (1f - num11);
									float5 += float11;
								}
								if (particleFlag2.IsMove())
								{
									nextPosList[parentVertexIndex2] = float6 + float10;
									posList[parentVertexIndex2] += float10 * (1f - num11);
									float6 += float10;
								}
								x3 = float5 - float6;
							}
							quaternion b2 = math.mul(obj3, localRot);
							b2 = math.mul(MathUtility.FromToRotation(float8, x3), b2);
							nextRotList[vertexIndex2] = b2;
						}
						if (groupData.useRestore == 1)
						{
							float3 float12 = float5 - float6;
							float3 float13 = math.mul(quaternion2, v);
							float num12 = groupData.restorePower.Evaluate(t);
							num12 = 1f - math.pow(1f - num12, updatePower);
							float3 float14 = math.mul(MathUtility.FromToRotation(float12, float13, num12), float12);
							float rotRatio = GetRotRatio(float13, gravityVector, num7);
							float3 obj6 = float6 + float12 * rotRatio;
							float3 float15 = obj6 - float14 * rotRatio;
							float3 obj7 = obj6 + float14 * (1f - rotRatio);
							float3 float16 = float15 - float6;
							float3 float17 = obj7 - float5;
							float16 *= num6;
							float17 *= num4;
							float restoreVelocityInfluence = groupData.restoreVelocityInfluence;
							if (particleFlag.IsMove())
							{
								nextPosList[vertexIndex2] = float5 + float17;
								posList[vertexIndex2] += float17 * (1f - restoreVelocityInfluence);
								float5 += float17;
							}
							if (particleFlag2.IsMove())
							{
								nextPosList[parentVertexIndex2] = float6 + float16;
								posList[parentVertexIndex2] += float16 * (1f - restoreVelocityInfluence);
								float6 += float16;
							}
						}
					}
				}
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			private float GetRotRatio(float3 tv, float3 gravityVector, float gravity, float minRatio = 0.25f, float maxRatio = 0.45f)
			{
				float num = math.dot(math.normalize(tv), gravityVector);
				num = num * 0.5f + 0.5f;
				float y = math.lerp(4f, 1f, math.saturate(gravity / 9.8f));
				num = math.pow(num, y);
				return math.lerp(minRatio, maxRatio, num);
			}
		}

		private FixedChunkNativeArray<RotationData> dataList;

		private FixedChunkNativeArray<RootInfo> rootInfoList;

		public FixedNativeList<GroupData> groupList;

		private FixedChunkNativeArray<int> rootTeamList;

		private FixedChunkNativeArray<float> lengthBuffer;

		public override void Create()
		{
			dataList = new FixedChunkNativeArray<RotationData>();
			rootInfoList = new FixedChunkNativeArray<RootInfo>();
			groupList = new FixedNativeList<GroupData>();
			rootTeamList = new FixedChunkNativeArray<int>();
			lengthBuffer = new FixedChunkNativeArray<float>();
		}

		public override void Release()
		{
			dataList.Dispose();
			rootInfoList.Dispose();
			groupList.Dispose();
			rootTeamList.Dispose();
			lengthBuffer.Dispose();
		}

		public int AddGroup(int teamId, bool useClamp, BezierParam maxAngle, bool useRestore, BezierParam restorePower, float velocityInfluence, RotationData[] dataArray, RootInfo[] rootInfoArray)
		{
			if (dataArray == null || dataArray.Length == 0 || rootInfoArray == null || rootInfoArray.Length == 0)
			{
				return -1;
			}
			GroupData element = default;
			element.teamId = teamId;
			element.useClamp = (useClamp ? 1 : 0);
			element.maxAngle.Setup(maxAngle);
			element.useRestore = (useRestore ? 1 : 0);
			element.restorePower.Setup(restorePower);
			element.restoreVelocityInfluence = velocityInfluence;
			element.dataChunk = dataList.AddChunk(dataArray.Length);
			element.rootInfoChunk = rootInfoList.AddChunk(rootInfoArray.Length);
			dataList.ToJobArray().CopyFromFast(element.dataChunk.startIndex, dataArray);
			rootInfoList.ToJobArray().CopyFromFast(element.rootInfoChunk.startIndex, rootInfoArray);
			int result = groupList.Add(element);
			ChunkData chunk = rootTeamList.AddChunk(rootInfoArray.Length);
			rootTeamList.Fill(chunk, teamId);
			lengthBuffer.AddChunk(dataArray.Length);
			return result;
		}

		public override void RemoveTeam(int teamId)
		{
			int compositeRotationGroupIndex = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId].compositeRotationGroupIndex;
			if (compositeRotationGroupIndex >= 0)
			{
				GroupData groupData = groupList[compositeRotationGroupIndex];
				dataList.RemoveChunk(groupData.dataChunk);
				rootInfoList.RemoveChunk(groupData.rootInfoChunk);
				rootTeamList.RemoveChunk(groupData.rootInfoChunk);
				lengthBuffer.RemoveChunk(groupData.dataChunk);
				groupList.Remove(compositeRotationGroupIndex);
			}
		}

		public void ChangeParam(int teamId, bool useClamp, BezierParam maxAngle, bool useRestore, BezierParam restorePower, float velocityInfluence)
		{
			int compositeRotationGroupIndex = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId].compositeRotationGroupIndex;
			if (compositeRotationGroupIndex >= 0)
			{
				GroupData value = groupList[compositeRotationGroupIndex];
				value.useClamp = (useClamp ? 1 : 0);
				value.maxAngle.Setup(maxAngle);
				value.useRestore = (useRestore ? 1 : 0);
				value.restorePower.Setup(restorePower);
				value.restoreVelocityInfluence = velocityInfluence;
				groupList[compositeRotationGroupIndex] = value;
			}
		}

		public override JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, JobHandle jobHandle)
		{
			if (groupList.Count > 0)
			{
				jobHandle = new RotationRootLineJob
				{
					updatePower = updatePower,
					runCount = runCount,
					maxMoveSpeed = dtime * 2f,
					dataList = dataList.ToJobArray(),
					rootInfoList = rootInfoList.ToJobArray(),
					rootTeamList = rootTeamList.ToJobArray(),
					groupList = groupList.ToJobArray(),
					teamDataList = base.Manager.Team.teamDataList.ToJobArray(),
					teamGravityList = base.Manager.Team.teamGravityList.ToJobArray(),
					depthList = base.Manager.Particle.depthList.ToJobArray(),
					flagList = base.Manager.Particle.flagList.ToJobArray(),
					frictionList = base.Manager.Particle.frictionList.ToJobArray(),
					basePosList = base.Manager.Particle.basePosList.ToJobArray(),
					baseRotList = base.Manager.Particle.baseRotList.ToJobArray(),
					nextPosList = base.Manager.Particle.InNextPosList.ToJobArray(),
					nextRotList = base.Manager.Particle.InNextRotList.ToJobArray(),
					posList = base.Manager.Particle.posList.ToJobArray(),
					lengthBuffer = lengthBuffer.ToJobArray()
				}.Schedule(rootTeamList.Length, 4, jobHandle);
			}
			return jobHandle;
		}
	}
}
