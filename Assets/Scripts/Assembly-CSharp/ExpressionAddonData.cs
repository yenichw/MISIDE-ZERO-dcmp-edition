using System;
using UnityEngine;

[Serializable]
public class ExpressionAddonData
{
	public string expressionName;

	public Texture2D overlayTexture;

	[Range(0f, 1f)]
	public float targetAlpha = 1f;

	public float fadeSpeed = 5f;
}
