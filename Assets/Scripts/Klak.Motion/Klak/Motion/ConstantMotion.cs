using UnityEngine;

namespace Klak.Motion
{
	[AddComponentMenu("Klak/Motion/Constant Motion")]
	public class ConstantMotion : MonoBehaviour
	{
		public enum TranslationMode
		{
			Off = 0,
			XAxis = 1,
			YAxis = 2,
			ZAxis = 3,
			Vector = 4,
			Random = 5
		}

		public enum RotationMode
		{
			Off = 0,
			XAxis = 1,
			YAxis = 2,
			ZAxis = 3,
			Vector = 4,
			Random = 5
		}

		[SerializeField]
		private TranslationMode _translationMode;

		[SerializeField]
		private Vector3 _translationVector = Vector3.forward;

		[SerializeField]
		private float _translationSpeed = 1f;

		[SerializeField]
		private RotationMode _rotationMode;

		[SerializeField]
		private Vector3 _rotationAxis = Vector3.up;

		[SerializeField]
		private float _rotationSpeed = 30f;

		[SerializeField]
		private bool _useLocalCoordinate = true;

		private Vector3 _randomVectorT;

		private Vector3 _randomVectorR;

		public TranslationMode translationMode
		{
			get
			{
				return _translationMode;
			}
			set
			{
				_translationMode = value;
			}
		}

		public Vector3 translationVector
		{
			get
			{
				return _translationVector;
			}
			set
			{
				_translationVector = value;
			}
		}

		public float translationSpeed
		{
			get
			{
				return _translationSpeed;
			}
			set
			{
				_translationSpeed = value;
			}
		}

		public RotationMode rotationMode
		{
			get
			{
				return _rotationMode;
			}
			set
			{
				_rotationMode = value;
			}
		}

		public Vector3 rotationAxis
		{
			get
			{
				return _rotationAxis;
			}
			set
			{
				_rotationAxis = value;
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

		public bool useLocalCoordinate
		{
			get
			{
				return _useLocalCoordinate;
			}
			set
			{
				_useLocalCoordinate = value;
			}
		}

		private Vector3 TranslationVector => _translationMode switch
		{
			TranslationMode.XAxis => Vector3.right, 
			TranslationMode.YAxis => Vector3.up, 
			TranslationMode.ZAxis => Vector3.forward, 
			TranslationMode.Vector => _translationVector, 
			_ => _randomVectorT, 
		};

		private Vector3 RotationVector => _rotationMode switch
		{
			RotationMode.XAxis => Vector3.right, 
			RotationMode.YAxis => Vector3.up, 
			RotationMode.ZAxis => Vector3.forward, 
			RotationMode.Vector => _rotationAxis, 
			_ => _randomVectorR, 
		};

		private void Start()
		{
			_randomVectorT = Random.onUnitSphere;
			_randomVectorR = Random.onUnitSphere;
		}

		private void Update()
		{
			float deltaTime = Time.deltaTime;
			if (_translationMode != TranslationMode.Off)
			{
				Vector3 vector = TranslationVector * _translationSpeed * deltaTime;
				if (_useLocalCoordinate)
				{
					base.transform.localPosition += vector;
				}
				else
				{
					base.transform.position += vector;
				}
			}
			if (_rotationMode != RotationMode.Off)
			{
				Quaternion quaternion = Quaternion.AngleAxis(_rotationSpeed * deltaTime, RotationVector);
				if (_useLocalCoordinate)
				{
					base.transform.localRotation = quaternion * base.transform.localRotation;
				}
				else
				{
					base.transform.rotation = quaternion * base.transform.rotation;
				}
			}
		}
	}
}
