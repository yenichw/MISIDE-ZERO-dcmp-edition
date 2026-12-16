using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MagicaCloth
{
	public class DressUpControl : MonoBehaviour
	{
		[Serializable]
		public class AvatarPartsGroup
		{
			public string groupName;

			public List<GameObject> partsPrefabList = new List<GameObject>();

			[NonSerialized]
			public int id;

			[NonSerialized]
			public int handle;

			[NonSerialized]
			public int index;
		}

		[SerializeField]
		private GameObject partsItemPrefab;

		[SerializeField]
		private VerticalLayoutGroup verticalLayoutGroup;

		[Space]
		[SerializeField]
		private MagicaAvatar avatar;

		[SerializeField]
		public List<AvatarPartsGroup> avatarPartsGroupList = new List<AvatarPartsGroup>();

		private void Start()
		{
			Init();
		}

		private void Update()
		{
		}

		private void OnDestroy()
		{
			avatar = null;
			partsItemPrefab = null;
			verticalLayoutGroup = null;
		}

		private void Init()
		{
			for (int i = 0; i < avatarPartsGroupList.Count; i++)
			{
				AvatarPartsGroup avatarPartsGroup = avatarPartsGroupList[i];
				avatarPartsGroup.id = i;
				GameObject obj = UnityEngine.Object.Instantiate(partsItemPrefab);
				obj.GetComponent<UIPartsItem>().Init(avatarPartsGroup.groupName, i, (int id, int dir) =>
				{
					ChangeParts(id, dir);
				});
				obj.transform.SetParent(verticalLayoutGroup.transform);
				obj.transform.localScale = Vector3.one;
				ChangeParts(i, 0);
			}
		}

		private void ChangeParts(int id, int dir)
		{
			AvatarPartsGroup avatarPartsGroup = avatarPartsGroupList[id];
			if (avatarPartsGroup.handle != 0)
			{
				avatar.DetachAvatarParts(avatarPartsGroup.handle);
				avatarPartsGroup.handle = 0;
			}
			int num = avatarPartsGroup.index + dir;
			int count = avatarPartsGroup.partsPrefabList.Count;
			if (num < 0)
			{
				num += count;
			}
			else if (num >= count)
			{
				num -= count;
			}
			avatarPartsGroup.index = num;
			avatarPartsGroup.handle = avatar.AttachAvatarParts(avatarPartsGroup.partsPrefabList[num]);
		}

		public void Clear()
		{
			foreach (AvatarPartsGroup avatarPartsGroup in avatarPartsGroupList)
			{
				if (avatarPartsGroup.handle != 0)
				{
					avatar.DetachAvatarParts(avatarPartsGroup.handle);
					avatarPartsGroup.handle = 0;
				}
			}
		}
	}
}
