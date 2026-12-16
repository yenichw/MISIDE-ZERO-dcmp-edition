using System.Collections;
using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Switching/Repeat")]
	public class Repeat : NodeBase
	{
		[SerializeField]
		private int _repeatCount = 3;

		[SerializeField]
		private float _interval = 0.5f;

		[SerializeField]
		[Outlet]
		private VoidEvent _outputEvent = new VoidEvent();

		[Inlet]
		public void Trigger()
		{
			StartCoroutine(InvokeRepeatedly());
		}

		private IEnumerator InvokeRepeatedly()
		{
			for (int i = 0; i < _repeatCount; i++)
			{
				_outputEvent.Invoke();
				yield return new WaitForSeconds(_interval);
			}
		}
	}
}
