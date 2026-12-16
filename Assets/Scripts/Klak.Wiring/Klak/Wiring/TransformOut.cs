using UnityEngine;

namespace Klak.Wiring
{
	[AddComponentMenu("Klak/Wiring/Output/Component/Transform Out")]
	public class TransformOut : NodeBase
	{
		[SerializeField]
		private Transform _targetTransform;

		[SerializeField]
		private bool _addToOriginal = true;

		private Vector3 _originalPosition;

		private Quaternion _originalRotation;

		private Vector3 _originalScale;

		[Inlet]
		public Vector3 position
		{
			set
			{
				if (base.enabled && !(_targetTransform == null))
				{
					_targetTransform.localPosition = (_addToOriginal ? (_originalPosition + value) : value);
				}
			}
		}

		[Inlet]
		public Quaternion rotation
		{
			set
			{
				if (base.enabled && !(_targetTransform == null))
				{
					_targetTransform.localRotation = (_addToOriginal ? (_originalRotation * value) : value);
				}
			}
		}

		[Inlet]
		public Vector3 scale
		{
			set
			{
				if (base.enabled && !(_targetTransform == null))
				{
					_targetTransform.localScale = (_addToOriginal ? (_originalScale + value) : value);
				}
			}
		}

		[Inlet]
		public float uniformScale
		{
			set
			{
				if (base.enabled && !(_targetTransform == null))
				{
					Vector3 localScale = Vector3.one * value;
					if (_addToOriginal)
					{
						localScale += _originalScale;
					}
					_targetTransform.localScale = localScale;
				}
			}
		}

		private void OnEnable()
		{
			if (_targetTransform != null)
			{
				_originalPosition = _targetTransform.localPosition;
				_originalRotation = _targetTransform.localRotation;
				_originalScale = _targetTransform.localScale;
			}
		}

		private void OnDisable()
		{
			if (_targetTransform != null)
			{
				_targetTransform.localPosition = _originalPosition;
				_targetTransform.localRotation = _originalRotation;
				_targetTransform.localScale = _originalScale;
			}
		}
	}
}
