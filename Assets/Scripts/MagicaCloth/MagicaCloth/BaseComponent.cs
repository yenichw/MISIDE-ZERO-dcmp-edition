using UnityEngine;

namespace MagicaCloth
{
	public abstract class BaseComponent : MonoBehaviour
	{
		public abstract ComponentType GetComponentType();
	}
}
