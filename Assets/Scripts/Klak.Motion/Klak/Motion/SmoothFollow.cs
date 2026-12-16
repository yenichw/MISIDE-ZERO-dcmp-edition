using Klak.Math;
using Klak.VectorMathExtension;
using UnityEngine;

namespace Klak.Motion
{
	[AddComponentMenu("Klak/Motion/Smooth Follow")]
	public class SmoothFollow : MonoBehaviour
	{
		public enum Interpolator
		{
			Exponential = 0,
			Spring = 1,
			DampedSpring = 2
		}

		[SerializeField]
		private Interpolator _interpolator = Interpolator.DampedSpring;

		[SerializeField]
		private Transform _target;

		[SerializeField]
		[Range(0f, 20f)]
		private float _positionSpeed = 2f;

		[SerializeField]
		[Range(0f, 20f)]
		private float _rotationSpeed = 2f;

		[SerializeField]
		private float _jumpDistance = 1f;

		[SerializeField]
		[Range(0f, 360f)]
		private float _jumpAngle = 60f;

		private Vector3 _vposition;

		private Vector4 _vrotation;

		public Interpolator interpolationType
		{
			get
			{
				return _interpolator;
			}
			set
			{
				_interpolator = value;
			}
		}

		public Transform target
		{
			get
			{
				return _target;
			}
			set
			{
				_target = value;
			}
		}

		public float positionSpeed
		{
			get
			{
				return _positionSpeed;
			}
			set
			{
				_positionSpeed = value;
			}
		}

		public float rotationSpeed
		{
			get
			{
				return _rotationSpeed;
			}
			set
			{
				_rotationSpeed = value;
			}
		}

		public float jumpDistance
		{
			get
			{
				return _jumpDistance;
			}
			set
			{
				_jumpDistance = value;
			}
		}

		public float jumpAngle
		{
			get
			{
				return _jumpAngle;
			}
			set
			{
				_jumpAngle = value;
			}
		}

		public void Snap()
		{
			if (_positionSpeed > 0f)
			{
				base.transform.position = target.position;
			}
			if (_rotationSpeed > 0f)
			{
				base.transform.rotation = target.rotation;
			}
		}

		public void JumpRandomly()
		{
			float num = Random.Range(0.5f, 1f);
			float num2 = Random.Range(0.5f, 1f);
			Vector3 vector = Random.onUnitSphere * _jumpDistance * num;
			Quaternion quaternion = Quaternion.AngleAxis(_jumpAngle * num2, Random.onUnitSphere);
			base.transform.position = vector + target.position;
			base.transform.rotation = quaternion * target.rotation;
		}

		private Vector3 SpringPosition(Vector3 current, Vector3 target)
		{
			_vposition = ETween.Step(_vposition, Vector3.zero, 1f + _positionSpeed * 0.5f);
			_vposition += (target - current) * (_positionSpeed * 0.1f);
			return current + _vposition * Time.deltaTime;
		}

		private Quaternion SpringRotation(Quaternion current, Quaternion target)
		{
			Vector4 vector = current.ToVector4();
			Vector4 vector2 = target.ToVector4();
			_vrotation = ETween.Step(_vrotation, Vector4.zero, 1f + _rotationSpeed * 0.5f);
			_vrotation += (vector2 - vector) * (_rotationSpeed * 0.1f);
			return (vector + _vrotation * Time.deltaTime).ToNormalizedQuaternion();
		}

		private void Update()
		{
			if (_interpolator == Interpolator.Exponential)
			{
				if (_positionSpeed > 0f)
				{
					base.transform.position = ETween.Step(base.transform.position, target.position, _positionSpeed);
				}
				if (_rotationSpeed > 0f)
				{
					base.transform.rotation = ETween.Step(base.transform.rotation, target.rotation, _rotationSpeed);
				}
			}
			else if (_interpolator == Interpolator.DampedSpring)
			{
				if (_positionSpeed > 0f)
				{
					base.transform.position = DTween.Step(base.transform.position, target.position, ref _vposition, _positionSpeed);
				}
				if (_rotationSpeed > 0f)
				{
					base.transform.rotation = DTween.Step(base.transform.rotation, target.rotation, ref _vrotation, _rotationSpeed);
				}
			}
			else
			{
				if (_positionSpeed > 0f)
				{
					base.transform.position = SpringPosition(base.transform.position, target.position);
				}
				if (_rotationSpeed > 0f)
				{
					base.transform.rotation = SpringRotation(base.transform.rotation, target.rotation);
				}
			}
		}
	}
}
