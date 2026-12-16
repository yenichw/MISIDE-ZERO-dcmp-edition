using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Input/Starter")]
	public class Starter : NodeBase
	{
		[SerializeField]
		[Outlet]
		private VoidEvent _onStartEvent = new VoidEvent();

		private void Start()
		{
			_onStartEvent.Invoke();
		}
	}
}
