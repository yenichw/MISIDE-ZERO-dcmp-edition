using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Output/Generic/Event Out")]
	public class EventOut : NodeBase
	{
		[SerializeField]
		private VoidEvent _event;

		[Inlet]
		public void Bang()
		{
			_event.Invoke();
		}
	}
}
