using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Convertion/HSB Color")]
	public class HSBColor : NodeBase
	{
		[SerializeField]
		[Range(0f, 1f)]
		private float _hue;

		[SerializeField]
		[Range(0f, 1f)]
		private float _saturation = 1f;

		[SerializeField]
		private float _brightness = 1f;

		[SerializeField]
		private float _alpha = 1f;

		[SerializeField]
		[Outlet]
		private ColorEvent _colorEvent = new ColorEvent();

		[Inlet]
		public float hue
		{
			set
			{
				_hue = value;
				if (base.enabled)
				{
					UpdateAndInvoke();
				}
			}
		}

		[Inlet]
		public float saturation
		{
			set
			{
				_saturation = value;
				if (base.enabled)
				{
					UpdateAndInvoke();
				}
			}
		}

		[Inlet]
		public float brightness
		{
			set
			{
				_brightness = value;
				if (base.enabled)
				{
					UpdateAndInvoke();
				}
			}
		}

		[Inlet]
		public float alpha
		{
			set
			{
				_alpha = value;
				if (base.enabled)
				{
					UpdateAndInvoke();
				}
			}
		}

		private void UpdateAndInvoke()
		{
			Color arg = Color.HSVToRGB(_hue - Mathf.Floor(_hue), _saturation, _brightness);
			arg.a = _alpha;
			_colorEvent.Invoke(arg);
		}
	}
}
