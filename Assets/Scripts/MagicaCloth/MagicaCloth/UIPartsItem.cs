using System;
using UnityEngine;
using UnityEngine.UI;

namespace MagicaCloth
{
	public class UIPartsItem : MonoBehaviour
	{
		public Text text;

		public Button prefButton;

		public Button nextButton;

		private int id;

		private void Start()
		{
		}

		public void Init(string title, int id, Action<int, int> onClick)
		{
			text.text = title;
			this.id = id;
			prefButton.onClick.AddListener(() =>
			{
				onClick(this.id, -1);
			});
			nextButton.onClick.AddListener(() =>
			{
				onClick(this.id, 1);
			});
		}
	}
}
