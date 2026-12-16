using System;
using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	public class ClothSetup
	{
		private int teamBoneIndex = -1;

		private float distanceBlendRatio = 1f;

		public float DistanceBlendRatio
		{
			get
			{
				return distanceBlendRatio;
			}
			set
			{
				distanceBlendRatio = value;
			}
		}

		public void ClothInit(PhysicsTeam team, MeshData meshData, ClothData clothData, ClothParams param, Func<int, uint> funcUserFlag)
		{
			MagicaPhysicsManager instance = CreateSingleton<MagicaPhysicsManager>.Instance;
			PhysicsManagerCompute compute = instance.Compute;
			instance.Team.SetMass(team.TeamId, param.GetMass());
			instance.Team.SetGravity(team.TeamId, param.GetGravity());
			instance.Team.SetGravityDirection(team.TeamId, param.GravityDirection);
			instance.Team.SetDrag(team.TeamId, param.GetDrag());
			instance.Team.SetMaxVelocity(team.TeamId, param.GetMaxVelocity());
			instance.Team.SetDepthInfluence(team.TeamId, param.GetDepthInfluence());
			instance.Team.SetFriction(team.TeamId, param.DynamicFriction, param.StaticFriction);
			instance.Team.SetExternalForce(team.TeamId, param.MassInfluence, param.WindInfluence, param.WindRandomScale, param.WindSynchronization);
			instance.Team.SetWorldInfluence(team.TeamId, param.MaxMoveSpeed, param.MaxRotationSpeed, param.GetWorldMoveInfluence(), param.GetWorldRotationInfluence(), param.UseResetTeleport, param.TeleportDistance, param.TeleportRotation, param.ResetStabilizationTime, param.TeleportResetMode, param.UseClampRotation, param.GetClampRotationAngle(clothData.clampRotationAlgorithm));
			_ = clothData.VertexUseCount;
			ChunkData chunk = team.CreateParticle(team.TeamId, clothData.useVertexList.Count, (int i) =>
			{
				bool num14 = clothData.IsFixedVertex(i) || clothData.IsExtendVertex(i);
				uint num15 = 0u;
				if (funcUserFlag != null)
				{
					num15 = funcUserFlag(i);
				}
				if (num14)
				{
					num15 |= 0x1000002;
				}
				if (clothData.IsFlag(i, 131072u))
				{
					num15 |= 0x400;
				}
				return num15 | 0x2000000;
			}, null, null, (int i) => clothData.vertexDepthList[i], (int i) =>
			{
				float depth = clothData.vertexDepthList[i];
				return param.GetRadius(depth);
			}, null);
			instance.Team.SetParticleChunk(team.TeamId, chunk);
			if (param.UseSpring)
			{
				int num = compute.Spring.AddGroup(team.TeamId, param.UseSpring, param.GetSpringPower());
				PhysicsManagerTeamData.TeamData value = instance.Team.teamDataList[team.TeamId];
				value.springGroupIndex = (short)num;
				instance.Team.teamDataList[team.TeamId] = value;
			}
			if (param.UseClampPositionLength)
			{
				int num2 = compute.ClampPosition.AddGroup(team.TeamId, param.UseClampPositionLength, param.GetClampPositionLength(), param.ClampPositionAxisRatio, param.ClampPositionVelocityInfluence);
				PhysicsManagerTeamData.TeamData value2 = instance.Team.teamDataList[team.TeamId];
				value2.clampPositionGroupIndex = (short)num2;
				instance.Team.teamDataList[team.TeamId] = value2;
			}
			if (param.UseClampDistanceRatio && clothData.ClampDistanceConstraintCount > 0)
			{
				int num3 = compute.ClampDistance.AddGroup(team.TeamId, param.UseClampDistanceRatio, param.ClampDistanceMinRatio, param.ClampDistanceMaxRatio, param.ClampDistanceVelocityInfluence, clothData.rootDistanceDataList, clothData.rootDistanceReferenceList);
				PhysicsManagerTeamData.TeamData value3 = instance.Team.teamDataList[team.TeamId];
				value3.clampDistanceGroupIndex = (short)num3;
				instance.Team.teamDataList[team.TeamId] = value3;
			}
			if (clothData.StructDistanceConstraintCount > 0 || clothData.BendDistanceConstraintCount > 0 || clothData.NearDistanceConstraintCount > 0)
			{
				int num4 = compute.RestoreDistance.AddGroup(team.TeamId, param.GetMass(), param.RestoreDistanceVelocityInfluence, param.GetStructDistanceStiffness(), clothData.structDistanceDataList, clothData.structDistanceReferenceList, param.UseBendDistance, param.GetBendDistanceStiffness(), clothData.bendDistanceDataList, clothData.bendDistanceReferenceList, param.UseNearDistance, param.GetNearDistanceStiffness(), clothData.nearDistanceDataList, clothData.nearDistanceReferenceList);
				PhysicsManagerTeamData.TeamData value4 = instance.Team.teamDataList[team.TeamId];
				value4.restoreDistanceGroupIndex = (short)num4;
				instance.Team.teamDataList[team.TeamId] = value4;
			}
			if (clothData.restoreRotationAlgorithm == ClothParams.Algorithm.Algorithm_1 && param.UseRestoreRotation && clothData.RestoreRotationConstraintCount > 0)
			{
				int num5 = compute.RestoreRotation.AddGroup(team.TeamId, param.UseRestoreRotation, param.GetRestoreRotationPower(clothData.restoreRotationAlgorithm), param.GetRestoreRotationVelocityInfluence(clothData.restoreRotationAlgorithm), clothData.restoreRotationDataList, clothData.restoreRotationReferenceList);
				PhysicsManagerTeamData.TeamData value5 = instance.Team.teamDataList[team.TeamId];
				value5.restoreRotationGroupIndex = (short)num5;
				instance.Team.teamDataList[team.TeamId] = value5;
			}
			if (clothData.clampRotationAlgorithm == ClothParams.Algorithm.Algorithm_1 && param.UseClampRotation)
			{
				int num6 = compute.ClampRotation.AddGroup(team.TeamId, param.UseClampRotation, param.GetClampRotationAngle(clothData.clampRotationAlgorithm), param.ClampRotationVelocityInfluence, clothData.clampRotationDataList, clothData.clampRotationRootInfoList);
				PhysicsManagerTeamData.TeamData value6 = instance.Team.teamDataList[team.TeamId];
				value6.clampRotationGroupIndex = (short)num6;
				instance.Team.teamDataList[team.TeamId] = value6;
			}
			if ((param.UseClampRotation || param.UseRestoreRotation) && clothData.CompositeRotationCount > 0)
			{
				int num7 = compute.CompositeRotation.AddGroup(team.TeamId, param.UseClampRotation, param.GetClampRotationAngle(ClothParams.Algorithm.Algorithm_2), param.UseRestoreRotation, param.GetRestoreRotationPower(ClothParams.Algorithm.Algorithm_2), param.GetRestoreRotationVelocityInfluence(ClothParams.Algorithm.Algorithm_2), clothData.compositeRotationDataList, clothData.compositeRotationRootInfoList);
				PhysicsManagerTeamData.TeamData value7 = instance.Team.teamDataList[team.TeamId];
				value7.compositeRotationGroupIndex = (short)num7;
				instance.Team.teamDataList[team.TeamId] = value7;
			}
			if (clothData.TwistConstraintCount > 0 && clothData.triangleBendAlgorithm == ClothParams.Algorithm.Algorithm_2)
			{
				int num8 = compute.Twist.AddGroup(team.TeamId, param.UseTriangleBend && param.GetUseTwistCorrection(clothData.triangleBendAlgorithm), param.TwistRecoveryPower, clothData.twistDataList, clothData.twistReferenceList);
				PhysicsManagerTeamData.TeamData value8 = instance.Team.teamDataList[team.TeamId];
				value8.twistGroupIndex = (short)num8;
				instance.Team.teamDataList[team.TeamId] = value8;
			}
			if (param.UseTriangleBend && clothData.TriangleBendConstraintCount > 0)
			{
				int num9 = compute.TriangleBend.AddGroup(team.TeamId, param.UseTriangleBend, clothData.triangleBendAlgorithm, param.GetTriangleBendStiffness(clothData.triangleBendAlgorithm), clothData.triangleBendDataList, clothData.triangleBendReferenceList, clothData.triangleBendWriteBufferCount);
				PhysicsManagerTeamData.TeamData value9 = instance.Team.teamDataList[team.TeamId];
				value9.triangleBendGroupIndex = (short)num9;
				instance.Team.teamDataList[team.TeamId] = value9;
			}
			if (param.UseCollision)
			{
				PhysicsManagerTeamData.TeamData value10 = instance.Team.teamDataList[team.TeamId];
				value10.SetFlag(32u, param.UseCollision);
				instance.Team.teamDataList[team.TeamId] = value10;
			}
			if (param.UsePenetration && clothData.PenetrationCount > 0)
			{
				int num10 = compute.Penetration.AddGroup(team.TeamId, param.UsePenetration, clothData.penetrationMode, param.GetPenetrationDistance(), param.GetPenetrationRadius(), param.PenetrationMaxDepth, clothData.penetrationDataList, clothData.penetrationReferenceList, clothData.penetrationDirectionDataList);
				PhysicsManagerTeamData.TeamData value11 = instance.Team.teamDataList[team.TeamId];
				value11.penetrationGroupIndex = (short)num10;
				instance.Team.teamDataList[team.TeamId] = value11;
			}
			if (team is MagicaBoneSpring || team is MagicaMeshSpring)
			{
				int num11 = compute.AdjustRotationWorker.AddGroup(team.TeamId, active: true, (int)param.AdjustRotationMode, param.AdjustRotationVector, clothData.adjustRotationDataList);
				PhysicsManagerTeamData.TeamData value12 = instance.Team.teamDataList[team.TeamId];
				value12.adjustRotationGroupIndex = (short)num11;
				instance.Team.teamDataList[team.TeamId] = value12;
			}
			if (clothData.lineRotationDataList != null && clothData.lineRotationDataList.Length != 0)
			{
				int num12 = compute.LineWorker.AddGroup(team.TeamId, param.UseLineAvarageRotation, clothData.lineRotationDataList, clothData.lineRotationRootInfoList);
				PhysicsManagerTeamData.TeamData value13 = instance.Team.teamDataList[team.TeamId];
				value13.lineWorkerGroupIndex = (short)num12;
				instance.Team.teamDataList[team.TeamId] = value13;
			}
			if (clothData.triangleRotationDataList != null && clothData.triangleRotationDataList.Length != 0)
			{
				int num13 = compute.TriangleWorker.AddGroup(team.TeamId, clothData.triangleRotationDataList, clothData.triangleRotationIndexList);
				PhysicsManagerTeamData.TeamData value14 = instance.Team.teamDataList[team.TeamId];
				value14.triangleWorkerGroupIndex = (short)num13;
				instance.Team.teamDataList[team.TeamId] = value14;
			}
			instance.Team.SetFlag(team.TeamId, 4u, param.UseFixedNonRotation);
		}

		public void ClothDispose(PhysicsTeam team)
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Compute.RemoveTeam(team.TeamId);
				team.RemoveAllParticle();
			}
		}

		public void ClothActive(PhysicsTeam team, ClothParams param, ClothData clothData)
		{
			MagicaPhysicsManager instance = CreateSingleton<MagicaPhysicsManager>.Instance;
			Transform transform = (param.GetInfluenceTarget() ? param.GetInfluenceTarget() : team.transform);
			teamBoneIndex = instance.Bone.AddBone(transform);
			instance.Team.SetBoneIndex(team.TeamId, teamBoneIndex, clothData.initScale);
			team.InfluenceTarget = transform;
		}

		public void ClothInactive(PhysicsTeam team)
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				MagicaPhysicsManager instance = CreateSingleton<MagicaPhysicsManager>.Instance;
				instance.Bone.RemoveBone(teamBoneIndex);
				instance.Team.SetBoneIndex(team.TeamId, -1, Vector3.zero);
				instance.Team.RemoveSkinningBoneIndex(team.TeamId);
			}
		}

		internal void ReplaceBone<T>(PhysicsTeam team, ClothParams param, Dictionary<T, Transform> boneReplaceDict) where T : class
		{
			Transform influenceTarget = param.GetInfluenceTarget();
			if ((bool)influenceTarget)
			{
				param.SetInfluenceTarget(MeshUtility.GetReplaceBone(influenceTarget, boneReplaceDict));
			}
		}

		internal HashSet<Transform> GetUsedBones(PhysicsTeam team, ClothParams param)
		{
			return new HashSet<Transform> { param.GetInfluenceTarget() };
		}

		public void ChangeUseUnityPhysics(bool sw)
		{
			CreateSingleton<MagicaPhysicsManager>.Instance.Bone.ChangeUnityPhysicsCount(teamBoneIndex, sw);
		}

		public void ChangeData(PhysicsTeam team, ClothParams param, ClothData clothData)
		{
			if (!Application.isPlaying || !CreateSingleton<MagicaPhysicsManager>.IsInstance() || team == null)
			{
				return;
			}
			MagicaPhysicsManager instance = CreateSingleton<MagicaPhysicsManager>.Instance;
			PhysicsManagerCompute compute = instance.Compute;
			bool flag = false;
			if (param.ChangedParam(ClothParams.ParamType.Radius))
			{
				for (int i = 0; i < team.ParticleChunk.dataLength; i++)
				{
					int index = team.ParticleChunk.startIndex + i;
					float depth = instance.Particle.depthList[index];
					float radius = param.GetRadius(depth);
					instance.Particle.SetRadius(index, radius);
				}
			}
			if (param.ChangedParam(ClothParams.ParamType.Mass))
			{
				instance.Team.SetMass(team.TeamId, param.GetMass());
				flag = true;
			}
			if (param.ChangedParam(ClothParams.ParamType.Gravity))
			{
				instance.Team.SetGravity(team.TeamId, param.GetGravity());
				instance.Team.SetGravityDirection(team.TeamId, param.GravityDirection);
			}
			if (param.ChangedParam(ClothParams.ParamType.Drag))
			{
				instance.Team.SetDrag(team.TeamId, param.GetDrag());
			}
			if (param.ChangedParam(ClothParams.ParamType.MaxVelocity))
			{
				instance.Team.SetMaxVelocity(team.TeamId, param.GetMaxVelocity());
			}
			if (param.ChangedParam(ClothParams.ParamType.ExternalForce))
			{
				instance.Team.SetExternalForce(team.TeamId, param.MassInfluence, param.WindInfluence, param.WindRandomScale, param.WindSynchronization);
				instance.Team.SetDepthInfluence(team.TeamId, param.GetDepthInfluence());
			}
			if (param.ChangedParam(ClothParams.ParamType.ColliderCollision))
			{
				instance.Team.SetFriction(team.TeamId, param.DynamicFriction, param.StaticFriction);
			}
			if (param.ChangedParam(ClothParams.ParamType.WorldInfluence))
			{
				instance.Team.SetWorldInfluence(team.TeamId, param.MaxMoveSpeed, param.MaxRotationSpeed, param.GetWorldMoveInfluence(), param.GetWorldRotationInfluence(), param.UseResetTeleport, param.TeleportDistance, param.TeleportRotation, param.ResetStabilizationTime, param.TeleportResetMode, param.UseClampRotation, param.GetClampRotationAngle(clothData.clampRotationAlgorithm));
			}
			if (param.ChangedParam(ClothParams.ParamType.RestoreDistance) | flag)
			{
				compute.RestoreDistance.ChangeParam(team.TeamId, param.GetMass(), param.RestoreDistanceVelocityInfluence, param.GetStructDistanceStiffness(), param.UseBendDistance, param.GetBendDistanceStiffness(), param.UseNearDistance, param.GetNearDistanceStiffness());
			}
			if (param.ChangedParam(ClothParams.ParamType.TriangleBend))
			{
				compute.TriangleBend.ChangeParam(team.TeamId, param.UseTriangleBend, param.GetTriangleBendStiffness(clothData.triangleBendAlgorithm));
				compute.Twist.ChangeParam(team.TeamId, param.UseTriangleBend && param.GetUseTwistCorrection(clothData.triangleBendAlgorithm), param.TwistRecoveryPower);
			}
			if (param.ChangedParam(ClothParams.ParamType.ClampDistance))
			{
				compute.ClampDistance.ChangeParam(team.TeamId, param.UseClampDistanceRatio, param.ClampDistanceMinRatio, param.ClampDistanceMaxRatio, param.ClampDistanceVelocityInfluence);
			}
			if (param.ChangedParam(ClothParams.ParamType.ClampPosition))
			{
				compute.ClampPosition.ChangeParam(team.TeamId, param.UseClampPositionLength, param.GetClampPositionLength(), param.ClampPositionAxisRatio, param.ClampPositionVelocityInfluence);
			}
			if (param.ChangedParam(ClothParams.ParamType.RestoreRotation))
			{
				ClothParams.Algorithm clampRotationAlgorithm = clothData.clampRotationAlgorithm;
				switch (clampRotationAlgorithm)
				{
				case ClothParams.Algorithm.Algorithm_1:
					compute.RestoreRotation.ChangeParam(team.TeamId, param.UseRestoreRotation, param.GetRestoreRotationPower(clothData.restoreRotationAlgorithm), param.GetRestoreRotationVelocityInfluence(clothData.restoreRotationAlgorithm));
					break;
				case ClothParams.Algorithm.Algorithm_2:
					compute.CompositeRotation.ChangeParam(team.TeamId, param.UseClampRotation, param.GetClampRotationAngle(clampRotationAlgorithm), param.UseRestoreRotation, param.GetRestoreRotationPower(clampRotationAlgorithm), param.GetRestoreRotationVelocityInfluence(clampRotationAlgorithm));
					break;
				}
			}
			if (param.ChangedParam(ClothParams.ParamType.ClampRotation))
			{
				ClothParams.Algorithm clampRotationAlgorithm2 = clothData.clampRotationAlgorithm;
				switch (clampRotationAlgorithm2)
				{
				case ClothParams.Algorithm.Algorithm_1:
					compute.ClampRotation.ChangeParam(team.TeamId, param.UseClampRotation, param.GetClampRotationAngle(clampRotationAlgorithm2), param.ClampRotationVelocityInfluence);
					break;
				case ClothParams.Algorithm.Algorithm_2:
					compute.CompositeRotation.ChangeParam(team.TeamId, param.UseClampRotation, param.GetClampRotationAngle(clampRotationAlgorithm2), param.UseRestoreRotation, param.GetRestoreRotationPower(clampRotationAlgorithm2), param.GetRestoreRotationVelocityInfluence(clampRotationAlgorithm2));
					break;
				}
				instance.Team.SetClampRotation(team.TeamId, param.UseClampRotation, param.GetClampRotationAngle(clampRotationAlgorithm2));
			}
			if (param.ChangedParam(ClothParams.ParamType.AdjustRotation))
			{
				compute.AdjustRotationWorker.ChangeParam(team.TeamId, active: true, (int)param.AdjustRotationMode, param.AdjustRotationVector);
			}
			if (param.ChangedParam(ClothParams.ParamType.ColliderCollision))
			{
				compute.Collision.ChangeParam(team.TeamId, param.UseCollision);
			}
			if (param.ChangedParam(ClothParams.ParamType.Spring))
			{
				compute.Spring.ChangeParam(team.TeamId, param.UseSpring, param.GetSpringPower());
			}
			if (param.ChangedParam(ClothParams.ParamType.RotationInterpolation))
			{
				compute.LineWorker.ChangeParam(team.TeamId, param.UseLineAvarageRotation);
				instance.Team.SetFlag(team.TeamId, 4u, param.UseFixedNonRotation);
			}
			if (param.ChangedParam(ClothParams.ParamType.Penetration))
			{
				compute.Penetration.ChangeParam(team.TeamId, param.UsePenetration, param.GetPenetrationDistance(), param.GetPenetrationRadius(), param.PenetrationMaxDepth);
			}
			param.ClearChangeParam();
		}
	}
}
