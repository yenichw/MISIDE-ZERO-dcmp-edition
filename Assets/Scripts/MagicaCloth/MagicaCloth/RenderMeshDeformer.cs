using System;
using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	[Serializable]
	public class RenderMeshDeformer : BaseMeshDeformer, IBoneReplace
	{
		public enum RecalculateMode
		{
			None = 0,
			UpdateNormalPerFrame = 1,
			UpdateNormalAndTangentPerFrame = 2
		}

		public enum BoundsMode
		{
			None = 0,
			ExpandedAtInitialization = 1
		}

		private const int DATA_VERSION = 2;

		[SerializeField]
		private RecalculateMode normalAndTangentUpdateMode = RecalculateMode.UpdateNormalPerFrame;

		[SerializeField]
		private BoundsMode boundsUpdateMode;

		[SerializeField]
		private Mesh sharedMesh;

		[SerializeField]
		private int meshOptimize;

		private Renderer renderer;

		private MeshFilter meshFilter;

		private SkinnedMeshRenderer skinMeshRenderer;

		private Transform[] originalBones;

		private Transform[] boneList;

		private Mesh cloneMesh;

		private GraphicsBuffer vertexBuffer;

		private bool oldUse;

		private bool IsWriteMeshNormal;

		private bool IsWriteMeshTangent;

		private bool IsChangePosition { get; set; }

		private bool IsChangeNormalTangent { get; set; }

		private bool IsChangeBoneWeights { get; set; }

		internal bool IsWriteSkip { get; set; }

		internal bool IsWriteMeshPosition { get; private set; }

		internal bool IsWriteMeshBoneWeight { get; private set; }

		public Mesh SharedMesh => sharedMesh;

		public bool IsRendererVisible
		{
			get
			{
				if (!renderer)
				{
					return false;
				}
				return renderer.isVisible;
			}
		}

		internal bool HasNormal
		{
			get
			{
				if (normalAndTangentUpdateMode != RecalculateMode.UpdateNormalPerFrame)
				{
					return normalAndTangentUpdateMode == RecalculateMode.UpdateNormalAndTangentPerFrame;
				}
				return true;
			}
		}

		public override int GetDataHash()
		{
			int num = base.GetDataHash();
			num += sharedMesh.GetDataHash();
			if (meshOptimize != 0)
			{
				num += meshOptimize.GetDataHash();
			}
			return num;
		}

		public void OnValidate()
		{
			if (Application.isPlaying && status.IsActive)
			{
				SetRecalculateNormalAndTangentMode();
			}
		}

		protected override void OnInit()
		{
			base.OnInit();
			if (status.IsInitError)
			{
				return;
			}
			if (base.TargetObject == null)
			{
				status.SetInitError();
				return;
			}
			renderer = base.TargetObject.GetComponent<Renderer>();
			if (renderer == null)
			{
				status.SetInitError();
				return;
			}
			if (MeshData.VerifyData() != Define.Error.None)
			{
				status.SetInitError();
				return;
			}
			base.VertexCount = MeshData.VertexCount;
			base.TriangleCount = MeshData.TriangleCount;
			cloneMesh = null;
			if (renderer is SkinnedMeshRenderer)
			{
				SkinnedMeshRenderer skinnedMeshRenderer = (skinMeshRenderer = renderer as SkinnedMeshRenderer);
				originalBones = skinnedMeshRenderer.bones;
				List<Transform> list = new List<Transform>(originalBones);
				list.Add(skinnedMeshRenderer.rootBone);
				boneList = list.ToArray();
				cloneMesh = UnityEngine.Object.Instantiate(sharedMesh);
				List<Matrix4x4> list2 = new List<Matrix4x4>(sharedMesh.bindposes);
				list2.Add(Matrix4x4.identity);
				cloneMesh.bindposes = list2.ToArray();
			}
			else
			{
				cloneMesh = UnityEngine.Object.Instantiate(sharedMesh);
				meshFilter = base.TargetObject.GetComponent<MeshFilter>();
			}
			oldUse = false;
			if (boundsUpdateMode == BoundsMode.ExpandedAtInitialization)
			{
				Bounds bounds = (skinMeshRenderer ? skinMeshRenderer.localBounds : sharedMesh.bounds);
				float num = Mathf.Max(Mathf.Max(bounds.extents.x, bounds.extents.y), bounds.extents.z);
				num *= 2f;
				bounds.extents = Vector3.one * num;
				if ((bool)skinMeshRenderer)
				{
					skinMeshRenderer.localBounds = bounds;
				}
				else
				{
					cloneMesh.bounds = bounds;
				}
			}
			int instanceID = sharedMesh.GetInstanceID();
			bool num2 = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.IsEmptySharedRenderMesh(instanceID);
			base.MeshIndex = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.AddRenderMesh(instanceID, MeshData.isSkinning, MeshData.baseScale, MeshData.VertexCount, base.IsSkinning ? (boneList.Length - 1) : 0, base.IsSkinning ? sharedMesh.GetAllBoneWeights().Length : 0);
			if (num2)
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.SetRenderSharedMeshData(base.MeshIndex, base.IsSkinning, sharedMesh.vertices, sharedMesh.normals, sharedMesh.tangents, sharedMesh.GetBonesPerVertex(), sharedMesh.GetAllBoneWeights());
			}
			CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.UpdateMeshState(base.MeshIndex);
			SetRecalculateNormalAndTangentMode();
		}

		protected override void OnActive()
		{
			base.OnActive();
			if (status.IsInitSuccess)
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.SetRenderMeshActive(base.MeshIndex, sw: true);
				Transform rendererTransform = (skinMeshRenderer ? skinMeshRenderer.rootBone : base.TargetObject.transform);
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.AddRenderMeshBone(base.MeshIndex, rendererTransform);
			}
		}

		protected override void OnInactive()
		{
			base.OnInactive();
			if (status.IsInitSuccess && CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.RemoveRenderMeshBone(base.MeshIndex);
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.SetRenderMeshActive(base.MeshIndex, sw: false);
			}
			if (vertexBuffer != null)
			{
				vertexBuffer.Dispose();
				vertexBuffer = null;
			}
		}

		public override void Dispose()
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.RemoveRenderMesh(base.MeshIndex);
			}
			if (vertexBuffer != null)
			{
				vertexBuffer.Dispose();
			}
			if ((bool)cloneMesh)
			{
				UnityEngine.Object.Destroy(cloneMesh);
			}
			base.Dispose();
		}

		private void SetRecalculateNormalAndTangentMode()
		{
			bool sw = false;
			bool sw2 = false;
			if (normalAndTangentUpdateMode == RecalculateMode.UpdateNormalPerFrame)
			{
				sw = true;
			}
			else if (normalAndTangentUpdateMode == RecalculateMode.UpdateNormalAndTangentPerFrame)
			{
				sw = (sw2 = true);
			}
			CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.SetRenderMeshFlag(base.MeshIndex, 8u, sw);
			CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.SetRenderMeshFlag(base.MeshIndex, 16u, sw2);
		}

		public override void ChangeUseUnityPhysics(bool sw)
		{
			if (status.IsInitSuccess)
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.ChangeRenderMeshUseUnityPhysics(base.MeshIndex, sw);
			}
		}

		public void ChangeCalculation(bool sw)
		{
			if (status.IsInitSuccess)
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.SetRenderMeshFlag(base.MeshIndex, 32u, !sw);
			}
		}

		public override bool IsMeshUse()
		{
			if (status.IsInitSuccess)
			{
				return CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.IsUseRenderMesh(base.MeshIndex);
			}
			return false;
		}

		public override bool IsActiveMesh()
		{
			if (status.IsInitSuccess)
			{
				return CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.IsActiveRenderMesh(base.MeshIndex);
			}
			return false;
		}

		public override void AddUseMesh(object parent)
		{
			VirtualMeshDeformer virtualMeshDeformer = parent as VirtualMeshDeformer;
			if (status.IsInitSuccess)
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.AddUseRenderMesh(base.MeshIndex);
				IsChangePosition = true;
				IsChangeNormalTangent = true;
				IsChangeBoneWeights = true;
				int meshIndex = virtualMeshDeformer.MeshIndex;
				PhysicsManagerMeshData.VirtualMeshInfo virtualMeshInfo = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.virtualMeshInfoList[meshIndex];
				PhysicsManagerMeshData.SharedVirtualMeshInfo sharedVirtualMeshInfo = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.sharedVirtualMeshInfoList[virtualMeshInfo.sharedVirtualMeshIndex];
				int renderMeshDeformerIndex = virtualMeshDeformer.GetRenderMeshDeformerIndex(this);
				long key = (long)sharedVirtualMeshInfo.uid << 16 + renderMeshDeformerIndex;
				int index = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.sharedChildMeshIdToSharedVirtualMeshIndexDict[key];
				PhysicsManagerMeshData.SharedChildMeshInfo sharedChildMeshInfo = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.sharedChildMeshInfoList[index];
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.LinkRenderMesh(base.MeshIndex, sharedChildMeshInfo.vertexChunk.startIndex, sharedChildMeshInfo.weightChunk.startIndex, virtualMeshInfo.vertexChunk.startIndex, sharedVirtualMeshInfo.vertexChunk.startIndex);
			}
		}

		public override void RemoveUseMesh(object parent)
		{
			VirtualMeshDeformer virtualMeshDeformer = parent as VirtualMeshDeformer;
			if (status.IsInitSuccess)
			{
				int meshIndex = virtualMeshDeformer.MeshIndex;
				PhysicsManagerMeshData.VirtualMeshInfo virtualMeshInfo = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.virtualMeshInfoList[meshIndex];
				PhysicsManagerMeshData.SharedVirtualMeshInfo sharedVirtualMeshInfo = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.sharedVirtualMeshInfoList[virtualMeshInfo.sharedVirtualMeshIndex];
				int renderMeshDeformerIndex = virtualMeshDeformer.GetRenderMeshDeformerIndex(this);
				long key = (long)sharedVirtualMeshInfo.uid << 16 + renderMeshDeformerIndex;
				int index = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.sharedChildMeshIdToSharedVirtualMeshIndexDict[key];
				PhysicsManagerMeshData.SharedChildMeshInfo sharedChildMeshInfo = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.sharedChildMeshInfoList[index];
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.UnlinkRenderMesh(base.MeshIndex, sharedChildMeshInfo.vertexChunk.startIndex, sharedChildMeshInfo.weightChunk.startIndex, virtualMeshInfo.vertexChunk.startIndex, sharedVirtualMeshInfo.vertexChunk.startIndex);
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.RemoveUseRenderMesh(base.MeshIndex);
				IsChangePosition = true;
				IsChangeNormalTangent = true;
				IsChangeBoneWeights = true;
			}
		}

		internal override void MeshCalculation(int bufferIndex)
		{
			IsWriteMeshPosition = false;
			IsWriteMeshNormal = false;
			IsWriteMeshTangent = false;
			IsWriteMeshBoneWeight = false;
			bool flag = IsMeshUse();
			if (!base.Parent.IsCalculate && base.Status.IsActive)
			{
				switch ((base.Parent as MagicaRenderDeformer)?.cullModeCash)
				{
				case PhysicsTeam.TeamCullingMode.Pause:
					return;
				case PhysicsTeam.TeamCullingMode.Reset:
					flag = false;
					break;
				}
			}
			bool flag2 = false;
			if (flag)
			{
				flag2 = bufferIndex != 1 || CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.renderMeshStateDict[base.MeshIndex].IsFlag(256u);
			}
			if (!flag2)
			{
				flag = false;
			}
			if (flag && IsWriteSkip)
			{
				flag = false;
				IsWriteSkip = false;
			}
			if (flag != oldUse)
			{
				if ((bool)meshFilter)
				{
					meshFilter.mesh = (flag ? cloneMesh : sharedMesh);
				}
				else if ((bool)skinMeshRenderer)
				{
					skinMeshRenderer.sharedMesh = (flag ? cloneMesh : sharedMesh);
					skinMeshRenderer.bones = (flag ? boneList : originalBones);
				}
				oldUse = flag;
				if (flag)
				{
					IsChangePosition = true;
					IsChangeNormalTangent = true;
					IsChangeBoneWeights = true;
				}
				else if (vertexBuffer != null)
				{
					vertexBuffer.Dispose();
					vertexBuffer = null;
				}
			}
			if (!flag2)
			{
				return;
			}
			bool flag3 = normalAndTangentUpdateMode == RecalculateMode.UpdateNormalPerFrame || normalAndTangentUpdateMode == RecalculateMode.UpdateNormalAndTangentPerFrame;
			bool flag4 = normalAndTangentUpdateMode == RecalculateMode.UpdateNormalAndTangentPerFrame;
			if (IsChangeNormalTangent && !flag3 && !flag4)
			{
				cloneMesh.normals = sharedMesh.normals;
				cloneMesh.tangents = sharedMesh.tangents;
				IsChangeNormalTangent = false;
			}
			if (flag || IsChangePosition)
			{
				IsWriteMeshPosition = true;
				if (flag3)
				{
					IsWriteMeshNormal = true;
				}
				if (flag4)
				{
					IsWriteMeshTangent = true;
				}
				IsChangePosition = false;
			}
			if (flag && base.IsSkinning && IsChangeBoneWeights)
			{
				IsWriteMeshBoneWeight = true;
				IsChangeBoneWeights = false;
			}
		}

		internal override void NormalWriting(int bufferIndex)
		{
			if (IsWriteMeshPosition)
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.CopyToRenderMeshLocalPositionData(base.MeshIndex, cloneMesh, bufferIndex);
				if (IsWriteMeshNormal || IsWriteMeshTangent)
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.CopyToRenderMeshLocalNormalTangentData(base.MeshIndex, cloneMesh, bufferIndex, IsWriteMeshNormal, IsWriteMeshTangent);
				}
			}
			if (IsWriteMeshBoneWeight)
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.CopyToRenderMeshBoneWeightData(base.MeshIndex, cloneMesh, sharedMesh, bufferIndex);
				vertexBuffer?.Release();
				vertexBuffer?.Dispose();
				vertexBuffer = null;
			}
		}

		public void ChangeNormalTangentUpdateMode()
		{
			IsChangeNormalTangent = true;
		}

		public void ReplaceBone<T>(Dictionary<T, Transform> boneReplaceDict) where T : class
		{
			if (originalBones != null)
			{
				for (int i = 0; i < originalBones.Length; i++)
				{
					originalBones[i] = MeshUtility.GetReplaceBone(originalBones[i], boneReplaceDict);
				}
			}
			if (boneList != null)
			{
				for (int j = 0; j < boneList.Length; j++)
				{
					boneList[j] = MeshUtility.GetReplaceBone(boneList[j], boneReplaceDict);
				}
			}
		}

		public HashSet<Transform> GetUsedBones()
		{
			HashSet<Transform> hashSet = new HashSet<Transform>();
			if (originalBones != null)
			{
				Transform[] array = originalBones;
				foreach (Transform item in array)
				{
					hashSet.Add(item);
				}
			}
			if (boneList != null)
			{
				Transform[] array = boneList;
				foreach (Transform item2 in array)
				{
					hashSet.Add(item2);
				}
			}
			return hashSet;
		}

		public override int GetEditorPositionNormalTangent(out List<Vector3> wposList, out List<Vector3> wnorList, out List<Vector3> wtanList)
		{
			wposList = new List<Vector3>();
			wnorList = new List<Vector3>();
			wtanList = new List<Vector3>();
			if (Application.isPlaying)
			{
				if (base.Status.IsDispose)
				{
					return 0;
				}
				if (!IsMeshUse() || base.TargetObject == null)
				{
					return 0;
				}
				Vector3[] array = new Vector3[base.VertexCount];
				Vector3[] array2 = new Vector3[base.VertexCount];
				Vector3[] array3 = new Vector3[base.VertexCount];
				Transform target = (skinMeshRenderer ? skinMeshRenderer.rootBone : base.TargetObject.transform);
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.CopyToRenderMeshWorldData(base.MeshIndex, target, array, array2, array3);
				wposList = new List<Vector3>(array);
				wnorList = new List<Vector3>(array2);
				wtanList = new List<Vector3>(array3);
				return base.VertexCount;
			}
			if (base.TargetObject == null)
			{
				return 0;
			}
			MeshUtility.CalcMeshWorldPositionNormalTangent(base.TargetObject.GetComponent<Renderer>(), sharedMesh, out wposList, out wnorList, out wtanList);
			return wposList.Count;
		}

		public override List<int> GetEditorTriangleList()
		{
			if ((bool)sharedMesh)
			{
				return new List<int>(sharedMesh.triangles);
			}
			return null;
		}

		public override List<int> GetEditorLineList()
		{
			return null;
		}

		public List<int> GetEditorUseList()
		{
			if (Application.isPlaying && IsMeshUse())
			{
				return CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.GetVertexUseList(base.MeshIndex);
			}
			return null;
		}

		public override int GetVersion()
		{
			return 2;
		}

		public override Define.Error VerifyData()
		{
			Define.Error error = base.VerifyData();
			if (error != Define.Error.None)
			{
				return error;
			}
			if (sharedMesh == null)
			{
				return Define.Error.SharedMeshNull;
			}
			if (!sharedMesh.isReadable)
			{
				return Define.Error.SharedMeshCannotRead;
			}
			Mesh targetSharedMesh = GetTargetSharedMesh();
			if (MeshData != null && targetSharedMesh != null && MeshData.vertexCount != targetSharedMesh.vertexCount)
			{
				return Define.Error.SharedMeshDifferentVertexCount;
			}
			if (sharedMesh.vertexCount > 65535)
			{
				return Define.Error.MeshVertexCount65535Over;
			}
			return Define.Error.None;
		}

		private Mesh GetTargetSharedMesh()
		{
			if (base.TargetObject == null)
			{
				return null;
			}
			Renderer component = base.TargetObject.GetComponent<Renderer>();
			if (component == null)
			{
				return null;
			}
			if (component is SkinnedMeshRenderer)
			{
				return (component as SkinnedMeshRenderer).sharedMesh;
			}
			meshFilter = base.TargetObject.GetComponent<MeshFilter>();
			return meshFilter.sharedMesh;
		}

		public override string GetInformation()
		{
			StaticStringBuilder.Clear();
			Define.Error error = VerifyData();
			switch (error)
			{
			case Define.Error.None:
				StaticStringBuilder.AppendLine("Active: ", base.Status.IsActive);
				StaticStringBuilder.AppendLine($"Visible: {base.Parent.IsVisible}");
				StaticStringBuilder.AppendLine($"Calculation:{base.Parent.IsCalculate}");
				StaticStringBuilder.AppendLine("Skinning: ", MeshData.isSkinning);
				StaticStringBuilder.AppendLine("Vertex: ", MeshData.VertexCount);
				StaticStringBuilder.AppendLine("Triangle: ", MeshData.TriangleCount);
				StaticStringBuilder.Append("Bone: ", MeshData.BoneCount);
				break;
			case Define.Error.EmptyData:
				StaticStringBuilder.Append(Define.GetErrorMessage(error));
				break;
			default:
				StaticStringBuilder.AppendLine("This mesh data is Invalid!");
				if (Application.isPlaying)
				{
					StaticStringBuilder.AppendLine("Execution stopped.");
				}
				else
				{
					StaticStringBuilder.AppendLine("Please create the mesh data.");
				}
				StaticStringBuilder.Append(Define.GetErrorMessage(error));
				break;
			}
			return StaticStringBuilder.ToString();
		}
	}
}
