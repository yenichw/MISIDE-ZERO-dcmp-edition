using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class EmissiveLightObject : MonoBehaviour, ILighting
{
	public bool autoAssign = true;

	public List<MaterialEmissionEntry> emissiveMaterials = new List<MaterialEmissionEntry>();

	[SerializeField]
	private int themeIndex;

	[SerializeField]
	private float lerpTime = 1f;

	private Renderer rend;

	private void Awake()
	{
		rend = GetComponent<Renderer>();
		if (emissiveMaterials.Count != 0 || !autoAssign)
		{
			return;
		}
		Material[] sharedMaterials = rend.sharedMaterials;
		for (int i = 0; i < sharedMaterials.Length; i++)
		{
			if (sharedMaterials[i] != null && sharedMaterials[i].HasProperty("_EmissionColor"))
			{
				emissiveMaterials.Add(new MaterialEmissionEntry
				{
					renderer = rend,
					materialIndex = i,
					themeColorIndex = themeIndex
				});
			}
		}
	}

	public void ApplyColor(Color color, bool lerp, float duration = 1f)
	{
		StopAllCoroutines();
		foreach (MaterialEmissionEntry emissiveMaterial in emissiveMaterials)
		{
			if (emissiveMaterial == null || emissiveMaterial.renderer == null)
			{
				continue;
			}
			Material[] materials = emissiveMaterial.renderer.materials;
			if (emissiveMaterial.materialIndex < 0 || emissiveMaterial.materialIndex >= materials.Length || emissiveMaterial.themeColorIndex < 0)
			{
				continue;
			}
			Material material = materials[emissiveMaterial.materialIndex];
			if (!(material == null) && material.HasProperty("_EmissionColor"))
			{
				material.EnableKeyword("_EMISSION");
				if (lerp && duration > 0f && base.isActiveAndEnabled)
				{
					StartCoroutine(LerpEmission(material, color, duration));
				}
				else
				{
					material.SetColor("_EmissionColor", color);
				}
			}
		}
	}

	private IEnumerator LerpEmission(Material mat, Color target, float time)
	{
		Color start = mat.GetColor("_EmissionColor");
		float t = 0f;
		while (t < time)
		{
			t += Time.deltaTime;
			mat.SetColor("_EmissionColor", Color.Lerp(start, target, t / time));
			yield return null;
		}
		mat.SetColor("_EmissionColor", target);
	}

	private void OnDisable()
	{
		StopAllCoroutines();
	}

	public int GetThemeIndex()
	{
		return themeIndex;
	}

	public LightingObjectType GetObjectType()
	{
		return LightingObjectType.Emissive;
	}
}
