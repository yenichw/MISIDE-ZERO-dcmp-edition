using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.LowLevel;

namespace MagicaCloth
{
	[HelpURL("https://magicasoft.jp/magica-cloth-physics-manager/")]
	public class MagicaPhysicsManager : CreateSingleton<MagicaPhysicsManager>
	{
		[SerializeField]
		private UpdateTimeManager updateTime = new UpdateTimeManager();

		private PhysicsManagerParticleData particle = new PhysicsManagerParticleData();

		private PhysicsManagerBoneData bone = new PhysicsManagerBoneData();

		private PhysicsManagerMeshData mesh = new PhysicsManagerMeshData();

		private PhysicsManagerTeamData team = new PhysicsManagerTeamData();

		private PhysicsManagerWindData wind = new PhysicsManagerWindData();

		private PhysicsManagerComponent component = new PhysicsManagerComponent();

		private PhysicsManagerCompute compute = new PhysicsManagerCompute();

		public PhysicsManagerPreUpdateEvent OnPreUpdate = new PhysicsManagerPreUpdateEvent();

		public PhysicsManagerPostUpdateEvent OnPostUpdate = new PhysicsManagerPostUpdateEvent();

		private bool useDelay;

		private bool updatePlayerLoop;

		private bool isActive = true;

		public UpdateTimeManager.UpdateCount UpdatePerSeccond
		{
			get
			{
				return (UpdateTimeManager.UpdateCount)UpdateTime.UpdatePerSecond;
			}
			set
			{
				UpdateTime.SetUpdatePerSecond(value);
			}
		}

		public UpdateTimeManager.UpdateMode UpdateMode
		{
			get
			{
				return UpdateTime.GetUpdateMode();
			}
			set
			{
				UpdateTime.SetUpdateMode(value);
			}
		}

		public float FuturePredictionRate
		{
			get
			{
				return UpdateTime.FuturePredictionRate;
			}
			set
			{
				UpdateTime.FuturePredictionRate = value;
			}
		}

		public UpdateTimeManager UpdateTime => updateTime;

		public PhysicsManagerParticleData Particle
		{
			get
			{
				particle.SetParent(this);
				return particle;
			}
		}

		public PhysicsManagerBoneData Bone
		{
			get
			{
				bone.SetParent(this);
				return bone;
			}
		}

		public PhysicsManagerMeshData Mesh
		{
			get
			{
				mesh.SetParent(this);
				return mesh;
			}
		}

		public PhysicsManagerTeamData Team
		{
			get
			{
				team.SetParent(this);
				return team;
			}
		}

		public PhysicsManagerWindData Wind
		{
			get
			{
				wind.SetParent(this);
				return wind;
			}
		}

		public PhysicsManagerComponent Component
		{
			get
			{
				component.SetParent(this);
				return component;
			}
		}

		public PhysicsManagerCompute Compute
		{
			get
			{
				compute.SetParent(this);
				return compute;
			}
		}

		public bool IsDelay => useDelay;

		public bool IsActive
		{
			get
			{
				return isActive;
			}
			set
			{
				base.enabled = value;
			}
		}

		public void SetGlobalTimeScale(float timeScale)
		{
			UpdateTime.TimeScale = Mathf.Clamp01(timeScale);
		}

		public float GetGlobalTimeScale()
		{
			return UpdateTime.TimeScale;
		}

		protected override void Awake()
		{
			base.Awake();
		}

		protected override void InitSingleton()
		{
			Component.Create();
			Particle.Create();
			Bone.Create();
			Mesh.Create();
			Team.Create();
			Wind.Create();
			Compute.Create();
		}

		protected override void DuplicateDetection(MagicaPhysicsManager duplicate)
		{
			UpdateMode = duplicate.UpdateMode;
			UpdatePerSeccond = duplicate.UpdatePerSeccond;
			FuturePredictionRate = duplicate.FuturePredictionRate;
		}

		protected void OnEnable()
		{
			if (!isActive)
			{
				isActive = true;
				Component.UpdateComponentStatus();
			}
		}

		protected void OnDisable()
		{
			if (isActive)
			{
				isActive = false;
				Component.UpdateComponentStatus();
			}
		}

		private void Update()
		{
			if (!updatePlayerLoop)
			{
				InitCustomGameLoop();
				updatePlayerLoop = true;
			}
		}

		private void FixedUpdate()
		{
			if (isActive)
			{
				UpdateTime.AddFixedUpdateCount();
			}
		}

		protected override void OnDestroy()
		{
			Compute.Dispose();
			Wind.Dispose();
			Team.Dispose();
			Mesh.Dispose();
			Bone.Dispose();
			Particle.Dispose();
			Component.Dispose();
			base.OnDestroy();
		}

		private void AfterEarlyUpdate()
		{
			Team.EarlyUpdateTeamAlways();
		}

		private void AfterFixedUpdate()
		{
			if (Team.ActiveTeamCount > 0 && Team.PhysicsUpdateCount > 0)
			{
				Compute.InitJob();
				Compute.UpdateRestoreBone(PhysicsTeam.TeamUpdateMode.UnityPhysics);
				Compute.CompleteJob();
			}
		}

		private void AfterUpdate()
		{
			if (Team.ActiveTeamCount > 0 && Team.NormalUpdateCount > 0)
			{
				Compute.InitJob();
				Compute.UpdateRestoreBone(PhysicsTeam.TeamUpdateMode.Normal);
				Compute.CompleteJob();
			}
		}

		private void BeforeLateUpdate()
		{
			if (updateTime.GetUpdateLocation() == UpdateTimeManager.UpdateLocation.BeforeLateUpdate)
			{
				DefaultUpdate();
			}
		}

		private void AfterLateUpdate()
		{
			if (updateTime.GetUpdateLocation() == UpdateTimeManager.UpdateLocation.AfterLateUpdate)
			{
				DefaultUpdate();
			}
		}

		private void DefaultUpdate()
		{
			if (useDelay != UpdateTime.IsDelay)
			{
				if (!useDelay)
				{
					Compute.UpdateSwapBuffer();
					Compute.UpdateSyncBuffer();
				}
				useDelay = UpdateTime.IsDelay;
			}
			Component.DataUpdateParticleComponent();
			if (!useDelay)
			{
				OnPreUpdate.Invoke();
				Compute.UpdateTeamAlways();
				Compute.InitJob();
				Compute.UpdateReadBone();
				Compute.UpdateStartSimulation(updateTime);
				Compute.UpdateWriteBone();
				Compute.MeshCalculation();
				Compute.UpdateCompleteSimulation();
				Compute.NormalWritingMesh();
				OnPostUpdate.Invoke();
			}
		}

		private void PostLateUpdate()
		{
			if (useDelay)
			{
				OnPreUpdate.Invoke();
				Compute.UpdateTeamAlways();
				Compute.InitJob();
				Compute.UpdateReadWriteBone();
				Compute.UpdateStartSimulation(updateTime);
				Compute.ScheduleJob();
				Compute.MeshCalculation();
				Compute.NormalWritingMesh();
			}
		}

		private void AfterRendering()
		{
			if (useDelay)
			{
				Compute.UpdateCompleteSimulation();
				Compute.UpdateSwapBuffer();
				Compute.UpdateSyncBuffer();
				OnPostUpdate.Invoke();
			}
			UpdateTime.ResetFixedUpdateCount();
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Init()
		{
			CreateSingleton<MagicaPhysicsManager>.InitMember();
		}

		[RuntimeInitializeOnLoadMethod]
		public static void InitCustomGameLoop()
		{
			PlayerLoopSystem playerLoop = PlayerLoop.GetCurrentPlayerLoop();
			if (!CheckRegist(ref playerLoop))
			{
				SetCustomGameLoop(ref playerLoop);
				PlayerLoop.SetPlayerLoop(playerLoop);
			}
		}

		public static void SetCustomGameLoop(ref PlayerLoopSystem playerLoop)
		{
			PlayerLoopSystem item = new PlayerLoopSystem
			{
				type = typeof(MagicaPhysicsManager),
				updateDelegate = () =>
				{
					if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
					{
						CreateSingleton<MagicaPhysicsManager>.Instance.AfterEarlyUpdate();
					}
				}
			};
			PlayerLoopSystem item2 = new PlayerLoopSystem
			{
				type = typeof(MagicaPhysicsManager),
				updateDelegate = () =>
				{
					if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
					{
						CreateSingleton<MagicaPhysicsManager>.Instance.AfterFixedUpdate();
					}
				}
			};
			PlayerLoopSystem item3 = new PlayerLoopSystem
			{
				type = typeof(MagicaPhysicsManager),
				updateDelegate = () =>
				{
					if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
					{
						CreateSingleton<MagicaPhysicsManager>.Instance.AfterUpdate();
					}
				}
			};
			PlayerLoopSystem item4 = new PlayerLoopSystem
			{
				type = typeof(MagicaPhysicsManager),
				updateDelegate = () =>
				{
					if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
					{
						CreateSingleton<MagicaPhysicsManager>.Instance.BeforeLateUpdate();
					}
				}
			};
			PlayerLoopSystem item5 = new PlayerLoopSystem
			{
				type = typeof(MagicaPhysicsManager),
				updateDelegate = () =>
				{
					if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
					{
						CreateSingleton<MagicaPhysicsManager>.Instance.AfterLateUpdate();
					}
				}
			};
			PlayerLoopSystem item6 = new PlayerLoopSystem
			{
				type = typeof(MagicaPhysicsManager),
				updateDelegate = () =>
				{
					if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
					{
						CreateSingleton<MagicaPhysicsManager>.Instance.PostLateUpdate();
					}
				}
			};
			PlayerLoopSystem item7 = new PlayerLoopSystem
			{
				type = typeof(MagicaPhysicsManager),
				updateDelegate = () =>
				{
					if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
					{
						CreateSingleton<MagicaPhysicsManager>.Instance.AfterRendering();
					}
				}
			};
			int num = 0;
			int num2 = 0;
			num = Array.FindIndex(playerLoop.subSystemList, (PlayerLoopSystem s) => s.type.Name == "EarlyUpdate");
			PlayerLoopSystem playerLoopSystem = playerLoop.subSystemList[num];
			List<PlayerLoopSystem> list = new List<PlayerLoopSystem>(playerLoopSystem.subSystemList);
			list.Add(item);
			playerLoopSystem.subSystemList = list.ToArray();
			playerLoop.subSystemList[num] = playerLoopSystem;
			num = Array.FindIndex(playerLoop.subSystemList, (PlayerLoopSystem s) => s.type.Name == "FixedUpdate");
			PlayerLoopSystem playerLoopSystem2 = playerLoop.subSystemList[num];
			List<PlayerLoopSystem> list2 = new List<PlayerLoopSystem>(playerLoopSystem2.subSystemList);
			num2 = list2.FindIndex((PlayerLoopSystem h) => h.type.Name.Contains("ScriptRunBehaviourFixedUpdate"));
			list2.Insert(num2 + 1, item2);
			playerLoopSystem2.subSystemList = list2.ToArray();
			playerLoop.subSystemList[num] = playerLoopSystem2;
			num = Array.FindIndex(playerLoop.subSystemList, (PlayerLoopSystem s) => s.type.Name == "Update");
			PlayerLoopSystem playerLoopSystem3 = playerLoop.subSystemList[num];
			List<PlayerLoopSystem> list3 = new List<PlayerLoopSystem>(playerLoopSystem3.subSystemList);
			num2 = list3.FindIndex((PlayerLoopSystem h) => h.type.Name.Contains("ScriptRunDelayedDynamicFrameRate"));
			list3.Insert(num2 + 1, item3);
			playerLoopSystem3.subSystemList = list3.ToArray();
			playerLoop.subSystemList[num] = playerLoopSystem3;
			num = Array.FindIndex(playerLoop.subSystemList, (PlayerLoopSystem s) => s.type.Name == "PreLateUpdate");
			PlayerLoopSystem playerLoopSystem4 = playerLoop.subSystemList[num];
			List<PlayerLoopSystem> list4 = new List<PlayerLoopSystem>(playerLoopSystem4.subSystemList);
			num2 = list4.FindIndex((PlayerLoopSystem h) => h.type.Name.Contains("ScriptRunBehaviourLateUpdate"));
			list4.Insert(num2, item4);
			list4.Insert(num2 + 2, item5);
			playerLoopSystem4.subSystemList = list4.ToArray();
			playerLoop.subSystemList[num] = playerLoopSystem4;
			num = Array.FindIndex(playerLoop.subSystemList, (PlayerLoopSystem s) => s.type.Name == "PostLateUpdate");
			PlayerLoopSystem playerLoopSystem5 = playerLoop.subSystemList[num];
			List<PlayerLoopSystem> list5 = new List<PlayerLoopSystem>(playerLoopSystem5.subSystemList);
			num2 = list5.FindIndex((PlayerLoopSystem h) => h.type.Name.Contains("ScriptRunDelayedDynamicFrameRate"));
			list5.Insert(num2 + 1, item6);
			playerLoopSystem5.subSystemList = list5.ToArray();
			playerLoop.subSystemList[num] = playerLoopSystem5;
			num = Array.FindIndex(playerLoop.subSystemList, (PlayerLoopSystem s) => s.type.Name == "PostLateUpdate");
			PlayerLoopSystem playerLoopSystem6 = playerLoop.subSystemList[num];
			List<PlayerLoopSystem> list6 = new List<PlayerLoopSystem>(playerLoopSystem6.subSystemList);
			num2 = list6.FindIndex((PlayerLoopSystem h) => h.type.Name.Contains("FinishFrameRendering"));
			list6.Insert(num2 + 1, item7);
			playerLoopSystem6.subSystemList = list6.ToArray();
			playerLoop.subSystemList[num] = playerLoopSystem6;
		}

		private static bool CheckRegist(ref PlayerLoopSystem playerLoop)
		{
			Type t = typeof(MagicaPhysicsManager);
			PlayerLoopSystem[] subSystemList = playerLoop.subSystemList;
			for (int i = 0; i < subSystemList.Length; i++)
			{
				PlayerLoopSystem playerLoopSystem = subSystemList[i];
				if (playerLoopSystem.subSystemList != null && playerLoopSystem.subSystemList.Any((PlayerLoopSystem x) => x.type == t))
				{
					return true;
				}
			}
			return false;
		}
	}
}
