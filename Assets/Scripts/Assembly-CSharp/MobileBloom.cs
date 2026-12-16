using UnityEngine;

[RequireComponent(typeof(Camera))]
public class MobileBloom : MonoBehaviour
{
	public Material bloomMaterial;

	[Header("Tuning")]
	[Range(0f, 1.5f)]
	public float threshold = 0.8f;

	[Range(0f, 5f)]
	public float intensity = 1.5f;

	[Range(1f, 10f)]
	public float exposureBoost = 3f;

	[Range(1f, 4f)]
	public int blurIterations = 3;

	private RenderTexture[] textures = new RenderTexture[16];

	public bool IsSupported
	{
		get
		{
			if (bloomMaterial != null && bloomMaterial.shader != null && bloomMaterial.shader.isSupported)
			{
				return bloomMaterial.passCount >= 2;
			}
			return false;
		}
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (!IsSupported || intensity <= 0.001f)
		{
			Graphics.Blit(source, destination);
			return;
		}
		bloomMaterial.SetFloat("_Threshold", threshold);
		bloomMaterial.SetFloat("_Intensity", intensity);
		bloomMaterial.SetFloat("_Exposure", exposureBoost);
		int num = Mathf.Max(1, source.width / 2);
		int num2 = Mathf.Max(1, source.height / 2);
		int num3 = Mathf.Clamp(blurIterations, 1, 4);
		RenderTexture temporary = RenderTexture.GetTemporary(num, num2, 0, source.format);
		temporary.filterMode = FilterMode.Bilinear;
		Graphics.Blit(source, temporary, bloomMaterial, 0);
		RenderTexture renderTexture = temporary;
		textures[0] = renderTexture;
		int i;
		for (i = 1; i < num3; i++)
		{
			if (num < 4)
			{
				break;
			}
			if (num2 < 4)
			{
				break;
			}
			num /= 2;
			num2 /= 2;
			temporary = RenderTexture.GetTemporary(num, num2, 0, source.format);
			temporary.filterMode = FilterMode.Bilinear;
			Graphics.Blit(renderTexture, temporary);
			renderTexture = temporary;
			textures[i] = renderTexture;
		}
		for (i -= 2; i >= 0; i--)
		{
			temporary = textures[i];
			textures[i] = null;
			Graphics.Blit(renderTexture, temporary);
			RenderTexture.ReleaseTemporary(renderTexture);
			renderTexture = temporary;
		}
		bloomMaterial.SetTexture("_BloomTex", renderTexture);
		Graphics.Blit(source, destination, bloomMaterial, 1);
		RenderTexture.ReleaseTemporary(renderTexture);
	}
}
