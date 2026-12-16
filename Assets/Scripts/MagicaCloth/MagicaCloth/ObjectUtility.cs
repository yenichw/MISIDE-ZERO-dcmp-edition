using UnityEngine;
using UnityEngine.Rendering;

namespace MagicaCloth
{
	public static class ObjectUtility
	{
		public static GameObject[] PlaceRandomCubes(int count, Vector3 center, float radius)
		{
			GameObject[] array = new GameObject[count];
			GameObject gameObject = MakeStrippedCube();
			for (int i = 0; i < count; i++)
			{
				GameObject gameObject2 = Object.Instantiate(gameObject);
				gameObject2.transform.position = center + Random.insideUnitSphere * radius;
				array[i] = gameObject2;
			}
			Object.Destroy(gameObject);
			return array;
		}

		public static GameObject[] PlaceRandomCubes(int count)
		{
			return PlaceRandomCubes(count, Vector3.zero, 0f);
		}

		public static GameObject MakeStrippedCube()
		{
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
			MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
			component.shadowCastingMode = ShadowCastingMode.Off;
			component.receiveShadows = false;
			gameObject.GetComponent<Collider>().enabled = false;
			return gameObject;
		}

		public static GameObject[] PlaceRandomGameObject(int count, Vector3 center, float radius, GameObject prefab)
		{
			GameObject[] array = new GameObject[count];
			for (int i = 0; i < count; i++)
			{
				GameObject gameObject = Object.Instantiate(prefab);
				gameObject.transform.position = center + Random.insideUnitSphere * radius;
				array[i] = gameObject;
			}
			return array;
		}
	}
}
