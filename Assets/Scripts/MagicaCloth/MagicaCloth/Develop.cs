using System.Diagnostics;
using UnityEngine;

namespace MagicaCloth
{
	public static class Develop
	{
		[Conditional("MAGICACLOTH_DEBUG")]
		public static void Log(string str)
		{
			UnityEngine.Debug.Log(str);
		}
	}
}
