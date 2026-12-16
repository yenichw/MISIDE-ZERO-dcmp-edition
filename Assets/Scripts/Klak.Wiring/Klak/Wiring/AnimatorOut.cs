using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Output/Component/Animator Out")]
	public class AnimatorOut : NodeBase
	{
		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private string _changeStateTo;

		[Inlet]
		public float speed
		{
			set
			{
				if (base.enabled && !(_animator == null))
				{
					_animator.speed = value;
				}
			}
		}

		[Inlet]
		public void ChangeState()
		{
			_animator.Play(_changeStateTo);
		}
	}
}
