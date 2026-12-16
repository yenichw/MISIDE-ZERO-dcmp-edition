using System.Collections.Generic;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class MeshParticleWorker : PhysicsManagerWorker
	{
		private struct CreateData
		{
			public int vertexIndex;

			public int particleIndex;
		}

		[BurstCompile]
		private struct VertexToParticleJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList;

			[ReadOnly]
			public NativeArray<int> vertexToParticleList;

			[ReadOnly]
			public NativeMultiHashMap<int, int> vertexToParticleMap;

			[ReadOnly]
			public NativeArray<float3> posList;

			[ReadOnly]
			public NativeArray<quaternion> rotList;

			[ReadOnly]
			public NativeArray<short> virtualVertexMeshIndexList;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<float3> snapBasePosList;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<quaternion> snapBaseRotList;

			private NativeMultiHashMapIterator<int> iterator;

			public void Execute(int index)
			{
				int num = vertexToParticleList[index];
				if (num < 0)
				{
					return;
				}
				int num2 = virtualVertexMeshIndexList[num];
				PhysicsManagerMeshData.VirtualMeshInfo virtualMeshInfo = virtualMeshInfoList[num2 - 1];
				if (virtualMeshInfo.IsUse() && !virtualMeshInfo.IsPause() && vertexToParticleMap.TryGetFirstValue(num, out var item, out iterator))
				{
					float3 value = posList[num];
					quaternion value2 = rotList[num];
					do
					{
						snapBasePosList[item] = value;
						snapBaseRotList[item] = value2;
					}
					while (vertexToParticleMap.TryGetNextValue(out item, ref iterator));
				}
			}
		}

		[BurstCompile]
		private struct ParticleToVertexJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<int> vertexToParticleList;

			[ReadOnly]
			public NativeMultiHashMap<int, int> vertexToParticleMap;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<float3> virtualPosList;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<quaternion> virtualRotList;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<byte> virtualVertexFlagList;

			[ReadOnly]
			public NativeArray<short> virtualVertexMeshIndexList;

			[ReadOnly]
			public NativeArray<PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList;

			[ReadOnly]
			public NativeArray<PhysicsManagerTeamData.TeamData> teamDataList;

			[ReadOnly]
			public NativeArray<int> teamIdList;

			[ReadOnly]
			public NativeArray<PhysicsManagerParticleData.ParticleFlag> particleFlagList;

			[ReadOnly]
			public NativeArray<float3> particlePosList;

			[ReadOnly]
			public NativeArray<quaternion> particleRotList;

			private NativeMultiHashMapIterator<int> iterator;

			public void Execute(int index)
			{
				int num = vertexToParticleList[index];
				if (num < 0)
				{
					return;
				}
				int num2 = virtualVertexMeshIndexList[num];
				PhysicsManagerMeshData.VirtualMeshInfo virtualMeshInfo = virtualMeshInfoList[num2 - 1];
				if (!virtualMeshInfo.IsUse() || virtualMeshInfo.IsPause() || !vertexToParticleMap.TryGetFirstValue(num, out var item, out iterator))
				{
					return;
				}
				float3 value = 0;
				float3 x = 0;
				float3 x2 = 0;
				int num3 = 0;
				do
				{
					if (particleFlagList[item].IsKinematic() && teamDataList[teamIdList[item]].IsFlag(4u))
					{
						return;
					}
					float3 float5 = particlePosList[item];
					quaternion q = particleRotList[item];
					value += float5;
					x += math.mul(q, new float3(0f, 0f, 1f));
					x2 += math.mul(q, new float3(0f, 1f, 0f));
					num3++;
				}
				while (vertexToParticleMap.TryGetNextValue(out item, ref iterator));
				if (num3 > 0)
				{
					value /= (float)num3;
					x = math.normalize(x);
					x2 = math.normalize(x2);
					virtualPosList[num] = value;
					virtualRotList[num] = quaternion.LookRotation(x, x2);
					virtualVertexFlagList[num] = 1;
				}
			}
		}

		private ExNativeMultiHashMap<int, int> vertexToParticleMap;

		private FixedNativeListWithCount<int> vertexToParticleList;

		private Dictionary<int, List<CreateData>> groupCreateDict = new Dictionary<int, List<CreateData>>();

		public override void Create()
		{
			vertexToParticleMap = new ExNativeMultiHashMap<int, int>();
			vertexToParticleList = new FixedNativeListWithCount<int>();
			vertexToParticleList.SetEmptyElement(-1);
		}

		public override void Release()
		{
			vertexToParticleMap.Dispose();
			vertexToParticleList.Dispose();
		}

		public void Add(int group, int vindex, int pindex)
		{
			vertexToParticleMap.Add(vindex, pindex);
			vertexToParticleList.Add(vindex);
			if (!groupCreateDict.ContainsKey(group))
			{
				groupCreateDict.Add(group, new List<CreateData>());
			}
			groupCreateDict[group].Add(new CreateData
			{
				vertexIndex = vindex,
				particleIndex = pindex
			});
		}

		public override void RemoveGroup(int group)
		{
			if (!groupCreateDict.ContainsKey(group))
			{
				return;
			}
			foreach (CreateData item in groupCreateDict[group])
			{
				vertexToParticleMap.Remove(item.vertexIndex, item.particleIndex);
				vertexToParticleList.Remove(item.vertexIndex);
			}
			groupCreateDict.Remove(group);
		}

		public override void Warmup()
		{
		}

		public override JobHandle PreUpdate(JobHandle jobHandle)
		{
			if (vertexToParticleList.Count == 0)
			{
				return jobHandle;
			}
			jobHandle = new VertexToParticleJob
			{
				virtualMeshInfoList = base.Manager.Mesh.virtualMeshInfoList.ToJobArray(),
				vertexToParticleList = vertexToParticleList.ToJobArray(),
				vertexToParticleMap = vertexToParticleMap.Map,
				posList = base.Manager.Mesh.virtualPosList.ToJobArray(),
				rotList = base.Manager.Mesh.virtualRotList.ToJobArray(),
				virtualVertexMeshIndexList = base.Manager.Mesh.virtualVertexMeshIndexList.ToJobArray(),
				snapBasePosList = base.Manager.Particle.snapBasePosList.ToJobArray(),
				snapBaseRotList = base.Manager.Particle.snapBaseRotList.ToJobArray()
			}.Schedule(vertexToParticleList.Length, 64, jobHandle);
			return jobHandle;
		}

		public override JobHandle PostUpdate(JobHandle jobHandle)
		{
			if (vertexToParticleList.Count == 0)
			{
				return jobHandle;
			}
			jobHandle = new ParticleToVertexJob
			{
				vertexToParticleList = vertexToParticleList.ToJobArray(),
				vertexToParticleMap = vertexToParticleMap.Map,
				virtualPosList = base.Manager.Mesh.virtualPosList.ToJobArray(),
				virtualRotList = base.Manager.Mesh.virtualRotList.ToJobArray(),
				virtualVertexFlagList = base.Manager.Mesh.virtualVertexFlagList.ToJobArray(),
				virtualVertexMeshIndexList = base.Manager.Mesh.virtualVertexMeshIndexList.ToJobArray(),
				virtualMeshInfoList = base.Manager.Mesh.virtualMeshInfoList.ToJobArray(),
				teamDataList = base.Manager.Team.teamDataList.ToJobArray(),
				teamIdList = base.Manager.Particle.teamIdList.ToJobArray(),
				particleFlagList = base.Manager.Particle.flagList.ToJobArray(),
				particlePosList = base.Manager.Particle.posList.ToJobArray(),
				particleRotList = base.Manager.Particle.rotList.ToJobArray()
			}.Schedule(vertexToParticleList.Length, 64, jobHandle);
			return jobHandle;
		}
	}
}
