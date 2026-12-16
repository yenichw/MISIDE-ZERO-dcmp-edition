using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Convertion/Color Ramp")]
	public class ColorRamp : NodeBase
	{
		public enum ColorMode
		{
			Gradient = 0,
			ColorArray = 1
		}

		[SerializeField]
		private ColorMode _colorMode;

		[SerializeField]
		private Gradient _gradient = new Gradient();

		[SerializeField]
		[ColorUsage(true, true)]
		private Color[] _colorArray = new Color[2]
		{
			Color.black,
			Color.white
		};

		[SerializeField]
		[Outlet]
		private ColorEvent _colorEvent = new ColorEvent();

		[Inlet]
		public float parameter
		{
			set
			{
				if (base.enabled)
				{
					if (_colorMode == ColorMode.Gradient)
					{
						_colorEvent.Invoke(_gradient.Evaluate(value));
						return;
					}
					int num = _colorArray.Length;
					int value2 = Mathf.FloorToInt(value * (float)(num - 1));
					value2 = Mathf.Clamp(value2, 0, num - 2);
					float t = value * (float)(num - 1) - (float)value2;
					Color arg = Color.Lerp(_colorArray[value2], _colorArray[value2 + 1], t);
					_colorEvent.Invoke(arg);
				}
			}
		}
	}
}
