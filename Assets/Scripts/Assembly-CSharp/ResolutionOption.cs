using System;

[Serializable]
public struct ResolutionOption
{
	public int width;

	public int height;

	public ResolutionOption(int w, int h)
	{
		width = w;
		height = h;
	}
}
