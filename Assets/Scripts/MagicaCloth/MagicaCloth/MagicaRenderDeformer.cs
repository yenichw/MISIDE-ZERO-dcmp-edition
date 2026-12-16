using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	[HelpURL("https://magicasoft.jp/magica-cloth-render-deformer/")]
	[AddComponentMenu("MagicaCloth/MagicaRenderDeformer")]
	public class MagicaRenderDeformer : CoreComponent
	{
		private const int DATA_VERSION = 2;

		private const int ERR_DATA_VERSION = 0;

		[SerializeField]
		private RenderMeshDeformer deformer = new RenderMeshDeformer();

		[SerializeField]
		private int deformerHash;

		[SerializeField]
		private int deformerVersion;

		internal PhysicsTeam.TeamCullingMode cullModeCash { get; private set; } = (PhysicsTeam.TeamCullingMode)(-1);

		public RenderMeshDeformer Deformer
		{
			get
			{
				deformer.Parent = this;
				return deformer;
			}
		}

		public override ComponentType GetComponentType()
		{
			return ComponentType.RenderDeformer;
		}

		public override int GetDataHash()
		{
			return 0 + Deformer.GetDataHash();
		}

		private void OnValidate()
		{
			Deformer.OnValidate();
		}

		protected override void OnInit()
		{
			Deformer.Init();
		}

		protected override void OnDispose()
		{
			Deformer.Dispose();
		}

		protected override void OnUpdate()
		{
			Deformer.Update();
		}

		protected override void OnActive()
		{
			Deformer.OnEnable();
		}

		protected override void OnInactive()
		{
			Deformer.OnDisable();
		}

		protected void OnBecameVisible()
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				UpdateCullingMode(this);
			}
		}

		protected void OnBecameInvisible()
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				UpdateCullingMode(this);
			}
		}

		internal override void UpdateCullingMode(CoreComponent caller)
		{
			cullModeCash = PhysicsTeam.TeamCullingMode.Reset;
			foreach (RuntimeStatus item in base.Status.parentStatusSet)
			{
				if (item == null)
				{
					continue;
				}
				MagicaVirtualDeformer magicaVirtualDeformer = item.OwnerFunc() as MagicaVirtualDeformer;
				if (magicaVirtualDeformer != null)
				{
					PhysicsTeam.TeamCullingMode teamCullingMode = magicaVirtualDeformer.cullModeCash;
					if (teamCullingMode > cullModeCash)
					{
						cullModeCash = teamCullingMode;
					}
				}
			}
			bool flag = true;
			if (cullModeCash != PhysicsTeam.TeamCullingMode.Off)
			{
				flag = Deformer.IsRendererVisible;
			}
			base.IsVisible = flag;
			bool num = cullModeCash != PhysicsTeam.TeamCullingMode.Off;
			bool flag2 = true;
			if (num)
			{
				flag2 = flag;
			}
			int num2 = (flag2 ? 1 : 0);
			if (calculateValue != num2)
			{
				calculateValue = num2;
				OnChangeCalculation();
			}
			foreach (RuntimeStatus item2 in base.Status.parentStatusSet)
			{
				CoreComponent coreComponent = item2?.OwnerFunc() as CoreComponent;
				if ((bool)coreComponent && coreComponent != caller)
				{
					coreComponent.UpdateCullingMode(this);
				}
			}
		}

		protected override void OnChangeCalculation()
		{
			Deformer.ChangeCalculation(base.IsCalculate);
			if (base.IsCalculate && CreateSingleton<MagicaPhysicsManager>.Instance.IsDelay && cullModeCash == PhysicsTeam.TeamCullingMode.Reset)
			{
				Deformer.IsWriteSkip = true;
			}
		}

		public override int GetVersion()
		{
			return 2;
		}

		public override int GetErrorVersion()
		{
			return 0;
		}

		public override void CreateVerifyData()
		{
			base.CreateVerifyData();
			deformerHash = Deformer.SaveDataHash;
			deformerVersion = Deformer.SaveDataVersion;
		}

		public override Define.Error VerifyData()
		{
			Define.Error error = base.VerifyData();
			if (error != Define.Error.None)
			{
				return error;
			}
			if (Deformer == null)
			{
				return Define.Error.DeformerNull;
			}
			Define.Error error2 = Deformer.VerifyData();
			if (error2 != Define.Error.None)
			{
				return error2;
			}
			if (deformerHash != Deformer.SaveDataHash)
			{
				return Define.Error.DeformerHashMismatch;
			}
			if (deformerVersion != Deformer.SaveDataVersion)
			{
				return Define.Error.DeformerVersionMismatch;
			}
			return Define.Error.None;
		}

		public override string GetInformation()
		{
			if (Deformer != null)
			{
				return Deformer.GetInformation();
			}
			return base.GetInformation();
		}

		public override void ReplaceBone<T>(Dictionary<T, Transform> boneReplaceDict)
		{
			base.ReplaceBone(boneReplaceDict);
			Deformer.ReplaceBone(boneReplaceDict);
		}

		public override HashSet<Transform> GetUsedBones()
		{
			HashSet<Transform> usedBones = base.GetUsedBones();
			usedBones.UnionWith(Deformer.GetUsedBones());
			return usedBones;
		}

		protected override void ChangeUseUnityPhysics(bool sw)
		{
			Deformer.ChangeUseUnityPhysics(sw);
		}

		public override int GetEditorPositionNormalTangent(out List<Vector3> wposList, out List<Vector3> wnorList, out List<Vector3> wtanList)
		{
			return Deformer.GetEditorPositionNormalTangent(out wposList, out wnorList, out wtanList);
		}

		public override List<int> GetEditorTriangleList()
		{
			return Deformer.GetEditorTriangleList();
		}

		public override List<int> GetEditorLineList()
		{
			return Deformer.GetEditorLineList();
		}

		public override List<int> GetUseList()
		{
			return Deformer.GetEditorUseList();
		}

		public override List<ShareDataObject> GetAllShareDataObject()
		{
			List<ShareDataObject> allShareDataObject = base.GetAllShareDataObject();
			allShareDataObject.Add(Deformer.MeshData);
			return allShareDataObject;
		}

		public override ShareDataObject DuplicateShareDataObject(ShareDataObject source)
		{
			if (Deformer.MeshData == source)
			{
				Deformer.MeshData = ShareDataObject.Clone(Deformer.MeshData);
				return Deformer.MeshData;
			}
			return null;
		}
	}
}
