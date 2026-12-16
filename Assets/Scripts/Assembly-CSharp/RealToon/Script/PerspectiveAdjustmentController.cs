using UnityEngine;

namespace RealToon.Script
{
	[ExecuteAlways]
	[AddComponentMenu("RealToon/Tools/Perspective Adjustment - Controller")]
	public class PerspectiveAdjustmentController : MonoBehaviour
	{
		[HideInInspector]
		[SerializeField]
		private Transform[] SubTran;

		[HideInInspector]
		[SerializeField]
		private Material[] Mat;

		[HideInInspector]
		[SerializeField]
		private Transform[] attac;

		[Header("Note: Perspective Adjustment feature will be automatically enable\nOn the materials of the object/model that uses RealToon Shader.")]
		[Header("It is recommend to set the Clipping Planes - Near of the camera\nto 0.01 to prevent slicing when near.")]
		[Space(25f)]
		[SerializeField]
		[Tooltip("This will change the perspective of an object to 2D or 3D or FOV stretch look.\nFor 2d toon/anime look, set it to 0.5 or 0.")]
		public float Perspective = 1f;

		[SerializeField]
		[Tooltip("This will change the clipping on the object.\nChange this if the object is overlapping front or back.")]
		public float Clip;

		[Space(15f)]
		[SerializeField]
		[Tooltip("This will adjust the size of the object when the camera is closer.")]
		public float CloseUpSize;

		[SerializeField]
		[Tooltip("How smooth the transition of the sizing.")]
		public float CloseUpSizeSmoothTransition = 1f;

		[SerializeField]
		[Tooltip("Distance transition from the camera to the object.")]
		public float CloseUpSizeDistance;

		[Space(15f)]
		[SerializeField]
		[Tooltip("Can animate the values/properties or create keyframe.")]
		public bool CanAnimateIt = true;

		private int coun_obj_wi_ralsha;

		private int coun_obj_mat;

		private int coun_obj_mat_arr;

		private string RT_Sha_Nam_URP = "Universal Render Pipeline/RealToon/Version 5/Default/Default";

		private string RT_Sha_Nam_HDRP = "HDRP/RealToon/Version 5/Default";

		private string RT_Sha_Nam_BiRP_DD = "RealToon/Version 5/Default/Default";

		private string RT_Sha_Nam_BiRP_DFT = "RealToon/Version 5/Default/Fade Transparency";

		private string RT_Sha_Nam_BiRP_DR = "RealToon/Version 5/Default/Refraction";

		private string RT_Sha_Nam_BiRP_TDD = "RealToon/Version 5/Tessellation/Default";

		private string RT_Sha_Nam_BiRP_TDFT = "RealToon/Version 5/Tessellation/Fade Transparency";

		private string RT_Sha_Nam_BiRP_TDR = "RealToon/Version 5/Tessellation/Refraction";

		private string RT_Sha_Nam_BiRP_DDL = "RealToon/Version 5/Lite/Default";

		private string RT_Sha_Nam_BiRP_DFTL = "RealToon/Version 5/Lite/Fade Transparency";

		[HideInInspector]
		[SerializeField]
		private bool checkstart = true;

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
			if (Mat == null || !CanAnimateIt)
			{
				return;
			}
			Material[] mat = Mat;
			foreach (Material material in mat)
			{
				if (material != null && (material.shader.name == RT_Sha_Nam_URP || material.shader.name == RT_Sha_Nam_HDRP || material.shader.name == RT_Sha_Nam_BiRP_DD || material.shader.name == RT_Sha_Nam_BiRP_DFT || material.shader.name == RT_Sha_Nam_BiRP_DR || material.shader.name == RT_Sha_Nam_BiRP_TDD || material.shader.name == RT_Sha_Nam_BiRP_TDFT || material.shader.name == RT_Sha_Nam_BiRP_TDR || material.shader.name == RT_Sha_Nam_BiRP_DDL || material.shader.name == RT_Sha_Nam_BiRP_DFTL))
				{
					Set_Shad_Prop(material);
				}
			}
		}

		private void OnValidate()
		{
			if (Mat == null)
			{
				return;
			}
			Material[] mat = Mat;
			foreach (Material material in mat)
			{
				if (material != null && (material.shader.name == RT_Sha_Nam_URP || material.shader.name == RT_Sha_Nam_HDRP || material.shader.name == RT_Sha_Nam_BiRP_DD || material.shader.name == RT_Sha_Nam_BiRP_DFT || material.shader.name == RT_Sha_Nam_BiRP_DR || material.shader.name == RT_Sha_Nam_BiRP_TDD || material.shader.name == RT_Sha_Nam_BiRP_TDFT || material.shader.name == RT_Sha_Nam_BiRP_TDR || material.shader.name == RT_Sha_Nam_BiRP_DDL || material.shader.name == RT_Sha_Nam_BiRP_DFTL))
				{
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
			checkstart = true;
			Res_Shad_Prop();
			Material[] mat = Mat;
			foreach (Material material in mat)
			{
				if (material != null && (material.shader.name == RT_Sha_Nam_URP || material.shader.name == RT_Sha_Nam_HDRP || material.shader.name == RT_Sha_Nam_BiRP_DD || material.shader.name == RT_Sha_Nam_BiRP_DFT || material.shader.name == RT_Sha_Nam_BiRP_DR || material.shader.name == RT_Sha_Nam_BiRP_TDD || material.shader.name == RT_Sha_Nam_BiRP_TDFT || material.shader.name == RT_Sha_Nam_BiRP_TDR || material.shader.name == RT_Sha_Nam_BiRP_DDL || material.shader.name == RT_Sha_Nam_BiRP_DFTL))
				{
					Set_Shad_Prop(material);
				}
			}
			coun_obj_wi_ralsha = 0;
			coun_obj_mat = 0;
			coun_obj_mat_arr = 0;
			InitStart();
		}

		private void InitStart()
		{
			if (attac == null || attac.Length == 0)
			{
				attac = base.gameObject.GetComponentsInChildren<Transform>();
			}
			int num = 0;
			Transform[] array = attac;
			foreach (Transform transform in array)
			{
				Debug.Log("yes");
				if ((bool)transform.GetComponent<SkinnedMeshRenderer>() && transform.GetComponent<SkinnedMeshRenderer>().sharedMaterial != null && (transform.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_URP || transform.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_HDRP || transform.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DD || transform.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DFT || transform.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DR || transform.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_TDD || transform.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_TDFT || transform.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_TDR || transform.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DDL || transform.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DFTL))
				{
					coun_obj_wi_ralsha++;
					coun_obj_mat += transform.GetComponent<SkinnedMeshRenderer>().sharedMaterials.Length;
				}
				if ((bool)transform.GetComponent<MeshRenderer>() && transform.GetComponent<MeshRenderer>().sharedMaterial != null && (transform.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_URP || transform.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_HDRP || transform.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DD || transform.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DFT || transform.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DR || transform.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_TDD || transform.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_TDFT || transform.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_TDR || transform.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DDL || transform.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DFTL))
				{
					coun_obj_wi_ralsha++;
					coun_obj_mat += transform.GetComponent<MeshRenderer>().sharedMaterials.Length;
				}
			}
			SubTran = new Transform[coun_obj_wi_ralsha];
			array = attac;
			foreach (Transform transform2 in array)
			{
				if ((bool)transform2.GetComponent<SkinnedMeshRenderer>() && transform2.GetComponent<SkinnedMeshRenderer>().sharedMaterial != null && (transform2.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_URP || transform2.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_HDRP || transform2.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DD || transform2.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DFT || transform2.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DR || transform2.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_TDD || transform2.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_TDFT || transform2.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_TDR || transform2.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DDL || transform2.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DFTL))
				{
					SubTran[num] = transform2;
					num++;
				}
				if ((bool)transform2.GetComponent<MeshRenderer>() && transform2.GetComponent<MeshRenderer>().sharedMaterial != null && (transform2.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_URP || transform2.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_HDRP || transform2.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DD || transform2.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DFT || transform2.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DR || transform2.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_TDD || transform2.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_TDFT || transform2.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_TDR || transform2.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DDL || transform2.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DFTL))
				{
					SubTran[num] = transform2;
					num++;
				}
			}
			Mat = new Material[coun_obj_mat];
			array = SubTran;
			foreach (Transform transform3 in array)
			{
				if ((bool)transform3.GetComponent<SkinnedMeshRenderer>() && transform3.GetComponent<SkinnedMeshRenderer>().sharedMaterial != null && (transform3.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_URP || transform3.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_HDRP || transform3.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DD || transform3.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DFT || transform3.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DR || transform3.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_TDD || transform3.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_TDFT || transform3.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_TDR || transform3.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DDL || transform3.GetComponent<SkinnedMeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DFTL))
				{
					for (int j = 0; j < transform3.GetComponent<SkinnedMeshRenderer>().sharedMaterials.Length; j++)
					{
						Mat[coun_obj_mat_arr] = transform3.GetComponent<SkinnedMeshRenderer>().sharedMaterials[j];
						coun_obj_mat_arr++;
					}
				}
				if ((bool)transform3.GetComponent<MeshRenderer>() && transform3.GetComponent<MeshRenderer>().sharedMaterial != null && (transform3.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_URP || transform3.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_HDRP || transform3.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DD || transform3.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DFT || transform3.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DR || transform3.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_TDD || transform3.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_TDFT || transform3.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_TDR || transform3.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DDL || transform3.GetComponent<MeshRenderer>().sharedMaterial.shader.name == RT_Sha_Nam_BiRP_DFTL))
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
			if (Mat.IsKeywordEnabled("N_F_PA_ON"))
			{
				Mat.SetFloat("_PresAdju", Perspective);
				Mat.SetFloat("_ClipAdju", Clip);
				Mat.SetFloat("_PASize", CloseUpSize);
				Mat.SetFloat("_PASmooTrans", CloseUpSizeSmoothTransition);
				Mat.SetFloat("_PADist", CloseUpSizeDistance);
			}
			else if (!Mat.IsKeywordEnabled("N_F_PA_ON"))
			{
				Mat.EnableKeyword("N_F_PA_ON");
				Mat.SetInt("_N_F_PA", 1);
			}
		}

		private void Res_Shad_Prop()
		{
			Perspective = 1f;
			Clip = 0f;
			CloseUpSize = 0f;
			CloseUpSizeSmoothTransition = 1f;
			CloseUpSizeDistance = 0f;
		}
	}
}
