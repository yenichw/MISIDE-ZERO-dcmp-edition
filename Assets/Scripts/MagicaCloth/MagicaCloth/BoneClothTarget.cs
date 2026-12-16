using System;
using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	[Serializable]
	public class BoneClothTarget : IDataHash, IBoneReplace
	{
		public enum ConnectionMode
		{
			Line = 0,
			MeshAutomatic = 1,
			MeshSequentialLoop = 2,
			MeshSequentialNoLoop = 3
		}

		[SerializeField]
		private List<Transform> rootList = new List<Transform>();

		[SerializeField]
		private ConnectionMode connection;

		[SerializeField]
		[Range(10f, 90f)]
		private float sameSurfaceAngle = 80f;

		private int[] parentIndexList;

		public int RootCount => rootList.Count;

		public ConnectionMode Connection => connection;

		public float SameSurfaceAngle => sameSurfaceAngle;

		public bool IsMeshConnection
		{
			get
			{
				if (connection != ConnectionMode.MeshAutomatic && connection != ConnectionMode.MeshSequentialLoop)
				{
					return connection == ConnectionMode.MeshSequentialNoLoop;
				}
				return true;
			}
		}

		public int GetDataHash()
		{
			return 0 + rootList.GetDataHash();
		}

		public Transform GetRoot(int index)
		{
			if (index < rootList.Count)
			{
				return rootList[index];
			}
			return null;
		}

		public int GetRootIndex(Transform root)
		{
			return rootList.IndexOf(root);
		}

		public void AddParentTransform()
		{
			if (rootList.Count <= 0)
			{
				return;
			}
			HashSet<Transform> hashSet = new HashSet<Transform>();
			foreach (Transform root in rootList)
			{
				if ((bool)root && (bool)root.parent)
				{
					hashSet.Add(root.parent);
				}
			}
			parentIndexList = new int[hashSet.Count];
			int num = 0;
			foreach (Transform item in hashSet)
			{
				int num2 = -1;
				if ((bool)item)
				{
					num2 = CreateSingleton<MagicaPhysicsManager>.Instance.Bone.AddBone(item);
				}
				parentIndexList[num] = num2;
				num++;
			}
		}

		public void RemoveParentTransform()
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance() && parentIndexList != null && parentIndexList.Length != 0)
			{
				for (int i = 0; i < parentIndexList.Length; i++)
				{
					int num = parentIndexList[i];
					if (num >= 0)
					{
						CreateSingleton<MagicaPhysicsManager>.Instance.Bone.RemoveBone(num);
					}
				}
			}
			parentIndexList = null;
		}

		public void ResetFuturePredictionParentTransform()
		{
			if (parentIndexList == null || parentIndexList.Length == 0)
			{
				return;
			}
			for (int i = 0; i < parentIndexList.Length; i++)
			{
				int num = parentIndexList[i];
				if (num >= 0)
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Bone.ResetFuturePrediction(num);
				}
			}
		}

		public void ChangeUnityPhysicsCount(bool sw)
		{
			if (parentIndexList == null || parentIndexList.Length == 0)
			{
				return;
			}
			for (int i = 0; i < parentIndexList.Length; i++)
			{
				int num = parentIndexList[i];
				if (num >= 0)
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Bone.ChangeUnityPhysicsCount(num, sw);
				}
			}
		}

		public void ReplaceBone<T>(Dictionary<T, Transform> boneReplaceDict) where T : class
		{
			for (int i = 0; i < rootList.Count; i++)
			{
				rootList[i] = MeshUtility.GetReplaceBone(rootList[i], boneReplaceDict);
			}
		}

		public HashSet<Transform> GetUsedBones()
		{
			return new HashSet<Transform>(rootList);
		}
	}
}
