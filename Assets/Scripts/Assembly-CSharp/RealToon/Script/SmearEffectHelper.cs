using System.Collections.Generic;
using UnityEngine;

namespace RealToon.Script
{
	[ExecuteAlways]
	[AddComponentMenu("RealToon/Tools/Smear Effect - Helper")]
	public class SmearEffectHelper : MonoBehaviour
	{
		private Queue<Vector3> recentPositions = new Queue<Vector3>();

		[HideInInspector]
		[SerializeField]
		private Transform[] SubTran;

		[HideInInspector]
		[SerializeField]
		private Material[] Mat;

		[HideInInspector]
		[SerializeField]
		private Transform[] attac;

		[Header("Note: Smear Effect feature will be automatically enable\nOn the materials of the object/model that uses RealToon Shader.")]
		[Space(25f)]
		[SerializeField]
		[Tooltip("An object to control the smear effect.")]
		public Transform SmearController;

		[Space(10f)]
		[SerializeField]
		[Tooltip("How long the distorted line trails stays on the previous position.")]
		private int Delay = 15;

		[SerializeField]
		[Tooltip("How large/small the trailing noise.")]
		private float NoiseSize = 100f;

		[SerializeField]
		[Tooltip("How tall/short the trailing noise.")]
		private float TrailSize = 1.5f;

		[Space(10f)]
		[SerializeField]
		[Tooltip("Pause the current smear effect.")]
		private bool PauseSmear;

		private int coun_obj_wi_ralsha;

		private int coun_obj_mat;

		private int coun_obj_mat_arr;

		[HideInInspector]
		[SerializeField]
		private bool checkstart = true;

		private string RT_Sha_Nam_URP = "Universal Render Pipeline/RealToon/Version 5/Default/Default";

		private string RT_Sha_Nam_HDRP = "HDRP/RealToon/Version 5/Default";

		private void Start()
		{
			if (checkstart)
			{
				InitStart();
				checkstart = false;
			}
		}

		private void LateUpdate()
		{
			if (!(SmearController != null) || PauseSmear || Mat == null)
			{
				return;
			}
			Material[] mat = Mat;
			foreach (Material material in mat)
			{
				if (material != null)
				{
					material.SetVector("_ObjPosi", SmearController.position);
					recentPositions.Enqueue(SmearController.position);
					if (recentPositions.Count > Delay)
					{
						material.SetVector("_PrevPosition", recentPositions.Dequeue());
					}
					Set_Shad_Prop(material);
				}
			}
		}

		private void Reset()
		{
			if (Mat == null)
			{
				return;
			}
			Material[] mat = Mat;
			foreach (Material material in mat)
			{
				if (material != null)
				{
					material.SetVector("_ObjPosi", new Vector4(0f, 0f, 0f, 0f));
					material.SetVector("_PrevPosition", new Vector4(0f, 0f, 0f, 0f));
				}
			}
			recentPositions.Dequeue();
			recentPositions.Clear();
			checkstart = true;
			coun_obj_wi_ralsha = 0;
			coun_obj_mat = 0;
			coun_obj_mat_arr = 0;
			Res_Shad_Prop();
			InitStart();
			checkstart = false;
		}

		private void OnDisable()
		{
			recentPositions.Dequeue();
			Material[] mat = Mat;
			foreach (Material material in mat)
			{
				if (material != null)
				{
					material.SetVector("_ObjPosi", new Vector4(0f, 0f, 0f, 0f));
					material.SetVector("_PrevPosition", new Vector4(0f, 0f, 0f, 0f));
				}
			}
		}

		private void InitStart()
		{
			if (attac == null || attac.Length == 0)
			{
				attac = base.gameObject.GetComponentsInChildren<Transform>();
			}
			if (SmearController == null)
			{
				SmearController = base.gameObject.transform;
			}
			int num = 0;
			Transform[] array = attac;
			foreach (Transform transform in array)
			{
				if ((bool)transform.GetComponent<SkinnedMeshRenderer>() && transform.GetComponent<SkinnedMeshRenderer>().sharedMaterial != null && (transform.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_URP || transform.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_HDRP))
				{
					coun_obj_wi_ralsha++;
					coun_obj_mat += transform.GetComponent<SkinnedMeshRenderer>().sharedMaterials.Length;
				}
				if ((bool)transform.GetComponent<MeshRenderer>() && transform.GetComponent<MeshRenderer>().sharedMaterial != null && (transform.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_URP || transform.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_HDRP))
				{
					coun_obj_wi_ralsha++;
					coun_obj_mat += transform.GetComponent<MeshRenderer>().sharedMaterials.Length;
				}
			}
			SubTran = new Transform[coun_obj_wi_ralsha];
			array = attac;
			foreach (Transform transform2 in array)
			{
				if ((bool)transform2.GetComponent<SkinnedMeshRenderer>() && transform2.GetComponent<SkinnedMeshRenderer>().sharedMaterial != null && (transform2.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_URP || transform2.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_HDRP))
				{
					SubTran[num] = transform2;
					num++;
				}
				if ((bool)transform2.GetComponent<MeshRenderer>() && transform2.GetComponent<MeshRenderer>().sharedMaterial != null && (transform2.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_URP || transform2.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_HDRP))
				{
					SubTran[num] = transform2;
					num++;
				}
			}
			Mat = new Material[coun_obj_mat];
			array = SubTran;
			foreach (Transform transform3 in array)
			{
				if ((bool)transform3.GetComponent<SkinnedMeshRenderer>() && transform3.GetComponent<SkinnedMeshRenderer>().sharedMaterial != null && (transform3.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_URP || transform3.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_HDRP))
				{
					for (int j = 0; j < transform3.GetComponent<SkinnedMeshRenderer>().sharedMaterials.Length; j++)
					{
						Mat[coun_obj_mat_arr] = transform3.GetComponent<SkinnedMeshRenderer>().sharedMaterials[j];
						coun_obj_mat_arr++;
					}
				}
				if ((bool)transform3.GetComponent<MeshRenderer>() && transform3.GetComponent<MeshRenderer>().sharedMaterial != null && (transform3.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_URP || transform3.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_HDRP))
				{
					for (int k = 0; k < transform3.GetComponent<MeshRenderer>().sharedMaterials.Length; k++)
					{
						Mat[coun_obj_mat_arr] = transform3.GetComponent<MeshRenderer>().sharedMaterials[k];
						coun_obj_mat_arr++;
					}
				}
			}
			Material[] mat = Mat;
			foreach (Material material in mat)
			{
				if (material != null)
				{
					Set_Shad_Prop(material);
				}
			}
		}

		private void Set_Shad_Prop(Material Mat)
		{
			if (Mat.IsKeywordEnabled("N_F_SE_ON"))
			{
				Mat.SetFloat("_NoiseSize", NoiseSize);
				Mat.SetFloat("_TrailSize", TrailSize);
			}
			else if (!Mat.IsKeywordEnabled("N_F_SE_ON"))
			{
				Mat.EnableKeyword("N_F_SE_ON");
				Mat.SetInt("_N_F_SE", 1);
			}
		}

		private void Res_Shad_Prop()
		{
			NoiseSize = 100f;
			TrailSize = 1.5f;
			Delay = 15;
		}
	}
}
