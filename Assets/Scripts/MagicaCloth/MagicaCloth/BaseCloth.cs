using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	public abstract class BaseCloth : PhysicsTeam
	{
		[SerializeField]
		protected ClothParams clothParams = new ClothParams();

		[SerializeField]
		protected List<int> clothParamDataHashList = new List<int>();

		[SerializeField]
		private ClothData clothData;

		[SerializeField]
		protected int clothDataHash;

		[SerializeField]
		protected int clothDataVersion;

		[SerializeField]
		private SelectionData clothSelection;

		[SerializeField]
		private int clothSelectionHash;

		[SerializeField]
		private int clothSelectionVersion;

		[SerializeField]
		private List<Renderer> cullRendererList = new List<Renderer>();

		protected ClothSetup setup = new ClothSetup();

		private float oldBlendRatio = -1f;

		private TeamUpdateMode oldUpdateMode;

		private TeamCullingMode oldCullingMode;

		private bool oldUseAnimatedDistance;

		public float BlendWeight
		{
			get
			{
				return base.UserBlendWeight;
			}
			set
			{
				base.UserBlendWeight = value;
			}
		}

		public Vector3 Gravity_GravityDirection
		{
			get
			{
				return clothParams.GravityDirection;
			}
			set
			{
				clothParams.GravityDirection = value;
				if (IsValid())
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetGravityDirection(base.TeamId, value);
				}
			}
		}

		public bool DistanceDisable_Active
		{
			get
			{
				return clothParams.UseDistanceDisable;
			}
			set
			{
				clothParams.UseDistanceDisable = value;
			}
		}

		public Transform DistanceDisable_ReferenceObject
		{
			get
			{
				return clothParams.DisableReferenceObject;
			}
			set
			{
				clothParams.DisableReferenceObject = value;
			}
		}

		public float DistanceDisable_Distance
		{
			get
			{
				return clothParams.DisableDistance;
			}
			set
			{
				clothParams.DisableDistance = Mathf.Max(value, 0f);
			}
		}

		public float DistanceDisable_FadeDistance
		{
			get
			{
				return clothParams.DisableFadeDistance;
			}
			set
			{
				clothParams.DisableFadeDistance = Mathf.Max(value, 0f);
			}
		}

		public float ExternalForce_WindInfluence
		{
			get
			{
				return clothParams.WindInfluence;
			}
			set
			{
				clothParams.WindInfluence = value;
				if (IsValid())
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetExternalForce(base.TeamId, clothParams.MassInfluence, clothParams.WindInfluence, clothParams.WindRandomScale, clothParams.WindSynchronization);
				}
			}
		}

		public float ExternalForce_WindRandomScale
		{
			get
			{
				return clothParams.WindRandomScale;
			}
			set
			{
				clothParams.WindRandomScale = value;
				if (IsValid())
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetExternalForce(base.TeamId, clothParams.MassInfluence, clothParams.WindInfluence, clothParams.WindRandomScale, clothParams.WindSynchronization);
				}
			}
		}

		public float WorldInfluence_MaxMoveSpeed
		{
			get
			{
				return clothParams.MaxMoveSpeed;
			}
			set
			{
				clothParams.MaxMoveSpeed = Mathf.Max(value, 0f);
				if (IsValid())
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetWorldInfluence(base.TeamId, clothParams.MaxMoveSpeed, clothParams.MaxRotationSpeed, clothParams.GetWorldMoveInfluence(), clothParams.GetWorldRotationInfluence());
				}
			}
		}

		public bool WorldInfluence_ResetAfterTeleport
		{
			get
			{
				return clothParams.UseResetTeleport;
			}
			set
			{
				clothParams.UseResetTeleport = value;
				if (IsValid())
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetAfterTeleport(base.TeamId, clothParams.UseResetTeleport, clothParams.TeleportDistance, clothParams.TeleportRotation, clothParams.TeleportResetMode);
				}
			}
		}

		public float WorldInfluence_TeleportDistance
		{
			get
			{
				return clothParams.TeleportDistance;
			}
			set
			{
				clothParams.TeleportDistance = value;
				if (IsValid())
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetAfterTeleport(base.TeamId, clothParams.UseResetTeleport, clothParams.TeleportDistance, clothParams.TeleportRotation, clothParams.TeleportResetMode);
				}
			}
		}

		public float WorldInfluence_TeleportRotation
		{
			get
			{
				return clothParams.TeleportRotation;
			}
			set
			{
				clothParams.TeleportRotation = value;
				if (IsValid())
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetAfterTeleport(base.TeamId, clothParams.UseResetTeleport, clothParams.TeleportDistance, clothParams.TeleportRotation, clothParams.TeleportResetMode);
				}
			}
		}

		public ClothParams.TeleportMode WorldInfluence_TeleportMode
		{
			get
			{
				return clothParams.TeleportResetMode;
			}
			set
			{
				clothParams.TeleportResetMode = value;
				if (IsValid())
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetAfterTeleport(base.TeamId, clothParams.UseResetTeleport, clothParams.TeleportDistance, clothParams.TeleportRotation, clothParams.TeleportResetMode);
				}
			}
		}

		public float WorldInfluence_StabilizationTime
		{
			get
			{
				return clothParams.ResetStabilizationTime;
			}
			set
			{
				clothParams.ResetStabilizationTime = Mathf.Max(value, 0f);
				if (IsValid())
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetStabilizationTime(base.TeamId, clothParams.ResetStabilizationTime);
				}
			}
		}

		public bool ColliderCollision_Active
		{
			get
			{
				return clothParams.UseCollision;
			}
			set
			{
				clothParams.SetCollision(value, clothParams.DynamicFriction, clothParams.StaticFriction);
				if (IsValid())
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Compute.Collision.ChangeParam(base.TeamId, clothParams.UseCollision);
				}
			}
		}

		public bool Penetration_Active
		{
			get
			{
				return clothParams.UsePenetration;
			}
			set
			{
				clothParams.UsePenetration = value;
				if (IsValid())
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Compute.Penetration.ChangeParam(base.TeamId, clothParams.UsePenetration, clothParams.GetPenetrationDistance(), clothParams.GetPenetrationRadius(), clothParams.PenetrationMaxDepth);
				}
			}
		}

		public bool Spring_Active
		{
			get
			{
				return clothParams.UseSpring;
			}
			set
			{
				clothParams.UseSpring = value;
				if (IsValid())
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Compute.Spring.ChangeParam(base.TeamId, clothParams.UseSpring, clothParams.GetSpringPower());
				}
			}
		}

		public float Spring_Power
		{
			get
			{
				return clothParams.SpringPowr;
			}
			set
			{
				clothParams.SpringPowr = value;
				if (IsValid())
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Compute.Spring.ChangeParam(base.TeamId, clothParams.UseSpring, clothParams.GetSpringPower());
				}
			}
		}

		public ClothParams Params => clothParams;

		public ClothData ClothData
		{
			get
			{
				return clothData;
			}
			set
			{
				clothData = value;
			}
		}

		public SelectionData ClothSelection => clothSelection;

		public ClothSetup Setup => setup;

		public void ResetCloth()
		{
			ResetClothInternal(clothParams.TeleportResetMode, -1f);
		}

		public void ResetCloth(float resetStabilizationTime)
		{
			ResetClothInternal(clothParams.TeleportResetMode, Mathf.Max(resetStabilizationTime, 0f));
		}

		public void ResetCloth(ClothParams.TeleportMode teleportMode, float resetStabilizationTime = -1f)
		{
			ResetClothInternal(teleportMode, resetStabilizationTime);
		}

		public void SetTimeScale(float timeScale)
		{
			if (IsValid())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetTimeScale(teamId, Mathf.Clamp01(timeScale));
			}
		}

		public float GetTimeScale()
		{
			if (IsValid())
			{
				return CreateSingleton<MagicaPhysicsManager>.Instance.Team.GetTimeScale(teamId);
			}
			return 1f;
		}

		public void AddForce(Vector3 force, PhysicsManagerTeamData.ForceMode mode)
		{
			if (IsValid() && IsActive())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetImpactForce(teamId, force, mode);
			}
		}

		public void AddCollider(ColliderComponent collider)
		{
			Init();
			if (IsValid() && (bool)collider && collider.CreateColliderParticle(teamId).IsValid())
			{
				base.TeamData.AddCollider(collider);
			}
		}

		public void RemoveCollider(ColliderComponent collider)
		{
			if (IsValid() && (bool)collider)
			{
				collider.RemoveColliderParticle(teamId);
				base.TeamData.RemoveCollider(collider);
			}
		}

		public void SetUpdateMode(TeamUpdateMode updateMode)
		{
			base.UpdateMode = updateMode;
		}

		public void SetCullingMode(TeamCullingMode cullingMode)
		{
			base.CullingMode = cullingMode;
		}

		public void Radius_SetRadius(float startVal, float endVal, float curveVal = 0f)
		{
			BezierParam bezierParam = clothParams.GetRadius().AutoSetup(Mathf.Max(startVal, 0.001f), Mathf.Max(endVal, 0.001f), curveVal);
			MagicaPhysicsManager instance = CreateSingleton<MagicaPhysicsManager>.Instance;
			for (int i = 0; i < base.ParticleChunk.dataLength; i++)
			{
				int index = base.ParticleChunk.startIndex + i;
				float x = instance.Particle.depthList[index];
				float num = bezierParam.Evaluate(x);
				instance.Particle.SetRadius(index, num);
			}
		}

		public void Mass_SetMass(float startVal, float endVal, float curveVal = 0f)
		{
			BezierParam mass = clothParams.GetMass().AutoSetup(Mathf.Max(startVal, 1f), Mathf.Max(endVal, 1f), curveVal);
			if (IsValid())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetMass(base.TeamId, mass);
				CreateSingleton<MagicaPhysicsManager>.Instance.Compute.RestoreDistance.ChangeParam(base.TeamId, clothParams.GetMass(), clothParams.RestoreDistanceVelocityInfluence, clothParams.GetStructDistanceStiffness(), clothParams.UseBendDistance, clothParams.GetBendDistanceStiffness(), clothParams.UseNearDistance, clothParams.GetNearDistanceStiffness());
			}
		}

		public void ClampPosition_SetPositionLength(float startVal, float endVal, float curveVal = 0f)
		{
			clothParams.GetClampPositionLength().AutoSetup(Mathf.Max(startVal, 1f), Mathf.Max(endVal, 1f), curveVal);
			if (IsValid())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Compute.ClampPosition.ChangeParam(base.TeamId, clothParams.UseClampPositionLength, clothParams.GetClampPositionLength(), clothParams.ClampPositionAxisRatio, clothParams.ClampPositionVelocityInfluence);
			}
		}

		public void Gravity_SetGravity(float startVal, float endVal, float curveVal = 0f)
		{
			BezierParam gravity = clothParams.GetGravity().AutoSetup(startVal, endVal, curveVal);
			if (IsValid())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetGravity(base.TeamId, gravity);
			}
		}

		public void Drag_SetDrag(float startVal, float endVal, float curveVal = 0f)
		{
			BezierParam drag = clothParams.GetDrag().AutoSetup(startVal, endVal, curveVal);
			if (IsValid())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetDrag(base.TeamId, drag);
			}
		}

		public void ExternalForce_DepthInfluence(float startVal, float endVal, float curveVal = 0f)
		{
			BezierParam depthInfluence = clothParams.GetDepthInfluence().AutoSetup(startVal, endVal, curveVal);
			if (IsValid())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetDepthInfluence(base.TeamId, depthInfluence);
			}
		}

		public void WorldInfluence_SetMovementInfluence(float startVal, float endVal, float curveVal = 0f)
		{
			BezierParam moveInfluence = clothParams.GetWorldMoveInfluence().AutoSetup(startVal, endVal, curveVal);
			if (IsValid())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetWorldInfluence(base.TeamId, clothParams.MaxMoveSpeed, clothParams.MaxRotationSpeed, moveInfluence, clothParams.GetWorldRotationInfluence());
			}
		}

		public void WorldInfluence_SetRotationInfluence(float startVal, float endVal, float curveVal = 0f)
		{
			BezierParam rotInfluence = clothParams.GetWorldRotationInfluence().AutoSetup(startVal, endVal, curveVal);
			if (IsValid())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetWorldInfluence(base.TeamId, clothParams.MaxMoveSpeed, clothParams.MaxRotationSpeed, clothParams.GetWorldMoveInfluence(), rotInfluence);
			}
		}

		public void WorldInfluence_ReplaceInfluenceTarget(Transform target)
		{
			bool isActive = status.IsActive;
			if (isActive)
			{
				Setup.ClothInactive(this);
			}
			Params.SetInfluenceTarget(target);
			CreateSingleton<MagicaPhysicsManager>.Instance.Team.ResetWorldInfluenceTarget(base.TeamId, target ? target : base.transform);
			if (isActive)
			{
				Setup.ClothActive(this, Params, ClothData);
			}
		}

		public void Penetration_SetMovingRadius(float startVal, float endVal, float curveVal = 0f)
		{
			clothParams.GetPenetrationRadius().AutoSetup(Mathf.Max(startVal, 0f), Mathf.Max(endVal, 0f), curveVal);
			if (IsValid())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Compute.Penetration.ChangeParam(base.TeamId, clothParams.UsePenetration, clothParams.GetPenetrationDistance(), clothParams.GetPenetrationRadius(), clothParams.PenetrationMaxDepth);
			}
		}

		public override int GetDataHash()
		{
			int num = base.GetDataHash();
			if (ClothData != null)
			{
				num += ClothData.GetDataHash();
			}
			if (ClothSelection != null)
			{
				num += ClothSelection.GetDataHash();
			}
			return num;
		}

		protected virtual void Reset()
		{
		}

		protected virtual void OnValidate()
		{
			if (Application.isPlaying)
			{
				setup.ChangeData(this, clothParams, clothData);
			}
		}

		protected override void OnInit()
		{
			base.OnInit();
			BaseClothInit();
		}

		protected override void OnActive()
		{
			base.OnActive();
			EnableParticle(UserTransform, UserTransformLocalPosition, UserTransformLocalRotation);
			base.TeamData.UpdateStatus();
			SetUseMesh(sw: true);
			ClothActive();
		}

		protected override void OnInactive()
		{
			base.OnInactive();
			DisableParticle(UserTransform, UserTransformLocalPosition, UserTransformLocalRotation);
			SetUseMesh(sw: false);
			ClothInactive();
		}

		protected override void OnDispose()
		{
			BaseClothDispose();
			base.OnDispose();
		}

		internal override void UpdateCullingMode(CoreComponent caller)
		{
			bool flag = GetComponentType() == ComponentType.BoneCloth || GetComponentType() == ComponentType.BoneSpring;
			if (((base.CullingMode != TeamCullingMode.Off) & flag) && cullRendererList.Count == 0)
			{
				base.CullingMode = TeamCullingMode.Off;
			}
			CoreComponent coreComponent = GetDeformer()?.Parent;
			bool flag2 = false;
			if (base.CullingMode == TeamCullingMode.Off)
			{
				flag2 = true;
			}
			else if (IsActive())
			{
				if (flag)
				{
					if (cullRendererList.Count > 0)
					{
						foreach (Renderer cullRenderer in cullRendererList)
						{
							if ((bool)cullRenderer && cullRenderer.isVisible)
							{
								flag2 = true;
								break;
							}
						}
					}
					else
					{
						flag2 = true;
					}
				}
				else
				{
					flag2 = (bool)coreComponent && coreComponent.IsVisible;
				}
			}
			base.IsVisible = flag2;
			bool num = base.CullingMode != TeamCullingMode.Off;
			bool flag3 = true;
			if (num)
			{
				flag3 = flag2;
			}
			int num2 = (flag3 ? 1 : 0);
			num2 = (base.Status.IsActive ? num2 : 0);
			if (calculateValue != num2)
			{
				calculateValue = num2;
				OnChangeCalculation();
			}
			if ((bool)coreComponent && coreComponent != caller)
			{
				GetDeformer()?.Parent?.UpdateCullingMode(this);
			}
		}

		protected override void OnChangeCalculation()
		{
			CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetFlag(teamId, 256u, !base.IsCalculate);
			if (base.IsCalculate)
			{
				if (base.CullingMode == TeamCullingMode.Reset)
				{
					ResetCloth(ClothParams.TeleportMode.Reset);
				}
				if (CreateSingleton<MagicaPhysicsManager>.Instance.IsDelay)
				{
					GetDeformer()?.ResetFuturePrediction();
				}
				if (CreateSingleton<MagicaPhysicsManager>.Instance.IsDelay)
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.ResetFuturePredictionCollidere(base.TeamId);
				}
			}
		}

		public int GetCullRenderListCount()
		{
			if (cullRendererList == null)
			{
				return 0;
			}
			return cullRendererList.Count((Renderer x) => x != null);
		}

		private void BaseClothInit()
		{
			if (IsRequiresDeformer())
			{
				BaseMeshDeformer deformer = GetDeformer();
				if (deformer == null)
				{
					base.Status.SetInitError();
					return;
				}
				CoreComponent parent = deformer.Parent;
				base.Status.LinkParentStatus(parent.Status);
				parent.Init();
				if (parent.Status.IsInitError)
				{
					base.Status.SetInitError();
					return;
				}
			}
			if (VerifyData() != Define.Error.None)
			{
				base.Status.SetInitError();
				return;
			}
			ClothInit();
			WorkerInit();
			SetUseVertex(sw: true);
			oldUpdateMode = base.UpdateMode;
			oldCullingMode = base.CullingMode;
			oldUseAnimatedDistance = base.UseAnimatedPose;
			if (base.UpdateMode == TeamUpdateMode.UnityPhysics)
			{
				SetUseUnityPhysics(sw: true);
			}
		}

		private void BaseClothDispose()
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				BaseMeshDeformer deformer = GetDeformer();
				if (deformer != null)
				{
					CoreComponent parent = deformer.Parent;
					base.Status.UnlinkParentStatus(parent.Status);
				}
				if (base.Status.IsInitSuccess)
				{
					SetUseVertex(sw: false);
					setup.ClothDispose(this);
					ClothDispose();
				}
			}
		}

		protected virtual void ClothInit()
		{
			setup.ClothInit(this, GetMeshData(), ClothData, clothParams, UserFlag);
		}

		protected virtual void ClothActive()
		{
			setup.ClothActive(this, clothParams, ClothData);
			CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetFlag(base.TeamId, 8u, base.UseAnimatedPose);
		}

		protected virtual void ClothInactive()
		{
			setup.ClothInactive(this);
		}

		protected virtual void ClothDispose()
		{
		}

		protected abstract uint UserFlag(int vindex);

		protected abstract Transform UserTransform(int vindex);

		protected abstract float3 UserTransformLocalPosition(int vindex);

		protected abstract quaternion UserTransformLocalRotation(int vindex);

		public abstract bool IsRequiresDeformer();

		public abstract BaseMeshDeformer GetDeformer();

		protected abstract MeshData GetMeshData();

		protected abstract void WorkerInit();

		private void SetUseMesh(bool sw)
		{
			if (!CreateSingleton<MagicaPhysicsManager>.IsInstance() || !base.Status.IsInitSuccess)
			{
				return;
			}
			BaseMeshDeformer deformer = GetDeformer();
			if (deformer != null)
			{
				if (sw)
				{
					deformer.AddUseMesh(this);
				}
				else
				{
					deformer.RemoveUseMesh(this);
				}
			}
		}

		private void SetUseVertex(bool sw)
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				BaseMeshDeformer deformer = GetDeformer();
				if (deformer != null)
				{
					SetDeformerUseVertex(sw, deformer);
				}
			}
		}

		protected abstract void SetDeformerUseVertex(bool sw, BaseMeshDeformer deformer);

		internal void DeformerForEach(Action<BaseMeshDeformer> act)
		{
			BaseMeshDeformer deformer = GetDeformer();
			if (deformer != null)
			{
				act(deformer);
			}
		}

		public void UpdateBlend()
		{
			if (teamId > 0)
			{
				float num = base.UserBlendWeight;
				num *= setup.DistanceBlendRatio;
				num = Mathf.Clamp01(num);
				if (num != oldBlendRatio)
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetBlendRatio(teamId, num);
					SetUserEnable(num >= 0.001f);
					oldBlendRatio = num;
				}
				if (base.CullingMode != oldCullingMode)
				{
					UpdateCullingMode(this);
					oldCullingMode = base.CullingMode;
				}
				if (base.UpdateMode != oldUpdateMode)
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetUpdateMode(base.TeamId, base.UpdateMode);
					SetUseUnityPhysics(base.UpdateMode == TeamUpdateMode.UnityPhysics);
					oldUpdateMode = base.UpdateMode;
				}
				if (base.UseAnimatedPose != oldUseAnimatedDistance)
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetFlag(base.TeamId, 8u, base.UseAnimatedPose);
					oldUseAnimatedDistance = base.UseAnimatedPose;
				}
			}
		}

		public override void ReplaceBone<T>(Dictionary<T, Transform> boneReplaceDict)
		{
			base.ReplaceBone(boneReplaceDict);
			setup.ReplaceBone(this, clothParams, boneReplaceDict);
		}

		public override HashSet<Transform> GetUsedBones()
		{
			HashSet<Transform> usedBones = base.GetUsedBones();
			usedBones.UnionWith(setup.GetUsedBones(this, clothParams));
			return usedBones;
		}

		protected override void ChangeUseUnityPhysics(bool sw)
		{
			if (teamId > 0)
			{
				setup.ChangeUseUnityPhysics(sw);
				CreateSingleton<MagicaPhysicsManager>.Instance.Team.ChangeUseUnityPhysics(base.TeamId, sw);
			}
		}

		public override void CreateVerifyData()
		{
			base.CreateVerifyData();
			clothDataHash = ((ClothData != null) ? ClothData.SaveDataHash : 0);
			clothDataVersion = ((ClothData != null) ? ClothData.SaveDataVersion : 0);
			clothSelectionHash = ((ClothSelection != null) ? ClothSelection.SaveDataHash : 0);
			clothSelectionVersion = ((ClothSelection != null) ? ClothSelection.SaveDataVersion : 0);
			clothParamDataHashList.Clear();
			for (int i = 0; i < 23; i++)
			{
				int paramHash = clothParams.GetParamHash(this, (ClothParams.ParamType)i);
				clothParamDataHashList.Add(paramHash);
			}
		}

		public override Define.Error VerifyData()
		{
			Define.Error error = base.VerifyData();
			if (error != Define.Error.None)
			{
				return error;
			}
			if (ClothData != null)
			{
				Define.Error error2 = ClothData.VerifyData();
				if (error2 != Define.Error.None)
				{
					return error2;
				}
				if (clothDataHash != ClothData.SaveDataHash)
				{
					return Define.Error.ClothDataHashMismatch;
				}
				if (clothDataVersion != ClothData.SaveDataVersion)
				{
					return Define.Error.ClothDataVersionMismatch;
				}
			}
			if (ClothSelection != null)
			{
				Define.Error error3 = ClothSelection.VerifyData();
				if (error3 != Define.Error.None)
				{
					return error3;
				}
				if (clothSelectionHash != ClothSelection.SaveDataHash)
				{
					return Define.Error.ClothSelectionHashMismatch;
				}
				if (clothSelectionVersion != ClothSelection.SaveDataVersion)
				{
					return Define.Error.ClothSelectionVersionMismatch;
				}
			}
			return Define.Error.None;
		}

		public bool HasChangedParam(ClothParams.ParamType ptype)
		{
			if (clothParamDataHashList.Count == 0)
			{
				return false;
			}
			if ((int)ptype >= clothParamDataHashList.Count)
			{
				return true;
			}
			int paramHash = clothParams.GetParamHash(this, ptype);
			if (paramHash == 0)
			{
				return false;
			}
			return clothParamDataHashList[(int)ptype] != paramHash;
		}

		public Define.Error VerifyAlgorithmVersion()
		{
			if (clothData == null)
			{
				return Define.Error.None;
			}
			if (clothData.clampRotationAlgorithm != ClothParams.Algorithm.Algorithm_2)
			{
				return Define.Error.OldAlgorithm;
			}
			if (clothData.restoreRotationAlgorithm != ClothParams.Algorithm.Algorithm_2)
			{
				return Define.Error.OldAlgorithm;
			}
			if (clothData.triangleBendAlgorithm != ClothParams.Algorithm.Algorithm_2)
			{
				return Define.Error.OldAlgorithm;
			}
			return Define.Error.None;
		}

		public override bool UpgradeFormat()
		{
			bool result = false;
			if (clothParams.AlgorithmType == ClothParams.Algorithm.Algorithm_1)
			{
				clothParams.AlgorithmType = ClothParams.Algorithm.Algorithm_2;
				clothParams.ConvertToLatestAlgorithmParameter();
				result = true;
			}
			return result;
		}

		public override List<ShareDataObject> GetAllShareDataObject()
		{
			List<ShareDataObject> allShareDataObject = base.GetAllShareDataObject();
			allShareDataObject.Add(ClothData);
			allShareDataObject.Add(ClothSelection);
			return allShareDataObject;
		}

		public override ShareDataObject DuplicateShareDataObject(ShareDataObject source)
		{
			if (ClothData == source)
			{
				clothData = ShareDataObject.Clone(ClothData);
				return clothData;
			}
			if (ClothSelection == source)
			{
				clothSelection = ShareDataObject.Clone(ClothSelection);
				return clothSelection;
			}
			return null;
		}

		private void ResetClothInternal(ClothParams.TeleportMode teleportMode, float resetStabilizationTime)
		{
			if (IsValid())
			{
				switch (teleportMode)
				{
				case ClothParams.TeleportMode.Reset:
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetFlag(teamId, 65536u, sw: true);
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetFlag(teamId, 131072u, sw: true);
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetFlag(teamId, 524288u, sw: false);
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.ResetStabilizationTime(teamId, resetStabilizationTime);
					break;
				case ClothParams.TeleportMode.Keep:
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetFlag(teamId, 65536u, sw: false);
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetFlag(teamId, 131072u, sw: false);
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetFlag(teamId, 524288u, sw: true);
					break;
				}
			}
		}
	}
}
