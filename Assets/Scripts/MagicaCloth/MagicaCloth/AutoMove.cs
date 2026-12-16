using System;
using UnityEngine;

namespace MagicaCloth
{
	public class AutoMove : MonoBehaviour
	{
		[SerializeField]
		private Vector3 direction = Vector3.up;

		[SerializeField]
		private float length = 0.5f;

		[SerializeField]
		[Range(0.1f, 10f)]
		private float interval = 2f;

		private Vector3 startPosition;

		private float time;

		private void Start()
		{
			startPosition = base.transform.localPosition;
		}

		private void Update()
		{
			time += Time.deltaTime;
			float f = time % interval / interval * MathF.PI * 2f;
			Vector3 vector = Vector3.Scale(direction, new Vector3(Mathf.Sin(f), Mathf.Sin(f), Mathf.Cos(f))) * length;
			base.transform.localPosition = startPosition + vector;
		}

		public void OnMoveButton()
		{
			base.enabled = !base.enabled;
		}
	}
}
