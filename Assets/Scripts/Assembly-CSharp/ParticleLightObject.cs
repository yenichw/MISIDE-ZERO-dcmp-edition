using System.Collections;
using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class ParticleLightObject : MonoBehaviour, ILighting
{
	private int themeIndex;

	private ParticleSystem particle;

	private ParticleSystem.Particle[] particles;

	private Coroutine colorRoutine;

	private void Awake()
	{
		particle = GetComponent<ParticleSystem>();
	}

	public void ApplyColor(Color color, bool lerp, float lerpTime = 1f)
	{
		if (!(particle == null))
		{
			StopColorRoutine();
			if (lerp && lerpTime > 0f && base.isActiveAndEnabled)
			{
				colorRoutine = StartCoroutine(LerpColor(color, lerpTime));
			}
			else
			{
				SetColor(color);
			}
		}
	}

	private IEnumerator LerpColor(Color target, float duration)
	{
		Color start = particle.main.startColor.color;
		float elapsed = 0f;
		while (elapsed < duration)
		{
			elapsed += Time.deltaTime;
			SetColor(Color.Lerp(start, target, elapsed / duration));
			yield return null;
		}
		SetColor(target);
		colorRoutine = null;
	}

	private void SetColor(Color color)
	{
		ParticleSystem.MainModule main = particle.main;
		main.startColor = color;
		int particleCount = particle.particleCount;
		if (particleCount != 0)
		{
			if (particles == null || particles.Length < particleCount)
			{
				particles = new ParticleSystem.Particle[Mathf.NextPowerOfTwo(particleCount)];
			}
			int num = particle.GetParticles(particles);
			for (int i = 0; i < num; i++)
			{
				particles[i].startColor = color;
			}
			particle.SetParticles(particles, num);
		}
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

	public int GetThemeIndex()
	{
		return themeIndex;
	}

	public LightingObjectType GetObjectType()
	{
		return LightingObjectType.Particle;
	}
}
