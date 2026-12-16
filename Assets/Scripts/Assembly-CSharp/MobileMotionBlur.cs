using UnityEngine;

[RequireComponent(typeof(Camera))]
public class MobileMotionBlur : MonoBehaviour
{
	public Material radialBlurMaterial;

	[Header("Tuning")]
	public float maxBlur = 0.08f;

	public float blurSensitivity = 0.05f;

	public float recoverySpeed = 10f;

	private float currentBlur;

	private float targetBlur;

	private void Update()
	{
		float num = Mathf.Abs(Input.GetAxis("Mouse X"));
		float num2 = Mathf.Abs(Input.GetAxis("Mouse Y"));
		float num3 = num + num2;
		targetBlur = Mathf.Clamp(num3 * blurSensitivity, 0f, maxBlur);
		currentBlur = Mathf.Lerp(currentBlur, targetBlur, Time.deltaTime * recoverySpeed);
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (currentBlur > 0.001f && radialBlurMaterial != null)
		{
			radialBlurMaterial.SetFloat("_BlurStrength", currentBlur);
			Graphics.Blit(source, destination, radialBlurMaterial);
		}
		else
		{
			Graphics.Blit(source, destination);
		}
	}
}
