using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	public class RenderMeshWorker : PhysicsManagerWorker
	{
		[BurstCompile]
		private struct CalcVertexUseFlagJob : IJobParallelFor
		{
			public uint updateFlag;

			public NativeArray<PhysicsManagerMeshData.RenderMeshInfo> renderMeshInfoList;

			[ReadOnly]
			public NativeArray<PhysicsManagerMeshData.SharedRenderMeshInfo> sharedRenderMeshInfoList;

			[ReadOnly]
			public NativeArray<byte> virtualVertexUseList;

			[ReadOnly]
			public NativeArray<byte> virtualVertexFixList;

			[ReadOnly]
			public NativeArray<uint> sharedChildVertexInfoList;

			[ReadOnly]
			public NativeArray<MeshData.VertexWeight> sharedChildVertexWeightList;

			[ReadOnly]
			public NativeArray<float3> sharedRenderVertices;

			[ReadOnly]
			public NativeArray<float3> sharedRenderNormals;

			[ReadOnly]
			public NativeArray<float4> sharedRenderTangents;

			[ReadOnly]
			public NativeArray<byte> sharedBonesPerVertexList;

			[ReadOnly]
			public NativeArray<int> sharedBonesPerVertexStartList;

			[ReadOnly]
			public NativeArray<BoneWeight1> sharedBoneWeightList;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<float3> renderPosList;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<float3> renderNormalList;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<float4> renderTangentList;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<BoneWeight1> renderBoneWeightList;

			[NativeDisableParallelForRestriction]
			public NativeArray<uint> renderVertexFlagList;

			public void Execute(int rmindex)
			{
				PhysicsManagerMeshData.RenderMeshInfo value = renderMeshInfoList[rmindex];
				if (!value.IsUse() || !value.IsFlag(updateFlag))
				{
					return;
				}
				PhysicsManagerMeshData.SharedRenderMeshInfo sharedRenderMeshInfo = sharedRenderMeshInfoList[value.renderSharedMeshIndex];
				int4 int5 = default;
				for (int i = 0; i < value.vertexChunk.dataLength; i++)
				{
					int index = value.vertexChunk.startIndex + i;
					uint num = renderVertexFlagList[index];
					num &= 0xFFFF;
					uint num2 = 65536u;
					for (int j = 0; j < 4; j++)
					{
						if (value.IsLinkMesh(j))
						{
							int5.x = value.childMeshVertexStartIndex[j];
							int5.y = value.childMeshWeightStartIndex[j];
							int5.z = value.virtualMeshVertexStartIndex[j];
							int5.w = value.sharedVirtualMeshVertexStartIndex[j];
							int y = int5.y;
							int z = int5.z;
							int index2 = int5.x + i;
							uint pack = sharedChildVertexInfoList[index2];
							int num3 = DataUtility.Unpack4_28Hi(pack);
							int num4 = DataUtility.Unpack4_28Low(pack);
							int num5 = 0;
							int num6 = num3 * 75 / 100;
							int k;
							for (k = 0; k < num3; k++)
							{
								int index3 = z + sharedChildVertexWeightList[y + num4 + k].parentIndex;
								if (virtualVertexUseList[index3] == 0)
								{
									break;
								}
								if (virtualVertexFixList[index3] > 0)
								{
									num5++;
									if (num5 > num6)
									{
										break;
									}
								}
							}
							if (num3 == k)
							{
								num |= num2;
							}
						}
						num2 <<= 1;
					}
					renderVertexFlagList[index] = num;
					int index4 = value.sharedRenderMeshVertexStartIndex + i;
					if ((num & 0xFFFF0000u) == 0)
					{
						float3 value2 = sharedRenderVertices[index4];
						renderPosList[index] = value2;
						float3 value3 = sharedRenderNormals[index4];
						renderNormalList[index] = value3;
						renderTangentList[index] = sharedRenderTangents[index4];
					}
					if (!sharedRenderMeshInfo.IsSkinning())
					{
						continue;
					}
					int index5 = sharedRenderMeshInfo.bonePerVertexChunk.startIndex + i;
					int num7 = sharedBonesPerVertexStartList[index5];
					int num8 = value.boneWeightsChunk.startIndex + num7;
					int num9 = sharedRenderMeshInfo.boneWeightsChunk.startIndex + num7;
					int rendererBoneIndex = sharedRenderMeshInfo.rendererBoneIndex;
					int num10 = sharedBonesPerVertexList[index5];
					if ((num & 0xFFFF0000u) == 0)
					{
						for (int l = 0; l < num10; l++)
						{
							renderBoneWeightList[num8 + l] = sharedBoneWeightList[num9 + l];
						}
						continue;
					}
					for (int m = 0; m < num10; m++)
					{
						BoneWeight1 value4 = sharedBoneWeightList[num9 + m];
						value4.boneIndex = rendererBoneIndex;
						renderBoneWeightList[num8 + m] = value4;
					}
				}
				value.SetFlag(updateFlag, sw: false);
				renderMeshInfoList[rmindex] = value;
			}
		}

		[BurstCompile]
		private struct CollectLocalPositionNormalTangentForEachMeshJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<PhysicsManagerMeshData.RenderMeshInfo> renderMeshInfoList;

			[ReadOnly]
			public NativeArray<float3> transformPosList;

			[ReadOnly]
			public NativeArray<quaternion> transformRotList;

			[ReadOnly]
			public NativeArray<float3> transformSclList;

			[ReadOnly]
			public NativeArray<uint> sharedChildVertexInfoList;

			[ReadOnly]
			public NativeArray<MeshData.VertexWeight> sharedChildVertexWeightList;

			[ReadOnly]
			public NativeArray<float3> virtualPosList;

			[ReadOnly]
			public NativeArray<quaternion> virtualRotList;

			[ReadOnly]
			public NativeArray<uint> renderVertexFlagList;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<float3> renderPosList;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<float3> renderNormalList;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<float4> renderTangentList;

			public void Execute(int rmindex)
			{
				PhysicsManagerMeshData.RenderMeshInfo r_minfo = renderMeshInfoList[rmindex];
				if (!r_minfo.IsUse() || r_minfo.IsPause())
				{
					return;
				}
				int transformIndex = r_minfo.transformIndex;
				float3 tpos = transformPosList[transformIndex];
				quaternion trot = transformRotList[transformIndex];
				float3 tscl = transformSclList[transformIndex];
				quaternion itrot = math.inverse(trot);
				bool calcNormal = r_minfo.IsFlag(8u);
				bool calcTangent = r_minfo.IsFlag(16u);
				float scaleRatio = ((r_minfo.baseScale > 0f) ? (math.length(tscl) / r_minfo.baseScale) : 1f);
				float3 scaleDirection = math.sign(tscl);
				for (int i = 0; i < r_minfo.vertexChunk.dataLength; i++)
				{
					int num = r_minfo.vertexChunk.startIndex + i;
					uint num2 = renderVertexFlagList[num];
					if ((num2 & 0xFFFF0000u) != 0)
					{
						CollectionVertex(in r_minfo, in sharedChildVertexInfoList, in sharedChildVertexWeightList, in virtualPosList, in virtualRotList, in tpos, in trot, in tscl, in itrot, scaleRatio, in scaleDirection, calcNormal, calcTangent, num, i, num2, ref renderPosList, ref renderNormalList, ref renderTangentList);
					}
				}
			}
		}

		[BurstCompile]
		private struct CollectLocalPositionNormalTangentForEachVertexJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<PhysicsManagerMeshData.RenderMeshInfo> renderMeshInfoList;

			[ReadOnly]
			public NativeArray<float3> transformPosList;

			[ReadOnly]
			public NativeArray<quaternion> transformRotList;

			[ReadOnly]
			public NativeArray<float3> transformSclList;

			[ReadOnly]
			public NativeArray<uint> sharedChildVertexInfoList;

			[ReadOnly]
			public NativeArray<MeshData.VertexWeight> sharedChildVertexWeightList;

			[ReadOnly]
			public NativeArray<float3> virtualPosList;

			[ReadOnly]
			public NativeArray<quaternion> virtualRotList;

			[ReadOnly]
			public NativeArray<uint> renderVertexFlagList;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<float3> renderPosList;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<float3> renderNormalList;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<float4> renderTangentList;

			public void Execute(int vindex)
			{
				uint num = renderVertexFlagList[vindex];
				if ((num & 0xFFFF0000u) != 0)
				{
					int index = DataUtility.Unpack16Low(num) - 1;
					PhysicsManagerMeshData.RenderMeshInfo r_minfo = renderMeshInfoList[index];
					if (r_minfo.IsUse() && !r_minfo.IsPause())
					{
						bool calcNormal = r_minfo.IsFlag(8u);
						bool calcTangent = r_minfo.IsFlag(16u);
						int transformIndex = r_minfo.transformIndex;
						float3 tpos = transformPosList[transformIndex];
						quaternion trot = transformRotList[transformIndex];
						float3 tscl = transformSclList[transformIndex];
						quaternion itrot = math.inverse(trot);
						float scaleRatio = ((r_minfo.baseScale > 0f) ? (math.length(tscl) / r_minfo.baseScale) : 1f);
						float3 scaleDirection = math.sign(tscl);
						int i = vindex - r_minfo.vertexChunk.startIndex;
						CollectionVertex(in r_minfo, in sharedChildVertexInfoList, in sharedChildVertexWeightList, in virtualPosList, in virtualRotList, in tpos, in trot, in tscl, in itrot, scaleRatio, in scaleDirection, calcNormal, calcTangent, vindex, i, num, ref renderPosList, ref renderNormalList, ref renderTangentList);
					}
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
			return base.Manager.Mesh.renderMeshInfoList.Count < base.Manager.UpdateTime.WorkerMaximumCount * 3;
		}

		public override void Warmup()
		{
			if (base.Manager.Mesh.renderMeshInfoList.Count != 0)
			{
				CalcVertexUseFlagJob jobData = new CalcVertexUseFlagJob
				{
					updateFlag = (uint)(16777216 << base.Manager.Compute.SwapIndex),
					renderMeshInfoList = base.Manager.Mesh.renderMeshInfoList.ToJobArray(),
					sharedRenderMeshInfoList = base.Manager.Mesh.sharedRenderMeshInfoList.ToJobArray(),
					virtualVertexUseList = base.Manager.Mesh.virtualVertexUseList.ToJobArray(),
					virtualVertexFixList = base.Manager.Mesh.virtualVertexFixList.ToJobArray(),
					sharedChildVertexInfoList = base.Manager.Mesh.sharedChildVertexInfoList.ToJobArray(),
					sharedChildVertexWeightList = base.Manager.Mesh.sharedChildWeightList.ToJobArray(),
					sharedRenderVertices = base.Manager.Mesh.sharedRenderVertices.ToJobArray(),
					sharedRenderNormals = base.Manager.Mesh.sharedRenderNormals.ToJobArray(),
					sharedRenderTangents = base.Manager.Mesh.sharedRenderTangents.ToJobArray(),
					sharedBonesPerVertexList = base.Manager.Mesh.sharedBonesPerVertexList.ToJobArray(),
					sharedBonesPerVertexStartList = base.Manager.Mesh.sharedBonesPerVertexStartList.ToJobArray(),
					sharedBoneWeightList = base.Manager.Mesh.sharedBoneWeightList.ToJobArray(),
					renderPosList = base.Manager.Mesh.renderPosList.ToJobArray(),
					renderNormalList = base.Manager.Mesh.renderNormalList.ToJobArray(),
					renderTangentList = base.Manager.Mesh.renderTangentList.ToJobArray(),
					renderBoneWeightList = base.Manager.Mesh.renderBoneWeightList.ToJobArray(),
					renderVertexFlagList = base.Manager.Mesh.renderVertexFlagList.ToJobArray()
				};
				base.Manager.Compute.MasterJob = jobData.Schedule(base.Manager.Mesh.renderMeshInfoList.Length, 1, base.Manager.Compute.MasterJob);
			}
		}

		public override JobHandle PreUpdate(JobHandle jobHandle)
		{
			return jobHandle;
		}

		public override JobHandle PostUpdate(JobHandle jobHandle)
		{
			if (base.Manager.Mesh.renderMeshInfoList.Count == 0)
			{
				return jobHandle;
			}
			jobHandle = ((!IsPerformMeshProcessForEachParticle()) ? new CollectLocalPositionNormalTangentForEachMeshJob
			{
				renderMeshInfoList = base.Manager.Mesh.renderMeshInfoList.ToJobArray(),
				transformPosList = base.Manager.Bone.bonePosList.ToJobArray(),
				transformRotList = base.Manager.Bone.boneRotList.ToJobArray(),
				transformSclList = base.Manager.Bone.boneSclList.ToJobArray(),
				sharedChildVertexInfoList = base.Manager.Mesh.sharedChildVertexInfoList.ToJobArray(),
				sharedChildVertexWeightList = base.Manager.Mesh.sharedChildWeightList.ToJobArray(),
				virtualPosList = base.Manager.Mesh.virtualPosList.ToJobArray(),
				virtualRotList = base.Manager.Mesh.virtualRotList.ToJobArray(),
				renderVertexFlagList = base.Manager.Mesh.renderVertexFlagList.ToJobArray(),
				renderPosList = base.Manager.Mesh.renderPosList.ToJobArray(),
				renderNormalList = base.Manager.Mesh.renderNormalList.ToJobArray(),
				renderTangentList = base.Manager.Mesh.renderTangentList.ToJobArray()
			}.Schedule(base.Manager.Mesh.renderMeshInfoList.Length, 1, jobHandle) : new CollectLocalPositionNormalTangentForEachVertexJob
			{
				renderMeshInfoList = base.Manager.Mesh.renderMeshInfoList.ToJobArray(),
				transformPosList = base.Manager.Bone.bonePosList.ToJobArray(),
				transformRotList = base.Manager.Bone.boneRotList.ToJobArray(),
				transformSclList = base.Manager.Bone.boneSclList.ToJobArray(),
				sharedChildVertexInfoList = base.Manager.Mesh.sharedChildVertexInfoList.ToJobArray(),
				sharedChildVertexWeightList = base.Manager.Mesh.sharedChildWeightList.ToJobArray(),
				virtualPosList = base.Manager.Mesh.virtualPosList.ToJobArray(),
				virtualRotList = base.Manager.Mesh.virtualRotList.ToJobArray(),
				renderVertexFlagList = base.Manager.Mesh.renderVertexFlagList.ToJobArray(),
				renderPosList = base.Manager.Mesh.renderPosList.ToJobArray(),
				renderNormalList = base.Manager.Mesh.renderNormalList.ToJobArray(),
				renderTangentList = base.Manager.Mesh.renderTangentList.ToJobArray()
			}.Schedule(base.Manager.Mesh.renderPosList.Length, 128, jobHandle));
			return jobHandle;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void CollectionVertex(in PhysicsManagerMeshData.RenderMeshInfo r_minfo, in NativeArray<uint> sharedChildVertexInfoList, in NativeArray<MeshData.VertexWeight> sharedChildVertexWeightList, in NativeArray<float3> virtualPosList, in NativeArray<quaternion> virtualRotList, in float3 tpos, in quaternion trot, in float3 tscl, in quaternion itrot, float scaleRatio, in float3 scaleDirection, bool calcNormal, bool calcTangent, int vindex, int i, uint flag, ref NativeArray<float3> renderPosList, ref NativeArray<float3> renderNormalList, ref NativeArray<float4> renderTangentList)
		{
			float3 float5 = 0;
			float3 float6 = 0;
			float3 float7 = 0;
			float4 value = 0;
			value.w = -1f;
			int num = 0;
			uint num2 = 65536u;
			int4 int5 = default;
			for (int j = 0; j < 4; j++)
			{
				if (r_minfo.IsLinkMesh(j))
				{
					int5.x = r_minfo.childMeshVertexStartIndex[j];
					int5.y = r_minfo.childMeshWeightStartIndex[j];
					int5.z = r_minfo.virtualMeshVertexStartIndex[j];
					int5.w = r_minfo.sharedVirtualMeshVertexStartIndex[j];
					if ((flag & num2) == 0)
					{
						num2 <<= 1;
						continue;
					}
					float3 float8 = 0;
					float3 v = 0;
					float3 v2 = 0;
					int index = int5.x + i;
					int y = int5.y;
					int z = int5.z;
					uint pack = sharedChildVertexInfoList[index];
					int num3 = DataUtility.Unpack4_28Hi(pack);
					int num4 = DataUtility.Unpack4_28Low(pack);
					if (calcTangent)
					{
						for (int k = 0; k < num3; k++)
						{
							MeshData.VertexWeight vertexWeight = sharedChildVertexWeightList[y + num4 + k];
							float3 float9 = virtualPosList[z + vertexWeight.parentIndex];
							quaternion q = virtualRotList[z + vertexWeight.parentIndex];
							float8 += (float9 + math.mul(q, vertexWeight.localPos * scaleDirection * scaleRatio)) * vertexWeight.weight;
							v += math.mul(q, vertexWeight.localNor * scaleDirection) * vertexWeight.weight;
							v2 += math.mul(q, vertexWeight.localTan * scaleDirection) * vertexWeight.weight;
						}
						float8 = math.mul(itrot, float8 - tpos) / tscl;
						v = math.mul(itrot, v);
						v2 = math.mul(itrot, v2);
						v *= scaleDirection;
						v2 *= scaleDirection;
						float5 += float8;
						float6 += v;
						float7 += v2;
					}
					else if (calcNormal)
					{
						for (int l = 0; l < num3; l++)
						{
							MeshData.VertexWeight vertexWeight2 = sharedChildVertexWeightList[y + num4 + l];
							float3 float10 = virtualPosList[z + vertexWeight2.parentIndex];
							quaternion q2 = virtualRotList[z + vertexWeight2.parentIndex];
							float8 += (float10 + math.mul(q2, vertexWeight2.localPos * scaleDirection * scaleRatio)) * vertexWeight2.weight;
							v += math.mul(q2, vertexWeight2.localNor * scaleDirection) * vertexWeight2.weight;
						}
						float8 = math.mul(itrot, float8 - tpos) / tscl;
						v = math.mul(itrot, v);
						v *= scaleDirection;
						float5 += float8;
						float6 += v;
					}
					else
					{
						for (int m = 0; m < num3; m++)
						{
							MeshData.VertexWeight vertexWeight3 = sharedChildVertexWeightList[y + num4 + m];
							float3 float11 = virtualPosList[z + vertexWeight3.parentIndex];
							quaternion q3 = virtualRotList[z + vertexWeight3.parentIndex];
							float8 += (float11 + math.mul(q3, vertexWeight3.localPos * scaleDirection * scaleRatio)) * vertexWeight3.weight;
						}
						float8 = math.mul(itrot, float8 - tpos) / tscl;
						float5 += float8;
					}
					num++;
				}
				num2 <<= 1;
			}
			if (num > 0)
			{
				float3 value2 = float5 / num;
				renderPosList[vindex] = value2;
				float3 float12 = 0;
				if (calcTangent)
				{
					float12 = float6 / num;
					renderNormalList[vindex] = float12;
					value.xyz = float7 / num;
					renderTangentList[vindex] = value;
				}
				else if (calcNormal)
				{
					float12 = float6 / num;
					renderNormalList[vindex] = float12;
				}
			}
		}
	}
}
