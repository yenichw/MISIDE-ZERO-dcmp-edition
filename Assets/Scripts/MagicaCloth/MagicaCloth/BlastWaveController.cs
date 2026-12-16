using System.Collections;
using UnityEngine;

namespace MagicaCloth
{
	public class BlastWaveController : MonoBehaviour
	{
		public MagicaAreaWind wind;

		public float attenuationStartTime = 1f;

		public float attenuationTime = 1f;

		private IEnumerator Start()
		{
			if ((bool)wind)
			{
				float main = wind.Main;
				yield return new WaitForSeconds(attenuationStartTime);
				float time = 0f;
				while (time < attenuationTime)
				{
					float num = Mathf.Clamp01(1f - time / attenuationTime);
					wind.Main = main * num;
					time += Time.deltaTime;
					yield return null;
				}
				Object.Destroy(base.gameObject);
			}
		}
	}
}
