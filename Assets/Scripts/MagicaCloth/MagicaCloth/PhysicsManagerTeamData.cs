using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	public class PhysicsManagerTeamData : PhysicsManagerAccess
	{
		public enum ForceMode
		{
			None = 0,
			VelocityAdd = 1,
			VelocityChange = 2,
			VelocityAddWithoutMass = 10,
			VelocityChangeWithoutMass = 11
		}

		public struct TeamData
		{
			public ChunkData particleChunk;

			public ChunkData colliderChunk;

			public ChunkData skinningBoneChunk;

			public uint flag;

			public float dynamicFriction;

			public float staticFriction;

			public float selfCollisionRange;

			public int boneIndex;

			public float3 initScale;

			public float scaleRatio;

			public float3 scaleDirection;

			public float4 quaternionScale;

			public float time;

			public float oldTime;

			public float addTime;

			public float timeScale;

			public float nowTime;

			public float startTime;

			public int updateCount;

			public float blendRatio;

			public float3 externalForce;

			public float forceMassInfluence;

			public float forceWindInfluence;

			public float forceWindRandomScale;

			public float forceWindSynchronization;

			public float velocityWeight;

			public float velocityRecoverySpeed;

			public float3 gravityDirection;

			public ForceMode forceMode;

			public float3 impactForce;

			public int calcCount;

			public short restoreDistanceGroupIndex;

			public short triangleBendGroupIndex;

			public short clampDistanceGroupIndex;

			public short clampDistance2GroupIndex;

			public short clampPositionGroupIndex;

			public short clampRotationGroupIndex;

			public short restoreRotationGroupIndex;

			public short adjustRotationGroupIndex;

			public short springGroupIndex;

			public short volumeGroupIndex;

			public short airLineGroupIndex;

			public short lineWorkerGroupIndex;

			public short triangleWorkerGroupIndex;

			public short selfCollisionGroupIndex;

			public short edgeCollisionGroupIndex;

			public short penetrationGroupIndex;

			public short baseSkinningGroupIndex;

			public short twistGroupIndex;

			public short compositeRotationGroupIndex;

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public bool IsActive()
			{
				return (flag & 1) != 0;
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public bool IsRunning()
			{
				return updateCount > 0;
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public bool IsUpdate(int runCount)
			{
				return runCount < updateCount;
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public bool IsInterpolate()
			{
				return (flag & 2) != 0;
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public bool IsPhysicsUpdate()
			{
				return (flag & 0x80) != 0;
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public bool IsFlag(uint flag)
			{
				return (this.flag & flag) != 0;
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public void SetFlag(uint flag, bool sw)
			{
				if (sw)
				{
					this.flag |= flag;
				}
				else
				{
					this.flag &= ~flag;
				}
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public bool IsReset()
			{
				return (flag & 0x30000) != 0;
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public bool IsPause()
			{
				return (flag & 0x100) != 0;
			}
		}

		public struct WorldInfluence
		{
			public CurveParam moveInfluence;

			public CurveParam rotInfluence;

			public float maxMoveSpeed;

			public float maxRotationSpeed;

			public float3 nowPosition;

			public float3 oldPosition;

			public float3 moveOffset;

			public float moveIgnoreRatio;

			public quaternion nowRotation;

			public quaternion oldRotation;

			public quaternion rotationOffset;

			public float rotationIgnoreRatio;

			public int resetTeleport;

			public float teleportDistance;

			public float teleportRotation;

			public ClothParams.TeleportMode teleportMode;

			public float stabilizationTime;

			public float clampRotationLimit;
		}

		public struct WindInfo
		{
			public int windCount;

			public int4 windDataIndexList;

			public float3x4 windDirectionList;

			public float4 windMainList;
		}

		[BurstCompile]
		private struct PreProcessTeamDataJob : IJobParallelFor
		{
			public float deltaTime;

			public float physicsDeltaTime;

			public float updateDeltaTime;

			public float globalTimeScale;

			public int maxUpdateCount;

			public float unityTimeScale;

			public float elapsedTime;

			public NativeArray<TeamData> teamData;

			public NativeArray<WorldInfluence> teamWorldInfluenceList;

			public NativeArray<WindInfo> teamWindInfoList;

			[ReadOnly]
			public NativeArray<float3> bonePosList;

			[ReadOnly]
			public NativeArray<quaternion> boneRotList;

			[ReadOnly]
			public NativeArray<float3> boneSclList;

			public int windCount;

			[ReadOnly]
			public NativeArray<PhysicsManagerWindData.WindData> windData;

			public void Execute(int teamId)
			{
				TeamData tdata = teamData[teamId];
				bool flag = teamId == 0;
				if (!tdata.IsActive() || (!flag && tdata.boneIndex < 0))
				{
					tdata.updateCount = 0;
					teamData[teamId] = tdata;
					return;
				}
				float num = (tdata.IsPhysicsUpdate() ? physicsDeltaTime : deltaTime);
				if (flag)
				{
					UpdateTime(ref tdata, reset: false, num);
				}
				else
				{
					float3 float5 = bonePosList[tdata.boneIndex];
					quaternion quaternion2 = boneRotList[tdata.boneIndex];
					float3 x = boneSclList[tdata.boneIndex];
					if (tdata.initScale.x > 0f)
					{
						tdata.scaleRatio = math.length(x) / math.length(tdata.initScale);
					}
					tdata.scaleDirection = math.sign(x);
					if (x.x < 0f || x.y < 0f || x.z < 0f)
					{
						tdata.quaternionScale = new float4(-math.sign(x), 1f);
					}
					else
					{
						tdata.quaternionScale = 1;
					}
					WorldInfluence value = teamWorldInfluenceList[teamId];
					float3 float6 = float5 - value.oldPosition;
					quaternion rotationOffset = MathUtility.FromToRotation(value.oldRotation, quaternion2);
					float num2 = math.length(float6);
					float num3 = math.degrees(MathUtility.Angle(value.oldRotation, quaternion2));
					float maxMoveSpeed = value.maxMoveSpeed;
					float maxRotationSpeed = value.maxRotationSpeed;
					maxMoveSpeed *= value.clampRotationLimit;
					maxRotationSpeed *= math.lerp(0.5f, 1f, value.clampRotationLimit);
					if (value.resetTeleport == 1 && (num2 >= value.teleportDistance * tdata.scaleRatio || num3 >= value.teleportRotation))
					{
						switch (value.teleportMode)
						{
						case ClothParams.TeleportMode.Reset:
							tdata.SetFlag(65536u, sw: true);
							tdata.SetFlag(131072u, sw: true);
							break;
						case ClothParams.TeleportMode.Keep:
							tdata.SetFlag(524288u, sw: true);
							break;
						}
					}
					if (tdata.IsFlag(524288u))
					{
						value.moveOffset = float6;
						value.moveIgnoreRatio = 0f;
					}
					else if (num2 > 1E-06f && num > 1E-06f)
					{
						float num4 = num2 / num;
						float moveIgnoreRatio = math.max(num4 - maxMoveSpeed, 0f) / num4;
						value.moveIgnoreRatio = moveIgnoreRatio;
						value.moveOffset = float6;
					}
					else
					{
						value.moveOffset = 0;
						value.moveIgnoreRatio = 0f;
					}
					if (tdata.IsFlag(524288u))
					{
						value.rotationOffset = rotationOffset;
						value.rotationIgnoreRatio = 0f;
					}
					if (num3 > 1E-06f && num > 1E-06f)
					{
						float num5 = num3 / num;
						float rotationIgnoreRatio = math.max(num5 - maxRotationSpeed, 0f) / num5;
						value.rotationOffset = rotationOffset;
						value.rotationIgnoreRatio = rotationIgnoreRatio;
					}
					else
					{
						value.rotationOffset = quaternion.identity;
						value.rotationIgnoreRatio = 0f;
					}
					if (tdata.velocityWeight < 1f)
					{
						float num6 = ((tdata.velocityRecoverySpeed > 1E-06f) ? (num / tdata.velocityRecoverySpeed) : 1f);
						tdata.velocityWeight = math.saturate(tdata.velocityWeight + num6);
					}
					bool reset = false;
					if (tdata.IsFlag(65536u) || tdata.IsFlag(131072u))
					{
						value.moveOffset = 0;
						value.moveIgnoreRatio = 0f;
						value.rotationOffset = quaternion.identity;
						value.rotationIgnoreRatio = 0f;
						value.oldPosition = float5;
						value.oldRotation = quaternion2;
						tdata.nowTime = updateDeltaTime;
						tdata.velocityWeight = ((value.stabilizationTime > 1E-06f) ? 0f : 1f);
						tdata.velocityRecoverySpeed = value.stabilizationTime;
						reset = true;
					}
					value.nowPosition = float5;
					value.nowRotation = quaternion2;
					teamWorldInfluenceList[teamId] = value;
					UpdateTime(ref tdata, reset, num);
					tdata.SetFlag(65536u, sw: false);
					Wind(ref tdata, float5, teamId);
				}
				teamData[teamId] = tdata;
			}

			private void UpdateTime(ref TeamData tdata, bool reset, float dtime)
			{
				tdata.updateCount = 0;
				float num = tdata.timeScale * globalTimeScale;
				num = (tdata.IsPause() ? 0f : num);
				float num2 = dtime * num;
				tdata.time += num2;
				tdata.addTime = num2;
				float num3 = tdata.nowTime + num2;
				while (num3 >= updateDeltaTime)
				{
					num3 -= updateDeltaTime;
					tdata.updateCount++;
				}
				if (reset)
				{
					if (!tdata.IsPhysicsUpdate())
					{
						tdata.updateCount = Mathf.Max(tdata.updateCount, 1);
					}
					tdata.oldTime = tdata.time;
				}
				tdata.updateCount = math.min(tdata.updateCount, maxUpdateCount);
				tdata.nowTime = num3;
				tdata.startTime = tdata.time - num3 - updateDeltaTime * (float)math.max(tdata.updateCount - 1, 0);
				if (num < 0.99f || unityTimeScale < 0.99f)
				{
					tdata.SetFlag(2u, sw: true);
				}
				else
				{
					tdata.SetFlag(2u, sw: false);
				}
			}

			private void Wind(ref TeamData tdata, float3 pos, int teamId)
			{
				WindInfo value = new WindInfo
				{
					windDataIndexList = -1
				};
				if (windCount > 0 && tdata.forceWindInfluence >= 0.01f)
				{
					float num = float.MaxValue;
					int num2 = 0;
					int num3 = 0;
					for (int i = 0; i < this.windData.Length; i++)
					{
						PhysicsManagerWindData.WindData windData = this.windData[i];
						if (!windData.IsActive())
						{
							continue;
						}
						bool flag = windData.IsFlag(2u);
						if (flag && num3 >= 3)
						{
							continue;
						}
						float3 float5 = bonePosList[windData.transformIndex];
						quaternion q = boneRotList[windData.transformIndex];
						float3 float6 = pos - float5;
						float3 x = math.mul(math.inverse(q), float6);
						float num4 = math.length(float6);
						float3 areaSize = windData.areaSize;
						PhysicsManagerWindData.ShapeType shapeType = windData.shapeType;
						if (shapeType != PhysicsManagerWindData.ShapeType.Box)
						{
							if (shapeType != PhysicsManagerWindData.ShapeType.Sphere || math.length(float6) > windData.areaSize.x)
							{
								continue;
							}
						}
						else
						{
							float3 float7 = math.abs(x);
							if (float7.x > areaSize.x || float7.y > areaSize.y || float7.z > areaSize.z)
							{
								continue;
							}
						}
						if (!flag && windData.areaVolume > num)
						{
							continue;
						}
						PhysicsManagerWindData.DirectionType directionType = windData.directionType;
						float3 float8;
						if (directionType != PhysicsManagerWindData.DirectionType.OneDirection)
						{
							if (directionType != PhysicsManagerWindData.DirectionType.Radial || num4 < 1E-06f)
							{
								continue;
							}
							float8 = math.normalize(float6);
						}
						else
						{
							float8 = math.mul(q, windData.direction);
						}
						float num5 = windData.main;
						if (windData.windType == PhysicsManagerWindData.WindType.Area && windData.directionType == PhysicsManagerWindData.DirectionType.Radial && windData.areaLength > 0.01f)
						{
							float t = math.saturate(num4 / windData.areaLength);
							float num6 = windData.attenuation.Evaluate(t);
							num5 *= num6;
						}
						if (!(num5 < 0.01f))
						{
							int index = (flag ? (1 + num3) : 0);
							value.windDataIndexList[index] = i;
							value.windDirectionList[index] = float8;
							value.windMainList[index] = num5;
							if (flag)
							{
								num3++;
								continue;
							}
							num2 = 1;
							num = windData.areaVolume;
						}
					}
					value.windCount = num2 + num3;
				}
				teamWindInfoList[teamId] = value;
				tdata.SetFlag(1048576u, value.windCount > 0);
			}
		}

		[BurstCompile]
		private struct PostProcessTeamDataJob : IJobParallelFor
		{
			public int fixedUpdateCount;

			public NativeArray<TeamData> teamData;

			public NativeArray<WorldInfluence> teamWorldInfluenceList;

			public void Execute(int index)
			{
				TeamData value = teamData[index];
				if (value.IsActive())
				{
					WorldInfluence value2 = teamWorldInfluenceList[index];
					value2.oldPosition = value2.nowPosition;
					value2.oldRotation = value2.nowRotation;
					if (value.IsRunning())
					{
						value.impactForce = 0;
						value.forceMode = ForceMode.None;
						value.oldTime = value.time;
						value.SetFlag(131072u, sw: false);
						value.SetFlag(524288u, sw: false);
						value.calcCount++;
					}
					teamData[index] = value;
					teamWorldInfluenceList[index] = value2;
				}
			}
		}

		public const uint Flag_Enable = 1u;

		public const uint Flag_Interpolate = 2u;

		public const uint Flag_FixedNonRotation = 4u;

		public const uint Flag_AnimatedPose = 8u;

		public const uint Flag_IgnoreClampPositionVelocity = 16u;

		public const uint Flag_Collision = 32u;

		public const uint Flag_AfterCollision = 64u;

		public const uint Flag_UpdatePhysics = 128u;

		public const uint Flag_Pause = 256u;

		public const uint Flag_Reset_WorldInfluence = 65536u;

		public const uint Flag_Reset_Position = 131072u;

		public const uint Flag_Reset_Keep = 524288u;

		public const uint Flag_Wind = 1048576u;

		public FixedNativeList<TeamData> teamDataList;

		public FixedNativeList<CurveParam> teamMassList;

		public FixedNativeList<CurveParam> teamGravityList;

		public FixedNativeList<CurveParam> teamDragList;

		public FixedNativeList<CurveParam> teamMaxVelocityList;

		public FixedNativeList<CurveParam> teamDepthInfluenceList;

		public FixedNativeList<WorldInfluence> teamWorldInfluenceList;

		public FixedNativeList<WindInfo> teamWindInfoList;

		public FixedMultiNativeList<int> colliderList;

		public FixedMultiNativeList<int> skinningBoneList;

		private Dictionary<int, PhysicsTeam> teamComponentDict = new Dictionary<int, PhysicsTeam>();

		private int activeTeamCount;

		private int normalUpdateCount;

		private int physicsUpdateCount;

		public int TeamCount => teamDataList.Count - 1;

		public int TeamLength => teamDataList.Length;

		public int ActiveTeamCount => activeTeamCount;

		public int ColliderCount
		{
			get
			{
				if (colliderList == null)
				{
					return 0;
				}
				return colliderList.Count;
			}
		}

		public int NormalUpdateCount => normalUpdateCount;

		public int PhysicsUpdateCount => physicsUpdateCount;

		public int PauseCount
		{
			get
			{
				int num = 0;
				for (int i = 0; i < teamDataList.Length; i++)
				{
					TeamData teamData = teamDataList[i];
					if (teamData.IsActive() && teamData.IsPause())
					{
						num++;
					}
				}
				return num;
			}
		}

		public override void Create()
		{
			teamDataList = new FixedNativeList<TeamData>();
			teamMassList = new FixedNativeList<CurveParam>();
			teamGravityList = new FixedNativeList<CurveParam>();
			teamDragList = new FixedNativeList<CurveParam>();
			teamMaxVelocityList = new FixedNativeList<CurveParam>();
			teamDepthInfluenceList = new FixedNativeList<CurveParam>();
			teamWorldInfluenceList = new FixedNativeList<WorldInfluence>();
			teamWindInfoList = new FixedNativeList<WindInfo>();
			colliderList = new FixedMultiNativeList<int>();
			skinningBoneList = new FixedMultiNativeList<int>();
			CreateTeam(null, 1u);
		}

		public override void Dispose()
		{
			if (teamDataList != null)
			{
				skinningBoneList.Dispose();
				colliderList.Dispose();
				teamMassList.Dispose();
				teamGravityList.Dispose();
				teamDragList.Dispose();
				teamMaxVelocityList.Dispose();
				teamDepthInfluenceList.Dispose();
				teamWorldInfluenceList.Dispose();
				teamWindInfoList.Dispose();
				teamDataList.Dispose();
				teamComponentDict.Clear();
			}
		}

		public int CreateTeam(PhysicsTeam team, uint flag)
		{
			TeamData element = default;
			flag |= 0x10000;
			if (team != null && team.UpdateMode == PhysicsTeam.TeamUpdateMode.UnityPhysics)
			{
				flag |= 0x80;
			}
			element.flag = flag;
			element.dynamicFriction = 0f;
			element.boneIndex = ((!(team != null)) ? (-1) : 0);
			element.initScale = 0;
			element.scaleDirection = 1;
			element.scaleRatio = 1f;
			element.quaternionScale = 1;
			element.timeScale = 1f;
			element.blendRatio = 1f;
			element.forceMassInfluence = 1f;
			element.forceWindInfluence = 1f;
			element.forceWindRandomScale = 0f;
			element.gravityDirection = new float3(0f, 1f, 0f);
			element.restoreDistanceGroupIndex = -1;
			element.triangleBendGroupIndex = -1;
			element.clampDistanceGroupIndex = -1;
			element.clampDistance2GroupIndex = -1;
			element.clampPositionGroupIndex = -1;
			element.clampRotationGroupIndex = -1;
			element.restoreRotationGroupIndex = -1;
			element.adjustRotationGroupIndex = -1;
			element.springGroupIndex = -1;
			element.volumeGroupIndex = -1;
			element.airLineGroupIndex = -1;
			element.lineWorkerGroupIndex = -1;
			element.triangleWorkerGroupIndex = -1;
			element.selfCollisionGroupIndex = -1;
			element.edgeCollisionGroupIndex = -1;
			element.penetrationGroupIndex = -1;
			element.baseSkinningGroupIndex = -1;
			element.twistGroupIndex = -1;
			element.compositeRotationGroupIndex = -1;
			int num = teamDataList.Add(element);
			teamMassList.Add(new CurveParam(1f));
			teamGravityList.Add(default);
			teamDragList.Add(default);
			teamMaxVelocityList.Add(default);
			teamDepthInfluenceList.Add(default);
			WorldInfluence element2 = default;
			if (team == null)
			{
				element2.moveInfluence = new CurveParam(1f);
				element2.rotInfluence = new CurveParam(1f);
				element2.maxMoveSpeed = 10000f;
				element2.maxRotationSpeed = 10000f;
			}
			teamWorldInfluenceList.Add(element2);
			teamWindInfoList.Add(default);
			teamComponentDict.Add(num, team);
			return num;
		}

		public void RemoveTeam(int teamId)
		{
			if (teamId >= 0)
			{
				teamDataList.Remove(teamId);
				teamMassList.Remove(teamId);
				teamGravityList.Remove(teamId);
				teamDragList.Remove(teamId);
				teamMaxVelocityList.Remove(teamId);
				teamDepthInfluenceList.Remove(teamId);
				teamWorldInfluenceList.Remove(teamId);
				teamWindInfoList.Remove(teamId);
				teamComponentDict.Remove(teamId);
			}
		}

		public void SetEnable(int teamId, bool sw)
		{
			if (teamId >= 0)
			{
				uint flag = 196609u;
				SetFlag(teamId, flag, sw);
			}
		}

		public bool IsValid(int teamId)
		{
			return teamId >= 0;
		}

		public bool IsValidData(int teamId)
		{
			if (teamId >= 0)
			{
				return teamComponentDict.ContainsKey(teamId);
			}
			return false;
		}

		public bool IsActive(int teamId)
		{
			if (teamId >= 0)
			{
				return teamDataList[teamId].IsActive();
			}
			return false;
		}

		public void SetFlag(int teamId, uint flag, bool sw)
		{
			if (teamId >= 0)
			{
				TeamData value = teamDataList[teamId];
				bool num = value.IsActive();
				value.SetFlag(flag, sw);
				bool flag2 = value.IsActive();
				if (num != flag2)
				{
					activeTeamCount += (flag2 ? 1 : (-1));
				}
				teamDataList[teamId] = value;
			}
		}

		public bool IsFlag(int teamId, uint flag)
		{
			if (teamId < 0)
			{
				return false;
			}
			return teamDataList[teamId].IsFlag(flag);
		}

		public void SetParticleChunk(int teamId, ChunkData chunk)
		{
			TeamData value = teamDataList[teamId];
			value.particleChunk = chunk;
			teamDataList[teamId] = value;
		}

		public void SetFriction(int teamId, float dynamicFriction, float staticFriction)
		{
			TeamData value = teamDataList[teamId];
			value.dynamicFriction = dynamicFriction;
			value.staticFriction = staticFriction;
			teamDataList[teamId] = value;
		}

		public void SetMass(int teamId, BezierParam mass)
		{
			teamMassList[teamId] = new CurveParam(mass);
		}

		public void SetGravity(int teamId, BezierParam gravity)
		{
			teamGravityList[teamId] = new CurveParam(gravity);
		}

		public void SetGravityDirection(int teamId, float3 dir)
		{
			TeamData value = teamDataList[teamId];
			if (math.lengthsq(dir) >= 1E-06f)
			{
				dir = math.normalize(dir);
			}
			value.gravityDirection = dir;
			teamDataList[teamId] = value;
		}

		public void SetDrag(int teamId, BezierParam drag)
		{
			teamDragList[teamId] = new CurveParam(drag);
		}

		public void SetMaxVelocity(int teamId, BezierParam maxVelocity)
		{
			teamMaxVelocityList[teamId] = new CurveParam(maxVelocity);
		}

		public void SetExternalForce(int teamId, float massInfluence, float windInfluence, float windRandomScale, float windSynchronization)
		{
			TeamData value = teamDataList[teamId];
			value.forceMassInfluence = massInfluence;
			value.forceWindInfluence = windInfluence;
			value.forceWindRandomScale = windRandomScale;
			value.forceWindSynchronization = windSynchronization;
			teamDataList[teamId] = value;
		}

		public void SetDepthInfluence(int teamId, BezierParam depthInfluence)
		{
			teamDepthInfluenceList[teamId] = new CurveParam(depthInfluence);
		}

		public void SetWorldInfluence(int teamId, float maxSpeed, float maxRotatinSpeed, BezierParam moveInfluence, BezierParam rotInfluence, bool resetTeleport, float teleportDistance, float teleportRotation, float resetStabilizationTime, ClothParams.TeleportMode teleportMode, bool useClampRotation, BezierParam clampRotation)
		{
			WorldInfluence value = teamWorldInfluenceList[teamId];
			value.maxMoveSpeed = maxSpeed;
			value.maxRotationSpeed = maxRotatinSpeed;
			value.moveInfluence = new CurveParam(moveInfluence);
			value.rotInfluence = new CurveParam(rotInfluence);
			value.resetTeleport = (resetTeleport ? 1 : 0);
			value.teleportDistance = teleportDistance;
			value.teleportRotation = teleportRotation;
			value.stabilizationTime = resetStabilizationTime;
			value.teleportMode = teleportMode;
			value.clampRotationLimit = CalcClampRotationLimit(useClampRotation, clampRotation);
			teamWorldInfluenceList[teamId] = value;
		}

		private float CalcClampRotationLimit(bool useClampRotation, BezierParam clampRotation)
		{
			return math.pow(math.saturate((useClampRotation ? clampRotation.Evaluate(0.5f) : 180f) / 90f), 0.5f);
		}

		public void SetWorldInfluence(int teamId, float maxSpeed, float maxRotationSpeed, BezierParam moveInfluence, BezierParam rotInfluence)
		{
			WorldInfluence value = teamWorldInfluenceList[teamId];
			value.maxMoveSpeed = maxSpeed;
			value.maxRotationSpeed = maxRotationSpeed;
			value.moveInfluence = new CurveParam(moveInfluence);
			value.rotInfluence = new CurveParam(rotInfluence);
			teamWorldInfluenceList[teamId] = value;
		}

		public void SetAfterTeleport(int teamId, bool resetTeleport, float teleportDistance, float teleportRotation, ClothParams.TeleportMode teleportMode)
		{
			WorldInfluence value = teamWorldInfluenceList[teamId];
			value.resetTeleport = (resetTeleport ? 1 : 0);
			value.teleportDistance = teleportDistance;
			value.teleportRotation = teleportRotation;
			value.teleportMode = teleportMode;
			teamWorldInfluenceList[teamId] = value;
		}

		public void SetStabilizationTime(int teamId, float resetStabilizationTime)
		{
			WorldInfluence value = teamWorldInfluenceList[teamId];
			value.stabilizationTime = resetStabilizationTime;
			teamWorldInfluenceList[teamId] = value;
		}

		public void ResetWorldInfluenceTarget(int teamId, Transform target)
		{
			float3 float5 = target.position;
			quaternion quaternion2 = target.rotation;
			WorldInfluence value = teamWorldInfluenceList[teamId];
			value.nowPosition = float5;
			value.oldPosition = float5;
			value.nowRotation = quaternion2;
			value.oldRotation = quaternion2;
			teamWorldInfluenceList[teamId] = value;
		}

		public void SetClampRotation(int teamId, bool useClampRotation, BezierParam clampRotation)
		{
			WorldInfluence value = teamWorldInfluenceList[teamId];
			value.clampRotationLimit = CalcClampRotationLimit(useClampRotation, clampRotation);
			teamWorldInfluenceList[teamId] = value;
		}

		public void SetSelfCollisionRange(int teamId, float range)
		{
			TeamData value = teamDataList[teamId];
			value.selfCollisionRange = range;
			teamDataList[teamId] = value;
		}

		public void SetBoneIndex(int teamId, int boneIndex, Vector3 initScale)
		{
			TeamData value = teamDataList[teamId];
			value.boneIndex = boneIndex;
			value.initScale = initScale;
			teamDataList[teamId] = value;
		}

		internal void AddColliderParticle(int teamId, int particleIndex)
		{
			TeamData value = teamDataList[teamId];
			ChunkData chunk = value.colliderChunk;
			if (!chunk.IsValid())
			{
				chunk = colliderList.AddChunk(4);
			}
			chunk = colliderList.AddData(chunk, particleIndex);
			value.colliderChunk = chunk;
			teamDataList[teamId] = value;
		}

		internal void RemoveColliderParticle(int teamId, int particleIndex)
		{
			TeamData value = teamDataList[teamId];
			ChunkData colliderChunk = value.colliderChunk;
			if (colliderChunk.IsValid())
			{
				colliderChunk = colliderList.RemoveData(colliderChunk, particleIndex);
				value.colliderChunk = colliderChunk;
				teamDataList[teamId] = value;
			}
		}

		internal void RemoveCollider(int teamId, ColliderComponent collider)
		{
			if (!(collider == null) && teamComponentDict.ContainsKey(teamId))
			{
				teamComponentDict[teamId].TeamData.RemoveCollider(collider);
			}
		}

		public void ResetFuturePredictionCollidere(int teamId)
		{
			ChunkData colliderChunk = teamDataList[teamId].colliderChunk;
			if (colliderChunk.IsValid())
			{
				colliderList.Process(colliderChunk, (int pindex) =>
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Particle.ResetFuturePredictionTransform(pindex);
				});
			}
		}

		public void AddSkinningBoneIndex(int teamId, List<Transform> boneList)
		{
			if (boneList.Count == 0)
			{
				return;
			}
			TeamData value = teamDataList[teamId];
			ChunkData chunkData = value.skinningBoneChunk;
			if (!chunkData.IsValid())
			{
				chunkData = skinningBoneList.AddChunk(boneList.Count);
			}
			foreach (Transform bone in boneList)
			{
				if ((bool)bone)
				{
					int data = base.Bone.AddBone(bone);
					chunkData = skinningBoneList.AddData(chunkData, data);
				}
			}
			value.skinningBoneChunk = chunkData;
			teamDataList[teamId] = value;
		}

		public void RemoveSkinningBoneIndex(int teamId)
		{
			TeamData value = teamDataList[teamId];
			ChunkData skinningBoneChunk = value.skinningBoneChunk;
			if (skinningBoneChunk.IsValid())
			{
				int num = 0;
				int num2 = skinningBoneChunk.startIndex;
				while (num < skinningBoneChunk.dataLength)
				{
					int boneIndex = skinningBoneList[num2];
					base.Bone.RemoveBone(boneIndex);
					num++;
					num2++;
				}
				skinningBoneList.RemoveChunk(skinningBoneChunk);
				value.skinningBoneChunk = default;
				teamDataList[teamId] = value;
			}
		}

		public void SetTimeScale(int teamId, float timeScale)
		{
			TeamData value = teamDataList[teamId];
			value.timeScale = Mathf.Clamp01(timeScale);
			teamDataList[teamId] = value;
		}

		public float GetTimeScale(int teamId)
		{
			return teamDataList[teamId].timeScale;
		}

		public void SetBlendRatio(int teamId, float blendRatio)
		{
			TeamData value = teamDataList[teamId];
			value.blendRatio = Mathf.Clamp01(blendRatio);
			teamDataList[teamId] = value;
		}

		public float GetBlendRatio(int teamId)
		{
			return teamDataList[teamId].blendRatio;
		}

		public void SetImpactForce(int teamId, float3 force, ForceMode mode)
		{
			TeamData value = teamDataList[teamId];
			value.impactForce = force;
			value.forceMode = mode;
			teamDataList[teamId] = value;
		}

		public void ResetStabilizationTime(int teamId, float resetStabilizationTime = -1f)
		{
			TeamData value = teamDataList[teamId];
			value.velocityWeight = 0f;
			if (resetStabilizationTime >= 0f)
			{
				value.velocityRecoverySpeed = resetStabilizationTime;
			}
			else
			{
				value.velocityRecoverySpeed = teamWorldInfluenceList[teamId].stabilizationTime;
			}
			teamDataList[teamId] = value;
		}

		public void SetUpdateMode(int teamId, PhysicsTeam.TeamUpdateMode updateMode)
		{
			TeamData value = teamDataList[teamId];
			switch (updateMode)
			{
			case PhysicsTeam.TeamUpdateMode.Normal:
				value.SetFlag(128u, sw: false);
				break;
			case PhysicsTeam.TeamUpdateMode.UnityPhysics:
				value.SetFlag(128u, sw: true);
				break;
			}
			teamDataList[teamId] = value;
		}

		public void ChangeUseUnityPhysics(int teamId, bool sw)
		{
			TeamData teamData = teamDataList[teamId];
			if (teamData.boneIndex >= 0)
			{
				base.Bone.ChangeUnityPhysicsCount(teamData.boneIndex, sw);
			}
			if (teamComponentDict[teamId].GetComponentType() != ComponentType.MeshCloth)
			{
				ChunkData particleChunk = teamData.particleChunk;
				for (int i = 0; i < particleChunk.dataLength; i++)
				{
					int pindex = particleChunk.startIndex + i;
					ChangeParticleUseUnityPhysics(pindex, sw);
				}
			}
			ChunkData colliderChunk = teamData.colliderChunk;
			for (int j = 0; j < colliderChunk.useLength; j++)
			{
				int pindex2 = colliderList[colliderChunk.startIndex + j];
				ChangeParticleUseUnityPhysics(pindex2, sw);
			}
		}

		private void ChangeParticleUseUnityPhysics(int pindex, bool unityPhysics)
		{
			PhysicsManagerParticleData.ParticleFlag value = base.Particle.flagList[pindex];
			if (value.IsReadTransform())
			{
				value.SetFlag(524288u, unityPhysics);
				base.Particle.flagList[pindex] = value;
				int num = base.Particle.transformIndexList[pindex];
				if (num >= 0)
				{
					base.Bone.ChangeUnityPhysicsCount(num, unityPhysics);
				}
			}
		}

		internal void ChangeBoneFlag(int teamId, PhysicsTeam.TeamCullingMode cullingMode, bool isCalculation)
		{
			TeamData teamData = teamDataList[teamId];
			NativeArray<byte> nativeArray = base.Bone.boneFlagList.ToJobArray();
			NativeArray<byte> nativeArray2 = base.Bone.boneFlagList.ToJobArray(1);
			bool flag = base.UpdateTime.IsDelay && nativeArray2.IsCreated && nativeArray2.Length == nativeArray.Length;
			byte b = 0;
			switch (cullingMode)
			{
			case PhysicsTeam.TeamCullingMode.Off:
				b |= 0x10;
				b |= 0x20;
				flag = false;
				break;
			case PhysicsTeam.TeamCullingMode.Reset:
				b |= 0x10;
				if (isCalculation)
				{
					b |= 0x20;
				}
				flag = false;
				break;
			case PhysicsTeam.TeamCullingMode.Pause:
				if (isCalculation)
				{
					b |= 0x10;
					b |= 0x20;
				}
				if (teamData.calcCount < 4)
				{
					flag = false;
				}
				break;
			}
			ChunkData particleChunk = teamData.particleChunk;
			int num = 0;
			int num2 = particleChunk.startIndex;
			while (num < particleChunk.dataLength)
			{
				int num3 = base.Particle.transformIndexList[num2];
				if (num3 >= 0)
				{
					byte b2 = nativeArray[num3];
					b2 &= 0xF;
					b2 = (nativeArray[num3] = (byte)(b2 | b));
					if (flag)
					{
						nativeArray2[num3] = b2;
					}
				}
				num++;
				num2++;
			}
		}

		internal void EarlyUpdateTeamAlways()
		{
			foreach (PhysicsTeam value in teamComponentDict.Values)
			{
				if (value != null && value.isActiveAndEnabled && value.CullingMode != PhysicsTeam.TeamCullingMode.Off)
				{
					ComponentType componentType = value.GetComponentType();
					if ((uint)(componentType - 1000) <= 1u)
					{
						value.UpdateCullingMode(value);
					}
				}
			}
		}

		internal void PreUpdateTeamAlways()
		{
			normalUpdateCount = 0;
			physicsUpdateCount = 0;
			if (!manager.IsActive)
			{
				return;
			}
			Transform transform = ((Camera.main != null) ? Camera.main.transform : manager.transform);
			foreach (PhysicsTeam value2 in teamComponentDict.Values)
			{
				BaseCloth baseCloth = value2 as BaseCloth;
				if (baseCloth == null)
				{
					continue;
				}
				float distanceBlendRatio = 1f;
				if (baseCloth.Params.UseDistanceDisable)
				{
					Transform transform2 = baseCloth.Params.DisableReferenceObject;
					if (transform2 == null)
					{
						transform2 = transform;
					}
					float value = Vector3.Distance(value2.transform.position, transform2.position);
					float disableDistance = baseCloth.Params.DisableDistance;
					float b = Mathf.Max(disableDistance - (baseCloth.Params.DisableFadeDistance + 1E-06f), 0f);
					distanceBlendRatio = Mathf.InverseLerp(disableDistance, b, value);
				}
				baseCloth.Setup.DistanceBlendRatio = distanceBlendRatio;
				baseCloth.UpdateBlend();
				if (baseCloth.Status.IsActive)
				{
					switch (baseCloth.UpdateMode)
					{
					case PhysicsTeam.TeamUpdateMode.Normal:
						normalUpdateCount++;
						break;
					case PhysicsTeam.TeamUpdateMode.UnityPhysics:
						physicsUpdateCount++;
						break;
					}
				}
			}
		}

		internal int CalcMaxUpdateCount(int ups, float deltaTime, float physicsDeltaTime, float updateDeltaTime)
		{
			bool flag = manager.UpdateTime.GetUpdateMode() == UpdateTimeManager.UpdateMode.OncePerFrame;
			float globalTimeScale = manager.GetGlobalTimeScale();
			int a = 0;
			foreach (KeyValuePair<int, PhysicsTeam> item in teamComponentDict)
			{
				if (item.Value == null)
				{
					continue;
				}
				int key = item.Key;
				if (key > 0)
				{
					TeamData teamData = teamDataList[key];
					bool flag2 = teamData.IsPhysicsUpdate();
					int num = 0;
					if (flag && !flag2)
					{
						num = 1;
					}
					else
					{
						float num2 = teamData.timeScale * globalTimeScale;
						num2 = (teamData.IsPause() ? 0f : num2);
						float num3 = (flag2 ? physicsDeltaTime : deltaTime) * num2;
						num = (int)((teamData.nowTime + num3) / updateDeltaTime);
					}
					if (teamData.IsReset() && !flag2)
					{
						num = Mathf.Max(num, 1);
					}
					a = Mathf.Max(a, num);
				}
			}
			return Mathf.Min(a, 4);
		}

		internal void PreUpdateTeamData(float deltaTime, float physicsDeltaTime, float updateDeltaTime, int ups, int maxUpdateCount)
		{
			bool isUnscaledUpdate = manager.UpdateTime.IsUnscaledUpdate;
			float globalTimeScale = manager.GetGlobalTimeScale();
			if (!isUnscaledUpdate)
			{
				deltaTime = updateDeltaTime;
			}
			PreProcessTeamDataJob jobData = new PreProcessTeamDataJob
			{
				deltaTime = deltaTime,
				physicsDeltaTime = physicsDeltaTime,
				updateDeltaTime = updateDeltaTime,
				globalTimeScale = globalTimeScale,
				maxUpdateCount = maxUpdateCount,
				unityTimeScale = Time.timeScale,
				elapsedTime = Time.time,
				teamData = teamDataList.ToJobArray(),
				teamWorldInfluenceList = teamWorldInfluenceList.ToJobArray(),
				teamWindInfoList = teamWindInfoList.ToJobArray(),
				bonePosList = base.Bone.bonePosList.ToJobArray(),
				boneRotList = base.Bone.boneRotList.ToJobArray(),
				boneSclList = base.Bone.boneSclList.ToJobArray(),
				windCount = base.Wind.windDataList.Count,
				windData = base.Wind.windDataList.ToJobArray()
			};
			base.Compute.MasterJob = jobData.Schedule(teamDataList.Length, 2, base.Compute.MasterJob);
		}

		internal void PostUpdateTeamData()
		{
			PostProcessTeamDataJob jobData = new PostProcessTeamDataJob
			{
				fixedUpdateCount = base.UpdateTime.FixedUpdateCount,
				teamData = teamDataList.ToJobArray(),
				teamWorldInfluenceList = teamWorldInfluenceList.ToJobArray()
			};
			base.Compute.MasterJob = jobData.Schedule(teamDataList.Length, 8, base.Compute.MasterJob);
		}
	}
}
