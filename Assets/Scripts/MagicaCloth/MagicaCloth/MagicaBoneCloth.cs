using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	[HelpURL("https://magicasoft.jp/magica-cloth-bone-cloth/")]
	[AddComponentMenu("MagicaCloth/MagicaBoneCloth")]
	public class MagicaBoneCloth : BaseCloth
	{
		private const int DATA_VERSION = 7;

		private const int ERR_DATA_VERSION = 3;

		[SerializeField]
		private MeshData meshData;

		[SerializeField]
		private int meshDataHash;

		[SerializeField]
		private int meshDataVersion;

		[SerializeField]
		private BoneClothTarget clothTarget = new BoneClothTarget();

		[SerializeField]
		private List<Transform> useTransformList = new List<Transform>();

		[SerializeField]
		private List<Vector3> useTransformPositionList = new List<Vector3>();

		[SerializeField]
		private List<Quaternion> useTransformRotationList = new List<Quaternion>();

		[SerializeField]
		private List<Vector3> useTransformScaleList = new List<Vector3>();

		public BoneClothTarget ClothTarget => clothTarget;

		public MeshData MeshData => meshData;

		private int UseTransformCount => useTransformList.Count;

		public override ComponentType GetComponentType()
		{
			return ComponentType.BoneCloth;
		}

		public override int GetDataHash()
		{
			return base.GetDataHash() + MeshData.GetDataHash() + clothTarget.GetDataHash() + useTransformList.GetDataHash() + useTransformPositionList.GetDataHash() + useTransformRotationList.GetDataHash() + useTransformScaleList.GetDataHash();
		}

		protected override void Reset()
		{
			base.Reset();
			ResetParams();
		}

		protected override void OnValidate()
		{
			base.OnValidate();
		}

		protected override void ClothInit()
		{
			ClothTarget.AddParentTransform();
			base.ClothInit();
		}

		protected override void ClothDispose()
		{
			ClothTarget.RemoveParentTransform();
			base.ClothDispose();
		}

		protected override void ClothActive()
		{
			base.ClothActive();
		}

		protected override uint UserFlag(int index)
		{
			bool flag = base.ClothData.IsFixedVertex(index);
			return (uint)(0x40000 | (flag ? 12288 : 0) | 0x4000 | 0x20000 | 0x100000);
		}

		protected override Transform UserTransform(int index)
		{
			return GetUseTransform(index);
		}

		protected override float3 UserTransformLocalPosition(int vindex)
		{
			int index = base.ClothData.useVertexList[vindex];
			return useTransformPositionList[index];
		}

		protected override quaternion UserTransformLocalRotation(int vindex)
		{
			int index = base.ClothData.useVertexList[vindex];
			return useTransformRotationList[index];
		}

		public override BaseMeshDeformer GetDeformer()
		{
			return null;
		}

		protected override MeshData GetMeshData()
		{
			return MeshData;
		}

		protected override void WorkerInit()
		{
		}

		public override bool IsRequiresDeformer()
		{
			return false;
		}

		protected override void SetDeformerUseVertex(bool sw, BaseMeshDeformer deformer)
		{
		}

		protected override void ChangeUseUnityPhysics(bool sw)
		{
			base.ChangeUseUnityPhysics(sw);
			if (teamId > 0)
			{
				ClothTarget.ChangeUnityPhysicsCount(sw);
			}
		}

		protected override void OnChangeCalculation()
		{
			base.OnChangeCalculation();
			if (base.IsCalculate && CreateSingleton<MagicaPhysicsManager>.Instance.IsDelay)
			{
				ClothTarget.ResetFuturePredictionParentTransform();
				CreateSingleton<MagicaPhysicsManager>.Instance.Particle.ResetFuturePredictionTransform(particleChunk);
			}
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Team.ChangeBoneFlag(base.TeamId, base.CullingMode, base.IsCalculate);
			}
		}

		public List<Transform> GetTransformList()
		{
			HashSet<Transform> hashSet = new HashSet<Transform>();
			int rootCount = clothTarget.RootCount;
			for (int i = 0; i < rootCount; i++)
			{
				Transform root = clothTarget.GetRoot(i);
				if (root != null)
				{
					Transform[] componentsInChildren = root.GetComponentsInChildren<Transform>();
					foreach (Transform item in componentsInChildren)
					{
						hashSet.Add(item);
					}
				}
			}
			List<Transform> list = new List<Transform>();
			foreach (Transform item2 in hashSet)
			{
				list.Add(item2);
			}
			return list;
		}

		private Transform GetUseTransform(int index)
		{
			int index2 = base.ClothData.useVertexList[index];
			return useTransformList[index2];
		}

		public List<List<List<Transform>>> GetTransformGrid(out int maxLevel)
		{
			maxLevel = 0;
			List<List<List<Transform>>> list = new List<List<List<Transform>>>();
			int rootCount = clothTarget.RootCount;
			for (int i = 0; i < rootCount; i++)
			{
				List<List<Transform>> list2 = new List<List<Transform>>();
				Transform root = clothTarget.GetRoot(i);
				if (root != null)
				{
					Queue<Transform> queue = new Queue<Transform>();
					Queue<int> queue2 = new Queue<int>();
					queue.Enqueue(root);
					queue2.Enqueue(0);
					while (queue.Count > 0)
					{
						Transform transform = queue.Dequeue();
						int num = queue2.Dequeue();
						if (list2.Count <= num)
						{
							list2.Add(new List<Transform>());
						}
						list2[num].Add(transform);
						maxLevel = Mathf.Max(maxLevel, num + 1);
						for (int j = 0; j < transform.childCount; j++)
						{
							Transform child = transform.GetChild(j);
							queue.Enqueue(child);
							queue2.Enqueue(num + 1);
						}
					}
				}
				list.Add(list2);
			}
			return list;
		}

		public override int GetVersion()
		{
			return 7;
		}

		public override int GetErrorVersion()
		{
			return 3;
		}

		public override void CreateVerifyData()
		{
			base.CreateVerifyData();
			meshDataHash = MeshData.SaveDataHash;
			meshDataVersion = MeshData.SaveDataVersion;
		}

		public override Define.Error VerifyData()
		{
			Define.Error error = base.VerifyData();
			if (error != Define.Error.None)
			{
				return error;
			}
			if (base.ClothData == null)
			{
				return Define.Error.ClothDataNull;
			}
			if (MeshData == null)
			{
				return Define.Error.MeshDataNull;
			}
			Define.Error error2 = MeshData.VerifyData();
			if (error2 != Define.Error.None)
			{
				return error2;
			}
			if (meshDataHash != MeshData.SaveDataHash)
			{
				return Define.Error.MeshDataHashMismatch;
			}
			if (meshDataVersion != MeshData.SaveDataVersion)
			{
				return Define.Error.MeshDataVersionMismatch;
			}
			if (useTransformList.Count == 0)
			{
				return Define.Error.UseTransformCountZero;
			}
			if (UseTransformCount != MeshData.VertexCount)
			{
				return Define.Error.UseTransformCountMismatch;
			}
			foreach (Transform useTransform in useTransformList)
			{
				if (useTransform == null)
				{
					return Define.Error.UseTransformNull;
				}
			}
			return Define.Error.None;
		}

		public override string GetInformation()
		{
			StaticStringBuilder.Clear();
			Define.Error error = VerifyData();
			switch (error)
			{
			case Define.Error.None:
			{
				ClothData clothData = base.ClothData;
				StaticStringBuilder.AppendLine("Active: ", base.Status.IsActive);
				StaticStringBuilder.AppendLine($"Visible: {base.IsVisible}");
				StaticStringBuilder.AppendLine($"Calculation:{base.IsCalculate}");
				StaticStringBuilder.AppendLine("Transform: ", MeshData.VertexCount);
				StaticStringBuilder.AppendLine("Line: ", MeshData.LineCount);
				StaticStringBuilder.AppendLine("Triangle: ", MeshData.TriangleCount);
				StaticStringBuilder.AppendLine("Clamp Distance: ", clothData.ClampDistanceConstraintCount);
				StaticStringBuilder.AppendLine("Clamp Position: ", clothParams.UseClampPositionLength ? clothData.VertexUseCount : 0);
				StaticStringBuilder.AppendLine("Clamp Rotation [", clothData.clampRotationAlgorithm, "] : ", clothData.GetClampRotationCount());
				StaticStringBuilder.AppendLine("Struct Distance: ", clothData.StructDistanceConstraintCount / 2);
				StaticStringBuilder.AppendLine("Bend Distance: ", clothData.BendDistanceConstraintCount / 2);
				StaticStringBuilder.AppendLine("Near Distance: ", clothData.NearDistanceConstraintCount / 2);
				StaticStringBuilder.AppendLine("Restore Rotation [", clothData.restoreRotationAlgorithm, "] : ", clothData.GetRestoreRotationCount());
				StaticStringBuilder.AppendLine("Triangle Bend [", clothData.triangleBendAlgorithm, "] : ", clothData.TriangleBendConstraintCount);
				StaticStringBuilder.Append("Rotation Interpolation: ");
				if (clothData.LineRotationWorkerCount > 0)
				{
					StaticStringBuilder.Append("Line ");
				}
				if (clothData.TriangleRotationWorkerCount > 0)
				{
					StaticStringBuilder.Append("Triangle ");
				}
				StaticStringBuilder.AppendLine();
				StaticStringBuilder.Append("Collider: ", teamData.ColliderCount);
				break;
			}
			case Define.Error.EmptyData:
				StaticStringBuilder.Append(Define.GetErrorMessage(error));
				break;
			default:
				StaticStringBuilder.AppendLine("This bone cloth is in a state error!");
				if (Application.isPlaying)
				{
					StaticStringBuilder.AppendLine("Execution stopped.");
				}
				else
				{
					StaticStringBuilder.AppendLine("Please recreate the bone cloth data.");
				}
				StaticStringBuilder.Append(Define.GetErrorMessage(error));
				break;
			}
			return StaticStringBuilder.ToString();
		}

		public override void ReplaceBone<T>(Dictionary<T, Transform> boneReplaceDict)
		{
			base.ReplaceBone(boneReplaceDict);
			for (int i = 0; i < useTransformList.Count; i++)
			{
				useTransformList[i] = MeshUtility.GetReplaceBone(useTransformList[i], boneReplaceDict);
			}
			clothTarget.ReplaceBone(boneReplaceDict);
		}

		public override HashSet<Transform> GetUsedBones()
		{
			HashSet<Transform> usedBones = base.GetUsedBones();
			usedBones.UnionWith(useTransformList);
			usedBones.UnionWith(clothTarget.GetUsedBones());
			return usedBones;
		}

		public override int GetEditorPositionNormalTangent(out List<Vector3> wposList, out List<Vector3> wnorList, out List<Vector3> wtanList)
		{
			wposList = new List<Vector3>();
			wnorList = new List<Vector3>();
			wtanList = new List<Vector3>();
			foreach (Transform transform in GetTransformList())
			{
				wposList.Add(transform.position);
				wnorList.Add(transform.TransformDirection(Vector3.forward));
				Vector3 item = transform.TransformDirection(Vector3.up);
				wtanList.Add(item);
			}
			return wposList.Count;
		}

		public override List<int> GetEditorTriangleList()
		{
			List<int> result = new List<int>();
			MeshData meshData = MeshData;
			if (meshData != null && meshData.triangleList != null)
			{
				result = new List<int>(meshData.triangleList);
			}
			return result;
		}

		public override List<int> GetEditorLineList()
		{
			List<int> result = new List<int>();
			MeshData meshData = MeshData;
			if (meshData != null && meshData.lineList != null)
			{
				result = new List<int>(meshData.lineList);
			}
			return result;
		}

		public override List<int> GetSelectionList()
		{
			if (base.ClothSelection != null && MeshData != null)
			{
				return base.ClothSelection.GetSelectionData(MeshData, null);
			}
			return null;
		}

		public override List<int> GetUseList()
		{
			return null;
		}

		public override List<ShareDataObject> GetAllShareDataObject()
		{
			List<ShareDataObject> allShareDataObject = base.GetAllShareDataObject();
			allShareDataObject.Add(MeshData);
			return allShareDataObject;
		}

		public override ShareDataObject DuplicateShareDataObject(ShareDataObject source)
		{
			ShareDataObject shareDataObject = base.DuplicateShareDataObject(source);
			if (shareDataObject != null)
			{
				return shareDataObject;
			}
			if (MeshData == source)
			{
				meshData = ShareDataObject.Clone(MeshData);
				return meshData;
			}
			return null;
		}

		private void ResetParams()
		{
			clothParams.AlgorithmType = ClothParams.Algorithm.Algorithm_2;
			clothParams.SetRadius(0.05f, 0.05f);
			clothParams.SetMass(10f, 1f, useEval: true, -0.5f, useCval: true);
			clothParams.SetGravity(sw: true, -5f, -5f);
			clothParams.SetDrag(sw: true, 0.01f, 0.01f);
			clothParams.SetMaxVelocity(sw: true);
			clothParams.SetWorldInfluence(3f, 0.5f, 1f);
			clothParams.SetTeleport(sw: false);
			clothParams.SetClampDistanceRatio(sw: true, 0.7f, 1.05f, 0.1f);
			clothParams.SetClampPositionLength(sw: false, 0f, 0.4f);
			clothParams.SetClampRotationAngle(sw: false);
			clothParams.SetRestoreDistance();
			clothParams.SetRestoreRotation(sw: false, 0.03f, 0.005f);
			clothParams.SetSpring(sw: false);
			clothParams.SetAdjustRotation();
			clothParams.SetTriangleBend(sw: true, 0.7f, 0.7f);
			clothParams.SetVolume(sw: false);
			clothParams.SetCollision(sw: false);
			clothParams.SetExternalForce(0.3f, 1f, 0.7f, 0.6f);
		}
	}
}
