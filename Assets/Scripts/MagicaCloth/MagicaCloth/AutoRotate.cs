using System;
using UnityEngine;

namespace MagicaCloth
{
	public class AutoRotate : MonoBehaviour
	{
		[SerializeField]
		private Vector3 rotateAngle = Vector3.zero;

		[SerializeField]
		[Range(0.1f, 5f)]
		private float interval = 2f;

		private float time;

		private void Start()
		{
		}

		private void Update()
		{
			time += Time.deltaTime;
			float num = Mathf.Sin(time % interval / interval * MathF.PI * 2f);
			base.transform.eulerAngles = rotateAngle * num;
		}

		public void OnMoveButton()
		{
			base.enabled = !base.enabled;
		}
	}
}
