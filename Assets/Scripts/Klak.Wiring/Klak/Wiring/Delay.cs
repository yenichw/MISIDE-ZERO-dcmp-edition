using System.Collections.Generic;
using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Switching/Delay")]
	public class Delay : NodeBase
	{
		public enum TimeUnit
		{
			Second = 0,
			Frame = 1
		}

		[SerializeField]
		private TimeUnit _timeUnit;

		[SerializeField]
		private float _interval = 1f;

		[SerializeField]
		[Outlet]
		private VoidEvent _outputEvent = new VoidEvent();

		private Queue<float> _timeQueue = new Queue<float>();

		private float CurrentTime
		{
			get
			{
				if (_timeUnit != TimeUnit.Second)
				{
					return Time.frameCount;
				}
				return Time.time;
			}
		}

		[Inlet]
		public void Trigger()
		{
			_timeQueue.Enqueue(CurrentTime);
		}

		private void Update()
		{
			while (_timeQueue.Count > 0 && _timeQueue.Peek() + _interval < CurrentTime)
			{
				_outputEvent.Invoke();
				_timeQueue.Dequeue();
			}
		}
	}
}
