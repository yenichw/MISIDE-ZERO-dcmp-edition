using System;
using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	public abstract class CoreComponent : BaseComponent, IShareDataObject, IDataVerify, IEditorMesh, IEditorCloth, IDataHash, IBoneReplace
	{
		[SerializeField]
		protected int dataHash;

		[SerializeField]
		protected int dataVersion;

		protected RuntimeStatus status = new RuntimeStatus();

		private int useUnityPhysicsCount;

		private bool nowUseUnityPhysics;

		protected int calculateValue = -1;

		public RuntimeStatus Status => status;

		public bool IsVisible { get; protected set; }

		public bool IsCalculate => calculateValue == 1;

		public int SaveDataHash => dataHash;

		public int SaveDataVersion => dataVersion;

		public Dictionary<string, Transform> GetUsedComponentBones()
		{
			Dictionary<string, Transform> dictionary = new Dictionary<string, Transform>();
			foreach (Transform usedBone in GetUsedBones())
			{
				if (!usedBone)
				{
					continue;
				}
				if (dictionary.ContainsKey(usedBone.name))
				{
					if (dictionary[usedBone.name] != usedBone)
					{
						Debug.LogWarning("The bone name is duplicated!:" + usedBone.name);
					}
				}
				else
				{
					dictionary.Add(usedBone.name, usedBone);
				}
			}
			return dictionary;
		}

		public List<string> GetUsedComponentBoneNames()
		{
			return new List<string>(GetUsedComponentBones().Keys);
		}

		public void ReplaceComponentBone(Dictionary<Transform, Transform> boneReplaceDict)
		{
			ChangeAvatar(boneReplaceDict);
		}

		public void ReplaceComponentBone(Dictionary<string, Transform> boneReplaceDict)
		{
			ChangeAvatar(boneReplaceDict);
		}

		public abstract int GetDataHash();

		protected virtual void Start()
		{
			Init();
		}

		public virtual void OnEnable()
		{
			status.SetEnable(sw: true);
			status.UpdateStatus();
		}

		public virtual void OnDisable()
		{
			status.SetEnable(sw: false);
			status.UpdateStatus();
		}

		protected virtual void OnDestroy()
		{
			if (!Status.IsDispose)
			{
				status.SetDispose();
				OnDispose();
				if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Component.RemoveComponent(this);
				}
			}
		}

		public void Init()
		{
			status.UpdateStatusAction = OnUpdateStatus;
			status.DisconnectedAction = OnDisconnectedStatus;
			status.OwnerFunc = () => this;
			if (status.IsInitComplete || status.IsInitStart)
			{
				return;
			}
			status.SetInitStart();
			CreateSingleton<MagicaPhysicsManager>.Instance.Component.AddComponent(this);
			if (VerifyData() != Define.Error.None)
			{
				status.SetInitError();
				return;
			}
			OnInit();
			if (!status.IsInitError)
			{
				status.SetInitComplete();
				status.UpdateStatus();
			}
		}

		protected abstract void OnInit();

		protected abstract void OnDispose();

		protected abstract void OnUpdate();

		protected abstract void OnActive();

		protected abstract void OnInactive();

		protected virtual void OnUpdateStatus()
		{
			if (status.IsActive)
			{
				OnActive();
				ActiveUseUnityPhysics();
				UpdateCullingMode(this);
			}
			else
			{
				InactiveUseUnityPhysics();
				calculateValue = 0;
				OnInactive();
			}
		}

		protected virtual void OnDisconnectedStatus()
		{
			OnDestroy();
		}

		public void SetUseUnityPhysics(bool sw)
		{
			useUnityPhysicsCount += (sw ? 1 : (-1));
			if (Status.IsActive && IsUseUnityPhysics() != nowUseUnityPhysics)
			{
				nowUseUnityPhysics = IsUseUnityPhysics();
				ChangeUseUnityPhysics(nowUseUnityPhysics);
			}
		}

		private void ActiveUseUnityPhysics()
		{
			if (!nowUseUnityPhysics && useUnityPhysicsCount > 0)
			{
				nowUseUnityPhysics = true;
				ChangeUseUnityPhysics(nowUseUnityPhysics);
			}
		}

		private void InactiveUseUnityPhysics()
		{
			if (nowUseUnityPhysics)
			{
				nowUseUnityPhysics = false;
				ChangeUseUnityPhysics(nowUseUnityPhysics);
			}
		}

		protected virtual void ChangeUseUnityPhysics(bool sw)
		{
		}

		protected bool IsUseUnityPhysics()
		{
			return useUnityPhysicsCount > 0;
		}

		public virtual List<ShareDataObject> GetAllShareDataObject()
		{
			return new List<ShareDataObject>();
		}

		public abstract ShareDataObject DuplicateShareDataObject(ShareDataObject source);

		protected void SetUserEnable(bool sw)
		{
			if (status.SetUserEnable(sw))
			{
				status.UpdateStatus();
			}
		}

		internal virtual void UpdateCullingMode(CoreComponent Caller)
		{
		}

		protected virtual void OnChangeCalculation()
		{
		}

		public abstract int GetVersion();

		public abstract int GetErrorVersion();

		public virtual Define.Error VerifyData()
		{
			if (dataVersion == 0)
			{
				return Define.Error.EmptyData;
			}
			if (dataHash == 0)
			{
				return Define.Error.InvalidDataHash;
			}
			if (dataVersion > 0 && GetErrorVersion() > 0 && dataVersion <= GetErrorVersion())
			{
				return Define.Error.TooOldDataVersion;
			}
			if (dataVersion > GetVersion())
			{
				return Define.Error.HigherDataVersion;
			}
			return Define.Error.None;
		}

		public Define.Error VerifyDataVersion()
		{
			if (dataVersion == 0)
			{
				return Define.Error.None;
			}
			if (dataVersion != GetVersion())
			{
				return Define.Error.OldDataVersion;
			}
			return Define.Error.None;
		}

		public bool IsOldDataVertion()
		{
			return dataVersion != GetVersion();
		}

		public virtual void CreateVerifyData()
		{
			dataHash = GetDataHash();
			dataVersion = GetVersion();
		}

		public virtual string GetInformation()
		{
			return "No information.";
		}

		public virtual bool UpgradeFormat()
		{
			return false;
		}

		public void ChangeAvatar<T>(Dictionary<T, Transform> boneReplaceDict) where T : class
		{
			bool isActive = status.IsActive;
			if (isActive)
			{
				status.SetEnable(sw: false);
				status.UpdateStatus();
			}
			ReplaceBone(boneReplaceDict);
			if (isActive)
			{
				status.SetEnable(sw: true);
				status.UpdateStatus();
			}
		}

		public virtual void ReplaceBone<T>(Dictionary<T, Transform> boneReplaceDict) where T : class
		{
		}

		public virtual HashSet<Transform> GetUsedBones()
		{
			return new HashSet<Transform> { base.transform };
		}

		public virtual int GetEditorPositionNormalTangent(out List<Vector3> wposList, out List<Vector3> wnorList, out List<Vector3> wtanList)
		{
			throw new NotImplementedException();
		}

		public virtual List<int> GetEditorTriangleList()
		{
			throw new NotImplementedException();
		}

		public virtual List<int> GetEditorLineList()
		{
			throw new NotImplementedException();
		}

		public virtual List<int> GetSelectionList()
		{
			return null;
		}

		public virtual List<int> GetUseList()
		{
			return null;
		}
	}
}
