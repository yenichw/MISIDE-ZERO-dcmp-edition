using UnityEngine;

namespace RealToon.Script
{
	[ExecuteAlways]
	[AddComponentMenu("RealToon/Tools/ShadowT SDF Mode - Helper")]
	public class ShadowTSDFModeHelper : MonoBehaviour
	{
		[Header("Note: ShadowT feature and SDF Mode will be automatically enable\nWhen you put a material that uses RealToon Shader on the Material slot.")]
		[Space(25f)]
		[Space(10f)]
		[SerializeField]
		[Tooltip("A material that uses 'RealToon - ShadowT' feature and enabled 'SDF Mode'.")]
		public Material Material;

		[SerializeField]
		[Tooltip("An object to follow the position.")]
		public Transform ObjectToFollow;

		[Space(10f)]
		[SerializeField]
		[Tooltip("The amount of light.")]
		private float LightThreshold = 200f;

		[Space(10f)]
		[SerializeField]
		[Tooltip("Invert the Foward/Front position of the object.")]
		private bool ForwardInverted;

		[Tooltip("Invert the Right position of the object.")]
		[SerializeField]
		private bool RightInverted;

		[HideInInspector]
		[SerializeField]
		private bool checkstart = true;

		private string RT_Sha_Nam_URP = "Universal Render Pipeline/RealToon/Version 5/Default/Default";

		private string RT_Sha_Nam_HDRP = "HDRP/RealToon/Version 5/Default";

		private string RT_Sha_Nam_BiRP_DD = "RealToon/Version 5/Default/Default";

		private string RT_Sha_Nam_BiRP_DFT = "RealToon/Version 5/Default/Fade Transparency";

		private string RT_Sha_Nam_BiRP_DR = "RealToon/Version 5/Default/Refraction";

		private string RT_Sha_Nam_BiRP_TDD = "RealToon/Version 5/Tessellation/Default";

		private string RT_Sha_Nam_BiRP_TDFT = "RealToon/Version 5/Tessellation/Fade Transparency";

		private string RT_Sha_Nam_BiRP_TDR = "RealToon/Version 5/Tessellation/Refraction";

		private void LateUpdate()
		{
			if (!(Material == null) && !(ObjectToFollow == null) && (Material.shader.name == RT_Sha_Nam_URP || Material.shader.name == RT_Sha_Nam_HDRP || Material.shader.name == RT_Sha_Nam_BiRP_DD || Material.shader.name == RT_Sha_Nam_BiRP_DFT || Material.shader.name == RT_Sha_Nam_BiRP_DR || Material.shader.name == RT_Sha_Nam_BiRP_TDD || Material.shader.name == RT_Sha_Nam_BiRP_TDFT || Material.shader.name == RT_Sha_Nam_BiRP_TDR))
			{
				Material.SetFloat("_ShadowTLightThreshold", LightThreshold);
				if (!ForwardInverted)
				{
					Material.SetVector("_ObjectForward", ObjectToFollow.transform.forward);
				}
				else
				{
					Material.SetVector("_ObjectForward", -ObjectToFollow.transform.forward);
				}
				if (!RightInverted)
				{
					Material.SetVector("_ObjectRight", ObjectToFollow.transform.right);
				}
				else
				{
					Material.SetVector("_ObjectRight", -ObjectToFollow.transform.right);
				}
			}
		}

		private void OnValidate()
		{
			if (Material == null)
			{
				checkstart = true;
			}
			else if (Material != null && (Material.shader.name == RT_Sha_Nam_URP || Material.shader.name == RT_Sha_Nam_HDRP || Material.shader.name == RT_Sha_Nam_BiRP_DD || Material.shader.name == RT_Sha_Nam_BiRP_DFT || Material.shader.name == RT_Sha_Nam_BiRP_DR || Material.shader.name == RT_Sha_Nam_BiRP_TDD || Material.shader.name == RT_Sha_Nam_BiRP_TDFT || Material.shader.name == RT_Sha_Nam_BiRP_TDR) && checkstart && ((!Material.IsKeywordEnabled("N_F_ST_ON") && !Material.IsKeywordEnabled("N_F_STSDFM_ON")) || (Material.IsKeywordEnabled("N_F_ST_ON") && !Material.IsKeywordEnabled("N_F_STSDFM_ON")) || (!Material.IsKeywordEnabled("N_F_ST_ON") && Material.IsKeywordEnabled("N_F_STSDFM_ON"))))
			{
				Material.EnableKeyword("N_F_ST_ON");
				Material.SetFloat("_N_F_ST", 1f);
				Material.EnableKeyword("N_F_STSDFM_ON");
				Material.SetFloat("_N_F_STSDFM", 1f);
				checkstart = false;
			}
		}

		private void Reset()
		{
			Material = null;
			ObjectToFollow = null;
			checkstart = true;
		}
	}
}
