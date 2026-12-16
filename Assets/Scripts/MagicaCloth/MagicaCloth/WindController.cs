using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	public class WindController : MonoBehaviour
	{
		[SerializeField]
		private WindZone unityWindZone;

		[SerializeField]
		private float unityWindZoneScale = 0.1f;

		[SerializeField]
		private Renderer arrowRenderer;

		[SerializeField]
		private Gradient arrowGradient = new Gradient();

		[SerializeField]
		private List<Transform> rotationTransforms = new List<Transform>();

		[SerializeField]
		private GameObject blastWavePrefab;

		[SerializeField]
		private float blastWaveSpawnRadius = 3f;

		private float angleY;

		private float angleX;

		private MagicaDirectionalWind Wind => GetComponent<MagicaDirectionalWind>();

		private void Start()
		{
		}

		public void OnDirectionY(float value)
		{
			angleY = value;
			UpdateDirection();
		}

		public void OnDirectionX(float value)
		{
			angleX = value;
			UpdateDirection();
		}

		public void OnMain(float value)
		{
			Wind.Main = value;
			if ((bool)unityWindZone)
			{
				unityWindZone.windMain = value * unityWindZoneScale;
			}
			if ((bool)arrowRenderer)
			{
				float time = Mathf.InverseLerp(0f, 50f, value);
				Color color = arrowGradient.Evaluate(time);
				arrowRenderer.material.color = color;
			}
		}

		public void OnTurbulence(float value)
		{
			Wind.Turbulence = value;
		}

		public void OnFrequency(float value)
		{
			Wind.Frequency = value;
		}

		public void OnBlastWave()
		{
			if (!(blastWavePrefab == null))
			{
				Vector3 position = Random.insideUnitSphere * blastWaveSpawnRadius;
				position.y = 0f;
				Vector3 position2 = base.transform.TransformPoint(position);
				Object.Instantiate(blastWavePrefab, position2, Quaternion.identity);
			}
		}

		private void UpdateDirection()
		{
			Quaternion localRotation = Quaternion.Euler(angleX, angleY, 0f);
			foreach (Transform rotationTransform in rotationTransforms)
			{
				if ((bool)rotationTransform)
				{
					rotationTransform.localRotation = localRotation;
				}
			}
			Wind.DirectionAngleX = angleX;
			Wind.DirectionAngleY = angleY;
		}
	}
}
