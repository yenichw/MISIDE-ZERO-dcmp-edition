using System.Collections;
using UnityEngine;

namespace MagicaCloth
{
	public class CopyObject : MonoBehaviour
	{
		public int seed;

		public int count = 1;

		public float radius = 5f;

		public GameObject prefab;

		public int delayFrame;

		private void Awake()
		{
		}

		private void Start()
		{
			StartCoroutine(CreateObject());
		}

		private IEnumerator CreateObject()
		{
			Random.InitState(seed);
			for (int i = 0; i < count; i++)
			{
				GameObject obj = Object.Instantiate(prefab);
				Vector2 vector = Random.insideUnitCircle * radius;
				obj.transform.position = base.transform.position + new Vector3(vector.x, 0f, vector.y);
				if (delayFrame > 0)
				{
					for (int j = 0; j < delayFrame; j++)
					{
						yield return null;
					}
				}
			}
		}
	}
}
