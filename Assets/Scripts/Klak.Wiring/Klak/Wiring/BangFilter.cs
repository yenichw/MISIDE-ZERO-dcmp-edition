using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Filter/Bang Filter")]
	public class BangFilter : NodeBase
	{
		[SerializeField]
		private bool _state;

		[SerializeField]
		[Outlet]
		private VoidEvent _bangEvent = new VoidEvent();

		[Inlet]
		public void Bang()
		{
			if (_state)
			{
				_bangEvent.Invoke();
			}
		}

		[Inlet]
		public void Open()
		{
			_state = true;
		}

		[Inlet]
		public void Close()
		{
			_state = false;
		}
	}
}
