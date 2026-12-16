using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class WorldOutline : MonoBehaviour
{
	public Material outlineMaterial;

	public Color outlineColor;

	private Material runtimeMat;

	private Camera cam;

	private Coroutine colorRoutine;

	private bool outlineEnabled = true;

	private static readonly int OutlineColorId = Shader.PropertyToID("_OutlineColor");

	private static readonly int DepthMultId = Shader.PropertyToID("_DepthMult");

	private void Awake()
	{
		cam = GetComponent<Camera>();
		EnsureMaterial();
	}

	private void OnEnable()
	{
		EnsureMaterial();
		if (runtimeMat != null && cam != null)
		{
			cam.depthTextureMode |= DepthTextureMode.DepthNormals;
		}
	}

	private void EnsureMaterial()
	{
		if (!(runtimeMat != null) && !(outlineMaterial == null) && !(outlineMaterial.shader == null) && outlineMaterial.shader.isSupported)
		{
			runtimeMat = new Material(outlineMaterial);
			runtimeMat.SetColor(OutlineColorId, outlineColor);
			runtimeMat.SetFloat(DepthMultId, outlineEnabled ? 0.5f : 0f);
		}
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (runtimeMat != null)
		{
			Graphics.Blit(source, destination, runtimeMat);
		}
		else
		{
			Graphics.Blit(source, destination);
		}
	}

	public void SetOutlineColor(Color newColor, bool lerp, float lerpTime = 1f)
	{
		outlineColor = newColor;
		StopColorRoutine();
		if (!(runtimeMat == null))
		{
			if (lerp && lerpTime > 0f && base.isActiveAndEnabled)
			{
				colorRoutine = StartCoroutine(LerpOutlineColor(newColor, lerpTime));
			}
			else
			{
				runtimeMat.SetColor(OutlineColorId, newColor);
			}
		}
	}

	public void ToggleOutline(bool enable)
	{
		outlineEnabled = enable;
		if (runtimeMat != null)
		{
			runtimeMat.SetFloat(DepthMultId, enable ? 0.5f : 0f);
		}
	}

	private IEnumerator LerpOutlineColor(Color newColor, float lerpTime)
	{
		float t = 0f;
		Color startOutlineColor = runtimeMat.GetColor(OutlineColorId);
		while (t < lerpTime)
		{
			t += Time.deltaTime;
			Color value = Color.Lerp(startOutlineColor, newColor, t / lerpTime);
			runtimeMat.SetColor(OutlineColorId, value);
			yield return null;
		}
		runtimeMat.SetColor(OutlineColorId, newColor);
		colorRoutine = null;
	}

	private void StopColorRoutine()
	{
		if (colorRoutine != null)
		{
			StopCoroutine(colorRoutine);
		}
		colorRoutine = null;
	}

	private void OnDisable()
	{
		StopColorRoutine();
	}

	private void OnDestroy()
	{
		if (runtimeMat != null)
		{
			Object.Destroy(runtimeMat);
		}
	}
}
