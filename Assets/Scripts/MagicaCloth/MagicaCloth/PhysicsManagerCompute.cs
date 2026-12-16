using System.Collections.Generic;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine.Profiling;

namespace MagicaCloth
{
	public class PhysicsManagerCompute : PhysicsManagerAccess
	{
		[BurstCompile]
		private struct ForceAndVelocityJob : IJobParallelFor
		{
			public float updateDeltaTime;

			public float updatePower;

			public int runCount;

			[ReadOnly]
			public NativeArray<PhysicsManagerTeamData.TeamData> teamDataList;

			[ReadOnly]
			public NativeArray<CurveParam> teamMassList;

			[ReadOnly]
			public NativeArray<CurveParam> teamGravityList;

			[ReadOnly]
			public NativeArray<CurveParam> teamDragList;

			[ReadOnly]
			public NativeArray<CurveParam> teamDepthInfluenceList;

			[ReadOnly]
			public NativeArray<PhysicsManagerTeamData.WindInfo> teamWindInfoList;

			public NativeArray<PhysicsManagerParticleData.ParticleFlag> flagList;

			[ReadOnly]
			public NativeArray<int> teamIdList;

			[ReadOnly]
			public NativeArray<float> depthList;

			[ReadOnly]
			public NativeArray<float3> snapBasePosList;

			[ReadOnly]
			public NativeArray<quaternion> snapBaseRotList;

			[WriteOnly]
			public NativeArray<float3> basePosList;

			[WriteOnly]
			public NativeArray<quaternion> baseRotList;

			[ReadOnly]
			public NativeArray<float3> oldBasePosList;

			[ReadOnly]
			public NativeArray<quaternion> oldBaseRotList;

			public NativeArray<float3> nextPosList;

			public NativeArray<quaternion> nextRotList;

			public NativeArray<float> frictionList;

			[WriteOnly]
			public NativeArray<float3> posList;

			[WriteOnly]
			public NativeArray<quaternion> rotList;

			[ReadOnly]
			public NativeArray<float3> oldPosList;

			[ReadOnly]
			public NativeArray<quaternion> oldRotList;

			[ReadOnly]
			public NativeArray<float3> velocityList;

			[ReadOnly]
			public NativeArray<PhysicsManagerWindData.WindData> windDataList;

			[ReadOnly]
			public NativeArray<float3> bonePosList;

			[ReadOnly]
			public NativeArray<quaternion> boneRotList;

			public void Execute(int index)
			{
				PhysicsManagerParticleData.ParticleFlag particleFlag = flagList[index];
				if (!particleFlag.IsValid())
				{
					return;
				}
				int num = teamIdList[index];
				PhysicsManagerTeamData.TeamData teamData = teamDataList[num];
				if (num != 0 && !teamData.IsUpdate(runCount))
				{
					return;
				}
				float3 float5 = oldPosList[index];
				quaternion quaternion2 = oldRotList[index];
				float3 float6 = float5;
				quaternion quaternion3 = quaternion2;
				float num2 = frictionList[index];
				float3 x = oldBasePosList[index];
				quaternion q = oldBaseRotList[index];
				float3 pos = snapBasePosList[index];
				quaternion q2 = snapBaseRotList[index];
				float num3 = teamData.startTime + updateDeltaTime * (float)runCount;
				float num4 = teamData.startTime - updateDeltaTime;
				float num5 = teamData.time - num4;
				float num6 = ((num5 >= 1E-06f) ? math.saturate((num3 - num4) / num5) : 0f);
				float3 float7 = math.lerp(x, pos, num6);
				quaternion q3 = math.slerp(q, q2, num6);
				q3 = math.normalize(q3);
				basePosList[index] = float7;
				baseRotList[index] = q3;
				if (particleFlag.IsFixed())
				{
					float6 = float7;
					quaternion3 = q3;
					float3 float8 = nextPosList[index];
					quaternion quaternion4 = nextRotList[index];
					if (particleFlag.IsCollider() && num == 0)
					{
						float5 = MathUtility.ClampDistance(float6, float8, 0.2f);
						quaternion2 = MathUtility.ClampAngle(quaternion3, quaternion4, math.radians(10f));
					}
					else
					{
						float5 = float8;
						quaternion2 = quaternion4;
					}
				}
				else
				{
					float t = depthList[index];
					float num7 = teamDragList[num].Evaluate(t);
					float num8 = teamGravityList[num].Evaluate(t);
					float3 gravityDirection = teamData.gravityDirection;
					float num9 = teamMassList[num].Evaluate(t);
					float num10 = teamDepthInfluenceList[num].Evaluate(t);
					float3 float9 = velocityList[index];
					float9 *= teamData.velocityWeight;
					float9 *= math.pow(1f - num7, updatePower);
					float3 float10 = 0;
					float10 += gravityDirection * (num8 * num9);
					float3 float11 = 0;
					switch (teamData.forceMode)
					{
					case PhysicsManagerTeamData.ForceMode.VelocityAdd:
						float11 += teamData.impactForce;
						break;
					case PhysicsManagerTeamData.ForceMode.VelocityAddWithoutMass:
						float11 += teamData.impactForce * num9;
						break;
					case PhysicsManagerTeamData.ForceMode.VelocityChange:
						float11 += teamData.impactForce;
						float9 = 0;
						break;
					case PhysicsManagerTeamData.ForceMode.VelocityChangeWithoutMass:
						float11 += teamData.impactForce * num9;
						float9 = 0;
						break;
					}
					float11 += teamData.externalForce;
					if (teamData.IsFlag(1048576u))
					{
						float11 += Wind(num, in teamData, in pos) * num9;
					}
					float11 *= num10;
					float10 += float11;
					float10 *= teamData.scaleRatio;
					float9 += float10 / num9 * updateDeltaTime;
					float6 = float5 + float9 * updateDeltaTime;
				}
				num2 *= 0.6f;
				frictionList[index] = num2;
				posList[index] = float5;
				rotList[index] = quaternion2;
				nextPosList[index] = float6;
				nextRotList[index] = quaternion3;
			}

			private float3 Wind(int teamId, in PhysicsManagerTeamData.TeamData teamData, in float3 pos)
			{
				PhysicsManagerTeamData.WindInfo windInfo = teamWindInfoList[teamId];
				float num = math.lerp(3f, 0.1f, teamData.forceWindSynchronization);
				float2 noiseBasePos = new float2(pos.x, pos.z) * num;
				float3 float5 = 0;
				for (int i = 0; i < 4; i++)
				{
					int num2 = windInfo.windDataIndexList[i];
					if (num2 >= 0)
					{
						PhysicsManagerWindData.WindData windData = windDataList[num2];
						float3 float6 = PhysicsManagerWindData.CalcWindForce(teamData.time, noiseBasePos, windInfo.windDirectionList[i], windInfo.windMainList[i], windData.turbulence, windData.frequency, teamData.forceWindRandomScale);
						float5 += float6;
					}
				}
				return float5 * teamData.forceWindInfluence;
			}
		}

		[BurstCompile]
		private struct FixPositionJob : IJobParallelFor
		{
			public float updatePower;

			public float updateDeltaTime;

			public int runCount;

			[ReadOnly]
			public NativeArray<PhysicsManagerTeamData.TeamData> teamDataList;

			[ReadOnly]
			public NativeArray<CurveParam> teamMaxVelocityList;

			[ReadOnly]
			public NativeArray<PhysicsManagerParticleData.ParticleFlag> flagList;

			[ReadOnly]
			public NativeArray<int> teamIdList;

			[ReadOnly]
			public NativeArray<float> depthList;

			[ReadOnly]
			public NativeArray<float3> nextPosList;

			[ReadOnly]
			public NativeArray<quaternion> nextRotList;

			[ReadOnly]
			public NativeArray<float> frictionList;

			public NativeArray<float3> velocityList;

			[WriteOnly]
			public NativeArray<quaternion> rotList;

			public NativeArray<float3> oldPosList;

			public NativeArray<quaternion> oldRotList;

			public NativeArray<float3> posList;

			[WriteOnly]
			public NativeArray<float3> localPosList;

			[ReadOnly]
			public NativeArray<float3> collisionNormalList;

			public NativeArray<float> staticFrictionList;

			public void Execute(int index)
			{
				PhysicsManagerParticleData.ParticleFlag particleFlag = flagList[index];
				if (!particleFlag.IsValid())
				{
					return;
				}
				int index2 = teamIdList[index];
				PhysicsManagerTeamData.TeamData teamData = teamDataList[index2];
				if (!teamData.IsUpdate(runCount) || particleFlag.IsFixed())
				{
					return;
				}
				float3 float5 = nextPosList[index];
				quaternion q = nextRotList[index];
				q = math.normalize(q);
				float3 float6 = 0;
				float3 float7 = posList[index];
				float3 float8 = oldPosList[index];
				float num = frictionList[index];
				float3 float9 = collisionNormalList[index];
				bool flag = math.lengthsq(float9) > 1E-06f;
				float num2 = staticFrictionList[index];
				if (flag && num > 0f)
				{
					float3 float10 = float5 - float8;
					float10 -= MathUtility.Project(float10, float9);
					float num3 = math.length(float10) / updateDeltaTime;
					float num4 = teamData.staticFriction * teamData.scaleRatio;
					if (num3 < num4)
					{
						num2 = math.saturate(num2 + 0.02f * updatePower);
					}
					else
					{
						float num5 = math.max((num3 - num4) / 0.2f, 0.05f) * updatePower;
						num2 = math.saturate(num2 - num5);
					}
					float10 *= num2;
					float5 -= float10;
					float7 -= float10;
				}
				else
				{
					num2 = math.saturate(num2 - 0.05f * updatePower);
				}
				staticFrictionList[index] = num2;
				float6 = (float5 - float7) / updateDeltaTime;
				float6 *= teamData.velocityWeight;
				if (((num > 1E-06f) & flag) && math.lengthsq(float6) >= 1E-06f)
				{
					float num6 = math.dot(float9, math.normalize(float6));
					num6 = 0.5f + 0.5f * num6;
					num6 *= num6;
					num6 = 1f - num6;
					float6 -= float6 * (num6 * math.saturate(num * teamData.dynamicFriction * 1.5f));
				}
				float t = depthList[index];
				float num7 = teamMaxVelocityList[index2].Evaluate(t);
				num7 *= teamData.scaleRatio;
				float6 = MathUtility.ClampVector(float6, 0f, num7);
				float3 v = (float5 - float8) / updateDeltaTime;
				v = MathUtility.ClampVector(v, 0f, num7);
				localPosList[index] = v;
				velocityList[index] = float6;
				oldPosList[index] = float5;
				oldRotList[index] = q;
			}
		}

		[BurstCompile]
		private struct PostUpdatePhysicsJob : IJobParallelFor
		{
			public float updateDeltaTime;

			[ReadOnly]
			public NativeArray<PhysicsManagerTeamData.TeamData> teamDataList;

			[ReadOnly]
			public NativeArray<PhysicsManagerParticleData.ParticleFlag> flagList;

			[ReadOnly]
			public NativeArray<int> teamIdList;

			[ReadOnly]
			public NativeArray<float3> snapBasePosList;

			[ReadOnly]
			public NativeArray<quaternion> snapBaseRotList;

			[ReadOnly]
			public NativeArray<float3> basePosList;

			[ReadOnly]
			public NativeArray<quaternion> baseRotList;

			[WriteOnly]
			public NativeArray<float3> oldBasePosList;

			[WriteOnly]
			public NativeArray<quaternion> oldBaseRotList;

			[ReadOnly]
			public NativeArray<float3> velocityList;

			[ReadOnly]
			public NativeArray<float3> localPosList;

			public NativeArray<float3> oldPosList;

			public NativeArray<quaternion> oldRotList;

			[WriteOnly]
			public NativeArray<float3> posList;

			[WriteOnly]
			public NativeArray<quaternion> rotList;

			[ReadOnly]
			public NativeArray<float3> nextPosList;

			[ReadOnly]
			public NativeArray<quaternion> nextRotList;

			public NativeArray<float3> oldSlowPosList;

			public void Execute(int index)
			{
				PhysicsManagerParticleData.ParticleFlag particleFlag = flagList[index];
				if (!particleFlag.IsValid())
				{
					return;
				}
				int index2 = teamIdList[index];
				PhysicsManagerTeamData.TeamData teamData = teamDataList[index2];
				float3 float5 = 0;
				quaternion identity = quaternion.identity;
				float3 float6 = snapBasePosList[index];
				quaternion quaternion2 = snapBaseRotList[index];
				if (!particleFlag.IsFixed())
				{
					float3 float7 = localPosList[index];
					float3 y = oldPosList[index] + float7 * updateDeltaTime;
					float3 float8 = oldSlowPosList[index];
					float addTime = teamData.addTime;
					float num = teamData.time - addTime;
					float num2 = teamData.time + (updateDeltaTime - teamData.nowTime) - num;
					if (addTime > 1E-06f && num2 > 1E-06f)
					{
						float s = teamData.addTime / num2;
						float5 = math.lerp(float8, y, s);
					}
					else
					{
						float5 = float8;
					}
					identity = oldRotList[index];
					identity = math.normalize(identity);
					oldSlowPosList[index] = float5;
				}
				else
				{
					float5 = float6;
					identity = quaternion2;
					if (teamData.IsRunning())
					{
						oldPosList[index] = nextPosList[index];
						oldRotList[index] = nextRotList[index];
					}
				}
				if (teamData.blendRatio < 0.99f)
				{
					float5 = math.lerp(float6, float5, teamData.blendRatio);
					identity = math.slerp(quaternion2, identity, teamData.blendRatio);
					identity = math.normalize(identity);
				}
				posList[index] = float5;
				rotList[index] = identity;
				if (teamData.IsRunning())
				{
					oldBasePosList[index] = basePosList[index];
					oldBaseRotList[index] = baseRotList[index];
				}
			}
		}

		private int solverIteration = 1;

		private List<PhysicsManagerConstraint> constraints = new List<PhysicsManagerConstraint>();

		private List<PhysicsManagerWorker> workers = new List<PhysicsManagerWorker>();

		private JobHandle jobHandle;

		private bool runMasterJob;

		private int swapIndex;

		public ClampPositionConstraint ClampPosition { get; private set; }

		public ClampDistanceConstraint ClampDistance { get; private set; }

		public ClampRotationConstraint ClampRotation { get; private set; }

		public SpringConstraint Spring { get; private set; }

		public RestoreDistanceConstraint RestoreDistance { get; private set; }

		public RestoreRotationConstraint RestoreRotation { get; private set; }

		public TriangleBendConstraint TriangleBend { get; private set; }

		public ColliderCollisionConstraint Collision { get; private set; }

		public PenetrationConstraint Penetration { get; private set; }

		public ColliderExtrusionConstraint ColliderExtrusion { get; private set; }

		public TwistConstraint Twist { get; private set; }

		public CompositeRotationConstraint CompositeRotation { get; private set; }

		public RenderMeshWorker RenderMeshWorker { get; private set; }

		public VirtualMeshWorker VirtualMeshWorker { get; private set; }

		public MeshParticleWorker MeshParticleWorker { get; private set; }

		public SpringMeshWorker SpringMeshWorker { get; private set; }

		public AdjustRotationWorker AdjustRotationWorker { get; private set; }

		public LineWorker LineWorker { get; private set; }

		public TriangleWorker TriangleWorker { get; private set; }

		public BaseSkinningWorker BaseSkinningWorker { get; private set; }

		public CustomSampler SamplerCalcMesh { get; set; }

		public CustomSampler SamplerWriteMesh { get; set; }

		public JobHandle MasterJob
		{
			get
			{
				return jobHandle;
			}
			set
			{
				jobHandle = value;
			}
		}

		public int SwapIndex => swapIndex;

		public override void Create()
		{
			ColliderExtrusion = new ColliderExtrusionConstraint();
			constraints.Add(ColliderExtrusion);
			Penetration = new PenetrationConstraint();
			constraints.Add(Penetration);
			Collision = new ColliderCollisionConstraint();
			constraints.Add(Collision);
			ClampDistance = new ClampDistanceConstraint();
			constraints.Add(ClampDistance);
			Spring = new SpringConstraint();
			constraints.Add(Spring);
			Twist = new TwistConstraint();
			constraints.Add(Twist);
			RestoreDistance = new RestoreDistanceConstraint();
			constraints.Add(RestoreDistance);
			RestoreRotation = new RestoreRotationConstraint();
			constraints.Add(RestoreRotation);
			CompositeRotation = new CompositeRotationConstraint();
			constraints.Add(CompositeRotation);
			TriangleBend = new TriangleBendConstraint();
			constraints.Add(TriangleBend);
			ClampPosition = new ClampPositionConstraint();
			constraints.Add(ClampPosition);
			ClampRotation = new ClampRotationConstraint();
			constraints.Add(ClampRotation);
			foreach (PhysicsManagerConstraint constraint in constraints)
			{
				constraint.Init(manager);
			}
			RenderMeshWorker = new RenderMeshWorker();
			workers.Add(RenderMeshWorker);
			VirtualMeshWorker = new VirtualMeshWorker();
			workers.Add(VirtualMeshWorker);
			MeshParticleWorker = new MeshParticleWorker();
			workers.Add(MeshParticleWorker);
			SpringMeshWorker = new SpringMeshWorker();
			workers.Add(SpringMeshWorker);
			AdjustRotationWorker = new AdjustRotationWorker();
			workers.Add(AdjustRotationWorker);
			LineWorker = new LineWorker();
			workers.Add(LineWorker);
			TriangleWorker = new TriangleWorker();
			workers.Add(TriangleWorker);
			BaseSkinningWorker = new BaseSkinningWorker();
			workers.Add(BaseSkinningWorker);
			foreach (PhysicsManagerWorker worker in workers)
			{
				worker.Init(manager);
			}
			SamplerCalcMesh = CustomSampler.Create("CalcMesh");
			SamplerWriteMesh = CustomSampler.Create("WriteMesh");
		}

		public override void Dispose()
		{
			if (constraints != null)
			{
				foreach (PhysicsManagerConstraint constraint in constraints)
				{
					constraint.Release();
				}
			}
			if (workers == null)
			{
				return;
			}
			foreach (PhysicsManagerWorker worker in workers)
			{
				worker.Release();
			}
		}

		public void RemoveTeam(int teamId)
		{
			if (!CreateSingleton<MagicaPhysicsManager>.Instance.Team.IsValidData(teamId))
			{
				return;
			}
			if (constraints != null)
			{
				foreach (PhysicsManagerConstraint constraint in constraints)
				{
					constraint.RemoveTeam(teamId);
				}
			}
			if (workers == null)
			{
				return;
			}
			foreach (PhysicsManagerWorker worker in workers)
			{
				worker.RemoveGroup(teamId);
			}
		}

		internal void UpdateRestoreBone(PhysicsTeam.TeamUpdateMode updateMode)
		{
			if (base.Team.ActiveTeamCount > 0)
			{
				base.Bone.ResetBoneFromTransform(updateMode == PhysicsTeam.TeamUpdateMode.UnityPhysics);
			}
		}

		internal void UpdateReadBone()
		{
			if (base.Team.ActiveTeamCount > 0)
			{
				base.Bone.ReadBoneFromTransform();
			}
		}

		internal void UpdateTeamAlways()
		{
			base.Team.PreUpdateTeamAlways();
		}

		internal void UpdateStartSimulation(UpdateTimeManager update)
		{
			if (!CreateSingleton<MagicaPhysicsManager>.Instance.IsActive)
			{
				return;
			}
			float deltaTime = update.DeltaTime;
			float physicsDeltaTime = update.PhysicsDeltaTime;
			float updatePower = update.UpdatePower;
			float updateIntervalTime = update.UpdateIntervalTime;
			int updatePerSecond = update.UpdatePerSecond;
			if (base.Team.ActiveTeamCount > 0)
			{
				int num = base.Team.CalcMaxUpdateCount(updatePerSecond, deltaTime, physicsDeltaTime, updateIntervalTime);
				base.Team.PreUpdateTeamData(deltaTime, physicsDeltaTime, updateIntervalTime, updatePerSecond, num);
				WarmupWorker();
				base.Particle.UpdateBoneToParticle();
				MasterJob = VirtualMeshWorker.PreUpdate(MasterJob);
				MasterJob = MeshParticleWorker.PreUpdate(MasterJob);
				MasterJob = BaseSkinningWorker.PreUpdate(MasterJob);
				base.Particle.UpdateResetParticle();
				int i = 0;
				for (int num2 = num; i < num2; i++)
				{
					UpdatePhysics(num, i, updatePower, updateIntervalTime);
				}
				PostUpdatePhysics(updateIntervalTime);
				MasterJob = TriangleWorker.PostUpdate(MasterJob);
				MasterJob = LineWorker.PostUpdate(MasterJob);
				MasterJob = AdjustRotationWorker.PostUpdate(MasterJob);
				base.Particle.UpdateParticleToBone();
				MasterJob = SpringMeshWorker.PostUpdate(MasterJob);
				MasterJob = MeshParticleWorker.PostUpdate(MasterJob);
				MasterJob = VirtualMeshWorker.PostUpdate(MasterJob);
				MasterJob = RenderMeshWorker.PostUpdate(MasterJob);
				base.Bone.ConvertWorldToLocal();
				base.Team.PostUpdateTeamData();
			}
		}

		internal void UpdateCompleteSimulation()
		{
			CompleteJob();
			runMasterJob = true;
		}

		internal void UpdateWriteBone()
		{
			base.Bone.WriteBoneToTransform(manager.IsDelay ? 1 : 0);
		}

		internal void MeshCalculation()
		{
			base.Mesh.ClearWritingList();
			if (base.Mesh.VirtualMeshCount > 0 && runMasterJob)
			{
				base.Mesh.MeshCalculation(manager.IsDelay ? 1 : 0);
			}
		}

		internal void NormalWritingMesh()
		{
			if (base.Mesh.VirtualMeshCount > 0 && runMasterJob)
			{
				base.Mesh.NormalWriting(manager.IsDelay ? 1 : 0);
			}
		}

		internal void UpdateReadWriteBone()
		{
			if (base.Team.ActiveTeamCount > 0)
			{
				base.Bone.ReadBoneFromTransform();
				if (runMasterJob)
				{
					base.Bone.WriteBoneToTransform(manager.IsDelay ? 1 : 0);
				}
			}
		}

		internal void UpdateSyncBuffer()
		{
			base.Bone.writeBoneIndexList.SyncBuffer();
			base.Bone.writeBonePosList.SyncBuffer();
			base.Bone.writeBoneRotList.SyncBuffer();
			base.Bone.boneFlagList.SyncBuffer();
			InitJob();
			base.Bone.CopyBoneBuffer();
			CompleteJob();
		}

		internal void UpdateSwapBuffer()
		{
			base.Mesh.renderPosList.SwapBuffer();
			base.Mesh.renderNormalList.SwapBuffer();
			base.Mesh.renderTangentList.SwapBuffer();
			base.Mesh.renderBoneWeightList.SwapBuffer();
			swapIndex ^= 1;
			base.Mesh.SetDelayedCalculatedFlag();
		}

		public void InitJob()
		{
			jobHandle = default;
		}

		public void ScheduleJob()
		{
			JobHandle.ScheduleBatchedJobs();
		}

		public void CompleteJob()
		{
			jobHandle.Complete();
			jobHandle = default;
		}

		private void UpdatePhysics(int updateCount, int runCount, float updatePower, float updateDeltaTime)
		{
			if (base.Particle.Count == 0)
			{
				return;
			}
			ForceAndVelocityJob jobData = new ForceAndVelocityJob
			{
				updateDeltaTime = updateDeltaTime,
				updatePower = updatePower,
				runCount = runCount,
				teamDataList = base.Team.teamDataList.ToJobArray(),
				teamMassList = base.Team.teamMassList.ToJobArray(),
				teamGravityList = base.Team.teamGravityList.ToJobArray(),
				teamDragList = base.Team.teamDragList.ToJobArray(),
				teamDepthInfluenceList = base.Team.teamDepthInfluenceList.ToJobArray(),
				teamWindInfoList = base.Team.teamWindInfoList.ToJobArray(),
				flagList = base.Particle.flagList.ToJobArray(),
				teamIdList = base.Particle.teamIdList.ToJobArray(),
				depthList = base.Particle.depthList.ToJobArray(),
				snapBasePosList = base.Particle.snapBasePosList.ToJobArray(),
				snapBaseRotList = base.Particle.snapBaseRotList.ToJobArray(),
				basePosList = base.Particle.basePosList.ToJobArray(),
				baseRotList = base.Particle.baseRotList.ToJobArray(),
				oldBasePosList = base.Particle.oldBasePosList.ToJobArray(),
				oldBaseRotList = base.Particle.oldBaseRotList.ToJobArray(),
				nextPosList = base.Particle.InNextPosList.ToJobArray(),
				nextRotList = base.Particle.InNextRotList.ToJobArray(),
				oldPosList = base.Particle.oldPosList.ToJobArray(),
				oldRotList = base.Particle.oldRotList.ToJobArray(),
				frictionList = base.Particle.frictionList.ToJobArray(),
				posList = base.Particle.posList.ToJobArray(),
				rotList = base.Particle.rotList.ToJobArray(),
				velocityList = base.Particle.velocityList.ToJobArray(),
				windDataList = base.Wind.windDataList.ToJobArray(),
				bonePosList = base.Bone.bonePosList.ToJobArray(),
				boneRotList = base.Bone.boneRotList.ToJobArray()
			};
			jobHandle = jobData.Schedule(base.Particle.Length, 64, jobHandle);
			if (constraints != null)
			{
				for (int i = 0; i < solverIteration; i++)
				{
					foreach (PhysicsManagerConstraint constraint in constraints)
					{
						if (constraint != null)
						{
							for (int j = 0; j < constraint.GetIterationCount(); j++)
							{
								jobHandle = constraint.SolverConstraint(runCount, updateDeltaTime, updatePower, j, jobHandle);
							}
						}
					}
				}
			}
			FixPositionJob jobData2 = new FixPositionJob
			{
				updatePower = updatePower,
				updateDeltaTime = updateDeltaTime,
				runCount = runCount,
				teamDataList = base.Team.teamDataList.ToJobArray(),
				teamMaxVelocityList = base.Team.teamMaxVelocityList.ToJobArray(),
				flagList = base.Particle.flagList.ToJobArray(),
				teamIdList = base.Particle.teamIdList.ToJobArray(),
				depthList = base.Particle.depthList.ToJobArray(),
				nextPosList = base.Particle.InNextPosList.ToJobArray(),
				nextRotList = base.Particle.InNextRotList.ToJobArray(),
				oldPosList = base.Particle.oldPosList.ToJobArray(),
				oldRotList = base.Particle.oldRotList.ToJobArray(),
				frictionList = base.Particle.frictionList.ToJobArray(),
				velocityList = base.Particle.velocityList.ToJobArray(),
				rotList = base.Particle.rotList.ToJobArray(),
				posList = base.Particle.posList.ToJobArray(),
				localPosList = base.Particle.localPosList.ToJobArray(),
				collisionNormalList = base.Particle.collisionNormalList.ToJobArray(),
				staticFrictionList = base.Particle.staticFrictionList.ToJobArray()
			};
			jobHandle = jobData2.Schedule(base.Particle.Length, 64, jobHandle);
		}

		private void PostUpdatePhysics(float updateDeltaTime)
		{
			if (base.Particle.Count != 0)
			{
				PostUpdatePhysicsJob jobData = new PostUpdatePhysicsJob
				{
					updateDeltaTime = updateDeltaTime,
					teamDataList = base.Team.teamDataList.ToJobArray(),
					flagList = base.Particle.flagList.ToJobArray(),
					teamIdList = base.Particle.teamIdList.ToJobArray(),
					snapBasePosList = base.Particle.snapBasePosList.ToJobArray(),
					snapBaseRotList = base.Particle.snapBaseRotList.ToJobArray(),
					basePosList = base.Particle.basePosList.ToJobArray(),
					baseRotList = base.Particle.baseRotList.ToJobArray(),
					oldBasePosList = base.Particle.oldBasePosList.ToJobArray(),
					oldBaseRotList = base.Particle.oldBaseRotList.ToJobArray(),
					oldPosList = base.Particle.oldPosList.ToJobArray(),
					oldRotList = base.Particle.oldRotList.ToJobArray(),
					velocityList = base.Particle.velocityList.ToJobArray(),
					localPosList = base.Particle.localPosList.ToJobArray(),
					posList = base.Particle.posList.ToJobArray(),
					rotList = base.Particle.rotList.ToJobArray(),
					nextPosList = base.Particle.InNextPosList.ToJobArray(),
					nextRotList = base.Particle.InNextRotList.ToJobArray(),
					oldSlowPosList = base.Particle.oldSlowPosList.ToJobArray()
				};
				jobHandle = jobData.Schedule(base.Particle.Length, 64, jobHandle);
			}
		}

		private void WarmupWorker()
		{
			if (workers != null && workers.Count != 0)
			{
				for (int i = 0; i < workers.Count; i++)
				{
					workers[i].Warmup();
				}
			}
		}
	}
}
