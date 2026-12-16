using System;
using System.Reflection;
using UnityEngine;

namespace MCPForUnity.Runtime.Helpers
{
	public static class UnityFindObjectsCompat
	{
		private static MethodInfo _findObjectsOfTypeByType;

		private static bool _findObjectsOfTypeByTypeProbed;

		private static MethodInfo _findObjectsOfTypeWithInactive;

		private static bool _findObjectsOfTypeWithInactiveProbed;

		private static MethodInfo _findObjectOfTypeByType;

		private static bool _findObjectOfTypeByTypeProbed;

		public static T[] FindAll<T>() where T : UnityEngine.Object
		{
			UnityEngine.Object[] array = LegacyFindObjectsOfType(typeof(T));
			if (array == null)
			{
				return Array.Empty<T>();
			}
			T[] array2 = new T[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = (T)array[i];
			}
			return array2;
		}

		public static UnityEngine.Object[] FindAll(Type type)
		{
			return LegacyFindObjectsOfType(type) ?? Array.Empty<UnityEngine.Object>();
		}

		public static UnityEngine.Object[] FindAll(Type type, bool includeInactive)
		{
			return LegacyFindObjectsOfType(type, includeInactive) ?? Array.Empty<UnityEngine.Object>();
		}

		public static UnityEngine.Object FindAny(Type type)
		{
			return LegacyFindObjectOfType(type);
		}

		private static UnityEngine.Object[] LegacyFindObjectsOfType(Type type)
		{
			if (!_findObjectsOfTypeByTypeProbed)
			{
				_findObjectsOfTypeByTypeProbed = true;
				_findObjectsOfTypeByType = typeof(UnityEngine.Object).GetMethod("FindObjectsOfType", BindingFlags.Static | BindingFlags.Public, null, new Type[1] { typeof(Type) }, null);
			}
			if (_findObjectsOfTypeByType == null)
			{
				return null;
			}
			try
			{
				return (UnityEngine.Object[])_findObjectsOfTypeByType.Invoke(null, new object[1] { type });
			}
			catch
			{
				return null;
			}
		}

		private static UnityEngine.Object[] LegacyFindObjectsOfType(Type type, bool includeInactive)
		{
			if (!_findObjectsOfTypeWithInactiveProbed)
			{
				_findObjectsOfTypeWithInactiveProbed = true;
				_findObjectsOfTypeWithInactive = typeof(UnityEngine.Object).GetMethod("FindObjectsOfType", BindingFlags.Static | BindingFlags.Public, null, new Type[2]
				{
					typeof(Type),
					typeof(bool)
				}, null);
			}
			if (_findObjectsOfTypeWithInactive == null)
			{
				return LegacyFindObjectsOfType(type);
			}
			try
			{
				return (UnityEngine.Object[])_findObjectsOfTypeWithInactive.Invoke(null, new object[2] { type, includeInactive });
			}
			catch
			{
				return null;
			}
		}

		private static UnityEngine.Object LegacyFindObjectOfType(Type type)
		{
			if (!_findObjectOfTypeByTypeProbed)
			{
				_findObjectOfTypeByTypeProbed = true;
				_findObjectOfTypeByType = typeof(UnityEngine.Object).GetMethod("FindObjectOfType", BindingFlags.Static | BindingFlags.Public, null, new Type[1] { typeof(Type) }, null);
			}
			if (_findObjectOfTypeByType == null)
			{
				return null;
			}
			try
			{
				return (UnityEngine.Object)_findObjectOfTypeByType.Invoke(null, new object[1] { type });
			}
			catch
			{
				return null;
			}
		}
	}
}
