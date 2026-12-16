using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Output/System Property Out")]
	public class SystemPropertyOut : NodeBase
	{
		[Inlet]
		public float timeScale
		{
			set
			{
				if (base.enabled)
				{
					Time.timeScale = value;
				}
			}
		}

		[Inlet]
		public Vector3 gravity
		{
			set
			{
				if (base.enabled)
				{
					Physics.gravity = value;
				}
			}
		}

		[Inlet]
		public float ambientIntensity
		{
			set
			{
				if (base.enabled)
				{
					RenderSettings.ambientIntensity = value;
				}
			}
		}

		[Inlet]
		public float reflectionIntensity
		{
			set
			{
				if (base.enabled)
				{
					RenderSettings.reflectionIntensity = value;
				}
			}
		}

		[Inlet]
		public Color fogColor
		{
			set
			{
				if (base.enabled)
				{
					RenderSettings.fogColor = value;
				}
			}
		}

		[Inlet]
		public float fogDensity
		{
			set
			{
				if (base.enabled)
				{
					RenderSettings.fogDensity = value;
				}
			}
		}

		[Inlet]
		public float fogStartDistance
		{
			set
			{
				if (base.enabled)
				{
					RenderSettings.fogStartDistance = value;
				}
			}
		}

		[Inlet]
		public float fogEndDistance
		{
			set
			{
				if (base.enabled)
				{
					RenderSettings.fogEndDistance = value;
				}
			}
		}
	}
}
