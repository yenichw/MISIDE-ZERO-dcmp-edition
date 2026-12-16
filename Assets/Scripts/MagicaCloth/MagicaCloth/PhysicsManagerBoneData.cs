using System.Collections.Generic;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;
using UnityEngine.Profiling;

namespace MagicaCloth
{
	public class PhysicsManagerBoneData : PhysicsManagerAccess
	{
		[BurstCompile]
		private struct RestoreBoneJob : IJobParallelForTransform
		{
			public bool fixedUpdate;

			[ReadOnly]
			public NativeArray<short> boneUnityPhysicsList;

			[ReadOnly]
			public NativeArray<byte> boneFlagList;

			[ReadOnly]
			public NativeArray<float3> restoreBoneLocalPosList;

			[ReadOnly]
			public NativeArray<quaternion> restoreBoneLocalRotList;

			[ReadOnly]
			public NativeArray<int> restoreBoneIndexList;

			public void Execute(int index, TransformAccess transform)
			{
				int index2 = restoreBoneIndexList[index];
				if (boneUnityPhysicsList[index2] > 0 == fixedUpdate && (boneFlagList[index2] & 0x10) != 0)
				{
					transform.localPosition = restoreBoneLocalPosList[index];
					transform.localRotation = restoreBoneLocalRotList[index];
				}
			}
		}

		[BurstCompile]
		private struct ReadBoneJob0 : IJobParallelForTransform
		{
			public int fixedUpdateCount;

			[WriteOnly]
			public NativeArray<float3> bonePosList;

			[WriteOnly]
			public NativeArray<quaternion> boneRotList;

			[WriteOnly]
			public NativeArray<float3> boneSclList;

			public NativeArray<float3> basePosList;

			public NativeArray<quaternion> baseRotList;

			[WriteOnly]
			public NativeArray<float3> futurePosList;

			[WriteOnly]
			public NativeArray<quaternion> futureRotList;

			[ReadOnly]
			public NativeArray<short> boneUnityPhysicsList;

			public NativeArray<byte> boneFlagList;

			public void Execute(int index, TransformAccess transform)
			{
				bool flag = boneUnityPhysicsList[index] > 0;
				byte b = boneFlagList[index];
				bool flag2 = (b & 1) != 0;
				if ((!flag || fixedUpdateCount > 0) | flag2)
				{
					float3 value = transform.position;
					quaternion quaternion2 = transform.rotation;
					bonePosList[index] = value;
					boneRotList[index] = quaternion2;
					basePosList[index] = value;
					baseRotList[index] = quaternion2;
					futurePosList[index] = value;
					futureRotList[index] = quaternion2;
					float4x4 b2 = transform.localToWorldMatrix;
					float4x4 float4x5 = math.mul(new float4x4(math.inverse(quaternion2), float3.zero), b2);
					float3 value2 = new float3(float4x5.c0.x, float4x5.c1.y, float4x5.c2.z);
					boneSclList[index] = value2;
				}
				else
				{
					bonePosList[index] = basePosList[index];
					boneRotList[index] = baseRotList[index];
				}
				if (flag2 && (!flag || fixedUpdateCount > 0))
				{
					b = (byte)(b & -2);
					boneFlagList[index] = b;
				}
			}
		}

		[BurstCompile]
		private struct ReadBoneJob1 : IJobParallelForTransform
		{
			public int fixedUpdateCount;

			public float normalFutureRatio;

			public float fixedFutureRatio;

			public float normalDeltaTime;

			public float fixedDeltaTime;

			[WriteOnly]
			public NativeArray<float3> bonePosList;

			[WriteOnly]
			public NativeArray<quaternion> boneRotList;

			[WriteOnly]
			public NativeArray<float3> boneSclList;

			public NativeArray<float3> basePosList;

			public NativeArray<quaternion> baseRotList;

			[ReadOnly]
			public NativeArray<short> boneUnityPhysicsList;

			public NativeArray<float3> futurePosList;

			public NativeArray<quaternion> futureRotList;

			public NativeArray<byte> boneFlagList;

			public void Execute(int index, TransformAccess transform)
			{
				bool flag = boneUnityPhysicsList[index] > 0;
				byte b = boneFlagList[index];
				bool flag2 = (b & 1) != 0;
				if ((!flag || fixedUpdateCount > 0) | flag2)
				{
					float3 float5 = transform.position;
					quaternion quaternion2 = transform.rotation;
					if (flag2)
					{
						basePosList[index] = float5;
						baseRotList[index] = quaternion2;
						bonePosList[index] = float5;
						boneRotList[index] = quaternion2;
						futurePosList[index] = float5;
						futureRotList[index] = quaternion2;
					}
					else
					{
						float3 x = basePosList[index];
						quaternion quaternion3 = baseRotList[index];
						basePosList[index] = float5;
						baseRotList[index] = quaternion2;
						float num = 0f;
						float num2 = 0f;
						float num3 = math.distance(x, float5);
						float num4 = math.degrees(math.abs(MathUtility.Angle(quaternion3, quaternion2)));
						float num5 = (flag ? fixedDeltaTime : normalDeltaTime);
						if (num5 > 1E-06f)
						{
							float num6 = num3 / num5;
							float num7 = num4 / num5;
							num = ((num6 > 1f) ? (1f / num6) : 1f);
							num2 = ((num7 > 360f) ? (360f / num7) : 1f);
						}
						float num8 = (flag ? fixedFutureRatio : normalFutureRatio);
						float5 = math.lerp(x, float5, 1f + num8 * num);
						quaternion2 = math.slerp(quaternion3, quaternion2, 1f + num8 * num2);
						quaternion2 = math.normalize(quaternion2);
						bonePosList[index] = float5;
						boneRotList[index] = quaternion2;
						futurePosList[index] = float5;
						futureRotList[index] = quaternion2;
					}
					float4x4 b2 = transform.localToWorldMatrix;
					float4x4 float4x5 = math.mul(new float4x4(math.inverse(quaternion2), float3.zero), b2);
					float3 value = new float3(float4x5.c0.x, float4x5.c1.y, float4x5.c2.z);
					boneSclList[index] = value;
				}
				else
				{
					bonePosList[index] = futurePosList[index];
					boneRotList[index] = futureRotList[index];
				}
				if (flag2 && (!flag || fixedUpdateCount > 0))
				{
					b = (byte)(b & -2);
					boneFlagList[index] = b;
				}
			}
		}

		[BurstCompile]
		private struct ConvertWorldToLocalJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<int> writeBoneIndexList;

			[ReadOnly]
			public NativeArray<byte> boneFlagList;

			[ReadOnly]
			public NativeArray<float3> bonePosList;

			[ReadOnly]
			public NativeArray<quaternion> boneRotList;

			[ReadOnly]
			public NativeArray<float3> boneSclList;

			[ReadOnly]
			public NativeArray<int> boneParentIndexList;

			[WriteOnly]
			public NativeArray<float3> writeBonePosList;

			[WriteOnly]
			public NativeArray<quaternion> writeBoneRotList;

			public void Execute(int index)
			{
				int num = writeBoneIndexList[index];
				if (num == 0)
				{
					return;
				}
				num--;
				if ((boneFlagList[num] & 0x20) == 0)
				{
					return;
				}
				float3 float5 = bonePosList[num];
				quaternion quaternion2 = boneRotList[num];
				int num2 = boneParentIndexList[num];
				if (num2 >= 0)
				{
					float3 float6 = bonePosList[num2];
					quaternion q = boneRotList[num2];
					float3 float7 = boneSclList[num2];
					quaternion obj = math.inverse(q);
					float3 v = float5 - float6;
					float3 value = math.mul(obj, v);
					value /= float7;
					quaternion value2 = math.mul(obj, quaternion2);
					if (float7.x < 0f || float7.y < 0f || float7.z < 0f)
					{
						value2 = new quaternion(value2.value * new float4(-math.sign(float7), 1f));
					}
					writeBonePosList[index] = value;
					writeBoneRotList[index] = value2;
				}
				else
				{
					writeBonePosList[index] = float5;
					writeBoneRotList[index] = quaternion2;
				}
			}
		}

		[BurstCompile]
		private struct WriteBontToTransformJob2 : IJobParallelForTransform
		{
			public int fixedUpdateCount;

			[ReadOnly]
			public NativeArray<byte> boneFlagList;

			[ReadOnly]
			public NativeArray<int> writeBoneIndexList;

			[ReadOnly]
			public NativeArray<int> boneParentIndexList;

			[ReadOnly]
			public NativeArray<float3> writeBonePosList;

			[ReadOnly]
			public NativeArray<quaternion> writeBoneRotList;

			[ReadOnly]
			public NativeArray<short> boneUnityPhysicsList;

			public void Execute(int index, TransformAccess transform)
			{
				if (index >= writeBoneIndexList.Length)
				{
					return;
				}
				int num = writeBoneIndexList[index];
				if (num == 0)
				{
					return;
				}
				num--;
				if ((boneFlagList[num] & 0x20) != 0 && (boneUnityPhysicsList[num] <= 0 || fixedUpdateCount > 0))
				{
					float3 float5 = writeBonePosList[index];
					quaternion quaternion2 = writeBoneRotList[index];
					if (boneParentIndexList[num] >= 0)
					{
						transform.localPosition = float5;
						transform.localRotation = quaternion2;
					}
					else
					{
						transform.position = float5;
						transform.rotation = quaternion2;
					}
				}
			}
		}

		[BurstCompile]
		private struct CopyBoneJob0 : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<float3> bonePosList;

			[ReadOnly]
			public NativeArray<quaternion> boneRotList;

			[WriteOnly]
			public NativeArray<float3> backBonePosList;

			[WriteOnly]
			public NativeArray<quaternion> backBoneRotList;

			public void Execute(int index)
			{
				backBonePosList[index] = bonePosList[index];
				backBoneRotList[index] = boneRotList[index];
			}
		}

		[BurstCompile]
		private struct CopyBoneJob1 : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<int> writeBoneIndexList;

			[WriteOnly]
			public NativeArray<int> backWriteBoneIndexList;

			public void Execute(int index)
			{
				backWriteBoneIndexList[index] = writeBoneIndexList[index];
			}
		}

		[BurstCompile]
		private struct CopyBoneJob2 : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<byte> boneFlagList;

			[WriteOnly]
			public NativeArray<byte> backBoneFlagList;

			public void Execute(int index)
			{
				backBoneFlagList[index] = boneFlagList[index];
			}
		}

		public const byte Flag_Reset = 1;

		public const byte Flag_Restore = 16;

		public const byte Flag_Write = 32;

		public FixedTransformAccessArray boneList;

		public FixedNativeList<byte> boneFlagList;

		public FixedNativeList<float3> bonePosList;

		public FixedNativeList<quaternion> boneRotList;

		public FixedNativeList<float3> boneSclList;

		public FixedNativeList<int> boneParentIndexList;

		public FixedNativeList<float3> basePosList;

		public FixedNativeList<quaternion> baseRotList;

		public FixedNativeList<short> boneUnityPhysicsList;

		public FixedNativeList<float3> futurePosList;

		public FixedNativeList<quaternion> futureRotList;

		public FixedTransformAccessArray restoreBoneList;

		public FixedNativeList<float3> restoreBoneLocalPosList;

		public FixedNativeList<quaternion> restoreBoneLocalRotList;

		public FixedNativeList<int> restoreBoneIndexList;

		public FixedTransformAccessArray writeBoneList;

		public FixedNativeList<int> writeBoneIndexList;

		public ExNativeMultiHashMap<int, int> writeBoneParticleIndexMap;

		private Dictionary<int, int> boneToWriteIndexDict = new Dictionary<int, int>();

		public FixedNativeList<float3> writeBonePosList;

		public FixedNativeList<quaternion> writeBoneRotList;

		public bool hasBoneChanged { get; private set; }

		private CustomSampler SamplerReadBoneScale { get; set; }

		public int RestoreBoneCount => restoreBoneList.Count;

		public int ReadBoneCount => boneList.Count;

		public int WriteBoneCount => writeBoneList.Count;

		public override void Create()
		{
			boneList = new FixedTransformAccessArray();
			boneFlagList = new FixedNativeList<byte>();
			bonePosList = new FixedNativeList<float3>();
			boneRotList = new FixedNativeList<quaternion>();
			boneSclList = new FixedNativeList<float3>();
			boneParentIndexList = new FixedNativeList<int>();
			basePosList = new FixedNativeList<float3>();
			baseRotList = new FixedNativeList<quaternion>();
			boneUnityPhysicsList = new FixedNativeList<short>();
			futurePosList = new FixedNativeList<float3>();
			futureRotList = new FixedNativeList<quaternion>();
			restoreBoneList = new FixedTransformAccessArray();
			restoreBoneLocalPosList = new FixedNativeList<float3>();
			restoreBoneLocalRotList = new FixedNativeList<quaternion>();
			restoreBoneIndexList = new FixedNativeList<int>();
			writeBoneList = new FixedTransformAccessArray();
			writeBoneIndexList = new FixedNativeList<int>();
			writeBoneParticleIndexMap = new ExNativeMultiHashMap<int, int>();
			writeBonePosList = new FixedNativeList<float3>();
			writeBoneRotList = new FixedNativeList<quaternion>();
			SamplerReadBoneScale = CustomSampler.Create("ReadBoneScale");
		}

		public override void Dispose()
		{
			if (boneList != null)
			{
				boneList.Dispose();
				boneFlagList.Dispose();
				bonePosList.Dispose();
				boneRotList.Dispose();
				boneSclList.Dispose();
				boneParentIndexList.Dispose();
				basePosList.Dispose();
				baseRotList.Dispose();
				boneUnityPhysicsList.Dispose();
				futurePosList.Dispose();
				futureRotList.Dispose();
				restoreBoneList.Dispose();
				restoreBoneLocalPosList.Dispose();
				restoreBoneLocalRotList.Dispose();
				restoreBoneIndexList.Dispose();
				writeBoneList.Dispose();
				writeBoneIndexList.Dispose();
				writeBoneParticleIndexMap.Dispose();
				writeBonePosList.Dispose();
				writeBoneRotList.Dispose();
			}
		}

		public int AddRestoreBone(Transform target, float3 lpos, quaternion lrot, int boneIndex)
		{
			int result;
			if (restoreBoneList.Exist(target))
			{
				result = restoreBoneList.Add(target);
			}
			else
			{
				result = restoreBoneList.Add(target);
				restoreBoneLocalPosList.Add(lpos);
				restoreBoneLocalRotList.Add(lrot);
				restoreBoneIndexList.Add(boneIndex);
				hasBoneChanged = true;
			}
			return result;
		}

		public void RemoveRestoreBone(int restoreBoneIndex)
		{
			restoreBoneList.Remove(restoreBoneIndex);
			if (!restoreBoneList.Exist(restoreBoneIndex))
			{
				restoreBoneLocalPosList.Remove(restoreBoneIndex);
				restoreBoneLocalRotList.Remove(restoreBoneIndex);
				restoreBoneIndexList.Remove(restoreBoneIndex);
				hasBoneChanged = true;
			}
		}

		public int AddBone(Transform target, int pindex = -1, bool addParent = false)
		{
			int num;
			if (boneList.Exist(target))
			{
				num = boneList.Add(target);
				if (addParent)
				{
					boneParentIndexList[num] = boneList.GetIndex(target.parent);
				}
				boneFlagList.Add(1);
			}
			else
			{
				float3 zero = float3.zero;
				quaternion identity = quaternion.identity;
				num = boneList.Add(target);
				boneFlagList.Add(1);
				bonePosList.Add(zero);
				boneRotList.Add(identity);
				boneSclList.Add(float3.zero);
				if (addParent)
				{
					boneParentIndexList.Add(boneList.GetIndex(target.parent));
				}
				else
				{
					boneParentIndexList.Add(-1);
				}
				basePosList.Add(zero);
				baseRotList.Add(identity);
				boneUnityPhysicsList.Add(0);
				futurePosList.Add(zero);
				futureRotList.Add(identity);
				hasBoneChanged = true;
			}
			if (pindex >= 0)
			{
				if (boneToWriteIndexDict.ContainsKey(num))
				{
					Debug.LogWarning("[" + target.name + "] is already registered as a write bone.");
				}
				else
				{
					if (writeBoneList.Exist(target))
					{
						writeBoneList.Add(target);
					}
					else
					{
						writeBoneList.Add(target);
						writeBoneIndexList.Add(num + 1);
						writeBonePosList.Add(float3.zero);
						writeBoneRotList.Add(quaternion.identity);
						hasBoneChanged = true;
					}
					int index = writeBoneList.GetIndex(target);
					boneToWriteIndexDict.Add(num, index);
					writeBoneParticleIndexMap.Add(index, pindex);
				}
			}
			return num;
		}

		public bool RemoveBone(int boneIndex, int pindex = -1)
		{
			bool result = false;
			boneList.Remove(boneIndex);
			if (!boneList.Exist(boneIndex))
			{
				boneFlagList.Remove(boneIndex);
				bonePosList.Remove(boneIndex);
				boneRotList.Remove(boneIndex);
				boneSclList.Remove(boneIndex);
				boneParentIndexList.Remove(boneIndex);
				basePosList.Remove(boneIndex);
				baseRotList.Remove(boneIndex);
				boneUnityPhysicsList.Remove(boneIndex);
				futurePosList.Remove(boneIndex);
				futureRotList.Remove(boneIndex);
				hasBoneChanged = true;
				result = true;
			}
			if (pindex >= 0 && boneToWriteIndexDict.ContainsKey(boneIndex))
			{
				int num = boneToWriteIndexDict[boneIndex];
				writeBoneList.Remove(num);
				writeBoneIndexList.Remove(num);
				writeBoneParticleIndexMap.Remove(num, pindex);
				writeBonePosList.Remove(num);
				writeBoneRotList.Remove(num);
				hasBoneChanged = true;
				if (!writeBoneList.Exist(num))
				{
					boneToWriteIndexDict.Remove(boneIndex);
				}
			}
			return result;
		}

		public void ChangeUnityPhysicsCount(int boneIndex, bool sw)
		{
			boneUnityPhysicsList[boneIndex] += (short)(sw ? 1 : (-1));
		}

		public void ResetFuturePrediction(int boneIndex)
		{
			byte b = boneFlagList[boneIndex];
			b |= 1;
			boneFlagList[boneIndex] = b;
		}

		public void ResetBoneFromTransform(bool fixedUpdate)
		{
			if (RestoreBoneCount > 0)
			{
				RestoreBoneJob jobData = new RestoreBoneJob
				{
					fixedUpdate = fixedUpdate,
					boneUnityPhysicsList = boneUnityPhysicsList.ToJobArray(),
					boneFlagList = boneFlagList.ToJobArray(),
					restoreBoneLocalPosList = restoreBoneLocalPosList.ToJobArray(),
					restoreBoneLocalRotList = restoreBoneLocalRotList.ToJobArray(),
					restoreBoneIndexList = restoreBoneIndexList.ToJobArray()
				};
				base.Compute.MasterJob = jobData.Schedule(restoreBoneList.GetTransformAccessArray(), base.Compute.MasterJob);
			}
		}

		public void ReadBoneFromTransform()
		{
			if (ReadBoneCount > 0)
			{
				UpdateTimeManager updateTime = manager.UpdateTime;
				float num = (updateTime.IsDelay ? updateTime.FuturePredictionRate : 0f);
				if (num < 0.01f)
				{
					ReadBoneJob0 jobData = new ReadBoneJob0
					{
						fixedUpdateCount = updateTime.FixedUpdateCount,
						bonePosList = bonePosList.ToJobArray(),
						boneRotList = boneRotList.ToJobArray(),
						boneSclList = boneSclList.ToJobArray(),
						basePosList = basePosList.ToJobArray(),
						baseRotList = baseRotList.ToJobArray(),
						futurePosList = futurePosList.ToJobArray(),
						futureRotList = futureRotList.ToJobArray(),
						boneUnityPhysicsList = boneUnityPhysicsList.ToJobArray(),
						boneFlagList = boneFlagList.ToJobArray()
					};
					base.Compute.MasterJob = jobData.Schedule(boneList.GetTransformAccessArray(), base.Compute.MasterJob);
				}
				else
				{
					float normalFutureRatio = ((updateTime.DeltaTime > 1E-06f) ? math.clamp(updateTime.AverageDeltaTime / updateTime.DeltaTime * num, 0f, 2f) : 0f);
					float num2 = ((updateTime.FixedUpdateCount > 0) ? (1f / (float)updateTime.FixedUpdateCount * num) : 0f);
					int num3 = math.max((int)((Time.time + Time.smoothDeltaTime - Time.fixedTime) / Time.fixedDeltaTime), 1);
					num2 *= (float)num3;
					ReadBoneJob1 jobData2 = new ReadBoneJob1
					{
						fixedUpdateCount = updateTime.FixedUpdateCount,
						normalFutureRatio = normalFutureRatio,
						fixedFutureRatio = num2,
						normalDeltaTime = Time.smoothDeltaTime,
						fixedDeltaTime = Time.fixedDeltaTime,
						bonePosList = bonePosList.ToJobArray(),
						boneRotList = boneRotList.ToJobArray(),
						boneSclList = boneSclList.ToJobArray(),
						basePosList = basePosList.ToJobArray(),
						baseRotList = baseRotList.ToJobArray(),
						boneUnityPhysicsList = boneUnityPhysicsList.ToJobArray(),
						futurePosList = futurePosList.ToJobArray(),
						futureRotList = futureRotList.ToJobArray(),
						boneFlagList = boneFlagList.ToJobArray()
					};
					base.Compute.MasterJob = jobData2.Schedule(boneList.GetTransformAccessArray(), base.Compute.MasterJob);
				}
			}
		}

		public void ConvertWorldToLocal()
		{
			if (WriteBoneCount > 0)
			{
				ConvertWorldToLocalJob jobData = new ConvertWorldToLocalJob
				{
					writeBoneIndexList = writeBoneIndexList.ToJobArray(),
					boneFlagList = boneFlagList.ToJobArray(),
					bonePosList = bonePosList.ToJobArray(),
					boneRotList = boneRotList.ToJobArray(),
					boneSclList = boneSclList.ToJobArray(),
					boneParentIndexList = boneParentIndexList.ToJobArray(),
					writeBonePosList = writeBonePosList.ToJobArray(),
					writeBoneRotList = writeBoneRotList.ToJobArray()
				};
				base.Compute.MasterJob = jobData.Schedule(writeBoneIndexList.Length, 16, base.Compute.MasterJob);
			}
		}

		public void WriteBoneToTransform(int bufferIndex)
		{
			if (WriteBoneCount > 0)
			{
				WriteBontToTransformJob2 jobData = new WriteBontToTransformJob2
				{
					fixedUpdateCount = manager.UpdateTime.FixedUpdateCount,
					boneFlagList = boneFlagList.ToJobArray(bufferIndex),
					writeBoneIndexList = writeBoneIndexList.ToJobArray(bufferIndex),
					boneParentIndexList = boneParentIndexList.ToJobArray(),
					writeBonePosList = writeBonePosList.ToJobArray(bufferIndex),
					writeBoneRotList = writeBoneRotList.ToJobArray(bufferIndex),
					boneUnityPhysicsList = boneUnityPhysicsList.ToJobArray()
				};
				base.Compute.MasterJob = jobData.Schedule(writeBoneList.GetTransformAccessArray(), base.Compute.MasterJob);
			}
		}

		public void CopyBoneBuffer()
		{
			JobHandle job = new CopyBoneJob0
			{
				bonePosList = writeBonePosList.ToJobArray(),
				boneRotList = writeBoneRotList.ToJobArray(),
				backBonePosList = writeBonePosList.ToJobArray(1),
				backBoneRotList = writeBoneRotList.ToJobArray(1)
			}.Schedule(writeBonePosList.Length, 16);
			JobHandle job2 = new CopyBoneJob1
			{
				writeBoneIndexList = writeBoneIndexList.ToJobArray(),
				backWriteBoneIndexList = writeBoneIndexList.ToJobArray(1)
			}.Schedule(writeBoneIndexList.Length, 16);
			JobHandle job3 = new CopyBoneJob2
			{
				boneFlagList = boneFlagList.ToJobArray(),
				backBoneFlagList = boneFlagList.ToJobArray(1)
			}.Schedule(boneFlagList.Length, 16);
			base.Compute.MasterJob = JobHandle.CombineDependencies(job, job2, job3);
		}
	}
}
