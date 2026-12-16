using System.Collections.Generic;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class SpringMeshWorker : PhysicsManagerWorker
	{
		public struct SpringData
		{
			public int particleIndex;

			public float weight;
		}

		[BurstCompile]
		private struct SpringJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<int> springVertexList;

			[ReadOnly]
			public NativeMultiHashMap<int, SpringData> springMap;

			[ReadOnly]
			public NativeArray<PhysicsManagerParticleData.ParticleFlag> flagList;

			[ReadOnly]
			public NativeArray<float3> particlePosList;

			[ReadOnly]
			public NativeArray<quaternion> particleRotList;

			[ReadOnly]
			public NativeArray<float3> snapBasePosList;

			[ReadOnly]
			public NativeArray<quaternion> snapBaseRotList;

			[NativeDisableParallelForRestriction]
			public NativeArray<float3> virtualPosList;

			[WriteOnly]
			[NativeDisableParallelForRestriction]
			public NativeArray<byte> virtualVertexFlagList;

			[ReadOnly]
			public NativeArray<short> virtualVertexMeshIndexList;

			[ReadOnly]
			public NativeArray<PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList;

			private NativeMultiHashMapIterator<int> iterator;

			public void Execute(int index)
			{
				int num = springVertexList[index];
				if (num < 0)
				{
					return;
				}
				int num2 = virtualVertexMeshIndexList[num];
				PhysicsManagerMeshData.VirtualMeshInfo virtualMeshInfo = virtualMeshInfoList[num2 - 1];
				if (!virtualMeshInfo.IsUse() || virtualMeshInfo.IsPause())
				{
					return;
				}
				float num3 = 0f;
				if (springMap.TryGetFirstValue(num, out var item, out iterator))
				{
					do
					{
						if (flagList[item.particleIndex].IsValid())
						{
							num3 += item.weight;
						}
					}
					while (springMap.TryGetNextValue(out item, ref iterator));
				}
				if (!(num3 > 0f) || !springMap.TryGetFirstValue(num, out item, out iterator))
				{
					return;
				}
				float3 float5 = virtualPosList[num];
				float3 value = 0;
				do
				{
					int particleIndex = item.particleIndex;
					if (flagList[item.particleIndex].IsValid())
					{
						float3 float6 = particlePosList[particleIndex];
						quaternion q = particleRotList[particleIndex];
						float3 v = math.mul(v: float5 - snapBasePosList[particleIndex], q: math.inverse(snapBaseRotList[particleIndex]));
						float3 y = math.mul(q, v) + float6;
						y = math.lerp(float5, y, item.weight);
						value += y * (item.weight / num3);
					}
				}
				while (springMap.TryGetNextValue(out item, ref iterator));
				virtualPosList[num] = value;
				virtualVertexFlagList[num] = 1;
			}
		}

		private ExNativeMultiHashMap<int, SpringData> springMap;

		private FixedNativeListWithCount<int> springVertexList;

		private Dictionary<int, List<int>> groupIndexDict = new Dictionary<int, List<int>>();

		public override void Create()
		{
			springMap = new ExNativeMultiHashMap<int, SpringData>();
			springVertexList = new FixedNativeListWithCount<int>();
			springVertexList.SetEmptyElement(-1);
		}

		public override void Release()
		{
			springMap.Dispose();
			springVertexList.Dispose();
		}

		public void Add(int group, int vertexIndex, int particleIndex, float weight)
		{
			SpringData value = new SpringData
			{
				particleIndex = particleIndex,
				weight = math.saturate(weight)
			};
			springMap.Add(vertexIndex, value);
			springVertexList.Add(vertexIndex);
			if (!groupIndexDict.ContainsKey(group))
			{
				groupIndexDict.Add(group, new List<int>());
			}
			groupIndexDict[group].Add(vertexIndex);
		}

		public override void RemoveGroup(int group)
		{
			if (!groupIndexDict.ContainsKey(group))
			{
				return;
			}
			foreach (int item in groupIndexDict[group])
			{
				springVertexList.Remove(item);
				springMap.Remove(item);
			}
			groupIndexDict.Remove(group);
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
			if (springMap.Count == 0)
			{
				return jobHandle;
			}
			jobHandle = new SpringJob
			{
				springVertexList = springVertexList.ToJobArray(),
				springMap = springMap.Map,
				flagList = base.Manager.Particle.flagList.ToJobArray(),
				particlePosList = base.Manager.Particle.posList.ToJobArray(),
				particleRotList = base.Manager.Particle.rotList.ToJobArray(),
				snapBasePosList = base.Manager.Particle.snapBasePosList.ToJobArray(),
				snapBaseRotList = base.Manager.Particle.snapBaseRotList.ToJobArray(),
				virtualPosList = base.Manager.Mesh.virtualPosList.ToJobArray(),
				virtualVertexFlagList = base.Manager.Mesh.virtualVertexFlagList.ToJobArray(),
				virtualVertexMeshIndexList = base.Manager.Mesh.virtualVertexMeshIndexList.ToJobArray(),
				virtualMeshInfoList = base.Manager.Mesh.virtualMeshInfoList.ToJobArray()
			}.Schedule(springVertexList.Length, 64, jobHandle);
			return jobHandle;
		}
	}
}
