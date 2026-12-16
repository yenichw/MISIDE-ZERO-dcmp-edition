using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class ExpressionAddonController : MonoBehaviour
{
	public List<ExpressionAddonData> addons;

	[SerializeField]
	private Material baseMaterial;

	private Material overlayMat;

	private float currentAlpha;

	private float targetAlpha;

	private Dictionary<string, ExpressionAddonData> addonMap;

	private void Awake()
	{
		Renderer component = GetComponent<Renderer>();
		if (!baseMaterial)
		{
			baseMaterial = component.material;
		}
		overlayMat = new Material(baseMaterial);
		component.material = overlayMat;
		overlayMat.SetFloat("_Opacity", 0f);
		overlayMat.SetTexture("_MainTex", null);
		addonMap = new Dictionary<string, ExpressionAddonData>();
		foreach (ExpressionAddonData addon in addons)
		{
			addonMap[addon.expressionName] = addon;
		}
	}

	public void ApplyAddon(string expressionName)
	{
		if (addonMap.TryGetValue(expressionName, out var value))
		{
			overlayMat.SetTexture("_MainTex", value.overlayTexture);
			targetAlpha = value.targetAlpha;
			StartCoroutine(LerpOverlay(value.fadeSpeed));
		}
		else
		{
			ClearAddon();
		}
	}

	private IEnumerator LerpOverlay(float speed)
	{
		while (!Mathf.Approximately(currentAlpha, targetAlpha))
		{
			currentAlpha = Mathf.Lerp(currentAlpha, targetAlpha, Time.deltaTime * speed);
			overlayMat.SetFloat("_Opacity", currentAlpha);
			yield return null;
		}
		if (targetAlpha == 0f)
		{
			overlayMat.SetFloat("_Opacity", 0f);
		}
	}

	public void ClearAddon()
	{
		targetAlpha = 0f;
		StartCoroutine(LerpOverlay(5f));
	}
}
