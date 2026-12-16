using UnityEngine;

public interface ILighting
{
	void ApplyColor(Color color, bool lerp, float lerpTime = 1f);

	int GetThemeIndex();

	LightingObjectType GetObjectType();
}
