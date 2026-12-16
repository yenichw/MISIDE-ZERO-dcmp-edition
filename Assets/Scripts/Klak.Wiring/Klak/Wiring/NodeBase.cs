using System;
using UnityEngine;
using UnityEngine.Events;

namespace Klak.Wiring
{
	public class NodeBase : MonoBehaviour
	{
		[Serializable]
		public class VoidEvent : UnityEvent
		{
		}

		[Serializable]
		public class FloatEvent : UnityEvent<float>
		{
		}

		[Serializable]
		public class Vector3Event : UnityEvent<Vector3>
		{
		}

		[Serializable]
		public class QuaternionEvent : UnityEvent<Quaternion>
		{
		}

		[Serializable]
		public class ColorEvent : UnityEvent<Color>
		{
		}

		[SerializeField]
		[HideInInspector]
		private Vector2 _wiringNodePosition = uninitializedNodePosition;

		public static Vector2 uninitializedNodePosition => new Vector2(-1000f, -1000f);
	}
}
