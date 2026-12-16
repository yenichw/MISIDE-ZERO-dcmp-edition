using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Animation/Float Animation")]
	public class FloatAnimation : NodeBase
	{
		[SerializeField]
		private AnimationCurve _curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

		[SerializeField]
		private float _speed = 1f;

		[SerializeField]
		private bool _playOnStart = true;

		[SerializeField]
		[Outlet]
		private FloatEvent _floatEvent = new FloatEvent();

		private float _time;

		private float _timeScale;

		private bool _isPlaying;

		[Inlet]
		public float timeScale
		{
			set
			{
				_timeScale = value;
			}
		}

		[Inlet]
		public void Play()
		{
			_time = 0f;
			_isPlaying = true;
		}

		[Inlet]
		public void Stop()
		{
			_isPlaying = false;
		}

		[Inlet]
		public void TogglePause()
		{
			_isPlaying = !_isPlaying;
		}

		private void Start()
		{
			_isPlaying = _playOnStart;
			_timeScale = 1f;
		}

		private void Update()
		{
			if (_isPlaying)
			{
				_time += Time.deltaTime * _speed * _timeScale;
				_floatEvent.Invoke(_curve.Evaluate(_time));
			}
		}
	}
}
