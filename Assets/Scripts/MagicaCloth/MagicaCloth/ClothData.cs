using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	[Serializable]
	public class ClothData : ShareDataObject
	{
		private class RestoreDistanceWork
		{
			public uint vertexPair;

			public float dist;
		}

		private class PenetrationBone
		{
			public Transform bone;

			public Transform childBone;
		}

		private class PenetrationWork
		{
			public Transform bone;

			public Transform childBone;

			public int boneIndex;

			public float distance;

			public float weight;
		}

		private class VertexInfo
		{
			public int vertexIndex;

			public int parentVertexIndex = -1;

			public List<int> childVertexList = new List<int>();

			public VertexInfo parentInfo;

			public List<VertexInfo> childInfoList = new List<VertexInfo>();
		}

		private const int DATA_VERSION = 5;

		public const uint VertexFlag_End = 65536u;

		public const uint VertexFlag_TriangleRotation = 131072u;

		public ClothParams.Algorithm triangleBendAlgorithm;

		public ClothParams.Algorithm restoreRotationAlgorithm;

		public ClothParams.Algorithm clampRotationAlgorithm;

		public List<int> useVertexList = new List<int>();

		public List<int> selectionData = new List<int>();

		public uint maxLevel;

		public List<uint> vertexFlagLevelList = new List<uint>();

		public List<float> vertexDepthList = new List<float>();

		public List<int> rootList = new List<int>();

		public List<int> parentList = new List<int>();

		public RestoreDistanceConstraint.RestoreDistanceData[] structDistanceDataList;

		public ReferenceDataIndex[] structDistanceReferenceList;

		public RestoreDistanceConstraint.RestoreDistanceData[] bendDistanceDataList;

		public ReferenceDataIndex[] bendDistanceReferenceList;

		public RestoreDistanceConstraint.RestoreDistanceData[] nearDistanceDataList;

		public ReferenceDataIndex[] nearDistanceReferenceList;

		public ClampDistanceConstraint.ClampDistanceData[] rootDistanceDataList;

		public ReferenceDataIndex[] rootDistanceReferenceList;

		public ClampDistance2Constraint.ClampDistance2Data[] clampDistance2DataList;

		public ClampDistance2Constraint.ClampDistance2RootInfo[] clampDistance2RootInfoList;

		public RestoreRotationConstraint.RotationData[] restoreRotationDataList;

		public ReferenceDataIndex[] restoreRotationReferenceList;

		public ClampRotationConstraint.ClampRotationData[] clampRotationDataList;

		public ClampRotationConstraint.ClampRotationRootInfo[] clampRotationRootInfoList;

		public CompositeRotationConstraint.RotationData[] compositeRotationDataList;

		public CompositeRotationConstraint.RootInfo[] compositeRotationRootInfoList;

		public TwistConstraint.TwistData[] twistDataList;

		public ReferenceDataIndex[] twistReferenceList;

		public AdjustRotationWorker.AdjustRotationData[] adjustRotationDataList;

		public TriangleBendConstraint.TriangleBendData[] triangleBendDataList;

		public ReferenceDataIndex[] triangleBendReferenceList;

		public int triangleBendWriteBufferCount;

		public VolumeConstraint.VolumeData[] volumeDataList;

		public ReferenceDataIndex[] volumeReferenceList;

		public int volumeWriteBufferCount;

		public LineWorker.LineRotationData[] lineRotationDataList;

		public LineWorker.LineRotationRootInfo[] lineRotationRootInfoList;

		public TriangleWorker.TriangleRotationData[] triangleRotationDataList;

		public int[] triangleRotationIndexList;

		public EdgeCollisionConstraint.EdgeCollisionData[] edgeCollisionDataList;

		public ReferenceDataIndex[] edgeCollisionReferenceList;

		public int edgeCollisionWriteBufferCount;

		public PenetrationConstraint.PenetrationData[] penetrationDataList;

		public ReferenceDataIndex[] penetrationReferenceList;

		public float3[] penetrationDirectionDataList;

		public ClothParams.PenetrationMode penetrationMode;

		public BaseSkinningWorker.BaseSkinningData[] baseSkinningDataList;

		public float4x4[] baseSkinningBindPoseList;

		public Vector3 initScale;

		public int VertexUseCount => useVertexList.Count;

		public int StructDistanceConstraintCount
		{
			get
			{
				if (structDistanceDataList == null)
				{
					return 0;
				}
				return structDistanceDataList.Length;
			}
		}

		public int BendDistanceConstraintCount
		{
			get
			{
				if (bendDistanceDataList == null)
				{
					return 0;
				}
				return bendDistanceDataList.Length;
			}
		}

		public int NearDistanceConstraintCount
		{
			get
			{
				if (nearDistanceDataList == null)
				{
					return 0;
				}
				return nearDistanceDataList.Length;
			}
		}

		public int ClampDistanceConstraintCount
		{
			get
			{
				if (rootDistanceDataList == null)
				{
					return 0;
				}
				return rootDistanceDataList.Length;
			}
		}

		public int ClampDistance2ConstraintCount
		{
			get
			{
				if (clampDistance2DataList == null)
				{
					return 0;
				}
				return clampDistance2DataList.Length;
			}
		}

		public int RestoreRotationConstraintCount
		{
			get
			{
				if (restoreRotationDataList == null)
				{
					return 0;
				}
				return restoreRotationDataList.Length;
			}
		}

		public int ClampRotationConstraintDataCount
		{
			get
			{
				if (clampRotationDataList == null)
				{
					return 0;
				}
				return clampRotationDataList.Length;
			}
		}

		public int ClampRotationConstraintRootCount
		{
			get
			{
				if (clampRotationRootInfoList == null)
				{
					return 0;
				}
				return clampRotationRootInfoList.Length;
			}
		}

		public int AdjustRotationConstraintCount
		{
			get
			{
				if (adjustRotationDataList == null)
				{
					return 0;
				}
				return adjustRotationDataList.Length;
			}
		}

		public int CompositeRotationCount
		{
			get
			{
				if (compositeRotationDataList == null)
				{
					return 0;
				}
				return compositeRotationDataList.Length;
			}
		}

		public int TwistConstraintCount
		{
			get
			{
				if (twistDataList == null)
				{
					return 0;
				}
				return twistDataList.Length;
			}
		}

		public int TriangleBendConstraintCount
		{
			get
			{
				if (triangleBendDataList == null)
				{
					return 0;
				}
				return triangleBendDataList.Length;
			}
		}

		public int EdgeCollisionConstraintCount
		{
			get
			{
				if (edgeCollisionDataList == null)
				{
					return 0;
				}
				return edgeCollisionDataList.Length;
			}
		}

		public int VolumeConstraintCount
		{
			get
			{
				if (volumeDataList == null)
				{
					return 0;
				}
				return volumeDataList.Length;
			}
		}

		public int LineRotationWorkerCount
		{
			get
			{
				if (lineRotationDataList == null)
				{
					return 0;
				}
				return lineRotationDataList.Length;
			}
		}

		public int TriangleRotationWorkerCount
		{
			get
			{
				if (triangleRotationDataList == null)
				{
					return 0;
				}
				return triangleRotationDataList.Length;
			}
		}

		public int PenetrationCount
		{
			get
			{
				if (penetrationDataList != null && penetrationDataList.Length != 0)
				{
					return penetrationDataList.Length;
				}
				if (penetrationDirectionDataList != null && penetrationDirectionDataList.Length != 0)
				{
					return penetrationDirectionDataList.Length;
				}
				return 0;
			}
		}

		public int BaseSkinningCount
		{
			get
			{
				if (baseSkinningDataList == null)
				{
					return 0;
				}
				return baseSkinningDataList.Length;
			}
		}

		public override int GetDataHash()
		{
			return 0 + triangleBendAlgorithm.GetDataHash() + restoreRotationAlgorithm.GetDataHash() + clampRotationAlgorithm.GetDataHash() + VertexUseCount.GetDataHash() + selectionData.Count.GetDataHash() + maxLevel.GetDataHash() + vertexFlagLevelList.Count.GetDataHash() + vertexDepthList.Count.GetDataHash() + rootList.Count.GetDataHash() + parentList.Count.GetDataHash() + StructDistanceConstraintCount.GetDataHash() + BendDistanceConstraintCount.GetDataHash() + NearDistanceConstraintCount.GetDataHash() + ClampDistanceConstraintCount.GetDataHash() + ClampDistance2ConstraintCount.GetDataHash() + RestoreRotationConstraintCount.GetDataHash() + ClampRotationConstraintDataCount.GetDataHash() + AdjustRotationConstraintCount.GetDataHash() + TriangleBendConstraintCount.GetDataHash() + VolumeConstraintCount.GetDataHash() + LineRotationWorkerCount.GetDataHash() + TwistConstraintCount.GetDataHash() + initScale.GetDataHash();
		}

		public int GetClampRotationCount()
		{
			return clampRotationAlgorithm switch
			{
				ClothParams.Algorithm.Algorithm_1 => ClampRotationConstraintDataCount, 
				ClothParams.Algorithm.Algorithm_2 => CompositeRotationCount, 
				_ => 0, 
			};
		}

		public int GetRestoreRotationCount()
		{
			return restoreRotationAlgorithm switch
			{
				ClothParams.Algorithm.Algorithm_1 => RestoreRotationConstraintCount, 
				ClothParams.Algorithm.Algorithm_2 => CompositeRotationCount, 
				_ => 0, 
			};
		}

		public bool IsInvalidVertex(int vindex)
		{
			return selectionData[vindex] == 0;
		}

		public bool IsFixedVertex(int vindex)
		{
			return selectionData[vindex] == 2;
		}

		public bool IsMoveVertex(int vindex)
		{
			return selectionData[vindex] == 1;
		}

		public bool IsExtendVertex(int vindex)
		{
			return selectionData[vindex] == 3;
		}

		public bool IsLastLevel(int vindex)
		{
			return IsFlag(vindex, 65536u);
		}

		public bool IsFlag(int vindex, uint flag)
		{
			return (vertexFlagLevelList[vindex] & flag) != 0;
		}

		public void SetFlag(int vindex, uint flag)
		{
			vertexFlagLevelList[vindex] |= flag;
		}

		public int GetLevel(int vindex)
		{
			return (int)(vertexFlagLevelList[vindex] & 0xFFFF);
		}

		public override int GetVersion()
		{
			return 5;
		}

		public override Define.Error VerifyData()
		{
			if (dataHash == 0)
			{
				return Define.Error.InvalidDataHash;
			}
			int vertexUseCount = VertexUseCount;
			if (vertexUseCount == 0)
			{
				return Define.Error.VertexUseCountZero;
			}
			if (selectionData.Count == 0 || selectionData.Count != vertexUseCount)
			{
				return Define.Error.SelectionDataCountMismatch;
			}
			if (vertexFlagLevelList.Count == 0 || vertexFlagLevelList.Count != vertexUseCount)
			{
				return Define.Error.VertexCountMismatch;
			}
			if (vertexDepthList.Count == 0 || vertexDepthList.Count != vertexUseCount)
			{
				return Define.Error.VertexCountMismatch;
			}
			if (rootList.Count == 0 || rootList.Count != vertexUseCount)
			{
				return Define.Error.RootListCountMismatch;
			}
			return Define.Error.None;
		}

		public void CreateData(PhysicsTeam team, ClothParams clothParams, PhysicsTeamData teamData, MeshData meshData, IEditorMesh editMesh, List<int> selData, Action<List<int>, List<int>, List<Vector3>, List<Vector3>, List<Vector3>, List<int>, List<int>> extensionAction = null)
		{
			int num = 0;
			num = editMesh.GetEditorPositionNormalTangent(out var wposList, out var wnorList, out var wtanList);
			List<int> editorTriangleList = editMesh.GetEditorTriangleList();
			List<int> editorLineList = editMesh.GetEditorLineList();
			useVertexList.Clear();
			for (int i = 0; i < num; i++)
			{
				if (selData[i] != 0)
				{
					useVertexList.Add(i);
					selectionData.Add(selData[i]);
				}
			}
			if (extensionAction != null)
			{
				extensionAction(useVertexList, selectionData, wposList, wnorList, wtanList, editorTriangleList, editorLineList);
				num = wposList.Count;
			}
			triangleBendAlgorithm = clothParams.AlgorithmType;
			restoreRotationAlgorithm = clothParams.AlgorithmType;
			clampRotationAlgorithm = clothParams.AlgorithmType;
			CreateVertexData(num, editorLineList, editorTriangleList);
			CreateConstraintData(team, clothParams, teamData, num, wposList, wnorList, wtanList, editorLineList, editorTriangleList);
			CreateVerifyData();
		}

		private void CreateVertexData(int vertexCount, List<int> lineList, List<int> triangleList)
		{
			vertexDepthList.Clear();
			vertexFlagLevelList.Clear();
			maxLevel = 0u;
			if (vertexCount == 0)
			{
				return;
			}
			float[] array = new float[vertexCount];
			uint[] array2 = new uint[vertexCount];
			List<HashSet<int>> triangleToVertexLinkList = MeshUtility.GetTriangleToVertexLinkList(vertexCount, lineList, triangleList);
			uint num = 1u;
			HashSet<int> hashSet = new HashSet<int>();
			for (int i = 0; i < vertexCount; i++)
			{
				int num2 = useVertexList.IndexOf(i);
				if (num2 < 0)
				{
					hashSet.Add(i);
				}
				else if (IsInvalidVertex(num2) || IsExtendVertex(num2))
				{
					hashSet.Add(i);
				}
				else if (IsFixedVertex(num2))
				{
					hashSet.Add(i);
					array2[i] = num;
				}
			}
			int num3;
			do
			{
				num3 = 0;
				for (int j = 0; j < vertexCount; j++)
				{
					if (hashSet.Contains(j))
					{
						continue;
					}
					foreach (int item in triangleToVertexLinkList[j])
					{
						if (array2[item] == num)
						{
							array2[j] = num + 1;
							hashSet.Add(j);
							num3++;
							break;
						}
					}
				}
				if (num3 > 0)
				{
					num++;
				}
			}
			while (num3 > 0);
			if (num > 1)
			{
				for (int k = 0; k < vertexCount; k++)
				{
					uint num4 = array2[k];
					if (num4 != 0)
					{
						array[k] = Mathf.Clamp01((float)(num4 - 1) / (float)(num - 1));
					}
				}
			}
			foreach (int useVertex in useVertexList)
			{
				vertexDepthList.Add(array[useVertex]);
				vertexFlagLevelList.Add(array2[useVertex]);
			}
			maxLevel = num;
		}

		private void CreateConstraintData(PhysicsTeam team, ClothParams clothParams, PhysicsTeamData teamData, int vertexCount, List<Vector3> wposList, List<Vector3> wnorList, List<Vector3> wtanList, List<int> lineList, List<int> triangleList)
		{
			parentList.Clear();
			rootList.Clear();
			structDistanceDataList = null;
			structDistanceReferenceList = null;
			bendDistanceDataList = null;
			bendDistanceReferenceList = null;
			nearDistanceDataList = null;
			nearDistanceReferenceList = null;
			rootDistanceDataList = null;
			rootDistanceReferenceList = null;
			restoreRotationDataList = null;
			restoreRotationReferenceList = null;
			adjustRotationDataList = null;
			triangleBendDataList = null;
			triangleBendReferenceList = null;
			triangleBendWriteBufferCount = 0;
			volumeDataList = null;
			volumeReferenceList = null;
			volumeWriteBufferCount = 0;
			clampRotationDataList = null;
			clampRotationRootInfoList = null;
			lineRotationDataList = null;
			lineRotationRootInfoList = null;
			triangleRotationDataList = null;
			triangleRotationIndexList = null;
			edgeCollisionDataList = null;
			edgeCollisionReferenceList = null;
			edgeCollisionWriteBufferCount = 0;
			twistDataList = null;
			compositeRotationDataList = null;
			compositeRotationRootInfoList = null;
			penetrationDataList = null;
			penetrationReferenceList = null;
			penetrationDirectionDataList = null;
			if (vertexCount == 0)
			{
				return;
			}
			Transform transform = (clothParams.GetInfluenceTarget() ? clothParams.GetInfluenceTarget() : team.transform);
			initScale = transform.lossyScale;
			List<HashSet<int>> triangleToVertexLinkList = MeshUtility.GetTriangleToVertexLinkList(vertexCount, lineList, triangleList);
			List<HashSet<int>> list = new List<HashSet<int>>();
			for (int i = 0; i < useVertexList.Count; i++)
			{
				int index = useVertexList[i];
				HashSet<int> hashSet = new HashSet<int>();
				foreach (int item29 in triangleToVertexLinkList[index])
				{
					int num = useVertexList.IndexOf(item29);
					if (num >= 0)
					{
						hashSet.Add(num);
					}
				}
				list.Add(hashSet);
			}
			if (team is MagicaBoneCloth)
			{
				List<HashSet<int>> triangleToVertexLinkList2 = MeshUtility.GetTriangleToVertexLinkList(vertexCount, lineList, null);
				parentList = GetUseParentVertexList(vertexCount, triangleToVertexLinkList2, wposList, vertexDepthList);
			}
			else
			{
				parentList = GetUseParentVertexList(vertexCount, triangleToVertexLinkList, wposList, vertexDepthList);
			}
			for (int j = 0; j < useVertexList.Count; j++)
			{
				if (!parentList.Contains(j) && selectionData[j] != 3)
				{
					SetFlag(j, 65536u);
				}
			}
			rootList = GetUseRootVertexList(parentList);
			GetMeshVertexDepthList(vertexCount, vertexDepthList);
			List<List<int>> useRootLineList = GetUseRootLineList(parentList);
			List<RestoreDistanceConstraint.RestoreDistanceData> list2 = new List<RestoreDistanceConstraint.RestoreDistanceData>();
			HashSet<uint> hashSet2 = new HashSet<uint>();
			for (int k = 0; k < useVertexList.Count; k++)
			{
				if (IsInvalidVertex(k) || IsExtendVertex(k))
				{
					continue;
				}
				int index2 = useVertexList[k];
				foreach (int item30 in triangleToVertexLinkList[index2])
				{
					int num2 = useVertexList.IndexOf(item30);
					if (num2 >= 0 && !IsInvalidVertex(num2) && !IsExtendVertex(num2) && ((!IsFixedVertex(k) && !IsExtendVertex(k)) || (!IsFixedVertex(num2) && !IsExtendVertex(num2))))
					{
						uint item = DataUtility.PackPair(k, num2);
						if (!hashSet2.Contains(item))
						{
							float length = Vector3.Distance(wposList[index2], wposList[item30]);
							list2.Add(new RestoreDistanceConstraint.RestoreDistanceData
							{
								vertexIndex = (ushort)k,
								targetVertexIndex = (ushort)num2,
								length = length
							});
							list2.Add(new RestoreDistanceConstraint.RestoreDistanceData
							{
								vertexIndex = (ushort)num2,
								targetVertexIndex = (ushort)k,
								length = length
							});
							hashSet2.Add(item);
						}
					}
				}
			}
			if (list2.Count > 0)
			{
				ReferenceDataBuilder<RestoreDistanceConstraint.RestoreDistanceData> referenceDataBuilder = new ReferenceDataBuilder<RestoreDistanceConstraint.RestoreDistanceData>();
				referenceDataBuilder.Init(useVertexList.Count);
				foreach (RestoreDistanceConstraint.RestoreDistanceData item31 in list2)
				{
					referenceDataBuilder.AddData(item31, item31.vertexIndex);
				}
				(List<ReferenceDataIndex>, List<RestoreDistanceConstraint.RestoreDistanceData>) directReferenceData = referenceDataBuilder.GetDirectReferenceData();
				List<ReferenceDataIndex> item2 = directReferenceData.Item1;
				List<RestoreDistanceConstraint.RestoreDistanceData> item3 = directReferenceData.Item2;
				structDistanceDataList = item3.ToArray();
				structDistanceReferenceList = item2.ToArray();
			}
			if (clothParams.UseBendDistance)
			{
				list2.Clear();
				for (int l = 0; l < useVertexList.Count; l++)
				{
					if (IsInvalidVertex(l) || IsExtendVertex(l))
					{
						continue;
					}
					int index3 = useVertexList[l];
					Vector3 vector = wposList[index3];
					List<RestoreDistanceWork> list3 = new List<RestoreDistanceWork>();
					List<int> list4 = new List<int>(triangleToVertexLinkList[index3]);
					for (int m = 0; m < list4.Count - 1; m++)
					{
						int num3 = list4[m];
						int num4 = useVertexList.IndexOf(num3);
						if (num4 < 0 || IsInvalidVertex(num4) || IsExtendVertex(num4))
						{
							continue;
						}
						for (int n = m + 1; n < list4.Count; n++)
						{
							int num5 = list4[n];
							int num6 = useVertexList.IndexOf(num5);
							if (num6 >= 0 && !IsInvalidVertex(num6) && !IsExtendVertex(num6) && ((!IsFixedVertex(num4) && !IsExtendVertex(num4)) || (!IsFixedVertex(num6) && !IsExtendVertex(num6))))
							{
								uint vertexPair = DataUtility.PackPair(num4, num6);
								RestoreDistanceWork restoreDistanceWork = new RestoreDistanceWork();
								restoreDistanceWork.vertexPair = vertexPair;
								Vector3 vector2 = wposList[num3];
								Vector3 vector3 = wposList[num5];
								float3 y = MathUtility.ClosestPtPointSegment(vector, vector2, vector3);
								restoreDistanceWork.dist = math.distance(vector, y);
								list3.Add(restoreDistanceWork);
							}
						}
					}
					list3.Sort((RestoreDistanceWork restoreDistanceWork5, RestoreDistanceWork restoreDistanceWork6) => (!(restoreDistanceWork5.dist < restoreDistanceWork6.dist)) ? 1 : (-1));
					for (int num7 = 0; num7 < list3.Count && num7 < clothParams.BendDistanceMaxCount; num7++)
					{
						RestoreDistanceWork restoreDistanceWork2 = list3[num7];
						if (!hashSet2.Contains(restoreDistanceWork2.vertexPair))
						{
							DataUtility.UnpackPair(restoreDistanceWork2.vertexPair, out var v, out var v2);
							int index4 = useVertexList[v];
							int index5 = useVertexList[v2];
							float length2 = Vector3.Distance(wposList[index4], wposList[index5]);
							list2.Add(new RestoreDistanceConstraint.RestoreDistanceData
							{
								vertexIndex = (ushort)v,
								targetVertexIndex = (ushort)v2,
								length = length2
							});
							list2.Add(new RestoreDistanceConstraint.RestoreDistanceData
							{
								vertexIndex = (ushort)v2,
								targetVertexIndex = (ushort)v,
								length = length2
							});
							hashSet2.Add(restoreDistanceWork2.vertexPair);
						}
					}
				}
				if (list2.Count > 0)
				{
					ReferenceDataBuilder<RestoreDistanceConstraint.RestoreDistanceData> referenceDataBuilder2 = new ReferenceDataBuilder<RestoreDistanceConstraint.RestoreDistanceData>();
					referenceDataBuilder2.Init(useVertexList.Count);
					foreach (RestoreDistanceConstraint.RestoreDistanceData item32 in list2)
					{
						referenceDataBuilder2.AddData(item32, item32.vertexIndex);
					}
					(List<ReferenceDataIndex>, List<RestoreDistanceConstraint.RestoreDistanceData>) directReferenceData2 = referenceDataBuilder2.GetDirectReferenceData();
					List<ReferenceDataIndex> item4 = directReferenceData2.Item1;
					List<RestoreDistanceConstraint.RestoreDistanceData> item5 = directReferenceData2.Item2;
					bendDistanceDataList = item5.ToArray();
					bendDistanceReferenceList = item4.ToArray();
				}
			}
			if (clothParams.UseNearDistance)
			{
				list2.Clear();
				for (int num8 = 0; num8 < useVertexList.Count; num8++)
				{
					if (!IsMoveVertex(num8))
					{
						continue;
					}
					int index6 = useVertexList[num8];
					Vector3 a = wposList[index6];
					_ = vertexDepthList[num8];
					if (vertexDepthList[num8] > clothParams.NearDistanceMaxDepth)
					{
						continue;
					}
					List<RestoreDistanceWork> list5 = new List<RestoreDistanceWork>();
					HashSet<int> hashSet3 = list[num8];
					for (int num9 = 0; num9 < useVertexList.Count; num9++)
					{
						if (num8 == num9 || hashSet3.Contains(num9) || vertexDepthList[num9] > clothParams.NearDistanceMaxDepth)
						{
							continue;
						}
						uint num10 = DataUtility.PackPair(num8, num9);
						if (!hashSet2.Contains(num10))
						{
							int index7 = useVertexList[num9];
							Vector3 b = wposList[index7];
							float num11 = Vector3.Distance(a, b);
							if (num11 <= clothParams.GetNearDistanceLength().Evaluate(vertexDepthList[num8]))
							{
								RestoreDistanceWork restoreDistanceWork3 = new RestoreDistanceWork();
								restoreDistanceWork3.vertexPair = num10;
								restoreDistanceWork3.dist = num11;
								list5.Add(restoreDistanceWork3);
							}
						}
					}
					list5.Sort((RestoreDistanceWork restoreDistanceWork5, RestoreDistanceWork restoreDistanceWork6) => (!(restoreDistanceWork5.dist < restoreDistanceWork6.dist)) ? 1 : (-1));
					for (int num12 = 0; num12 < list5.Count && num12 < clothParams.NearDistanceMaxCount; num12++)
					{
						RestoreDistanceWork restoreDistanceWork4 = list5[num12];
						if (!hashSet2.Contains(restoreDistanceWork4.vertexPair))
						{
							DataUtility.UnpackPair(restoreDistanceWork4.vertexPair, out var v3, out var v4);
							list2.Add(new RestoreDistanceConstraint.RestoreDistanceData
							{
								vertexIndex = (ushort)v3,
								targetVertexIndex = (ushort)v4,
								length = restoreDistanceWork4.dist
							});
							list2.Add(new RestoreDistanceConstraint.RestoreDistanceData
							{
								vertexIndex = (ushort)v4,
								targetVertexIndex = (ushort)v3,
								length = restoreDistanceWork4.dist
							});
							hashSet2.Add(restoreDistanceWork4.vertexPair);
						}
					}
				}
				if (list2.Count > 0)
				{
					ReferenceDataBuilder<RestoreDistanceConstraint.RestoreDistanceData> referenceDataBuilder3 = new ReferenceDataBuilder<RestoreDistanceConstraint.RestoreDistanceData>();
					referenceDataBuilder3.Init(useVertexList.Count);
					foreach (RestoreDistanceConstraint.RestoreDistanceData item33 in list2)
					{
						referenceDataBuilder3.AddData(item33, item33.vertexIndex);
					}
					(List<ReferenceDataIndex>, List<RestoreDistanceConstraint.RestoreDistanceData>) directReferenceData3 = referenceDataBuilder3.GetDirectReferenceData();
					List<ReferenceDataIndex> item6 = directReferenceData3.Item1;
					List<RestoreDistanceConstraint.RestoreDistanceData> item7 = directReferenceData3.Item2;
					nearDistanceDataList = item7.ToArray();
					nearDistanceReferenceList = item6.ToArray();
				}
			}
			List<ClampDistanceConstraint.ClampDistanceData> list6 = new List<ClampDistanceConstraint.ClampDistanceData>();
			if (clothParams.UseClampDistanceRatio)
			{
				for (int num13 = 0; num13 < useVertexList.Count; num13++)
				{
					if (!IsInvalidVertex(num13) && IsMoveVertex(num13) && rootList[num13] >= 0)
					{
						int index8 = useVertexList[num13];
						int index9 = useVertexList[rootList[num13]];
						float length3 = Vector3.Distance(wposList[index8], wposList[index9]);
						list6.Add(new ClampDistanceConstraint.ClampDistanceData
						{
							vertexIndex = (ushort)num13,
							targetVertexIndex = (ushort)rootList[num13],
							length = length3
						});
					}
				}
			}
			if (list6.Count > 0)
			{
				ReferenceDataBuilder<ClampDistanceConstraint.ClampDistanceData> referenceDataBuilder4 = new ReferenceDataBuilder<ClampDistanceConstraint.ClampDistanceData>();
				referenceDataBuilder4.Init(useVertexList.Count);
				foreach (ClampDistanceConstraint.ClampDistanceData item34 in list6)
				{
					referenceDataBuilder4.AddData(item34, item34.vertexIndex);
				}
				(List<ReferenceDataIndex>, List<ClampDistanceConstraint.ClampDistanceData>) directReferenceData4 = referenceDataBuilder4.GetDirectReferenceData();
				List<ReferenceDataIndex> item8 = directReferenceData4.Item1;
				List<ClampDistanceConstraint.ClampDistanceData> item9 = directReferenceData4.Item2;
				rootDistanceDataList = item9.ToArray();
				rootDistanceReferenceList = item8.ToArray();
			}
			if (restoreRotationAlgorithm == ClothParams.Algorithm.Algorithm_1)
			{
				List<RestoreRotationConstraint.RotationData> list7 = new List<RestoreRotationConstraint.RotationData>();
				if (clothParams.UseRestoreRotation)
				{
					for (int num14 = 0; num14 < useVertexList.Count; num14++)
					{
						if (IsMoveVertex(num14))
						{
							int num15 = parentList[num14];
							if (num15 >= 0)
							{
								int index10 = useVertexList[num14];
								int index11 = useVertexList[num15];
								Vector3 vector4 = wposList[index10] - wposList[index11];
								Vector3 vector5 = Quaternion.Inverse(Quaternion.LookRotation(wnorList[index11], wtanList[index11])) * vector4;
								list7.Add(new RestoreRotationConstraint.RotationData
								{
									vertexIndex = (ushort)num14,
									targetVertexIndex = (ushort)num15,
									localPos = vector5
								});
							}
						}
					}
				}
				if (list7.Count > 0)
				{
					ReferenceDataBuilder<RestoreRotationConstraint.RotationData> referenceDataBuilder5 = new ReferenceDataBuilder<RestoreRotationConstraint.RotationData>();
					referenceDataBuilder5.Init(useVertexList.Count);
					foreach (RestoreRotationConstraint.RotationData item35 in list7)
					{
						referenceDataBuilder5.AddData(item35, item35.vertexIndex);
					}
					(List<ReferenceDataIndex>, List<RestoreRotationConstraint.RotationData>) directReferenceData5 = referenceDataBuilder5.GetDirectReferenceData();
					List<ReferenceDataIndex> item10 = directReferenceData5.Item1;
					List<RestoreRotationConstraint.RotationData> item11 = directReferenceData5.Item2;
					restoreRotationDataList = item11.ToArray();
					restoreRotationReferenceList = item10.ToArray();
				}
			}
			if (clothParams.AlgorithmType == ClothParams.Algorithm.Algorithm_1)
			{
				List<ClampRotationConstraint.ClampRotationData> list8 = new List<ClampRotationConstraint.ClampRotationData>();
				List<ClampRotationConstraint.ClampRotationRootInfo> list9 = new List<ClampRotationConstraint.ClampRotationRootInfo>();
				if (clothParams.UseClampRotation)
				{
					foreach (List<int> item36 in useRootLineList)
					{
						if (item36.Count <= 1)
						{
							continue;
						}
						ClampRotationConstraint.ClampRotationRootInfo item12 = new ClampRotationConstraint.ClampRotationRootInfo
						{
							startIndex = (ushort)list8.Count,
							dataLength = (ushort)item36.Count
						};
						for (int num16 = 0; num16 < item36.Count; num16++)
						{
							int num17 = item36[num16];
							int num18 = parentList[num17];
							ClampRotationConstraint.ClampRotationData item13 = new ClampRotationConstraint.ClampRotationData
							{
								vertexIndex = num17,
								parentVertexIndex = num18
							};
							if (num18 >= 0)
							{
								int index12 = useVertexList[num17];
								int index13 = useVertexList[num18];
								Vector3 vector6 = wposList[index12] - wposList[index13];
								vector6.Normalize();
								Quaternion obj = Quaternion.Inverse(Quaternion.LookRotation(wnorList[index13], wtanList[index13]));
								Vector3 vector7 = obj * vector6;
								Quaternion quaternion2 = Quaternion.LookRotation(wnorList[index12], wtanList[index12]);
								Quaternion quaternion3 = obj * quaternion2;
								item13.localPos = vector7;
								item13.localRot = quaternion3;
							}
							list8.Add(item13);
						}
						list9.Add(item12);
					}
				}
				if (list8.Count > 0)
				{
					clampRotationDataList = list8.ToArray();
					clampRotationRootInfoList = list9.ToArray();
				}
			}
			if (clothParams.AlgorithmType == ClothParams.Algorithm.Algorithm_2)
			{
				List<CompositeRotationConstraint.RotationData> list10 = new List<CompositeRotationConstraint.RotationData>();
				List<CompositeRotationConstraint.RootInfo> list11 = new List<CompositeRotationConstraint.RootInfo>();
				if (clothParams.UseClampRotation || clothParams.UseRestoreRotation)
				{
					foreach (List<int> item37 in useRootLineList)
					{
						if (item37.Count <= 1)
						{
							continue;
						}
						CompositeRotationConstraint.RootInfo item14 = new CompositeRotationConstraint.RootInfo
						{
							startIndex = (ushort)list10.Count
						};
						int num19 = 0;
						for (int num20 = 0; num20 < item37.Count; num20++)
						{
							int num21 = item37[num20];
							int num22 = parentList[num21];
							if (num22 >= 0)
							{
								CompositeRotationConstraint.RotationData item15 = new CompositeRotationConstraint.RotationData
								{
									vertexIndex = num21,
									parentVertexIndex = num22
								};
								int index14 = useVertexList[num21];
								int index15 = useVertexList[num22];
								Vector3 vector8 = wposList[index14] - wposList[index15];
								vector8.Normalize();
								Quaternion obj2 = Quaternion.Inverse(Quaternion.LookRotation(wnorList[index15], wtanList[index15]));
								Vector3 vector9 = obj2 * vector8;
								Quaternion quaternion4 = Quaternion.LookRotation(wnorList[index14], wtanList[index14]);
								Quaternion quaternion5 = obj2 * quaternion4;
								item15.localPos = vector9;
								item15.localRot = quaternion5;
								list10.Add(item15);
								num19++;
							}
						}
						if (num19 > 0)
						{
							item14.dataLength = (ushort)num19;
							list11.Add(item14);
						}
					}
				}
				if (list10.Count > 0)
				{
					compositeRotationDataList = list10.ToArray();
					compositeRotationRootInfoList = list11.ToArray();
				}
			}
			if (clothParams.UseTriangleBend && clothParams.GetUseTwistCorrection(clothParams.AlgorithmType) && triangleList.Count > 0)
			{
				List<TwistConstraint.TwistData> list12 = new List<TwistConstraint.TwistData>();
				for (int num23 = 0; num23 < useVertexList.Count; num23++)
				{
					if (!IsMoveVertex(num23))
					{
						continue;
					}
					int index16 = useVertexList[num23];
					float num24 = vertexDepthList[num23];
					foreach (int item38 in triangleToVertexLinkList[index16])
					{
						int num25 = useVertexList.IndexOf(item38);
						if (num25 >= 0)
						{
							float num26 = vertexDepthList[num25];
							if (num24 == num26)
							{
								TwistConstraint.TwistData item16 = new TwistConstraint.TwistData
								{
									vertexIndex0 = (ushort)num23,
									vertexIndex1 = (ushort)num25
								};
								list12.Add(item16);
							}
						}
					}
				}
				if (list12.Count > 0)
				{
					ReferenceDataBuilder<TwistConstraint.TwistData> referenceDataBuilder6 = new ReferenceDataBuilder<TwistConstraint.TwistData>();
					referenceDataBuilder6.Init(useVertexList.Count);
					foreach (TwistConstraint.TwistData item39 in list12)
					{
						referenceDataBuilder6.AddData(item39, item39.vertexIndex0);
					}
					(List<ReferenceDataIndex>, List<TwistConstraint.TwistData>) directReferenceData6 = referenceDataBuilder6.GetDirectReferenceData();
					List<ReferenceDataIndex> item17 = directReferenceData6.Item1;
					List<TwistConstraint.TwistData> item18 = directReferenceData6.Item2;
					twistDataList = item18.ToArray();
					twistReferenceList = item17.ToArray();
				}
			}
			MagicaBoneCloth magicaBoneCloth = team as MagicaBoneCloth;
			if (magicaBoneCloth != null && magicaBoneCloth.ClothTarget.IsMeshConnection && triangleList.Count > 0)
			{
				List<TriangleWorker.TriangleRotationData> list13 = new List<TriangleWorker.TriangleRotationData>();
				List<int> list14 = new List<int>();
				List<VertexInfo> useVertexInfoList = GetUseVertexInfoList(parentList);
				int num27 = triangleList.Count / 3;
				for (int num28 = 0; num28 < useVertexList.Count; num28++)
				{
					int num29 = useVertexList[num28];
					VertexInfo vertexInfo = useVertexInfoList[num28];
					TriangleWorker.TriangleRotationData item19 = default;
					int num30 = 0;
					int count = list14.Count;
					Vector3 zero = Vector3.zero;
					int num31 = -1;
					if (vertexInfo.parentVertexIndex >= 0)
					{
						num31 = vertexInfo.parentVertexIndex;
					}
					else if (vertexInfo.childVertexList.Count > 0)
					{
						num31 = vertexInfo.childVertexList[0];
					}
					if (num31 >= 0)
					{
						List<int> list15 = new List<int>();
						list15.Add(vertexInfo.parentVertexIndex);
						list15.AddRange(vertexInfo.childVertexList);
						for (int num32 = 0; num32 < num27; num32++)
						{
							int num33 = triangleList[num32 * 3];
							int num34 = triangleList[num32 * 3 + 1];
							int num35 = triangleList[num32 * 3 + 2];
							int num36 = useVertexList.IndexOf(num33);
							int num37 = useVertexList.IndexOf(num34);
							int num38 = useVertexList.IndexOf(num35);
							if ((num29 == num33 || num29 == num34 || num29 == num35) && num36 >= 0 && num37 >= 0 && num38 >= 0)
							{
								list14.Add(num36);
								list14.Add(num37);
								list14.Add(num38);
								num30++;
								zero += Vector3.Cross(wposList[num34] - wposList[num33], wposList[num35] - wposList[num33]).normalized;
							}
						}
					}
					Quaternion quaternion6 = Quaternion.identity;
					if (num30 > 0)
					{
						zero.Normalize();
						Vector3 upwards = wposList[useVertexList[num31]] - wposList[num29];
						upwards.Normalize();
						Quaternion obj3 = Quaternion.Inverse(Quaternion.LookRotation(zero, upwards));
						Quaternion quaternion7 = Quaternion.LookRotation(wnorList[num29], wtanList[num29]);
						quaternion6 = obj3 * quaternion7;
					}
					item19.targetIndex = ((num31 >= 0) ? num31 : (-1));
					item19.triangleCount = num30;
					item19.triangleStartIndex = count;
					item19.localRot = quaternion6;
					if (num30 > 0)
					{
						SetFlag(num28, 131072u);
					}
					list13.Add(item19);
				}
				if (list13.Count > 0)
				{
					triangleRotationDataList = list13.ToArray();
					triangleRotationIndexList = list14.ToArray();
				}
			}
			List<LineWorker.LineRotationData> list16 = new List<LineWorker.LineRotationData>();
			List<LineWorker.LineRotationRootInfo> list17 = new List<LineWorker.LineRotationRootInfo>();
			if (lineList.Count > 0)
			{
				HashSet<int> hashSet4 = new HashSet<int>();
				foreach (int line in lineList)
				{
					hashSet4.Add(line);
				}
				List<VertexInfo> useVertexInfoList2 = GetUseVertexInfoList(parentList);
				for (int num39 = 0; num39 < useVertexList.Count; num39++)
				{
					int index17 = num39;
					_ = useVertexList[num39];
					VertexInfo vertexInfo2 = useVertexInfoList2[index17];
					if (vertexInfo2.parentVertexIndex >= 0)
					{
						continue;
					}
					LineWorker.LineRotationRootInfo item20 = new LineWorker.LineRotationRootInfo
					{
						startIndex = (ushort)list16.Count
					};
					int num40 = list16.Count;
					int num41 = 0;
					int num42 = 0;
					List<LineWorker.LineRotationData> list18 = new List<LineWorker.LineRotationData>();
					Queue<VertexInfo> queue = new Queue<VertexInfo>();
					queue.Enqueue(vertexInfo2);
					while (queue.Count > 0)
					{
						vertexInfo2 = queue.Dequeue();
						LineWorker.LineRotationData item21 = default;
						index17 = (item21.vertexIndex = vertexInfo2.vertexIndex);
						item21.localPos = float3.zero;
						item21.localRot = quaternion.identity;
						if (hashSet4.Contains(useVertexList[index17]))
						{
							num42++;
						}
						if (vertexInfo2.parentInfo != null)
						{
							int parentVertexIndex = vertexInfo2.parentVertexIndex;
							int index18 = useVertexList[index17];
							int index19 = useVertexList[parentVertexIndex];
							Vector3 vector10 = wposList[index18] - wposList[index19];
							Quaternion obj4 = Quaternion.Inverse(Quaternion.LookRotation(wnorList[index19], wtanList[index19]));
							Vector3 vector11 = obj4 * vector10;
							Quaternion quaternion8 = Quaternion.LookRotation(wnorList[index18], wtanList[index18]);
							Quaternion quaternion9 = obj4 * quaternion8;
							item21.localPos = vector11;
							item21.localRot = quaternion9;
						}
						if (vertexInfo2.childInfoList.Count > 0)
						{
							item21.childCount = vertexInfo2.childInfoList.Count;
							item21.childStartDataIndex = num40 + 1;
						}
						list18.Add(item21);
						num41++;
						num40 += vertexInfo2.childInfoList.Count;
						foreach (VertexInfo childInfo in vertexInfo2.childInfoList)
						{
							queue.Enqueue(childInfo);
						}
					}
					item20.dataLength = (ushort)num41;
					if (num42 != 0 && num41 > 1)
					{
						list16.AddRange(list18);
						list17.Add(item20);
					}
				}
			}
			if (list16.Count > 0)
			{
				lineRotationDataList = list16.ToArray();
				lineRotationRootInfoList = list17.ToArray();
			}
			List<TriangleBendConstraint.TriangleBendData> list19 = new List<TriangleBendConstraint.TriangleBendData>();
			if (clothParams.UseTriangleBend && triangleList.Count > 0)
			{
				Dictionary<uint, List<int>> triangleEdgePair = MeshUtility.GetTriangleEdgePair(triangleList);
				foreach (KeyValuePair<uint, List<int>> item40 in triangleEdgePair)
				{
					DataUtility.UnpackPair(item40.Key, out var v5, out var v6);
					int num43 = useVertexList.IndexOf(v5);
					int num44 = useVertexList.IndexOf(v6);
					if (num43 < 0 || num44 < 0 || IsInvalidVertex(num43) || IsExtendVertex(num43) || IsInvalidVertex(num44) || IsExtendVertex(num44) || ((IsFixedVertex(num43) || IsExtendVertex(num43)) && (IsFixedVertex(num44) || IsExtendVertex(num44))))
					{
						continue;
					}
					List<int> value = item40.Value;
					for (int num45 = 0; num45 < value.Count - 1; num45++)
					{
						int item22 = MeshUtility.RestTriangleVertex(value[num45], v5, v6, triangleList);
						int num46 = useVertexList.IndexOf(item22);
						if (num46 < 0 || IsInvalidVertex(num46) || IsExtendVertex(num46))
						{
							continue;
						}
						for (int num47 = num45 + 1; num47 < value.Count; num47++)
						{
							int item23 = MeshUtility.RestTriangleVertex(value[num47], v5, v6, triangleList);
							int num48 = useVertexList.IndexOf(item23);
							if (num48 >= 0 && !IsInvalidVertex(num48) && !IsExtendVertex(num48))
							{
								RegistTriangleBend(num46, num48, num43, num44, wposList, clothParams, list19);
							}
						}
					}
				}
				if (clothParams.GetUseTwistCorrection(clothParams.AlgorithmType))
				{
					foreach (KeyValuePair<int, HashSet<int>> vertexToTriangle in MeshUtility.GetVertexToTriangles(triangleList))
					{
						HashSet<int> value2 = vertexToTriangle.Value;
						if (value2.Count != 2)
						{
							continue;
						}
						List<int> list20 = new List<int>(value2);
						for (int num49 = 0; num49 < list20.Count - 1; num49++)
						{
							int num50 = list20[num49];
							int num51 = list20[num49 + 1];
							if (!MeshUtility.CheckAdjacentTriangle(num50, num51, triangleList))
							{
								int key = vertexToTriangle.Key;
								MeshUtility.RestTriangleVertex(num50, key, triangleList, out var v7, out var v8);
								MeshUtility.RestTriangleVertex(num51, key, triangleList, out var v9, out var v10);
								int num52 = useVertexList.IndexOf(key);
								int num53 = useVertexList.IndexOf(v7);
								int num54 = useVertexList.IndexOf(v8);
								int num55 = useVertexList.IndexOf(v9);
								int num56 = useVertexList.IndexOf(v10);
								if (num52 >= 0 && num53 >= 0 && num54 >= 0 && num55 >= 0 && num56 >= 0 && IsMoveVertex(num52))
								{
									RegistTriangleBend(num53, num56, num52, num54, wposList, clothParams, list19);
									RegistTriangleBend(num54, num55, num52, num56, wposList, clothParams, list19);
									RegistTriangleBend(num56, num53, num52, num55, wposList, clothParams, list19);
									RegistTriangleBend(num55, num54, num52, num53, wposList, clothParams, list19);
								}
							}
						}
					}
				}
				if (clothParams.GetUseTwistCorrection(clothParams.AlgorithmType) && lineList.Count > 0)
				{
					HashSet<int> hashSet5 = new HashSet<int>();
					for (int num57 = 0; num57 < triangleList.Count; num57++)
					{
						int num58 = triangleList[num57];
						if (hashSet5.Contains(num58))
						{
							continue;
						}
						hashSet5.Add(num58);
						int num59 = lineList.IndexOf(num58);
						if (num59 < 0)
						{
							continue;
						}
						int index20 = ((num59 % 2 == 0) ? (num59 + 1) : (num59 - 1));
						int num60 = num58;
						int num61 = lineList[index20];
						uint key2 = DataUtility.PackPair(num60, num61);
						if (!triangleEdgePair.ContainsKey(key2))
						{
							int num62 = num57 % 3;
							int num63 = -1;
							int num64 = -1;
							switch (num62)
							{
							case 0:
								num63 = triangleList[num57 + 1];
								num64 = triangleList[num57 + 2];
								break;
							case 1:
								num63 = triangleList[num57 + 1];
								num64 = triangleList[num57 - 1];
								break;
							default:
								num63 = triangleList[num57 - 1];
								num64 = triangleList[num57 - 2];
								break;
							}
							int num65 = useVertexList.IndexOf(num58);
							int num66 = useVertexList.IndexOf(num63);
							int num67 = useVertexList.IndexOf(num64);
							int num68 = useVertexList.IndexOf(num60);
							int num69 = useVertexList.IndexOf(num61);
							if (num65 >= 0 && num66 >= 0 && num67 >= 0 && num68 >= 0 && num69 >= 0 && (IsMoveVertex(num65) || IsMoveVertex(num66) || IsMoveVertex(num67)))
							{
								RegistTriangleBend(num66, num67, num65, num69, wposList, clothParams, list19);
								RegistTriangleBend(num69, num66, num65, num67, wposList, clothParams, list19);
								RegistTriangleBend(num69, num67, num65, num66, wposList, clothParams, list19);
							}
						}
					}
				}
			}
			if (list19.Count > 0)
			{
				ReferenceDataBuilder<TriangleBendConstraint.TriangleBendData> referenceDataBuilder7 = new ReferenceDataBuilder<TriangleBendConstraint.TriangleBendData>();
				referenceDataBuilder7.Init(useVertexList.Count);
				foreach (TriangleBendConstraint.TriangleBendData item41 in list19)
				{
					if (item41.IsPositionBend())
					{
						referenceDataBuilder7.AddData(item41, item41.vindex0, item41.vindex1, item41.vindex2);
					}
					else
					{
						referenceDataBuilder7.AddData(item41, item41.vindex0, item41.vindex1, item41.vindex2, item41.vindex3);
					}
				}
				(List<ReferenceDataIndex>, List<int>, List<List<int>>) indirectReferenceData = referenceDataBuilder7.GetIndirectReferenceData();
				List<ReferenceDataIndex> item24 = indirectReferenceData.Item1;
				List<int> item25 = indirectReferenceData.Item2;
				List<List<int>> item26 = indirectReferenceData.Item3;
				for (int num70 = 0; num70 < list19.Count; num70++)
				{
					TriangleBendConstraint.TriangleBendData value3 = list19[num70];
					value3.writeIndex0 = item26[num70][0];
					value3.writeIndex1 = item26[num70][1];
					value3.writeIndex2 = item26[num70][2];
					if (value3.IsPositionBend())
					{
						value3.writeIndex3 = -1;
					}
					else
					{
						value3.writeIndex3 = item26[num70][3];
					}
					list19[num70] = value3;
				}
				triangleBendDataList = list19.ToArray();
				triangleBendReferenceList = item24.ToArray();
				triangleBendWriteBufferCount = item25.Count;
			}
			if (!clothParams.UsePenetration)
			{
				return;
			}
			ClothParams.PenetrationMode penetrationMode = clothParams.GetPenetrationMode();
			if (penetrationMode != ClothParams.PenetrationMode.SurfacePenetration && penetrationMode != ClothParams.PenetrationMode.ColliderPenetration)
			{
				return;
			}
			List<PenetrationConstraint.PenetrationData> list21 = new List<PenetrationConstraint.PenetrationData>();
			for (int num71 = 0; num71 < useVertexList.Count; num71++)
			{
				if (!IsMoveVertex(num71))
				{
					continue;
				}
				int index21 = useVertexList[num71];
				Vector3 vector12 = wposList[index21];
				float num72 = vertexDepthList[num71];
				List<PenetrationConstraint.PenetrationData> list22 = new List<PenetrationConstraint.PenetrationData>();
				switch (penetrationMode)
				{
				case ClothParams.PenetrationMode.SurfacePenetration:
					if (num72 <= clothParams.PenetrationMaxDepth)
					{
						Vector3 vector13 = Vector3.zero;
						switch (clothParams.GetPenetrationAxis())
						{
						case ClothParams.PenetrationAxis.X:
							vector13 = Vector3.right;
							break;
						case ClothParams.PenetrationAxis.Y:
							vector13 = Vector3.up;
							break;
						case ClothParams.PenetrationAxis.Z:
							vector13 = Vector3.forward;
							break;
						case ClothParams.PenetrationAxis.InverseX:
							vector13 = Vector3.left;
							break;
						case ClothParams.PenetrationAxis.InverseY:
							vector13 = Vector3.down;
							break;
						case ClothParams.PenetrationAxis.InverseZ:
							vector13 = Vector3.back;
							break;
						}
						list22.Add(new PenetrationConstraint.PenetrationData
						{
							vertexIndex = (short)num71,
							localDir = vector13
						});
					}
					break;
				case ClothParams.PenetrationMode.ColliderPenetration:
				{
					if (num72 <= clothParams.PenetrationMaxDepth)
					{
						for (int num73 = 0; num73 < teamData.ColliderCount; num73++)
						{
							ColliderComponent colliderComponent = teamData.ColliderList[num73];
							if (!(colliderComponent == null) && !teamData.PenetrationIgnoreColliderList.Contains(colliderComponent) && colliderComponent.CalcNearPoint(vector12, out var p, out var _, out var d, skinning: false))
							{
								float num74 = Vector3.Distance(vector12, p);
								if (!(num74 > clothParams.GetPenetrationConnectDistance().Evaluate(num72)))
								{
									list22.Add(new PenetrationConstraint.PenetrationData
									{
										vertexIndex = (short)num71,
										colliderIndex = (short)num73,
										localPos = colliderComponent.transform.InverseTransformPoint(d),
										localDir = colliderComponent.transform.InverseTransformDirection(vector12 - d),
										distance = num74
									});
								}
							}
						}
						if (list22.Count >= 2)
						{
							list22.Sort((PenetrationConstraint.PenetrationData penetrationData, PenetrationConstraint.PenetrationData penetrationData2) => (!(penetrationData.distance < penetrationData2.distance)) ? 1 : (-1));
						}
					}
					if (list22.Count >= 2)
					{
						float num75 = list22[0].distance * 1.5f;
						int num76 = 1;
						while (num76 < list22.Count)
						{
							if (list22[num76].distance > num75)
							{
								list22.RemoveAt(num76);
							}
							else
							{
								num76++;
							}
						}
					}
					if (list22.Count > 2)
					{
						list22.RemoveRange(2, list22.Count - 2);
					}
					for (int num77 = 0; num77 < list22.Count; num77++)
					{
						PenetrationConstraint.PenetrationData value4 = list22[num77];
						value4.distance = math.length(value4.localDir);
						value4.localDir = math.normalize(value4.localDir);
						list22[num77] = value4;
					}
					break;
				}
				}
				foreach (PenetrationConstraint.PenetrationData item42 in list22)
				{
					list21.Add(item42);
				}
			}
			if (list21.Count <= 0)
			{
				return;
			}
			ReferenceDataBuilder<PenetrationConstraint.PenetrationData> referenceDataBuilder8 = new ReferenceDataBuilder<PenetrationConstraint.PenetrationData>();
			referenceDataBuilder8.Init(useVertexList.Count);
			foreach (PenetrationConstraint.PenetrationData item43 in list21)
			{
				referenceDataBuilder8.AddData(item43, item43.vertexIndex);
			}
			(List<ReferenceDataIndex>, List<PenetrationConstraint.PenetrationData>) directReferenceData7 = referenceDataBuilder8.GetDirectReferenceData();
			List<ReferenceDataIndex> item27 = directReferenceData7.Item1;
			List<PenetrationConstraint.PenetrationData> item28 = directReferenceData7.Item2;
			penetrationDataList = item28.ToArray();
			penetrationReferenceList = item27.ToArray();
			this.penetrationMode = clothParams.GetPenetrationMode();
		}

		private void RegistTriangleBend(int v0, int v1, int v2, int v3, List<Vector3> wposList, ClothParams clothParams, List<TriangleBendConstraint.TriangleBendData> triangleBendData)
		{
			int index = useVertexList[v0];
			int index2 = useVertexList[v1];
			int index3 = useVertexList[v2];
			int index4 = useVertexList[v3];
			Vector3 vector = wposList[index];
			Vector3 vector2 = wposList[index2];
			Vector3 vector3 = wposList[index3];
			Vector3 vector4 = wposList[index4];
			if (!CalcTriangleBendRestAngle(vector, vector2, vector3, vector4, out var restAngle))
			{
				return;
			}
			TriangleBendConstraint.TriangleBendData item = new TriangleBendConstraint.TriangleBendData
			{
				vindex0 = v0,
				vindex1 = v1,
				vindex2 = v2,
				vindex3 = v3,
				restAngle = restAngle,
				depth = (vertexDepthList[v2] + vertexDepthList[v3]) * 0.5f
			};
			switch (clothParams.AlgorithmType)
			{
			case ClothParams.Algorithm.Algorithm_1:
				triangleBendData.Add(item);
				break;
			case ClothParams.Algorithm.Algorithm_2:
				if (!(math.degrees(restAngle) >= 90f))
				{
					float3 y = vector4 - vector3;
					float3 x = MathUtility.TriangleNormal(vector, vector3, vector4);
					float3 y2 = MathUtility.TriangleNormal(vector2, vector4, vector3);
					float num = math.dot(math.cross(x, y2), y);
					num = ((num == 0f) ? 1f : num);
					item.direction = num;
					item.restAngle = restAngle * math.sign(item.direction);
					triangleBendData.Add(item);
				}
				break;
			}
		}

		private List<int> SortTetra(int v0, int v1, int v2, int v3, List<float> meshVertexDepthList)
		{
			List<int> list = new List<int>();
			list.Add(v0);
			list.Add(v1);
			list.Add(v2);
			list.Add(v3);
			list.Sort((int a, int b) => (!(meshVertexDepthList[a] < meshVertexDepthList[b])) ? 1 : (-1));
			return list;
		}

		private List<int> CheckTetraDirection(int v0, int v1, int v2, int v3, HashSet<ulong> trianglePackSet, List<float> meshVertexDepthList)
		{
			ulong item = DataUtility.PackTriple(v0, v1, v2);
			ulong item2 = DataUtility.PackTriple(v0, v2, v3);
			ulong item3 = DataUtility.PackTriple(v0, v3, v1);
			ulong item4 = DataUtility.PackTriple(v1, v2, v3);
			List<ulong> list = new List<ulong>();
			list.Add(item);
			list.Add(item2);
			list.Add(item3);
			list.Add(item4);
			int num = 0;
			while (num < list.Count)
			{
				if (!trianglePackSet.Contains(list[num]))
				{
					list.RemoveAt(num);
				}
				else
				{
					num++;
				}
			}
			if (list.Count == 0)
			{
				return null;
			}
			if (list.Count >= 2)
			{
				list.Sort((ulong a, ulong b) =>
				{
					DataUtility.UnpackTriple(a, out var v4, out var v5, out var v6);
					DataUtility.UnpackTriple(b, out var v7, out var v8, out var v9);
					float num2 = (meshVertexDepthList[v4] + meshVertexDepthList[v5] + meshVertexDepthList[v6]) / 3f;
					float num3 = (meshVertexDepthList[v7] + meshVertexDepthList[v8] + meshVertexDepthList[v9]) / 3f;
					return (!(num2 > num3)) ? 1 : (-1);
				});
			}
			List<int> obj = new List<int> { v0, v1, v2, v3 };
			DataUtility.UnpackTriple(list[0], out v0, out v1, out v2);
			obj.Remove(v0);
			obj.Remove(v1);
			obj.Remove(v2);
			v3 = obj[0];
			if (meshVertexDepthList[v3] == 0f)
			{
				return null;
			}
			return new List<int> { v0, v1, v2, v3 };
		}

		private bool CalcTriangleBendRestAngle(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, out float restAngle)
		{
			restAngle = 0f;
			if ((p3 - p2).magnitude < 1E-06f)
			{
				return false;
			}
			Vector3 lhs = Vector3.Cross(p2 - p0, p3 - p0);
			Vector3 rhs = Vector3.Cross(p3 - p1, p2 - p1);
			lhs /= lhs.sqrMagnitude;
			rhs /= rhs.sqrMagnitude;
			lhs.Normalize();
			rhs.Normalize();
			float num = Vector3.Dot(lhs, rhs);
			if (num < -1f)
			{
				num = -1f;
			}
			if (num > 1f)
			{
				num = 1f;
			}
			restAngle = Mathf.Acos(num);
			return true;
		}

		private List<float> GetMeshVertexDepthList(int vertexCount, List<float> depthList)
		{
			List<float> list = new List<float>();
			for (int i = 0; i < vertexCount; i++)
			{
				float item = 0f;
				int item2 = i;
				int num = useVertexList.IndexOf(item2);
				if (num >= 0)
				{
					item = depthList[num];
				}
				list.Add(item);
			}
			return list;
		}

		private List<int> GetUseParentVertexList(int vertexCount, List<HashSet<int>> vlink, List<Vector3> wposList, List<float> depthList)
		{
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			List<int> list3 = new List<int>();
			for (int i = 0; i < vertexCount; i++)
			{
				list.Add(-1);
				int num = useVertexList.IndexOf(i);
				if (num >= 0)
				{
					list2.Add(num);
					if (IsFixedVertex(num))
					{
						list3.Add(num);
					}
				}
			}
			List<Vector3> list4 = new List<Vector3>();
			List<float> nearFixedDistList = new List<float>();
			for (int j = 0; j < depthList.Count; j++)
			{
				Vector3 item = Vector3.zero;
				float item2 = 0f;
				int index = useVertexList[j];
				Vector3 a = wposList[index];
				float num2 = 10000f;
				_ = Vector3.zero;
				foreach (int item3 in list3)
				{
					int index2 = useVertexList[item3];
					float num3 = Vector3.Distance(a, wposList[index2]);
					if (num3 < num2)
					{
						num2 = num3;
						item = wposList[index2];
						item2 = num3;
					}
				}
				list4.Add(item);
				nearFixedDistList.Add(item2);
			}
			if (list3.Count > 0)
			{
				list2.Sort((int index3, int b) =>
				{
					if (depthList[index3] > depthList[b])
					{
						return -1;
					}
					if (depthList[index3] < depthList[b])
					{
						return 1;
					}
					return (!(nearFixedDistList[index3] > nearFixedDistList[b])) ? 1 : (-1);
				});
				new HashSet<int>();
				foreach (int item4 in list2)
				{
					if (!IsMoveVertex(item4))
					{
						continue;
					}
					int num4 = useVertexList[item4];
					Vector3 vector = wposList[num4];
					Vector3 normalized = (list4[item4] - vector).normalized;
					HashSet<int> hashSet = vlink[num4];
					int value = -1;
					int num5 = -1;
					_ = Vector3.zero;
					float num6 = -10000f;
					foreach (int item5 in hashSet)
					{
						int num7 = useVertexList.IndexOf(item5);
						if (num7 < 0 || depthList[num7] > depthList[item4])
						{
							continue;
						}
						int num8 = item5;
						while (list[num8] >= 0)
						{
							num8 = list[num8];
							if (num8 == num4)
							{
								break;
							}
						}
						if (num8 != num4)
						{
							Vector3 vector2 = wposList[item5];
							Vector3 normalized2 = (vector2 - vector).normalized;
							float num9 = Vector3.Dot(normalized, normalized2);
							if (num9 > num6)
							{
								num6 = num9;
								value = item5;
								num5 = num7;
							}
						}
					}
					if (num5 >= 0)
					{
						list[num4] = value;
					}
				}
			}
			List<int> list5 = new List<int>();
			foreach (int useVertex in useVertexList)
			{
				list5.Add(useVertexList.IndexOf(list[useVertex]));
			}
			return list5;
		}

		private List<int> GetUseRootVertexList(List<int> parentVertexList)
		{
			List<int> list = new List<int>();
			for (int i = 0; i < useVertexList.Count; i++)
			{
				int item = -1;
				for (int num = parentVertexList[i]; num >= 0; num = parentVertexList[num])
				{
					item = num;
				}
				list.Add(item);
			}
			return list;
		}

		private List<VertexInfo> GetUseVertexInfoList(List<int> parentVertexList)
		{
			List<VertexInfo> list = new List<VertexInfo>();
			for (int i = 0; i < useVertexList.Count; i++)
			{
				VertexInfo vertexInfo = new VertexInfo();
				vertexInfo.vertexIndex = i;
				list.Add(vertexInfo);
			}
			for (int j = 0; j < useVertexList.Count; j++)
			{
				int num = parentVertexList[j];
				if (num >= 0)
				{
					VertexInfo vertexInfo2 = list[j];
					VertexInfo vertexInfo3 = list[num];
					vertexInfo2.parentVertexIndex = num;
					vertexInfo2.parentInfo = vertexInfo3;
					vertexInfo3.childVertexList.Add(j);
					vertexInfo3.childInfoList.Add(vertexInfo2);
				}
			}
			return list;
		}

		private List<List<int>> GetUseRootLineList(List<int> parentVertexList)
		{
			List<VertexInfo> useVertexInfoList = GetUseVertexInfoList(parentVertexList);
			List<List<int>> list = new List<List<int>>();
			foreach (VertexInfo item in useVertexInfoList)
			{
				if (item.parentVertexIndex >= 0)
				{
					continue;
				}
				for (int i = 0; i < item.childVertexList.Count; i++)
				{
					List<int> list2 = new List<int>();
					Queue<VertexInfo> queue = new Queue<VertexInfo>();
					list2.Add(item.vertexIndex);
					queue.Enqueue(useVertexInfoList[item.childVertexList[i]]);
					while (queue.Count > 0)
					{
						VertexInfo vertexInfo = queue.Dequeue();
						list2.Add(vertexInfo.vertexIndex);
						foreach (int childVertex in vertexInfo.childVertexList)
						{
							queue.Enqueue(useVertexInfoList[childVertex]);
						}
					}
					list.Add(list2);
				}
			}
			return list;
		}
	}
}
