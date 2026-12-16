using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class VirtualMeshWorker : PhysicsManagerWorker
	{
		[BurstCompile]
		private struct ReadMeshPositionJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList;

			[ReadOnly]
			public NativeArray<PhysicsManagerMeshData.SharedVirtualMeshInfo> sharedVirtualMeshInfoList;

			[ReadOnly]
			public NativeArray<short> virtualVertexMeshIndexList;

			[ReadOnly]
			public NativeArray<byte> virtualVertexUseList;

			[ReadOnly]
			public NativeArray<int> virtualTransformIndexList;

			[ReadOnly]
			public NativeArray<uint> sharedVirtualVertexInfoList;

			[ReadOnly]
			public NativeArray<MeshData.VertexWeight> sharedVirtualWeightList;

			[ReadOnly]
			public NativeArray<float3> transformPosList;

			[ReadOnly]
			public NativeArray<quaternion> transformRotList;

			[ReadOnly]
			public NativeArray<float3> transformSclList;

			[WriteOnly]
			public NativeArray<float3> virtualPosList;

			[WriteOnly]
			public NativeArray<quaternion> virtualRotList;

			[WriteOnly]
			public NativeArray<byte> virtualVertexFlagList;

			public void Execute(int vindex)
			{
				if (virtualVertexUseList[vindex] == 0)
				{
					return;
				}
				int num = virtualVertexMeshIndexList[vindex];
				PhysicsManagerMeshData.VirtualMeshInfo virtualMeshInfo = virtualMeshInfoList[num - 1];
				if (!virtualMeshInfo.IsUse() || virtualMeshInfo.IsPause())
				{
					return;
				}
				virtualVertexFlagList[vindex] = 0;
				PhysicsManagerMeshData.SharedVirtualMeshInfo sharedVirtualMeshInfo = sharedVirtualMeshInfoList[virtualMeshInfo.sharedVirtualMeshIndex];
				int num2 = vindex - virtualMeshInfo.vertexChunk.startIndex;
				int index = sharedVirtualMeshInfo.vertexChunk.startIndex + num2;
				int startIndex = sharedVirtualMeshInfo.weightChunk.startIndex;
				int startIndex2 = virtualMeshInfo.boneChunk.startIndex;
				float3 value = 0;
				float3 forward = 0;
				float3 up = 0;
				uint pack = sharedVirtualVertexInfoList[index];
				int num3 = DataUtility.Unpack4_28Hi(pack);
				int num4 = DataUtility.Unpack4_28Low(pack);
				for (int i = 0; i < num3; i++)
				{
					MeshData.VertexWeight vertexWeight = sharedVirtualWeightList[startIndex + num4 + i];
					int index2 = virtualTransformIndexList[startIndex2 + vertexWeight.parentIndex];
					float3 float5 = transformPosList[index2];
					quaternion q = transformRotList[index2];
					float3 float6 = transformSclList[index2];
					value += (float5 + math.mul(q, vertexWeight.localPos * float6)) * vertexWeight.weight;
					if (float6.x < 0f || float6.y < 0f || float6.z < 0f)
					{
						quaternion q2 = new quaternion(quaternion.LookRotation(vertexWeight.localNor, vertexWeight.localTan).value * new float4(-math.sign(float6), 1f));
						forward += math.mul(q, math.mul(q2, new float3(0f, 0f, 1f))) * vertexWeight.weight;
						up += math.mul(q, math.mul(q2, new float3(0f, 1f, 0f))) * vertexWeight.weight;
					}
					else
					{
						forward += math.mul(q, vertexWeight.localNor) * vertexWeight.weight;
						up += math.mul(q, vertexWeight.localTan) * vertexWeight.weight;
					}
				}
				virtualPosList[vindex] = value;
				virtualRotList[vindex] = quaternion.LookRotation(forward, up);
			}
		}

		[BurstCompile]
		private struct CalcMeshTriangleNormalTangentJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList;

			[ReadOnly]
			public NativeArray<PhysicsManagerMeshData.SharedVirtualMeshInfo> sharedVirtualMeshInfoList;

			[ReadOnly]
			public NativeArray<ushort> virtualTriangleMeshIndexList;

			[ReadOnly]
			public NativeArray<byte> virtualVertexUseList;

			[ReadOnly]
			public NativeArray<float3> virtualPosList;

			[ReadOnly]
			public NativeArray<int> sharedTriangles;

			[ReadOnly]
			public NativeArray<float2> sharedMeshUv;

			[WriteOnly]
			public NativeArray<float3> virtualTriangleNormalList;

			[WriteOnly]
			public NativeArray<float3> virtualTriangleTangentList;

			[ReadOnly]
			public NativeArray<float3> transformSclList;

			public void Execute(int tindex)
			{
				int num = virtualTriangleMeshIndexList[tindex];
				if (num == 0)
				{
					return;
				}
				PhysicsManagerMeshData.VirtualMeshInfo virtualMeshInfo = virtualMeshInfoList[num - 1];
				if (!virtualMeshInfo.IsUse() || virtualMeshInfo.IsPause())
				{
					return;
				}
				PhysicsManagerMeshData.SharedVirtualMeshInfo sharedVirtualMeshInfo = sharedVirtualMeshInfoList[virtualMeshInfo.sharedVirtualMeshIndex];
				int startIndex = virtualMeshInfo.vertexChunk.startIndex;
				int startIndex2 = sharedVirtualMeshInfo.vertexChunk.startIndex;
				int startIndex3 = sharedVirtualMeshInfo.triangleChunk.startIndex;
				int num2 = tindex - virtualMeshInfo.triangleChunk.startIndex;
				int num3 = sharedTriangles[startIndex3 + num2 * 3];
				int num4 = sharedTriangles[startIndex3 + num2 * 3 + 1];
				int num5 = sharedTriangles[startIndex3 + num2 * 3 + 2];
				int index = startIndex + num3;
				int index2 = startIndex + num4;
				int index3 = startIndex + num5;
				if (virtualVertexUseList[index] != 0 && virtualVertexUseList[index2] != 0 && virtualVertexUseList[index3] != 0)
				{
					float3 float5 = virtualPosList[index];
					float3 float6 = virtualPosList[index2];
					float3 float7 = virtualPosList[index3];
					float3 obj = float6 - float5;
					float3 y = float7 - float5;
					float3 x = obj * 1000f;
					y *= 1000f;
					float3 float8 = math.normalize(math.cross(x, y));
					float2 float9 = sharedMeshUv[startIndex2 + num3];
					float2 float10 = sharedMeshUv[startIndex2 + num4];
					float2 obj2 = sharedMeshUv[startIndex2 + num5];
					float3 float11 = float6 - float5;
					float3 float12 = float7 - float5;
					float2 float13 = float10 - float9;
					float2 float14 = obj2 - float9;
					float num6 = float13.x * float14.y - float13.y * float14.x;
					float3 float15 = 1;
					if (num6 != 0f)
					{
						float num7 = 1f / num6;
						float15 = new float3(float11.x * float14.y + float12.x * (0f - float13.y), float11.y * float14.y + float12.y * (0f - float13.y), float11.z * float14.y + float12.z * (0f - float13.y)) * num7;
						float15 = -float15;
					}
					float3 float16 = transformSclList[virtualMeshInfo.transformIndex];
					if (float16.x < 0f)
					{
						float8 = -float8;
					}
					else if (float16.y < 0f)
					{
						float8 = -float8;
						float15 = -float15;
					}
					virtualTriangleNormalList[tindex] = float8;
					virtualTriangleTangentList[tindex] = float15;
				}
			}
		}

		[BurstCompile]
		private struct CalcVertexNormalTangentFromTriangleJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList;

			[ReadOnly]
			public NativeArray<PhysicsManagerMeshData.SharedVirtualMeshInfo> sharedVirtualMeshInfoList;

			[ReadOnly]
			public NativeArray<short> virtualVertexMeshIndexList;

			[ReadOnly]
			public NativeArray<byte> virtualVertexUseList;

			[ReadOnly]
			public NativeArray<byte> virtualVertexFlagList;

			[ReadOnly]
			public NativeArray<uint> sharedVirtualVertexToTriangleInfoList;

			[ReadOnly]
			public NativeArray<int> sharedVirtualVertexToTriangleIndexList;

			[ReadOnly]
			public NativeArray<float3> virtualTriangleNormalList;

			[ReadOnly]
			public NativeArray<float3> virtualTriangleTangentList;

			[WriteOnly]
			public NativeArray<quaternion> virtualRotList;

			public void Execute(int vindex)
			{
				if (virtualVertexFlagList[vindex] == 0 || virtualVertexUseList[vindex] == 0)
				{
					return;
				}
				int num = virtualVertexMeshIndexList[vindex];
				PhysicsManagerMeshData.VirtualMeshInfo virtualMeshInfo = virtualMeshInfoList[num - 1];
				if (!virtualMeshInfo.IsUse() || virtualMeshInfo.IsPause())
				{
					return;
				}
				PhysicsManagerMeshData.SharedVirtualMeshInfo sharedVirtualMeshInfo = sharedVirtualMeshInfoList[virtualMeshInfo.sharedVirtualMeshIndex];
				int startIndex = sharedVirtualMeshInfo.vertexChunk.startIndex;
				int num2 = vindex - virtualMeshInfo.vertexChunk.startIndex;
				int startIndex2 = virtualMeshInfo.triangleChunk.startIndex;
				uint pack = sharedVirtualVertexToTriangleInfoList[startIndex + num2];
				int num3 = DataUtility.Unpack8_24Hi(pack);
				int num4 = DataUtility.Unpack8_24Low(pack);
				if (num3 != 0)
				{
					num4 += sharedVirtualMeshInfo.vertexToTriangleChunk.startIndex;
					float3 x = 0;
					float3 x2 = 0;
					for (int i = 0; i < num3; i++)
					{
						int index = sharedVirtualVertexToTriangleIndexList[num4 + i] + startIndex2;
						x += virtualTriangleNormalList[index];
						x2 += virtualTriangleTangentList[index];
					}
					if (math.lengthsq(x) > 1E-06f)
					{
						x = math.normalize(x);
						x2 = math.normalize(x2);
						virtualRotList[vindex] = quaternion.LookRotation(x, x2);
					}
				}
			}
		}

		[BurstCompile]
		private struct CalcMeshTriangleNormalTangentForEachMeshJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList;

			[ReadOnly]
			public NativeArray<PhysicsManagerMeshData.SharedVirtualMeshInfo> sharedVirtualMeshInfoList;

			[ReadOnly]
			public NativeArray<byte> virtualVertexUseList;

			[ReadOnly]
			public NativeArray<byte> virtualVertexFlagList;

			[ReadOnly]
			public NativeArray<float3> virtualPosList;

			[ReadOnly]
			public NativeArray<int> sharedTriangles;

			[ReadOnly]
			public NativeArray<float2> sharedMeshUv;

			[ReadOnly]
			public NativeArray<uint> sharedVirtualVertexToTriangleInfoList;

			[ReadOnly]
			public NativeArray<int> sharedVirtualVertexToTriangleIndexList;

			[ReadOnly]
			public NativeArray<float3> transformSclList;

			[NativeDisableParallelForRestriction]
			public NativeArray<float3> virtualTriangleNormalList;

			[NativeDisableParallelForRestriction]
			public NativeArray<float3> virtualTriangleTangentList;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<quaternion> virtualRotList;

			public void Execute(int mindex)
			{
				if (mindex == 0)
				{
					return;
				}
				PhysicsManagerMeshData.VirtualMeshInfo virtualMeshInfo = virtualMeshInfoList[mindex - 1];
				if (!virtualMeshInfo.IsUse() || virtualMeshInfo.IsPause())
				{
					return;
				}
				PhysicsManagerMeshData.SharedVirtualMeshInfo sharedVirtualMeshInfo = sharedVirtualMeshInfoList[virtualMeshInfo.sharedVirtualMeshIndex];
				int startIndex = sharedVirtualMeshInfo.vertexChunk.startIndex;
				int startIndex2 = sharedVirtualMeshInfo.triangleChunk.startIndex;
				int startIndex3 = virtualMeshInfo.vertexChunk.startIndex;
				float3 float5 = transformSclList[virtualMeshInfo.transformIndex];
				ChunkData triangleChunk = virtualMeshInfo.triangleChunk;
				int num = 0;
				int num2 = triangleChunk.startIndex;
				while (num < triangleChunk.dataLength)
				{
					int num3 = sharedTriangles[startIndex2 + num * 3];
					int num4 = sharedTriangles[startIndex2 + num * 3 + 1];
					int num5 = sharedTriangles[startIndex2 + num * 3 + 2];
					int index = startIndex3 + num3;
					int index2 = startIndex3 + num4;
					int index3 = startIndex3 + num5;
					if (virtualVertexUseList[index] != 0 && virtualVertexUseList[index2] != 0 && virtualVertexUseList[index3] != 0)
					{
						float3 float6 = virtualPosList[index];
						float3 float7 = virtualPosList[index2];
						float3 float8 = virtualPosList[index3];
						float3 obj = float7 - float6;
						float3 y = float8 - float6;
						float3 x = obj * 1000f;
						y *= 1000f;
						float3 float9 = math.normalize(math.cross(x, y));
						float2 float10 = sharedMeshUv[startIndex + num3];
						float2 float11 = sharedMeshUv[startIndex + num4];
						float2 obj2 = sharedMeshUv[startIndex + num5];
						float3 float12 = float7 - float6;
						float3 float13 = float8 - float6;
						float2 float14 = float11 - float10;
						float2 float15 = obj2 - float10;
						float num6 = float14.x * float15.y - float14.y * float15.x;
						float3 float16 = 1;
						if (num6 != 0f)
						{
							float num7 = 1f / num6;
							float16 = new float3(float12.x * float15.y + float13.x * (0f - float14.y), float12.y * float15.y + float13.y * (0f - float14.y), float12.z * float15.y + float13.z * (0f - float14.y)) * num7;
							float16 = -float16;
						}
						if (float5.x < 0f)
						{
							float9 = -float9;
						}
						else if (float5.y < 0f)
						{
							float9 = -float9;
							float16 = -float16;
						}
						virtualTriangleNormalList[num2] = float9;
						virtualTriangleTangentList[num2] = float16;
					}
					num++;
					num2++;
				}
				int startIndex4 = sharedVirtualMeshInfo.vertexToTriangleChunk.startIndex;
				ChunkData vertexChunk = virtualMeshInfo.vertexChunk;
				int num8 = 0;
				int num9 = vertexChunk.startIndex;
				while (num8 < vertexChunk.dataLength)
				{
					if (virtualVertexFlagList[num9] != 0 && virtualVertexUseList[num9] != 0)
					{
						uint pack = sharedVirtualVertexToTriangleInfoList[startIndex + num8];
						int num10 = DataUtility.Unpack8_24Hi(pack);
						int num11 = DataUtility.Unpack8_24Low(pack);
						if (num10 == 0)
						{
							break;
						}
						num11 += startIndex4;
						float3 x2 = 0;
						float3 x3 = 0;
						for (int i = 0; i < num10; i++)
						{
							int index4 = sharedVirtualVertexToTriangleIndexList[num11 + i] + triangleChunk.startIndex;
							x2 += virtualTriangleNormalList[index4];
							x3 += virtualTriangleTangentList[index4];
						}
						if (math.lengthsq(x2) > 1E-06f)
						{
							x2 = math.normalize(x2);
							x3 = math.normalize(x3);
							virtualRotList[num9] = quaternion.LookRotation(x2, x3);
						}
					}
					num8++;
					num9++;
				}
			}
		}

		public override void Create()
		{
		}

		public override void Release()
		{
		}

		public override void RemoveGroup(int group)
		{
		}

		private bool IsPerformMeshProcessForEachParticle()
		{
			return base.Manager.Mesh.virtualMeshInfoList.Count < base.Manager.UpdateTime.WorkerMaximumCount * 3;
		}

		public override void Warmup()
		{
		}

		public override JobHandle PreUpdate(JobHandle jobHandle)
		{
			if (base.Manager.Mesh.VirtualMeshUseCount == 0)
			{
				return jobHandle;
			}
			jobHandle = new ReadMeshPositionJob
			{
				virtualMeshInfoList = base.Manager.Mesh.virtualMeshInfoList.ToJobArray(),
				sharedVirtualMeshInfoList = base.Manager.Mesh.sharedVirtualMeshInfoList.ToJobArray(),
				virtualVertexMeshIndexList = base.Manager.Mesh.virtualVertexMeshIndexList.ToJobArray(),
				virtualVertexUseList = base.Manager.Mesh.virtualVertexUseList.ToJobArray(),
				virtualTransformIndexList = base.Manager.Mesh.virtualTransformIndexList.ToJobArray(),
				sharedVirtualVertexInfoList = base.Manager.Mesh.sharedVirtualVertexInfoList.ToJobArray(),
				sharedVirtualWeightList = base.Manager.Mesh.sharedVirtualWeightList.ToJobArray(),
				transformPosList = base.Manager.Bone.bonePosList.ToJobArray(),
				transformRotList = base.Manager.Bone.boneRotList.ToJobArray(),
				transformSclList = base.Manager.Bone.boneSclList.ToJobArray(),
				virtualPosList = base.Manager.Mesh.virtualPosList.ToJobArray(),
				virtualRotList = base.Manager.Mesh.virtualRotList.ToJobArray(),
				virtualVertexFlagList = base.Manager.Mesh.virtualVertexFlagList.ToJobArray()
			}.Schedule(base.Manager.Mesh.virtualPosList.Length, 64, jobHandle);
			return jobHandle;
		}

		public override JobHandle PostUpdate(JobHandle jobHandle)
		{
			if (base.Manager.Mesh.VirtualMeshUseCount == 0)
			{
				return jobHandle;
			}
			if (IsPerformMeshProcessForEachParticle())
			{
				jobHandle = new CalcMeshTriangleNormalTangentJob
				{
					virtualMeshInfoList = base.Manager.Mesh.virtualMeshInfoList.ToJobArray(),
					sharedVirtualMeshInfoList = base.Manager.Mesh.sharedVirtualMeshInfoList.ToJobArray(),
					virtualTriangleMeshIndexList = base.Manager.Mesh.virtualTriangleMeshIndexList.ToJobArray(),
					virtualVertexUseList = base.Manager.Mesh.virtualVertexUseList.ToJobArray(),
					virtualPosList = base.Manager.Mesh.virtualPosList.ToJobArray(),
					sharedTriangles = base.Manager.Mesh.sharedVirtualTriangleList.ToJobArray(),
					sharedMeshUv = base.Manager.Mesh.sharedVirtualUvList.ToJobArray(),
					virtualTriangleNormalList = base.Manager.Mesh.virtualTriangleNormalList.ToJobArray(),
					virtualTriangleTangentList = base.Manager.Mesh.virtualTriangleTangentList.ToJobArray(),
					transformSclList = base.Manager.Bone.boneSclList.ToJobArray()
				}.Schedule(base.Manager.Mesh.virtualTriangleMeshIndexList.Length, 128, jobHandle);
				jobHandle = new CalcVertexNormalTangentFromTriangleJob
				{
					virtualMeshInfoList = base.Manager.Mesh.virtualMeshInfoList.ToJobArray(),
					sharedVirtualMeshInfoList = base.Manager.Mesh.sharedVirtualMeshInfoList.ToJobArray(),
					virtualVertexMeshIndexList = base.Manager.Mesh.virtualVertexMeshIndexList.ToJobArray(),
					virtualVertexUseList = base.Manager.Mesh.virtualVertexUseList.ToJobArray(),
					virtualVertexFlagList = base.Manager.Mesh.virtualVertexFlagList.ToJobArray(),
					sharedVirtualVertexToTriangleInfoList = base.Manager.Mesh.sharedVirtualVertexToTriangleInfoList.ToJobArray(),
					sharedVirtualVertexToTriangleIndexList = base.Manager.Mesh.sharedVirtualVertexToTriangleIndexList.ToJobArray(),
					virtualTriangleNormalList = base.Manager.Mesh.virtualTriangleNormalList.ToJobArray(),
					virtualTriangleTangentList = base.Manager.Mesh.virtualTriangleTangentList.ToJobArray(),
					virtualRotList = base.Manager.Mesh.virtualRotList.ToJobArray()
				}.Schedule(base.Manager.Mesh.virtualPosList.Length, 128, jobHandle);
			}
			else
			{
				jobHandle = new CalcMeshTriangleNormalTangentForEachMeshJob
				{
					virtualMeshInfoList = base.Manager.Mesh.virtualMeshInfoList.ToJobArray(),
					sharedVirtualMeshInfoList = base.Manager.Mesh.sharedVirtualMeshInfoList.ToJobArray(),
					virtualVertexUseList = base.Manager.Mesh.virtualVertexUseList.ToJobArray(),
					virtualVertexFlagList = base.Manager.Mesh.virtualVertexFlagList.ToJobArray(),
					virtualPosList = base.Manager.Mesh.virtualPosList.ToJobArray(),
					sharedTriangles = base.Manager.Mesh.sharedVirtualTriangleList.ToJobArray(),
					sharedMeshUv = base.Manager.Mesh.sharedVirtualUvList.ToJobArray(),
					sharedVirtualVertexToTriangleInfoList = base.Manager.Mesh.sharedVirtualVertexToTriangleInfoList.ToJobArray(),
					sharedVirtualVertexToTriangleIndexList = base.Manager.Mesh.sharedVirtualVertexToTriangleIndexList.ToJobArray(),
					transformSclList = base.Manager.Bone.boneSclList.ToJobArray(),
					virtualTriangleNormalList = base.Manager.Mesh.virtualTriangleNormalList.ToJobArray(),
					virtualTriangleTangentList = base.Manager.Mesh.virtualTriangleTangentList.ToJobArray(),
					virtualRotList = base.Manager.Mesh.virtualRotList.ToJobArray()
				}.Schedule(base.Manager.Mesh.virtualMeshInfoList.Length, 1, jobHandle);
			}
			return jobHandle;
		}
	}
}
